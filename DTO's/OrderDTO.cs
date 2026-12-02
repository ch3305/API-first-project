using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_s
{
    public record OrderDTOReqeust(
        int userId
        
    );
    public record OrderDTOResponse(
       int id,
       int userId,
       List<OrderItemDTORequest> orderItems
   );

}
