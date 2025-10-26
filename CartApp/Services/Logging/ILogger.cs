namespace CartApp.Services.Loggin
{
    public interface ILogger
    {
        void Info(string message);
        void Error(string message);
    }
}
