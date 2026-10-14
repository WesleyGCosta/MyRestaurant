using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class Role(string name) : IdentityRole<Guid>(name);
}
