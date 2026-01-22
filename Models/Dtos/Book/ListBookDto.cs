using System;

namespace library_managment.Models.Dtos.Book;

public class ListBookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsAvailable { get; set; }
}
