using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.BanTypeDTOs
{
    public record GetBanTypeDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }    
    }
}
