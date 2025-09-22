using Application.DTOs;
using Application.Repositories;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IUserRepository _userRepository;

        
        public CategoryService(ICategoryRepository repository, IUserRepository userRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<CategoryDTO>> GetAllCategories()
        {
            var users=await _userRepository.GetAllUsers();
            var categories =await _repository.GetAllCategories();
            return (
                from c in categories join u in users on c.UserId equals u.Id
                select new CategoryDTO(c.Id,c.Name,c.Type==1?"Income":"Expense",c.ColorHex,u.Email)
                );
        }

        public async Task<CategoryDTO> CreateCategory(CategoryDTO dto)
        {
            if (dto.Type is null) throw new ArgumentNullException(nameof(dto.Type));
            var type =dto.Type.ToUpper() == "INCOME" ? 1 : 2;
            if (dto.UserEmail is null) throw new ArgumentNullException(nameof(dto.UserEmail));
            var user=await _userRepository.GetUserByEmail(dto.UserEmail);
            var newDomain = new CategoryDomain(dto.Id,dto.Name,(byte)type,dto.ColorHex,user.Id);
            await _repository.CreateCategory(newDomain);
            return dto;
        }

    }
}
