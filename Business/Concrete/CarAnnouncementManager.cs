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
    public class CarAnnouncementManager : BaseManager<CarAnnouncement,GetCarAnnouncementDTO,CreateCarAnnouncementDTO,UpdateCarAnnouncementDTO>, ICarAnnouncementService
    {
        public CarAnnouncementManager(ICarAnnouncementDAL _carAnnouncementDAL) : base (_carAnnouncementDAL,
            createDTO => new CarAnnouncement
            {
                Title = createDTO.Title,
                Description = createDTO.Description,
                Mileage = createDTO.Mileage,
                Price = createDTO.Price,
                Year = createDTO.Year,

                IsNew = createDTO.IsNew,
                IsBarter = createDTO.IsBarter,
                IsCredit = createDTO.IsCredit,

                ModelId = createDTO.ModelId,
                CityId = createDTO.CityId,
                BanTypeId = createDTO.BanTypeId
            },

            entity => new GetCarAnnouncementDTO
            {
                Id = entity.Id,
                Title = entity.Title,
                Description= entity.Description,
                Mileage= entity.Mileage,
                Price = entity.Price,
                Year = entity.Year,

                IsNew = entity.IsNew,
                IsBarter = entity.IsBarter,
                IsCredit = entity.IsCredit,

                Model = entity.Model.Name,
                City = entity.City.Name,
                Bantype = entity.Bantype.Name,
                Brand = entity.Model.Brand.Name,
            },

            (updateDTO, existingEntity) =>
            {
                existingEntity.Title=updateDTO.Title;
                existingEntity.Description=updateDTO.Description;
                existingEntity.Price=updateDTO.Price;
                existingEntity.Mileage=updateDTO.Mileage;
                existingEntity.CityId=updateDTO.CityId;
                existingEntity.Year = updateDTO.Year;   

                existingEntity.IsNew = updateDTO.IsNew;          
                existingEntity.IsBarter = updateDTO.IsBarter;    
                existingEntity.IsCredit = updateDTO.IsCredit;

                existingEntity.ModelId=updateDTO.ModelId;
                existingEntity.BanTypeId = updateDTO.BantypeId;
            })

        {

        }


    }
}
