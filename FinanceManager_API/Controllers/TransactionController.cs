using Application.DTOs;
using Application.Services;
using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MoneyManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly TransactionService transactionService;

        public TransactionController(TransactionService transactionService)
        {
            this.transactionService = transactionService;
        }

        // GET: TransactionController
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var result= await transactionService.GetAllTransactions();
            return Ok(result);
        }

        // POST: TransactionController/Create
        [HttpPost]
        public async Task<ActionResult> Create([FromBody]TransactionDTO dto)
        {
            var result=await transactionService.CreateTransaction(dto);
            return Ok(result);
        }
        
    }
}
