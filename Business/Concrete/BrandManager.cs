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

        public async Task DeleteAsync(Guid id)
        {
            var findBrand = await _brandDAL.GetAsync(x => x.Id == id);

            if (findBrand == null)
                throw new Exception("Silinəcək marka tapılmadı!");

            await _brandDAL.RemoveAsync(findBrand);
        }

        public async Task<GetBrandDTO?> GetAsync(Guid id)
        {
            var findBrand = await _brandDAL.GetAsync(x => x.Id == id);

            if (findBrand != null)
            {
                return new GetBrandDTO
                {
                    Name = findBrand.Name,
                };
            }

        }

      

        
    }
}
