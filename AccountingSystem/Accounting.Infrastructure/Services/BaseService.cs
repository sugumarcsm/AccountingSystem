using Accounting.Infrastructure.Repositories.Interfaces;

namespace Accounting.Infrastructure.Services
{
    public class BaseService
    {
        protected readonly IUnitOfWork _unitOfWork;

        public BaseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        protected async Task SaveAsync()
        {
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
