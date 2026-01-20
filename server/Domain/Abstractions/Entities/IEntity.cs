namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// Defines a base entity with a single primary key.
    /// </summary>
    /// <typeparam name="TKey">The type of the primary key.</typeparam>
    public interface IEntity<TKey>
    {
        /// <summary>
        /// The primary key for this entity.
        /// </summary>
        TKey Id { get; set; }
    }

    /// <summary>
    /// Defines a base entity with a single primary key (default long).
    /// </summary>
    public interface IEntity : IEntity<long>
    {
    }
}
