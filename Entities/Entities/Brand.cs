using Entities.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities
{
    public class Brand : BaseEntity
    {
        public string Name { get; set; }    
       
        
        public List<Model> Models { get; set; } 

        public List<CarAnnouncement> Cars { get; set; }
    }
}
