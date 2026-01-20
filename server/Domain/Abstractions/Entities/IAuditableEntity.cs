using System;

namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// Defines an entity that has creation and modification timestamps.
    /// </summary>
    public interface IAuditableEntity
    {
        /// <summary>
        /// The time this entity was created.
        /// </summary>
        DateTime CreatedTime { get; set; }

        /// <summary>
        /// The user who created this entity.
        /// </summary>
        string? CreatedBy { get; set; }

        /// <summary>
        /// The last time this entity was modified.
        /// </summary>
        DateTime? ModifiedTime { get; set; }
        
        /// <summary>
        /// The user who modified this entity.
        /// </summary>
        string? ModifiedBy { get; set; }

    }
}