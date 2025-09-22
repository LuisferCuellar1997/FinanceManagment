using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MoneyManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result=await _categoryService.GetAllCategories();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CategoryDTO dto)
        {
            var result= await _categoryService.CreateCategory(dto);
            return Ok(result);
        }
    }
}
