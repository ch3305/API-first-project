namespace DTO_s
{
    public record UserDTORequest(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        string Password
    );

    public record UserDTOResponse(
        int Id,
        string Email,
        string FirstName,
        string LastName
    );
}