using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.ModelDTOs
{
    public  record UpdateModelDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }    
    }
}
