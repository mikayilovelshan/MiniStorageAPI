using Entities.DTOs.BrandDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.ModelDTOs
{
    public record GetModelDTO
    {
        public Guid Id { get; set; }    

        public string Name { get; set; }  
        
        public Guid BrandId { get; set; }

        public string Brand { get; set; }

        public Guid BanTypeId { get; set; } 

        public string BanType { get; set; } 
    }
}
