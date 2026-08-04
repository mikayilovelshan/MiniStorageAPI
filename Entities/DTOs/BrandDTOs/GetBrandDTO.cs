using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Entities.DTOs.BrandDTO
{
    public record GetBrandDTO
    {
        public Guid Id { get; set; }    

        public string Name { get; set; }    


            
    }
}
