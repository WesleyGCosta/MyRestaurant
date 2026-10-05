using Domain.Enums;

namespace Domain.Entities
{
    public class Table(int number, TableStatus status) : BaseEntity
    {
        public int Number { get; private set; } = number;
        public TableStatus Status { get; private set; } = status;

        public bool Active { get; private set; } = true;
        public ICollection<Order> Orders { get; private set; } = [];

        public void Update(TableStatus status)
        {
            Status = status;
        }

        public void ToggleActive()
        {
            Active = !Active;
        }

    }
}
