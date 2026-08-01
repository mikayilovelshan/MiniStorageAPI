using Entities.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities
{
    public class City : BaseEntity
    {
        public string Name { get; set; }    

        public List<CarAnnouncement> Cars { get; set; } 
    }
}
