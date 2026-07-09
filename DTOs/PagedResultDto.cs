namespace ProductApi_Advanced.DTOs;

public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new();

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }
}
