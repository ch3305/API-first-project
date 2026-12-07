namespace Services
{
    public interface IPasswordService
    {
        bool IsPasswordStrong(string password);
    }
}