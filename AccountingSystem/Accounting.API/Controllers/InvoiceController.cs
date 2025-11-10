using Accounting.API.Helpers;
using Accounting.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers
{
    [AuthorizeRoles("Admin", "Accountant")]
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {


        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var invoices = await _invoiceService.GetAllAsync();
            return Ok(invoices);
        }
        [HttpGet]
        public IActionResult GetAllInvoices()
        {
            return Ok("Only Admin and Accountant can access this endpoint.");
        }
    }
}
