using Domain;
using Infraestructure.Models;
using Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infraestructure.Context;

namespace Infraestructure.Interfaces
{
    public class BudgetRepository : IBudgetRepository   {
        private readonly FinanceDbContext _db;
        public BudgetRepository(FinanceDbContext db) 
        {
            _db = db;
        }
        public async Task<BudgetDomain> CreateBudget(BudgetDomain domain)
        {
            
            var entity = new Budget
            {
                Id = domain.Id,
                UserId = domain.UserId,
                CategoryId = domain.CategoryId,
                Month = domain.Month,
                Amount = domain.Amount
            };
            await _db.AddAsync(entity);
            await _db.SaveChangesAsync();
            return domain;
        }

        public Task DeleteBudget(BudgetDomain domain)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<BudgetDomain>> GetAllBudgets()
        {
            var result = await _db.Budgets.ToListAsync();
            if (result.IsNullOrEmpty()) throw new ArgumentException("Coudln't find data");
            var response = new List<BudgetDomain>();
            result.ForEach(x=> response.Add(new BudgetDomain(x.Id,x.UserId,x.CategoryId,x.Month,x.Amount)));
            return response;
        }

        public Task<BudgetDomain> UpdateBudget(BudgetDomain domain)
        {
            throw new NotImplementedException();
        }
    }
}
