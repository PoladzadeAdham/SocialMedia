namespace SocialMedia.DataAccess.Abstractions
{
    public interface IContextInitializer
    {
        Task InitDatabaseAsync();

    }
}
