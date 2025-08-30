using System.Collections.Generic;
using System.Threading.Tasks;
using ShareBook.API.Domain.Entities;

namespace ShareBook.API.Domain.Repositories
{
    public interface IAuthorRepository
    {
        Task<Author?> GetByIdAsync(int authorId);
        Task<IEnumerable<Author>> GetAllAsync();
        Task<IEnumerable<Author>> GetOrCreateAuthorAsync(IEnumerable<string> fullNames);
        Task<Author?> GetByFullNameAsync(string fullName);
        Task AddAsync(Author author);
        Task UpdateAsync(Author author);
        Task DeleteAsync(int authorId);
    }
}
