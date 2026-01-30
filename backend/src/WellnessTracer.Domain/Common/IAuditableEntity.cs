namespace WellnessTracer.Domain.Common
{
    public interface IAuditableEntity
    {
    
    Guid CreatedByUserId { get; set; } // The Id who created the entity.
    Guid UpdatedByUserId { get; set; } // The Id who last updated the entity.


    }
}