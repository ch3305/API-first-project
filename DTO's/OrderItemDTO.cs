using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_s
{
    public record OrderItemDTOResponse(
        int Id,
        int OrderId,
        int ProductId,
        string ProductName,
        int Quantity
    );
    public record OrderItemDTORequest(
       int ProductId,
       string ProductName,
       int Quantity
   );


}
