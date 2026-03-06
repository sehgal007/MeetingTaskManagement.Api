namespace MeetingTaskManagement.Domain.Entities;

/// <summary>
/// Base entity that provides audit tracking and soft-delete support
/// for domain entities.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>
    /// Date and time when the entity was created (UTC).
    /// </summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>
    /// Identifier of the user or system that created the entity.
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Date and time when the entity was last updated (UTC).
    /// </summary>
    public DateTime? UpdatedOn { get; set; }

    /// <summary>
    /// Identifier of the user or system that last updated the entity.
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Indicates whether the entity has been soft deleted.
    /// Soft-deleted entities remain in storage but are excluded from queries.
    /// </summary>
    public bool IsDeleted { get; set; }
}