using Business.Abstract;
using DataAccess.Abstract;
using Entities.DTOs.BrandDTO;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Business.Concrete
{
    public class BrandManager :BaseManager<Brand,GetBrandDTO,CreateBrandDTO,UpdateBrandDTO>, IBrandService
    {
        public BrandManager(IBrandDAL _brandDAL) : base(_brandDAL,

            createDTO=> new Brand
            {
                Name = createDTO.Name
            },


            entity=>new GetBrandDTO
            {
                Id = entity.Id,
                Name = entity.Name,

            },

            (updateDTO, existingBrand) =>
            {
                existingBrand.Name = updateDTO.Name;
            })

            
        {

        }
        

        
    }
}
