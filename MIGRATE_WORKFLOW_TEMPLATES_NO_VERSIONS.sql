USE [WaterSMS];
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID('dbo.workflow_template_versions', 'U') IS NULL
        THROW 52010, 'Expected workflow_template_versions to exist before migration.', 1;

    ALTER TABLE dbo.workflow_steps
        ADD workflow_template_id INT NULL;

    ALTER TABLE dbo.workflow_transitions
        ADD workflow_template_id INT NULL;

    ALTER TABLE dbo.rpa_workflow_instances
        ADD workflow_template_id INT NULL;

    ALTER TABLE dbo.workflow_steps
        ADD is_enabled BIT NOT NULL
                CONSTRAINT DF_workflow_steps_is_enabled DEFAULT (1),
            is_deleted BIT NOT NULL
                CONSTRAINT DF_workflow_steps_is_deleted DEFAULT (0);

    EXEC sys.sp_executesql N'
        UPDATE steps
        SET workflow_template_id = versions.workflow_template_id
        FROM dbo.workflow_steps AS steps
        INNER JOIN dbo.workflow_template_versions AS versions
            ON versions.workflow_template_version_id = steps.workflow_template_version_id;

        UPDATE transitions
        SET workflow_template_id = versions.workflow_template_id
        FROM dbo.workflow_transitions AS transitions
        INNER JOIN dbo.workflow_template_versions AS versions
            ON versions.workflow_template_version_id = transitions.workflow_template_version_id;

        UPDATE instances
        SET workflow_template_id = versions.workflow_template_id
        FROM dbo.rpa_workflow_instances AS instances
        INNER JOIN dbo.workflow_template_versions AS versions
            ON versions.workflow_template_version_id = instances.workflow_template_version_id;

        IF EXISTS (SELECT 1 FROM dbo.workflow_steps WHERE workflow_template_id IS NULL)
           OR EXISTS (SELECT 1 FROM dbo.workflow_transitions WHERE workflow_template_id IS NULL)
           OR EXISTS (SELECT 1 FROM dbo.rpa_workflow_instances WHERE workflow_template_id IS NULL)
            THROW 52011, ''Could not resolve every workflow row to a template.'', 1;
    ';

    DECLARE @ExecuteActionDefinition NVARCHAR(MAX) =
        OBJECT_DEFINITION(OBJECT_ID('dbo.sp_RPAWorkflow_ExecuteAction'));

    IF @ExecuteActionDefinition IS NULL
        THROW 52012, 'sp_RPAWorkflow_ExecuteAction must exist before migration.', 1;

    SET @ExecuteActionDefinition =
        REPLACE(@ExecuteActionDefinition, 'CREATE   PROCEDURE', 'ALTER PROCEDURE');
    SET @ExecuteActionDefinition =
        REPLACE(@ExecuteActionDefinition, 'CREATE PROCEDURE', 'ALTER PROCEDURE');
    SET @ExecuteActionDefinition =
        REPLACE(@ExecuteActionDefinition, '@VersionId', '@WorkflowTemplateId');
    SET @ExecuteActionDefinition =
        REPLACE(
            @ExecuteActionDefinition,
            'workflow_template_version_id',
            'workflow_template_id');
    SET @ExecuteActionDefinition =
        REPLACE(
            @ExecuteActionDefinition,
            'AND s.workflow_template_id = @WorkflowTemplateId;',
            'AND s.workflow_template_id = @WorkflowTemplateId
          AND s.is_enabled = 1
          AND s.is_deleted = 0;');
    SET @ExecuteActionDefinition =
        REPLACE(
            @ExecuteActionDefinition,
            'IF @TransitionType IS NULL',
            'IF @ToStepId IS NOT NULL AND NOT EXISTS (
                SELECT 1
                FROM dbo.workflow_steps
                WHERE workflow_step_id = @ToStepId
                  AND workflow_template_id = @WorkflowTemplateId
                  AND is_enabled = 1
                  AND is_deleted = 0
            )
            BEGIN
                DECLARE @DisabledTargetSequenceNumber INT;

                SELECT @DisabledTargetSequenceNumber = sequence_number
                FROM dbo.workflow_steps
                WHERE workflow_step_id = @ToStepId
                  AND workflow_template_id = @WorkflowTemplateId;

                SET @ToStepId = NULL;

                SELECT TOP (1) @ToStepId = workflow_step_id
                FROM dbo.workflow_steps
                WHERE workflow_template_id = @WorkflowTemplateId
                  AND workflow_step_id <> @CurrentStepId
                  AND is_enabled = 1
                  AND is_deleted = 0
                ORDER BY
                    CASE WHEN sequence_number > @DisabledTargetSequenceNumber THEN 0 ELSE 1 END,
                    ABS(sequence_number - @DisabledTargetSequenceNumber),
                    workflow_step_id;

                IF @ToStepId IS NULL
                    THROW 51031, ''No enabled step is available after the configured step was disabled or removed.'', 1;
            END;

            IF @TransitionType IS NULL');

    IF @ExecuteActionDefinition LIKE '%workflow_template_version_id%'
       OR @ExecuteActionDefinition LIKE '%@VersionId%'
        THROW 52013, 'Could not convert sp_RPAWorkflow_ExecuteAction to template-based routing.', 1;

    EXEC sys.sp_executesql @ExecuteActionDefinition;

    DECLARE @DropVersionForeignKeys NVARCHAR(MAX) = N'';

    SELECT @DropVersionForeignKeys +=
        N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(fk.parent_object_id))
        + N'.' + QUOTENAME(OBJECT_NAME(fk.parent_object_id))
        + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';'
    FROM sys.foreign_keys AS fk
    WHERE fk.parent_object_id = OBJECT_ID('dbo.workflow_template_versions')
       OR fk.referenced_object_id = OBJECT_ID('dbo.workflow_template_versions');

    IF @DropVersionForeignKeys <> N''
        EXEC sys.sp_executesql @DropVersionForeignKeys;

    DECLARE @DropVersionIndexes NVARCHAR(MAX) = N'';

    SELECT @DropVersionIndexes +=
        CASE
            WHEN idx.is_unique_constraint = 1 THEN
                N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(idx.object_id))
                + N'.' + QUOTENAME(OBJECT_NAME(idx.object_id))
                + N' DROP CONSTRAINT ' + QUOTENAME(idx.name) + N';'
            ELSE
                N'DROP INDEX ' + QUOTENAME(idx.name) + N' ON '
                + QUOTENAME(OBJECT_SCHEMA_NAME(idx.object_id))
                + N'.' + QUOTENAME(OBJECT_NAME(idx.object_id)) + N';'
        END
    FROM sys.indexes AS idx
    INNER JOIN sys.index_columns AS ic
        ON ic.object_id = idx.object_id
       AND ic.index_id = idx.index_id
    INNER JOIN sys.columns AS cols
        ON cols.object_id = ic.object_id
       AND cols.column_id = ic.column_id
    WHERE idx.object_id IN
    (
        OBJECT_ID('dbo.workflow_steps'),
        OBJECT_ID('dbo.workflow_transitions'),
        OBJECT_ID('dbo.rpa_workflow_instances')
    )
      AND idx.index_id > 0
      AND idx.is_primary_key = 0
      AND cols.name = 'workflow_template_version_id';

    IF @DropVersionIndexes <> N''
        EXEC sys.sp_executesql @DropVersionIndexes;

    ALTER TABLE dbo.workflow_steps
        ALTER COLUMN workflow_template_id INT NOT NULL;

    ALTER TABLE dbo.workflow_transitions
        ALTER COLUMN workflow_template_id INT NOT NULL;

    ALTER TABLE dbo.rpa_workflow_instances
        ALTER COLUMN workflow_template_id INT NOT NULL;

    ALTER TABLE dbo.workflow_steps
        DROP COLUMN workflow_template_version_id;

    ALTER TABLE dbo.workflow_transitions
        DROP COLUMN workflow_template_version_id;

    ALTER TABLE dbo.rpa_workflow_instances
        DROP COLUMN workflow_template_version_id;

    DROP TABLE dbo.workflow_template_versions;

    ALTER TABLE dbo.workflow_steps
        ADD CONSTRAINT FK_workflow_steps_workflow_templates
        FOREIGN KEY (workflow_template_id)
        REFERENCES dbo.workflow_templates (workflow_template_id);

    ALTER TABLE dbo.workflow_transitions
        ADD CONSTRAINT FK_workflow_transitions_workflow_templates
        FOREIGN KEY (workflow_template_id)
        REFERENCES dbo.workflow_templates (workflow_template_id);

    ALTER TABLE dbo.rpa_workflow_instances
        ADD CONSTRAINT FK_rpa_workflow_instances_workflow_templates
        FOREIGN KEY (workflow_template_id)
        REFERENCES dbo.workflow_templates (workflow_template_id);

    EXEC sys.sp_executesql N'
        CREATE UNIQUE INDEX UQ_workflow_steps_code
            ON dbo.workflow_steps (workflow_template_id, step_code)
            WHERE is_deleted = 0;

        CREATE UNIQUE INDEX UQ_workflow_steps_sequence
            ON dbo.workflow_steps (workflow_template_id, sequence_number)
            WHERE is_deleted = 0;

        CREATE UNIQUE INDEX UX_workflow_steps_one_initial
            ON dbo.workflow_steps (workflow_template_id)
            WHERE is_initial_step = 1 AND is_deleted = 0;

        CREATE UNIQUE INDEX UQ_workflow_transitions_code
            ON dbo.workflow_transitions (workflow_template_id, transition_code);
    ';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE dbo.sp_WorkflowStep_ApplyAvailability
    @WorkflowTemplateId INT,
    @WorkflowStepId INT,
    @ActorUserId INT,
    @IsEnabled BIT,
    @IsDeleted BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.fn_UserHasPermission(
            @ActorUserId, 'Workflow.Template.Manage', 'Global', NULL
        )
    )
        THROW 52020, 'Unauthorized to manage workflow templates.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @SequenceNumber INT,
                @IsInitialStep BIT,
                @TargetStepId INT,
                @Now DATETIME2(7) = SYSUTCDATETIME(),
                @ActionCode VARCHAR(100);

        SELECT
            @SequenceNumber = sequence_number,
            @IsInitialStep = is_initial_step
        FROM dbo.workflow_steps WITH (UPDLOCK, HOLDLOCK)
        WHERE workflow_template_id = @WorkflowTemplateId
          AND workflow_step_id = @WorkflowStepId
          AND is_deleted = 0;

        IF @SequenceNumber IS NULL
            THROW 52021, 'Workflow step was not found in this template.', 1;

        IF @IsDeleted = 1 OR @IsEnabled = 0
        BEGIN
            SELECT TOP (1)
                @TargetStepId = workflow_step_id
            FROM dbo.workflow_steps WITH (UPDLOCK, HOLDLOCK)
            WHERE workflow_template_id = @WorkflowTemplateId
              AND workflow_step_id <> @WorkflowStepId
              AND is_enabled = 1
              AND is_deleted = 0
            ORDER BY
                CASE WHEN sequence_number > @SequenceNumber THEN 0 ELSE 1 END,
                ABS(sequence_number - @SequenceNumber),
                workflow_step_id;

            IF @IsInitialStep = 1 AND @TargetStepId IS NULL
                THROW 52022, 'The template needs another enabled step before its initial step can be disabled or removed.', 1;

            IF @TargetStepId IS NULL
               AND EXISTS (
                   SELECT 1
                   FROM dbo.rpa_workflow_instances WITH (UPDLOCK, HOLDLOCK)
                   WHERE current_step_id = @WorkflowStepId
                     AND workflow_status = 'InProgress'
               )
                THROW 52023, 'No enabled adjacent step is available for in-progress RPAs.', 1;

            IF @TargetStepId IS NOT NULL
            BEGIN
                IF @IsInitialStep = 1
                BEGIN
                    UPDATE dbo.workflow_steps
                    SET is_initial_step = 0
                    WHERE workflow_step_id = @WorkflowStepId;

                    UPDATE dbo.workflow_steps
                    SET is_initial_step = 1
                    WHERE workflow_step_id = @TargetStepId;
                END;

                SET @ActionCode =
                    CASE WHEN @IsDeleted = 1
                         THEN 'STEP_REMOVED'
                         ELSE 'STEP_DISABLED'
                    END;

                INSERT INTO dbo.rpa_workflow_history
                (
                    rpa_workflow_instance_id,
                    from_step_id,
                    to_step_id,
                    action_code,
                    actor_user_id,
                    remarks,
                    content_version,
                    performed_at
                )
                SELECT
                    wi.rpa_workflow_instance_id,
                    @WorkflowStepId,
                    @TargetStepId,
                    @ActionCode,
                    @ActorUserId,
                    'Workflow template step was changed.',
                    r.content_version,
                    @Now
                FROM dbo.rpa_workflow_instances wi
                INNER JOIN dbo.rpas r ON r.rpa_number = wi.rpa_number
                WHERE wi.workflow_template_id = @WorkflowTemplateId
                  AND wi.current_step_id = @WorkflowStepId
                  AND wi.workflow_status = 'InProgress';

                UPDATE dbo.rpa_workflow_instances
                SET current_step_id = @TargetStepId
                WHERE workflow_template_id = @WorkflowTemplateId
                  AND current_step_id = @WorkflowStepId
                  AND workflow_status = 'InProgress';
            END;
        END;

        IF @IsDeleted = 1
        BEGIN
            UPDATE dbo.workflow_steps
            SET is_enabled = 0,
                is_deleted = 1,
                is_initial_step = 0
            WHERE workflow_step_id = @WorkflowStepId;
        END
        ELSE
        BEGIN
            UPDATE dbo.workflow_steps
            SET is_enabled = @IsEnabled
            WHERE workflow_step_id = @WorkflowStepId;
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_WorkflowStep_SetEnabled
    @WorkflowTemplateId INT,
    @WorkflowStepId INT,
    @IsEnabled BIT,
    @ActorUserId INT
