namespace Model.Abstractions.Entities
{
    /// <summary>
    /// Defines a base entity with a single primary key.
    /// </summary>
    public interface IEntity
    {
        /// <summary>
        /// The primary key for this entity.
        /// </summary>
        long Id { get; set; }
    }
}