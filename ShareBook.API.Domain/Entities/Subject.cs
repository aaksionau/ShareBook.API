using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace ShareBook.API.Domain.Entities;

public class Subject
{
    public int SubjectId { get; set; }

    [MaxLength(128)]
    public required string LibraryId { get; set; }

    [MaxLength(128)]
    public required string Name { get; set; }

    public virtual Collection<Book> Books { get; set; } = new Collection<Book>();
}
