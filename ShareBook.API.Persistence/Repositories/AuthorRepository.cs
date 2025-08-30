using Microsoft.EntityFrameworkCore;
using ShareBook.API.Domain.Entities;
using ShareBook.API.Domain.Repositories;
using ShareBook.API.Services.Abstractions.Services;

namespace ShareBook.API.Persistence.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly AppDbContext _context;
    private readonly IUserService _userService;

    public AuthorRepository(AppDbContext context, IUserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task<IEnumerable<Author>> GetOrCreateAuthorAsync(IEnumerable<string> fullNames)
    {
        var libraryId = await _userService.GetCurrentLibraryIdAsync();
        var authors = new List<Author>();
        foreach (var fullName in fullNames)
        {
            var author = await GetByFullNameAsync(fullName);
            if (author == null)
            {
                author = new Author { FullName = fullName, LibraryId = libraryId };
                await AddAsync(author);
            }
            authors.Add(author);
        }
        return authors;
    }

    public async Task<Author?> GetByFullNameAsync(string fullName)
    {
        var libraryId = await _userService.GetCurrentLibraryIdAsync();
        return await _context
            .Set<Author>()
            .FirstOrDefaultAsync(a =>
                a.FullName.ToUpper() == fullName.ToUpper() && a.LibraryId == libraryId
            );
    }

    public async Task<Author?> GetByIdAsync(int authorId)
    {
        var libraryId = await _userService.GetCurrentLibraryIdAsync();
        return await _context
            .Set<Author>()
            .FirstOrDefaultAsync(a => a.AuthorId == authorId && a.LibraryId == libraryId);
    }

    public async Task<IEnumerable<Author>> GetAllAsync()
    {
        var libraryId = await _userService.GetCurrentLibraryIdAsync();
        return await _context.Set<Author>().Where(a => a.LibraryId == libraryId).ToListAsync();
    }

    public async Task AddAsync(Author author)
    {
        var libraryId = await _userService.GetCurrentLibraryIdAsync();
        author.LibraryId = libraryId;
        await _context.Set<Author>().AddAsync(author);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Author author)
    {
        var libraryId = await _userService.GetCurrentLibraryIdAsync();
        var existingAuthor = await _context.Set<Author>().FindAsync(author.AuthorId);
        if (existingAuthor != null)
        {
            existingAuthor.LibraryId = libraryId;
            _context.Entry(existingAuthor).CurrentValues.SetValues(author);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int authorId)
    {
        var author = await _context.Set<Author>().FindAsync(authorId);
        if (author != null)
        {
            _context.Set<Author>().Remove(author);
            await _context.SaveChangesAsync();
        }
    }
}
