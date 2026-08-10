namespace Ecom.Core.Interfaces
{
    public interface IGenericRepositry<T>
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
    }
}