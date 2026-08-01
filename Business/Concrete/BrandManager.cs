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
    public class BrandManager(IBrandDAL _brandDAL) : IBrandService
    {
        public async Task AddAsync(CreateBrandDTO model)
        {
            Brand brand = new()
            {
                Name = model.Name
            };

            await _brandDAL.AddAsync(brand);    
        }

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

            else
                return null;
        }

      

        public async Task UpdateAsync(UpdateBrandDTO model)
        {
            var findBrand = await _brandDAL.GetAsync(x => x.Id == model.Id);

            if (findBrand != null)
            {
                findBrand.Name = model.Name;
                await _brandDAL.UpdateAsync(findBrand);
            }
        }
    }
}
