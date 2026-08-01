using Core.Repository.Entity_Framework;
using DataAccess.Abstract;
using DataAccess.Context;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Concrete
{
    public class EfCarAnnouncementDAL : EfRepositoryBase<CarAnnouncement, AppDbContext>, ICarAnnouncementDAL
    {
    }
}
