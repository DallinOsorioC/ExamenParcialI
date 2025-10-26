namespace CartApp.Services.Notify.interfaces
{
    public interface IEmailSender
    {
        void Send(string recipient, string subject, string body);
    }
}
