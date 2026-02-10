namespace WellnessTracer.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } // for super unique identification.

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // to track when the entity was created.

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; // to track when the entity was last updated.

        public bool IsDeleted { get; set; } // to implement soft deletion to be able to return the data if needed. That is very important

        protected BaseEntity()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow; 
            IsDeleted = false; // False has been given as default value because when an entity is created, it is not deleted.
        }


    }
}