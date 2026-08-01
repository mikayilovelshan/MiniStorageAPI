using Entities.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities
{
    public class Model : BaseEntity
    {
        public string Name { get; set; }    

        public Guid BrandId { get; set; }

        public Brand Brand { get; set; }

        public Guid BanTypeId { get; set; }

        public Bantype Bantype { get; set; }    
    }
}
