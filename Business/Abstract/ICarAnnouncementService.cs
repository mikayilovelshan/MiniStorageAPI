using Entities.DTOs.CarAnnouncemenDTOs;
using Entities.DTOs.CarAnnouncementDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICarAnnouncementService
    {
        Task CreateCarAsync(CreateCarAnnouncementDTO model);

        Task UpdateCarAsync(UpdateCarAnnouncementDTO model);

        Task GetCarAsync(GetCarAnnouncementDTO model);
    }
}
