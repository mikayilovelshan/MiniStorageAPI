using Entities.DTOs.ModelDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IModelService : IServiceBase<GetModelDTO, CreateModelDTO, UpdateModelDTO>
    {
    }
}
