using Accounting.Core.Entities;
using Accounting.Infrastructure.Repositories.Interfaces;
using Accounting.Application.Services.Interfaces;

namespace Accounting.Application.Services.Implementations
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IGenericRepository<Invoice> _invoiceRepo;
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IGenericRepository<Invoice> invoiceRepo, IUnitOfWork unitOfWork)
        {
            _invoiceRepo = invoiceRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            return await _invoiceRepo.GetAllAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _invoiceRepo.GetByIdAsync(id);
        }

        public async Task<Invoice> CreateAsync(Invoice invoice)
        {
            await _invoiceRepo.AddAsync(invoice);
            await _unitOfWork.SaveChangesAsync();
            return invoice;
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            _invoiceRepo.Update(invoice);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _invoiceRepo.GetByIdAsync(id);
            if (existing != null)
            {
                _invoiceRepo.Remove(existing);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
