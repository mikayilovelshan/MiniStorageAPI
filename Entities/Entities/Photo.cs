using Entities.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities
{
    public class Photo : BaseEntity
    {
        public Guid Id { get; set; }    

        public string PhotoUrl { get; set; } 
        
        public Guid CarAnnouncementId { get; set; } 
        
        public CarAnnouncement Cars { get; set; }    
    }
}
