using Application.Repositories;
using Domain;
using Infraestructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class BudgetService
    {
        private readonly IBudgetRepository budgetRepository;
        private readonly ICategoryRepository categoryRepository;
        private readonly IUserRepository userRepository;

        public BudgetService(IBudgetRepository _budgetRepository, 
                            ICategoryRepository _categoryRepository,
                            IUserRepository _userRepository)
        {
            budgetRepository = _budgetRepository;
            categoryRepository = _categoryRepository;
            userRepository = _userRepository;
        }

        public async Task<IEnumerable<BudgetDTO>> GetAllBudgets()
        {
            var budgets = await budgetRepository.GetAllBudgets();
            var categories= await categoryRepository.GetAllCategories();
            var users= await userRepository.GetAllUsers();
            return (from b in budgets join c in categories on b.CategoryId equals c.Id
                    join u in users on c.UserId equals u.Id
                    select new BudgetDTO(b.Id,u.Email,c.Name,b.Month,b.Amount));
        }

        public async Task<BudgetDomain> CreateBudget(BudgetDTO domain)
        {
            var category=await categoryRepository.GetCategoryByName(domain.CategoryName);
            var user=await userRepository.GetUserByEmail(domain.UserEmail);
            var domainV = new BudgetDomain(0,user.Id,category.Id,domain.Month,domain.Amount);
            var result= await budgetRepository.CreateBudget(domainV);
            return result;
        }
    }
}
