/*
    WaterSMS Postman test data
    -------------------------
    Run this script against the WaterSMS database after the schema and stored
    procedures from script.sql have been installed.

    Test-only credentials:
      Admin:  postman.seed.admin  / PostmanTest123!
      Reader: postman.seed.reader / PostmanTest123!

    Re-running this script resets only the RPA rows marked POSTMAN-SEED-* and
    their workflow history/approval records, so the state-changing Postman
    requests can be tested again. It does not delete unrelated project data.
    Remove these explicitly named test rows/users manually when they are no
    longer needed. Do not use the test accounts in a production database.

    The password hash below was generated and verified with ASP.NET Core
    PasswordHasher<string>.
*/
USE [WaterSMS];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID('dbo.sp_RPAWorkflow_ExecuteAction', 'P') IS NULL
       OR OBJECT_ID('dbo.sp_RPA_Review', 'P') IS NULL
       OR OBJECT_ID('dbo.sp_RPA_Approve', 'P') IS NULL
       OR OBJECT_ID('dbo.sp_RPA_Cancel', 'P') IS NULL
       OR OBJECT_ID('dbo.fn_UserHasPermission', 'IF') IS NULL
        THROW 52003, 'Install the WaterSMS workflow procedures and permission function before running this seed script.', 1;

    DECLARE @Now DATETIME2(7) = SYSUTCDATETIME();
    DECLARE @PasswordHash NVARCHAR(500) =
        N'AQAAAAIAAYagAAAAEFbldD5bNTTrPjeKBDQHE4YeEAgccitONH7hqAU4lA9PCWn7+RsLbE+BGJVf9ArLKA==';
    DECLARE @DepartmentId INT;
    DECLARE @AdminUserId INT;
    DECLARE @ReaderUserId INT;
    DECLARE @TemplateId INT;
    DECLARE @VersionId INT;
    DECLARE @ActionStepId INT;
    DECLARE @DoneStepId INT;
    DECLARE @ReviewRpaNumber INT;
    DECLARE @ApproveRpaNumber INT;
    DECLARE @CancelRpaNumber INT;

    INSERT INTO dbo.departments (department_name)
    SELECT 'Postman Test Department'
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.departments
        WHERE department_name = 'Postman Test Department'
    );

    SELECT @DepartmentId = department_id
    FROM dbo.departments
    WHERE department_name = 'Postman Test Department';

    IF @DepartmentId IS NULL
        THROW 52000, 'Could not create or find the Postman test department.', 1;

    INSERT INTO dbo.permissions
        (permission_name, permission_description)
    SELECT v.permission_name, v.permission_description
    FROM (VALUES
        ('User.Create', 'Create users for API testing.'),
        ('RPA.Read', 'Read RPAs for workflow API testing.'),
        ('RPA.Review', 'Review RPAs for API testing.'),
        ('RPA.Approve', 'Approve RPAs for API testing.'),
        ('RPA.Cancel', 'Cancel RPAs for API testing.')
    ) AS v(permission_name, permission_description)
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.permissions p
        WHERE p.permission_name = v.permission_name
    );

    IF EXISTS
    (
        SELECT 1
        FROM dbo.users
        WHERE username = 'postman.seed.admin'
          AND fullname <> 'Postman Seed Admin'
    )
        THROW 52001, 'Username postman.seed.admin belongs to a non-seed user; refusing to overwrite it.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.users
        WHERE username = 'postman.seed.reader'
          AND fullname <> 'Postman Seed Reader'
    )
        THROW 52002, 'Username postman.seed.reader belongs to a non-seed user; refusing to overwrite it.', 1;

    IF EXISTS (SELECT 1 FROM dbo.users WHERE username = 'postman.seed.admin')
    BEGIN
        UPDATE dbo.users
        SET fullname = 'Postman Seed Admin',
            department_id = @DepartmentId,
            position = 'Postman Test Administrator',
            password_hash = @PasswordHash,
            is_active = 1
        WHERE username = 'postman.seed.admin';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.users
            (fullname, username, department_id, position, password_hash, is_active)
        VALUES
            ('Postman Seed Admin', 'postman.seed.admin', @DepartmentId,
             'Postman Test Administrator', @PasswordHash, 1);
    END;

    SELECT @AdminUserId = user_id
    FROM dbo.users
    WHERE username = 'postman.seed.admin';

    IF EXISTS (SELECT 1 FROM dbo.users WHERE username = 'postman.seed.reader')
    BEGIN
        UPDATE dbo.users
        SET fullname = 'Postman Seed Reader',
            department_id = @DepartmentId,
            position = 'Postman Test Reader',
            password_hash = @PasswordHash,
            is_active = 1
        WHERE username = 'postman.seed.reader';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.users
            (fullname, username, department_id, position, password_hash, is_active)
        VALUES
            ('Postman Seed Reader', 'postman.seed.reader', @DepartmentId,
             'Postman Test Reader', @PasswordHash, 1);
    END;

    SELECT @ReaderUserId = user_id
    FROM dbo.users
    WHERE username = 'postman.seed.reader';

    DECLARE @AdminPermissions TABLE (permission_name VARCHAR(100) PRIMARY KEY);
    INSERT INTO @AdminPermissions (permission_name)
    VALUES
        ('User.Create'),
        ('RPA.Read'),
        ('RPA.Review'),
        ('RPA.Approve'),
        ('RPA.Cancel');

    UPDATE pa
    SET is_active = 1,
        effective_from = NULL,
        effective_to = NULL,
        scope_id = NULL
    FROM dbo.permission_assignments pa
    INNER JOIN dbo.permissions p
        ON p.permission_id = pa.permission_id
    INNER JOIN @AdminPermissions wanted
        ON wanted.permission_name = p.permission_name
    WHERE pa.user_id = @AdminUserId
      AND pa.scope_type = 'Global'
      AND pa.scope_id IS NULL;

    INSERT INTO dbo.permission_assignments
        (permission_id, user_id, scope_type, scope_id, is_active,
         effective_from, effective_to, assigned_by_user_id, assigned_at)
    SELECT p.permission_id, @AdminUserId, 'Global', NULL, 1,
           NULL, NULL, NULL, @Now
    FROM dbo.permissions p
    INNER JOIN @AdminPermissions wanted
        ON wanted.permission_name = p.permission_name
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.permission_assignments pa
        WHERE pa.user_id = @AdminUserId
          AND pa.permission_id = p.permission_id
          AND pa.scope_type = 'Global'
          AND pa.scope_id IS NULL
    );

    UPDATE pa
    SET is_active = 1,
        effective_from = NULL,
        effective_to = NULL,
        scope_id = NULL
    FROM dbo.permission_assignments pa
    INNER JOIN dbo.permissions p
        ON p.permission_id = pa.permission_id
    WHERE pa.user_id = @ReaderUserId
      AND p.permission_name = 'RPA.Read'
      AND pa.scope_type = 'Global'
      AND pa.scope_id IS NULL;

    INSERT INTO dbo.permission_assignments
        (permission_id, user_id, scope_type, scope_id, is_active,
         effective_from, effective_to, assigned_by_user_id, assigned_at)
    SELECT p.permission_id, @ReaderUserId, 'Global', NULL, 1,
           NULL, NULL, NULL, @Now
    FROM dbo.permissions p
    WHERE p.permission_name = 'RPA.Read'
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.permission_assignments pa
          WHERE pa.user_id = @ReaderUserId
            AND pa.permission_id = p.permission_id
            AND pa.scope_type = 'Global'
            AND pa.scope_id IS NULL
      );

    IF EXISTS
    (
        SELECT 1
        FROM dbo.workflow_templates
        WHERE template_code = 'POSTMAN-SEED-WORKFLOW'
    )
    BEGIN
        UPDATE dbo.workflow_templates
        SET template_name = 'Postman Seed Workflow',
            description = 'Workflow used only for Postman endpoint tests.',
            is_active = 1,
            created_by_user_id = @AdminUserId
        WHERE template_code = 'POSTMAN-SEED-WORKFLOW';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.workflow_templates
            (template_code, template_name, description, is_active,
             created_by_user_id, created_at)
        VALUES
            ('POSTMAN-SEED-WORKFLOW', 'Postman Seed Workflow',
             'Workflow used only for Postman endpoint tests.', 1,
             @AdminUserId, @Now);
    END;

    SELECT @TemplateId = workflow_template_id
    FROM dbo.workflow_templates
    WHERE template_code = 'POSTMAN-SEED-WORKFLOW';

    IF EXISTS
    (
        SELECT 1
        FROM dbo.workflow_template_versions
        WHERE workflow_template_id = @TemplateId
          AND version_number = 1
    )
    BEGIN
        UPDATE dbo.workflow_template_versions
        SET version_status = 'Published',
            published_at = COALESCE(published_at, @Now)
        WHERE workflow_template_id = @TemplateId
          AND version_number = 1;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.workflow_template_versions
            (workflow_template_id, version_number, version_status,
             published_at, created_at)
        VALUES
            (@TemplateId, 1, 'Published', @Now, @Now);
    END;

    SELECT @VersionId = workflow_template_version_id
    FROM dbo.workflow_template_versions
    WHERE workflow_template_id = @TemplateId
      AND version_number = 1;

    IF EXISTS
    (
        SELECT 1 FROM dbo.workflow_steps
        WHERE workflow_template_version_id = @VersionId
          AND step_code = 'POSTMAN-ACTION'
    )
    BEGIN
        UPDATE dbo.workflow_steps
        SET step_name = 'Postman Action Step',
            step_description = 'Allows the test user to review, approve, or cancel.',
            sequence_number = 1,
            scope_resolution = 'Global',
            permission_match_mode = 'ANY',
            completion_policy = 'First',
            is_initial_step = 1,
            is_terminal_step = 0
        WHERE workflow_template_version_id = @VersionId
          AND step_code = 'POSTMAN-ACTION';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.workflow_steps
            (workflow_template_version_id, step_code, step_name,
             step_description, sequence_number, scope_resolution,
             permission_match_mode, completion_policy, is_initial_step,
             is_terminal_step)
        VALUES
            (@VersionId, 'POSTMAN-ACTION', 'Postman Action Step',
             'Allows the test user to review, approve, or cancel.', 1,
             'Global', 'ANY', 'First', 1, 0);
    END;

    IF EXISTS
    (
        SELECT 1 FROM dbo.workflow_steps
        WHERE workflow_template_version_id = @VersionId
          AND step_code = 'POSTMAN-DONE'
    )
    BEGIN
        UPDATE dbo.workflow_steps
        SET step_name = 'Postman Completed Step',
            step_description = 'Target step for successful review or approval tests.',
            sequence_number = 2,
            scope_resolution = 'Global',
            permission_match_mode = 'ANY',
            completion_policy = 'First',
            is_initial_step = 0,
            is_terminal_step = 1
        WHERE workflow_template_version_id = @VersionId
          AND step_code = 'POSTMAN-DONE';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.workflow_steps
            (workflow_template_version_id, step_code, step_name,
             step_description, sequence_number, scope_resolution,
             permission_match_mode, completion_policy, is_initial_step,
             is_terminal_step)
        VALUES
            (@VersionId, 'POSTMAN-DONE', 'Postman Completed Step',
             'Target step for successful review or approval tests.', 2,
             'Global', 'ANY', 'First', 0, 1);
    END;

    SELECT @ActionStepId = workflow_step_id
    FROM dbo.workflow_steps
    WHERE workflow_template_version_id = @VersionId
      AND step_code = 'POSTMAN-ACTION';

    SELECT @DoneStepId = workflow_step_id
    FROM dbo.workflow_steps
    WHERE workflow_template_version_id = @VersionId
      AND step_code = 'POSTMAN-DONE';

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.workflow_step_permissions
        WHERE workflow_step_id = @ActionStepId
          AND permission_id = (SELECT permission_id FROM dbo.permissions WHERE permission_name = 'RPA.Read')
    )
    BEGIN
        INSERT INTO dbo.workflow_step_permissions (workflow_step_id, permission_id)
        SELECT @ActionStepId, permission_id
        FROM dbo.permissions
        WHERE permission_name = 'RPA.Read';
    END;

    DECLARE @Actions TABLE
    (
        action_code VARCHAR(100) PRIMARY KEY,
        action_name VARCHAR(150),
        permission_name VARCHAR(100),
        requires_remarks BIT
    );

    INSERT INTO @Actions (action_code, action_name, permission_name, requires_remarks)
    VALUES
        ('Review', 'Postman Review', 'RPA.Review', 0),
        ('Approve', 'Postman Approve', 'RPA.Approve', 1),
        ('Cancel', 'Postman Cancel', 'RPA.Cancel', 1);

    UPDATE a
    SET action_name = wanted.action_name,
        requires_remarks = wanted.requires_remarks,
        is_enabled = 1
    FROM dbo.workflow_step_actions a
    INNER JOIN @Actions wanted
        ON wanted.action_code = a.action_code
    WHERE a.workflow_step_id = @ActionStepId;

    INSERT INTO dbo.workflow_step_actions
        (workflow_step_id, action_code, action_name, requires_remarks, is_enabled)
    SELECT @ActionStepId, wanted.action_code, wanted.action_name,
           wanted.requires_remarks, 1
    FROM @Actions wanted
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.workflow_step_actions a
        WHERE a.workflow_step_id = @ActionStepId
          AND a.action_code = wanted.action_code
    );

    INSERT INTO dbo.workflow_action_permissions
        (workflow_step_action_id, permission_id)
    SELECT a.workflow_step_action_id, p.permission_id
    FROM dbo.workflow_step_actions a
    INNER JOIN @Actions wanted
        ON wanted.action_code = a.action_code
    INNER JOIN dbo.permissions p
        ON p.permission_name = wanted.permission_name
    WHERE a.workflow_step_id = @ActionStepId
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.workflow_action_permissions ap
          WHERE ap.workflow_step_action_id = a.workflow_step_action_id
            AND ap.permission_id = p.permission_id
      );

    IF EXISTS
    (
        SELECT 1 FROM dbo.workflow_transitions
        WHERE workflow_template_version_id = @VersionId
          AND transition_code = 'Review'
    )
    BEGIN
        UPDATE dbo.workflow_transitions
        SET from_step_id = @ActionStepId,
            to_step_id = @DoneStepId,
            transition_name = 'Postman Review',
            transition_type = 'Forward',
            requires_remarks = 0
        WHERE workflow_template_version_id = @VersionId
          AND transition_code = 'Review';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.workflow_transitions
            (workflow_template_version_id, from_step_id, to_step_id,
             transition_code, transition_name, transition_type, requires_remarks)
        VALUES
            (@VersionId, @ActionStepId, @DoneStepId, 'Review',
             'Postman Review', 'Forward', 0);
    END;

    IF EXISTS
    (
        SELECT 1 FROM dbo.workflow_transitions
        WHERE workflow_template_version_id = @VersionId
          AND transition_code = 'Approve'
    )
    BEGIN
        UPDATE dbo.workflow_transitions
        SET from_step_id = @ActionStepId,
            to_step_id = @DoneStepId,
            transition_name = 'Postman Approve',
            transition_type = 'Forward',
            requires_remarks = 1
        WHERE workflow_template_version_id = @VersionId
          AND transition_code = 'Approve';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.workflow_transitions
            (workflow_template_version_id, from_step_id, to_step_id,
             transition_code, transition_name, transition_type, requires_remarks)
        VALUES
            (@VersionId, @ActionStepId, @DoneStepId, 'Approve',
             'Postman Approve', 'Forward', 1);
    END;

    IF EXISTS
    (
        SELECT 1 FROM dbo.rpas
        WHERE created_by_user_id = @AdminUserId
          AND subject = 'POSTMAN-SEED-REVIEW'
    )
    BEGIN
        UPDATE dbo.rpas
        SET status = 'Pending',
            activity_date_time = @Now,
            message = 'Seed RPA for the Postman review endpoint.',
            remarks = NULL,
            origin_department_id = @DepartmentId,
            content_version = 1,
            conductor_id = NULL,
            date_time_received = NULL,
            date_time_posted = NULL
        WHERE created_by_user_id = @AdminUserId
          AND subject = 'POSTMAN-SEED-REVIEW';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.rpas
            (subject, activity_date_time, message, status, remarks,
             created_by_user_id, origin_department_id, content_version,
             conductor_id, date_time_received, date_time_posted)
        VALUES
            ('POSTMAN-SEED-REVIEW', @Now,
             'Seed RPA for the Postman review endpoint.', 'Pending', NULL,
             @AdminUserId, @DepartmentId, 1, NULL, NULL, NULL);
    END;

    IF EXISTS
    (
        SELECT 1 FROM dbo.rpas
        WHERE created_by_user_id = @AdminUserId
          AND subject = 'POSTMAN-SEED-APPROVE'
    )
    BEGIN
        UPDATE dbo.rpas
        SET status = 'Pending',
            activity_date_time = @Now,
            message = 'Seed RPA for the Postman approve endpoint.',
            remarks = NULL,
            origin_department_id = @DepartmentId,
            content_version = 1,
            conductor_id = NULL,
            date_time_received = NULL,
            date_time_posted = NULL
        WHERE created_by_user_id = @AdminUserId
          AND subject = 'POSTMAN-SEED-APPROVE';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.rpas
            (subject, activity_date_time, message, status, remarks,
             created_by_user_id, origin_department_id, content_version,
             conductor_id, date_time_received, date_time_posted)
        VALUES
            ('POSTMAN-SEED-APPROVE', @Now,
             'Seed RPA for the Postman approve endpoint.', 'Pending', NULL,
             @AdminUserId, @DepartmentId, 1, NULL, NULL, NULL);
    END;

    IF EXISTS
    (
        SELECT 1 FROM dbo.rpas
        WHERE created_by_user_id = @AdminUserId
          AND subject = 'POSTMAN-SEED-CANCEL'
    )
    BEGIN
        UPDATE dbo.rpas
        SET status = 'Pending',
            activity_date_time = @Now,
            message = 'Seed RPA for the Postman cancel endpoint.',
            remarks = NULL,
            origin_department_id = @DepartmentId,
            content_version = 1,
            conductor_id = NULL,
            date_time_received = NULL,
            date_time_posted = NULL
        WHERE created_by_user_id = @AdminUserId
          AND subject = 'POSTMAN-SEED-CANCEL';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.rpas
            (subject, activity_date_time, message, status, remarks,
             created_by_user_id, origin_department_id, content_version,
             conductor_id, date_time_received, date_time_posted)
        VALUES
            ('POSTMAN-SEED-CANCEL', @Now,
             'Seed RPA for the Postman cancel endpoint.', 'Pending', NULL,
             @AdminUserId, @DepartmentId, 1, NULL, NULL, NULL);
    END;

    SELECT @ReviewRpaNumber = rpa_number
    FROM dbo.rpas
    WHERE created_by_user_id = @AdminUserId
      AND subject = 'POSTMAN-SEED-REVIEW';

    SELECT @ApproveRpaNumber = rpa_number
    FROM dbo.rpas
    WHERE created_by_user_id = @AdminUserId
      AND subject = 'POSTMAN-SEED-APPROVE';

    SELECT @CancelRpaNumber = rpa_number
    FROM dbo.rpas
    WHERE created_by_user_id = @AdminUserId
      AND subject = 'POSTMAN-SEED-CANCEL';

    DELETE h
    FROM dbo.rpa_workflow_history h
    INNER JOIN dbo.rpa_workflow_instances wi
        ON wi.rpa_workflow_instance_id = h.rpa_workflow_instance_id
    WHERE wi.rpa_number IN (@ReviewRpaNumber, @ApproveRpaNumber, @CancelRpaNumber);

    DELETE a
    FROM dbo.rpa_approvals a
    INNER JOIN dbo.rpa_workflow_instances wi
        ON wi.rpa_workflow_instance_id = a.rpa_workflow_instance_id
    WHERE wi.rpa_number IN (@ReviewRpaNumber, @ApproveRpaNumber, @CancelRpaNumber);

    UPDATE wi
    SET workflow_template_version_id = @VersionId,
        current_step_id = @ActionStepId,
        workflow_status = 'InProgress',
        started_at = @Now,
        completed_at = NULL
    FROM dbo.rpa_workflow_instances wi
    WHERE wi.rpa_number IN (@ReviewRpaNumber, @ApproveRpaNumber, @CancelRpaNumber);

    INSERT INTO dbo.rpa_workflow_instances
        (rpa_number, workflow_template_version_id, current_step_id,
         workflow_status, started_at, completed_at)
    SELECT seed.rpa_number, @VersionId, @ActionStepId,
           'InProgress', @Now, NULL
    FROM (VALUES
        (@ReviewRpaNumber),
        (@ApproveRpaNumber),
        (@CancelRpaNumber)
    ) AS seed(rpa_number)
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.rpa_workflow_instances wi
        WHERE wi.rpa_number = seed.rpa_number
    );

    COMMIT TRANSACTION;

    SELECT
        'postman.seed.admin' AS admin_username,
        'PostmanTest123!' AS test_password,
        @AdminUserId AS admin_user_id,
        'postman.seed.reader' AS reader_username,
        'PostmanTest123!' AS reader_test_password,
        @ReaderUserId AS reader_user_id,
        @DepartmentId AS department_id,
        (SELECT permission_id FROM dbo.permissions WHERE permission_name = 'User.Create')
            AS user_create_permission_id,
        @ReviewRpaNumber AS review_rpa_number,
        @ApproveRpaNumber AS approve_rpa_number,
        @CancelRpaNumber AS cancel_rpa_number;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
