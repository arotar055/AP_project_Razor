namespace AP_project_Razor.Services
{
    public interface IHashService
    {
        string ComputeHash(string salt, string password);
        string GenerateSalt();
    }
}