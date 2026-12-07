namespace DTO_s
{
    public record ProductDTOResponse(
        int Id,
        string ProductName,
        string Description,
        decimal Price,
        CategoryDTOResponse Category
    );
}