using Core.Abtract;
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
    public class EfModelDAL : EfRepositoryBase<Model, AppDbContext>, IModelDAL
    {
        public override async Task<List<Model>> GetAllAsync(Expression<Func<Model, bool>> expression = null, bool tracking = false)
        {
            using var context = new AppDbContext();
            
                IQueryable<Model> query = context.Models
                    .Include(m => m.Brand)
                    .Include(m => m.Bantype);

            if (!tracking)
            {
                query = query.AsNoTracking();
            }
                   
            if(expression != null)
                query = query.Where(expression);    

            return await query.ToListAsync();   
                    
            
        }
    }
}
