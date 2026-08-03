using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs.CarAnnouncementDTOs
{
    public record UpdateCarAnnouncementDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public Guid CityId { get; set; }
        public int Year {  get; set; }
        
        public bool IsNew {  get; set; }
        public bool IsCredit { get; set; }
        public bool IsBarter  { get; set; }

        public Guid ModelId { get; set; }
        public Guid BantypeId { get; set; }
    }
}
