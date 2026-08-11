using Entities.DTOs.CarAnnouncemenDTOs;
using Entities.DTOs.CarAnnouncementDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICarAnnouncementService : IServiceBase<GetCarAnnouncementDTO, CreateCarAnnouncementDTO, UpdateCarAnnouncementDTO>
    {

    }
}
