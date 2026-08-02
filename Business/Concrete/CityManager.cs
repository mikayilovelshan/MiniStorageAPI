using Business.Abstract;
using DataAccess.Abstract;
using Entities.DTOs.CityDTOs;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CityManager : BaseManager<City, GetCityDTO, CreateCityDTO, UpdateCityDTO>, ICityService
    {
        public CityManager(ICityDAL _cityDAL) : base(_cityDAL,

            createDTO => new City
            {
                Name = createDTO.Name
            },

            entity => new GetCityDTO
            {
                Id = entity.Id,
                Name = entity.Name
            },

            (updateDTO, existingEntity) =>
            {
                existingEntity.Name = updateDTO.Name;

            })
            
        {
            
        }
        

    }
}
