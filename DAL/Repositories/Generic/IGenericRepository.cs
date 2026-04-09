using DAL.Entities;
using Demo2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Generic
{
    public interface IGenericRepository<TEntity> where TEntity : Base
    {
       Task<IEnumerable<TEntity>?> GetAllAsync(bool Withtracking = false);
        Task<TEntity?> GetByIdAsync(int id);
       void Add(TEntity TEntity);
       void Update(TEntity TEntity);
       void Delete(TEntity TEntity);
    }
}
