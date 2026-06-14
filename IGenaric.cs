namespace HospitalApiff.GenaricRepos
{
    public interface IGenaric<T> where T : class
    {
       public Task<List<T>> GetAllasync();
        public Task<T>GetbyIdAsync(int id);
        public Task AddAsync(T entity);
        public void UpdateAsync(T entity);
        public Task DeleteAsync(T entity);

    }
}
