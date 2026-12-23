using System.ComponentModel.DataAnnotations;

namespace WaterSMS.Business.DTOs.Inputs;

public class CreateWorkflowStepDto
{
    [Required]
    [StringLength(100)]
    public string StepCode { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string StepName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? StepDescription { get; set; }

    [Range(1, int.MaxValue)]
    public int SequenceNumber { get; set; }

    [Required]
    [RegularExpression("Global|OriginDepartment|ConfiguredDepartment")]
    public string ScopeResolution { get; set; } = "OriginDepartment";

    [Required]
    [RegularExpression("ANY|ALL")]
    public string PermissionMatchMode { get; set; } = "ANY";

    [Required]
    [RegularExpression("First|All")]
    public string CompletionPolicy { get; set; } = "First";

    public bool IsInitialStep { get; set; }
    public bool IsTerminalStep { get; set; }
}
