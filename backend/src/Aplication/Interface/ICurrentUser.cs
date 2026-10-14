using Domain.Enums;

namespace Aplication.Interface
{
    public interface ICurrentUser
    {
        public Guid Id { get; }
        public bool IsInRole(ERole role);
    }
}
