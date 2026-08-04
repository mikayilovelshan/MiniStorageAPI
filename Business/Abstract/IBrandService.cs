using Core.Repository.Entity_Framework;
using DataAccess.Context;
using Entities.DTOs.BrandDTO;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IBrandService 
    {
        public Task AddAsync(CreateBrandDTO model);

        public Task UpdateAsync(UpdateBrandDTO model);  

        public Task<GetBrandDTO?> GetAsync(Guid id);

        public Task DeleteAsync(Guid id);
        public Task<GetBrandDTO?> GetAsync(Guid id);
    }
}
