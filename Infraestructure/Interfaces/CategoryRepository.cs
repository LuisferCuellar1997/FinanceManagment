using Application.Repositories;
using Domain;
using Infraestructure.Context;
using Infraestructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Interfaces
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly FinanceDbContext _db;
        public CategoryRepository(FinanceDbContext db)
        {
            _db = db;
        }

        public async Task<CategoryDomain> CreateCategory(CategoryDomain category)
        {
            var newDomain = new Category 
            {
                Id=category.Id,
                Name=category.Name,
                Type=category.Type, 
                ColorHex="#00ff00",
                UserId=category.UserId 
            };
            await _db.AddAsync(newDomain);
            await _db.SaveChangesAsync();
            return category;
        }

        public async Task<IEnumerable<CategoryDomain>> GetAllCategories()
        {
            var result= await _db.Categories.ToListAsync();
            var categories = new List<CategoryDomain>();
            result.ForEach(x => categories.Add(new CategoryDomain(x.Id,x.Name,x.Type, x.ColorHex,x.UserId)));
            return categories;
        }

        public async Task<CategoryDomain> GetCategoryByName(string categoryName)
        {
            var result = await _db.Categories.Where(x=>x.Name.ToUpper().Equals(categoryName.ToUpper())).FirstOrDefaultAsync();
            if (result == null) throw new ArgumentException("Couldn't find data");
            return new CategoryDomain(result.Id,result.Name, result.Type,result.ColorHex,result.UserId);
        }
    }
}
