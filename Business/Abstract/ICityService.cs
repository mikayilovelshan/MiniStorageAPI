using Entities.DTOs.CityDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICityService: IServiceBase<GetCityDTO,CreateCityDTO,UpdateCityDTO>
    {

    }
}
