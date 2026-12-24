namespace Services.Services.Contracts
{
    public interface IEmailService
    {
        Task Send(string to, string subject, string text, CancellationToken cancellationToken);
    }
}
