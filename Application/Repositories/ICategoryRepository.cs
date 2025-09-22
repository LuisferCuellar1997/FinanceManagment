using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface ICategoryRepository
    {

        Task<IEnumerable<CategoryDomain>> GetAllCategories();
        Task<CategoryDomain> GetCategoryByName(string categoryName);
        Task<CategoryDomain> CreateCategory(CategoryDomain category);
    }
}
