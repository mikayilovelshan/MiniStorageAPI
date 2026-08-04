using Core.Repository.Entity_Framework;
using DataAccess.Abstract;
using DataAccess.Context;
using Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DataAccess.Concrete
{
    public class EfCarAnnouncementDAL : EfRepositoryBase<CarAnnouncement, AppDbContext>, ICarAnnouncementDAL
    {
        public override async Task<List<CarAnnouncement>> GetAllAsync(Expression<Func<CarAnnouncement, bool>> expression = null, bool tracking = false)
        {
            using var context = new AppDbContext();

            IQueryable<CarAnnouncement> query = context.CarAnnouncements
                .Include(c => c.Model)
                .ThenInclude(m=>m.Brand)
                .Include(c => c.City)
                .Include(c => c.Bantype);
            if (!tracking)
            {
                query=query.AsNoTracking();
            }

            if(expression != null)
            {
                query = query.Where(expression);
            }

            return await query.ToListAsync();
        }
                                
    }
}
