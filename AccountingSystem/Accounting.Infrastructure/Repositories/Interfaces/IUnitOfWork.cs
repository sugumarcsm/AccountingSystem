using System.Threading.Tasks;

namespace Accounting.Infrastructure.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
    }
}
