using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.BrandDTO
{
    public record UpdateBrandDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }   
        
    
    }
}
