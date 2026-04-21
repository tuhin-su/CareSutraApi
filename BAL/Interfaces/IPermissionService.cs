using System;
using System.Threading.Tasks;

namespace BabyQueen.BAL.Interfaces
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(Guid userId, string module, string action, Guid? organizationId = null);
    }
}
