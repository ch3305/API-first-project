using System;
using System.Collections.Generic;
using System.Text;

namespace DTO_s
{
    public record UserDTORequest(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        string Password
    );
    public record UserDTOPResponeById(
        int Id
       
    );
    public record UserDTOPRespone(
       int Id,
         string Email,
         string Password

   );


}
