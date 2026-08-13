using Business.Abstract;
using DataAccess.Abstract;
using Entities.DTOs.BanTypeDTOs;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class BanTypeManager : BaseManager<Bantype, GetBanTypeDTO, CreateBanTypeDTO, UpdateBanTypeDTO>, IBanTypeService
    {
        public BanTypeManager(IBanTypeDAL _banTypeDAL) : base(_banTypeDAL,

            createDTO => new Bantype
            {
                Name = createDTO.Name,
                CreatedDate = DateTime.Now
            },

            entity => new GetBanTypeDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                
            },

            (updateDTO, existingDTO) =>
            {
                existingDTO.Name = updateDTO.Name;
                existingDTO.UpdatedDate = DateTime.Now;
               
            })

        {

        }
    }
}
