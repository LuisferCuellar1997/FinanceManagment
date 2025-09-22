using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Interfaces
{
    public interface IBudgetRepository
    {
        Task<IEnumerable<BudgetDomain>> GetAllBudgets();
        Task<BudgetDomain> CreateBudget(BudgetDomain domain);
        Task<BudgetDomain> UpdateBudget(BudgetDomain domain);
        Task DeleteBudget(BudgetDomain domain);

    }
}
