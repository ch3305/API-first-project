using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_s
{
   
    public record ProductDTOResponse(
        int Id,
        string Name,
        string Description,
        decimal Price,
        string CategoryName 
    );

}
