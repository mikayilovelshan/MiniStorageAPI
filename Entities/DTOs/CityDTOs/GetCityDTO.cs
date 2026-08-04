using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.CityDTOs
{
    public record GetCityDTO
    {
        public Guid Id { get; set; }    

        public string Name { get; set; }    
    }
}