AS
BEGIN
    EXEC dbo.sp_WorkflowStep_ApplyAvailability
        @WorkflowTemplateId = @WorkflowTemplateId,
        @WorkflowStepId = @WorkflowStepId,
        @ActorUserId = @ActorUserId,
        @IsEnabled = @IsEnabled,
        @IsDeleted = 0;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_WorkflowStep_Delete
    @WorkflowTemplateId INT,
    @WorkflowStepId INT,
    @ActorUserId INT
AS
BEGIN
    EXEC dbo.sp_WorkflowStep_ApplyAvailability
        @WorkflowTemplateId = @WorkflowTemplateId,
        @WorkflowStepId = @WorkflowStepId,
        @ActorUserId = @ActorUserId,
        @IsEnabled = 0,
        @IsDeleted = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RPAWorkflow_Submit
    @RpaNumber INT,
    @ActorUserId INT,
    @WorkflowTemplateId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @OriginDepartmentId INT,
            @SelectedWorkflowTemplateId INT,
            @InitialStepId INT,
            @InstanceId BIGINT,
            @Now DATETIME2(7) = SYSUTCDATETIME();

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @OriginDepartmentId = r.origin_department_id
        FROM dbo.rpas r WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.users u
            ON u.user_id = @ActorUserId
           AND u.is_active = 1
        WHERE r.rpa_number = @RpaNumber
          AND r.created_by_user_id = @ActorUserId
          AND r.status = 'Pending';

        IF @OriginDepartmentId IS NULL
            THROW 51001, 'RPA not found, not owned by actor, or not in Pending status.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.fn_UserHasPermission(
                @ActorUserId, 'RPA.Create', 'Department', @OriginDepartmentId
            )
        )
            THROW 51002, 'Actor is not authorized to submit an RPA for its origin department.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.rpa_workflow_instances
            WHERE rpa_number = @RpaNumber
        )
            THROW 51003, 'This RPA already has a workflow instance.', 1;

        SELECT TOP (1)
            @SelectedWorkflowTemplateId = workflow_template_id
        FROM dbo.workflow_templates
        WHERE is_active = 1
          AND (
              @WorkflowTemplateId IS NULL
              OR workflow_template_id = @WorkflowTemplateId
          )
        ORDER BY
            CASE WHEN workflow_template_id = @WorkflowTemplateId THEN 0 ELSE 1 END,
            created_at DESC,
            workflow_template_id DESC;

        IF @SelectedWorkflowTemplateId IS NULL
            THROW 51004, 'No active workflow template was found.', 1;

        SELECT @InitialStepId = workflow_step_id
        FROM dbo.workflow_steps
        WHERE workflow_template_id = @SelectedWorkflowTemplateId
          AND is_initial_step = 1
          AND is_enabled = 1
          AND is_deleted = 0;

        IF @InitialStepId IS NULL
            THROW 51005, 'Selected workflow template has no enabled initial step.', 1;

        INSERT dbo.rpa_workflow_instances
        (
            rpa_number,
            workflow_template_id,
            current_step_id,
            workflow_status,
            started_at
        )
        VALUES
        (
            @RpaNumber,
            @SelectedWorkflowTemplateId,
            @InitialStepId,
            'InProgress',
            @Now
        );

        SET @InstanceId = CONVERT(BIGINT, SCOPE_IDENTITY());

        INSERT dbo.rpa_workflow_history
        (
            rpa_workflow_instance_id,
            from_step_id,
            to_step_id,
            action_code,
            actor_user_id,
            remarks,
            content_version,
            performed_at
        )
        SELECT
            @InstanceId,
            NULL,
            @InitialStepId,
            'SUBMIT',
            @ActorUserId,
            NULL,
            r.content_version,
            @Now
        FROM dbo.rpas r
        WHERE r.rpa_number = @RpaNumber;

        COMMIT TRANSACTION;

        SELECT
            @InstanceId AS rpa_workflow_instance_id,
            @RpaNumber AS rpa_number,
            @SelectedWorkflowTemplateId AS workflow_template_id,
            @InitialStepId AS current_step_id,
            'InProgress' AS workflow_status;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

DECLARE @DropLegacyWorkflowProcedures NVARCHAR(MAX) = N'';

SELECT @DropLegacyWorkflowProcedures +=
    N'DROP PROCEDURE ' + QUOTENAME(OBJECT_SCHEMA_NAME(p.object_id))
    + N'.' + QUOTENAME(p.name) + N';'
FROM sys.procedures AS p
INNER JOIN sys.sql_modules AS m
    ON m.object_id = p.object_id
WHERE p.schema_id = SCHEMA_ID('dbo')
  AND (
      m.definition LIKE '%workflow_template_versions%'
      OR m.definition LIKE '%workflow_template_version_id%'
      OR m.definition LIKE '%WorkflowTemplateVersion%'
  )
  AND p.name NOT IN
  (
      'sp_RPAWorkflow_ExecuteAction',
      'sp_RPAWorkflow_Submit'
  );

IF @DropLegacyWorkflowProcedures <> N''
    EXEC sys.sp_executesql @DropLegacyWorkflowProcedures;
GO
