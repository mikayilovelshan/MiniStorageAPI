using Core.Repository;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DataAccess.Abstract
{
    public interface IModelDAL : IRepositoryBase<Model>
    {
        Task<List<Model>> GetAllAsync(Expression<Func<Model, bool>> expression = null, bool tracking = false);
    }
}
