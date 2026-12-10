namespace Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public DateTime CreateAt { get; private set; } = DateTime.UtcNow;
    }
}
