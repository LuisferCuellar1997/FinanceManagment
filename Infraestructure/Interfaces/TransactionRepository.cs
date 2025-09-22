using Application.Repositories;
using Infraestructure.Context;
using Infraestructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Interfaces
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly FinanceDbContext _db;
        public TransactionRepository(FinanceDbContext db)
        {
            _db = db;   
        }
        public async Task<TransactionDomain> CreateTransaction(TransactionDomain transaction)
        {
            var entity = new Transaction 
            { 
                Id = transaction.Id,
                Amount = transaction.Amount,
                CategoryId = transaction.CategoryId,
                Date = transaction.Date,
                Note = transaction.Note,
                UserId = transaction.UserId,
                PaymentMethod = transaction.PaymentMethod
            };
            await _db.AddAsync(entity);
            await _db.SaveChangesAsync();
            return transaction;
        }

        public async Task<IEnumerable<TransactionDomain>> GetAllTransactions()
        {
            var result= await _db.Transactions.ToListAsync();
            var domains=new List<TransactionDomain>();
            result.ForEach(x=>domains.Add(new TransactionDomain(x.Id,x.UserId,x.CategoryId,x.Amount,x.Date,x.Note,x.PaymentMethod)));
            return domains;
        }
    }
}
