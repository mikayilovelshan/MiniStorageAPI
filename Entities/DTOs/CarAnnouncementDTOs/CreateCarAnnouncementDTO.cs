using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.CarAnnouncemenDTOs
{
    public record CreateCarAnnouncementDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }

        public bool IsNew { get; set; }
        public bool IsCredit { get; set; }
        public bool IsBarter { get; set; }

        public Guid ModelId { get; set; }
        

        public Guid CityId { get; set; }
        

        public Guid BanTypeId { get; set; }
        

        //public List<Photo> PhotoUrls { get; set; }
    }
}
