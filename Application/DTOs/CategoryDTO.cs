using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CategoryDTO
    {
        public CategoryDTO()
        {
            
        }

        public CategoryDTO(int id, string name, string? type, string? colorHex, string? userEmail)
        {
            Id = id;
            Name = name;
            Type = type;
            ColorHex = colorHex;
            UserEmail = userEmail;
        }

        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Type { get; set; }

        public string? ColorHex { get; set; }

        public string? UserEmail { get; set; }

    }
}
