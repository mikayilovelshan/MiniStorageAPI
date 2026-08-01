using Business.Abstract;
using Entities.DTOs.CarAnnouncemenDTOs;
using Entities.DTOs.CarAnnouncementDTOs;
using DataAccess.Abstract;

using System;
using System.Collections.Generic;
using System.Text;
using Entities.Entities;
using System.Net;

namespace Business.Concrete
{
    public class CarAnnouncementManager(ICarAnnouncementDAL _carAnnouncementDAL) : ICarAnnouncementService
    {
        public async Task CreateCarAsync(CreateCarAnnouncementDTO model)
        {
            CarAnnouncement carAnnouncement = new()
            {
                Title = model.Title,
                Price = model.Price,    
                Description = model.Description,    
                Year = model.Year,
                Mileage = model.Mileage,
                IsBarter = model.IsBarter,
                IsCredit = model.IsCredit,
                IsNew = model.IsNew,
                ModelId = model.ModelId,    
            };

            await _carAnnouncementDAL.AddAsync(carAnnouncement);
        }

        public async Task<GetCarAnnouncementDTO> GetCarAsync(Guid id)
        {
            var findCar = await _carAnnouncementDAL.GetAsync(x => x.Id == id);

            if (findCar != null)
                return new GetCarAnnouncementDTO
                {
                    Title = findCar.Title,
                    Price = findCar.Price,
                    Description = findCar.Description,
                    Mileage = findCar.Mileage,
                    Year = findCar.Year,
                    IsBarter = findCar.IsBarter,
                    IsCredit = findCar.IsCredit,
                    IsNew = findCar.IsNew,
                    Model = findCar.Model,
                    City = findCar.City,
                    Bantype = findCar.Bantype,
                    Photos = findCar.Photos ?? new List<Photo>()

                };

            else
                return null;
        }

        public Task GetCarAsync(GetCarAnnouncementDTO model)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateCarAsync(UpdateCarAnnouncementDTO model)
        {
            var findCar = await _carAnnouncementDAL.GetAsync(x => x.Id == model.Id);

            if (findCar != null)
            {
                findCar.Title = model.Title;
                findCar.Price = model.Price;
                findCar.CityId = model.CityId;
                findCar.Description = model.Description;
                findCar.Mileage = model.Mileage;

                await _carAnnouncementDAL.UpdateAsync(findCar);
            }
            


        }
    }
}
