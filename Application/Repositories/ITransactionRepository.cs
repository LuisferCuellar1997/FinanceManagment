using Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface ITransactionRepository
    {
        Task<TransactionDomain> CreateTransaction(TransactionDomain transaction);
        Task<IEnumerable<TransactionDomain>> GetAllTransactions();
    }
}
