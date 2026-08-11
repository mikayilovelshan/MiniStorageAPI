using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.CarAnnouncementDTOs
{
    public record GetCarAnnouncementDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }
        public int WatchCount { get; set; }
        public bool IsNew { get; set; }
        public bool IsCredit { get; set; }
        public bool IsBarter { get; set; }
        public string Brand  { get; set; }
        public string Model { get; set; }
        public string City { get; set; }
        public string Bantype { get; set; }
        //public List<Photo> Photos { get; set; }
    }
}
