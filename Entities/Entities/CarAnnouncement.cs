using Entities.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities
{
    public class CarAnnouncement : BaseEntity
    {
        public Guid? BrandId { get; set; }
        public Brand Brand { get; set; }

        public string Title { get; set; } 
        public string Description { get; set; } 
        public decimal Price { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; } 
        public int WatchCount { get; set; } 

        public bool IsNew { get; set; }
        public bool IsCredit { get; set; }
        public bool IsBarter { get; set; }

        public Guid ModelId { get; set; }
        public Model Model { get; set; } 

        public Guid CityId { get; set; }
        public City City { get; set; } 

        public Guid BanTypeId { get; set; }
        public Bantype Bantype { get; set; } 

        public List<Photo> Photos { get; set; }
    }
}
