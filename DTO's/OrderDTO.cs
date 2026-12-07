namespace DTO_s
{
  
    public record OrderDTORequest(
        int UserId,
        List<OrderItemDTOPost> OrderItems
    );

  
    public record OrderDTOResponse(
        int Id,
        int UserId,
        DateOnly Date,
        decimal OrderSum,
        List<OrderItemDTOResponse> OrderItems

    );
}