namespace Server.Common.Infrastructure.Localization.Abstractions
{
    public interface ITextProvider
    {
        string Get(string key);
        string Get(string key, params object[] args);
    }
}
