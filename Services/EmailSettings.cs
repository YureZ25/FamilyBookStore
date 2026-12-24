namespace Services
{
    public class EmailSettings
    {
        public const string Key = nameof(EmailSettings);

        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool EnableSsl { get; set; } = true;
    }
}
