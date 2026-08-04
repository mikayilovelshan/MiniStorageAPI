using Business.Abstract;
using DataAccess.Abstract;
using Entities.DTOs.ModelDTOs;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class ModelManager : BaseManager<Model, GetModelDTO, CreateModelDTO, UpdateModelDTO>, IModelService
    {
        public ModelManager(IModelDAL _modelDAL) : base(_modelDAL,
               
            createDTO => new Model
            {
                Name = createDTO.Name,
                BrandId = createDTO.BrandId,
                BanTypeId = createDTO.BanTypeId,
                
            },

            entity => new GetModelDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                BrandId = entity.BrandId,
                BanTypeId = entity.BanTypeId,
                Brand = entity.Brand.Name,
                BanType = entity.Bantype.Name
            },

            (updateDTO, existingModel) => 
            {
                existingModel.Name = updateDTO.Name;
                existingModel.BrandId = updateDTO.BrandId;
                existingModel.BanTypeId = updateDTO.BanTypeId;
            })

            {
        
            }
        
    }
}
