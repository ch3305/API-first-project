using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_s
{
    public record CategoryDTOResponse(
        int id,
        string name
    );
    public record CategoryDTORequest(
   
        string name
    );

}
