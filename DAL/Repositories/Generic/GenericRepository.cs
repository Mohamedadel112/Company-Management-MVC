using DAL.Data;
using Demo2.Models;
using Microsoft.EntityFrameworkCore;



namespace DAL.Repositories.Generic
{
    public class GenericRepository<TEntity> :IGenericRepository<TEntity> where TEntity : Base
    {

        private readonly ApplicationDbContext _context;
        public GenericRepository(ApplicationDbContext Context)
        {
            _context = Context;
        }
    
        //ApplivcationDbContext context =new(); // Don't do This , This is Wrong 

        public async Task <TEntity?> GetByIdAsync(int id) =>await

            _context.Set<TEntity>().FindAsync(id);
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool Withtracking = false)

            => Withtracking ? await  _context.Set<TEntity>().Where(x => !x.ISDeleted).ToListAsync()
                : await _context.Set<TEntity>().AsNoTracking().Where(x => !x.ISDeleted).ToListAsync();
        public void Add(TEntity TEntity)
        {
            _context.Set<TEntity>().Add(TEntity);
        }
        public void Update(TEntity TEntity)
        {
            _context.Set<TEntity>().Update(TEntity);
        }
        public void Delete(TEntity TEntity)
        {
            TEntity.ISDeleted = true;
            _context.Set<TEntity>().Update(TEntity);
            
        }



    }
}
