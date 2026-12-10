using Domain.Enums;

namespace Application.Interface
{
    public interface ICurrentUser
    {
        public Guid Id { get; }
        public bool IsInRole(ERole role);
    }
}
