using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public DateTime CreateAt { get; private set; } = DateTime.UtcNow;
    }
}
