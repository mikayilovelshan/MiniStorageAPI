using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.ModelDTOs
{
    public record CreateModelDTO
    {
        public string Name {  get; set; }

        public Guid BrandId { get; set; }

        public Guid BanTypeId { get; set; }
    }
}
