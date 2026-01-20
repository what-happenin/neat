using System;

namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// Defines an entity that supports soft deletion.
    /// </summary>
    public interface ISoftDeletable
    {
        /// <summary>
        /// Indicates whether this entity has been deleted.
        /// </summary>
        bool IsDeleted { get; set; }

        /// <summary>
        /// The time this entity was deleted.
        /// </summary>
        DateTime? DeletedTime { get; set; }
    }
}