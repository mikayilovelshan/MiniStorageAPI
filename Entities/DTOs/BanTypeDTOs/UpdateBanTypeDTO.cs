using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.BanTypeDTOs
{
    public record UpdateBanTypeDTO
    {
        public Guid Id { get; set; }    

        public string Name { get; set; }    
    }
}
