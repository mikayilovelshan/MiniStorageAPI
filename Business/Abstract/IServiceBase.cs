using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IServiceBase<TGetDTO,TCreateDTO,TUpdateDTO>
    {
        public Task AddAsync(TCreateDTO model);
        public Task UpdateAsync(TUpdateDTO model);
        public Task DeleteAsync(Guid id);
        public Task<TGetDTO> GetAsync(Guid id);
        public Task<List<TGetDTO>> GetAllAsync();   
    }
}
