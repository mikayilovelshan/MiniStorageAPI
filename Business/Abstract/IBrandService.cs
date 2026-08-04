using Core.Repository.Entity_Framework;
using DataAccess.Context;
using Entities.DTOs.BrandDTO;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IBrandService : IServiceBase<GetBrandDTO, CreateBrandDTO, UpdateBrandDTO>
    {

    }
}
