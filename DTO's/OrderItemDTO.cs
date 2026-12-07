namespace DTO_s
{
   
    public record OrderItemDTOPost(
        int ProductId,
        int Quantity
    );

    
    public record OrderItemDTOResponse(
        int Id,
        int OrderId,
        ProductDTOResponse Product,
        int Quantity
    );
}