using Main.Dtos;

namespace Main
{
    public interface IFERepository<TEntity> where TEntity : class
    {
        Task<int> Create(TEntity entity);
        Task<int> Update(TEntity entity);
        Task<int> Delete(string id);
        Task<TEntity> GetById(string id);
        Task<List<TEntity>> GetAll();
        Task<PageView<TEntity>> GetAllPaging(PagingRequest request, Func<IQueryable<TEntity>, IQueryable<TEntity>>? filter = null);
    }
}
