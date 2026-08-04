using Business.Abstract;
using Core.Abtract;
using Core.Repository;
using Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Business.Concrete
{
    public class BaseManager<TEntity, TGetDTO, TCreateDTO, TUpdateDTO>
        : IServiceBase<TGetDTO, TCreateDTO, TUpdateDTO>
        where TEntity : class,IEntity,new()
    {

        private readonly IRepositoryBase<TEntity> _repository;
        private readonly Func<TCreateDTO, TEntity> _mapToEntity;
        private readonly Func<TEntity, TGetDTO> _mapToGetDTO;
        private readonly Action<TUpdateDTO, TEntity> _mapUpdateToEntity;


        public BaseManager(IRepositoryBase<TEntity> repository, Func<TCreateDTO, TEntity> mapToEntity, Func<TEntity, TGetDTO> mapToGetDTO, 
            Action<TUpdateDTO,TEntity> mapUpdateToEntity)
        {
            _repository = repository;
            _mapToEntity = mapToEntity;
            _mapToGetDTO = mapToGetDTO;
            _mapUpdateToEntity = mapUpdateToEntity;
        }

        public async Task AddAsync(TCreateDTO model)
        {
            var entity= _mapToEntity(model);
            await _repository.AddAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity=await _repository.GetAsync(x=>EF.Property<Guid>(x,"Id")==id);
            if(entity!=null)
            {
                await _repository.RemoveAsync(entity);
            }
        }



        public async Task<List<TGetDTO>> GetAllAsync()
        {
            var list= await _repository.GetAllAsync();
            return list.Select(_mapToGetDTO).ToList();
        }


        public async Task<TGetDTO> GetAsync(Guid id)
        {
            var entity=await _repository.GetAsync(x=>EF.Property<Guid>(x,"Id")==id);
            if( entity==null )
            {
                return default;
            }
            return _mapToGetDTO(entity);
        }



        public async Task UpdateAsync(TUpdateDTO model)
        {
            var id = (Guid)model.GetType().GetProperty("Id")?.GetValue(model);

            var entity = await _repository.GetAsync(x => EF.Property<Guid>(x, "Id") == id);
            if(entity!= null )
            {
                _mapUpdateToEntity(model,entity);
                await _repository.UpdateAsync(entity);
            }

        }
    }
}
