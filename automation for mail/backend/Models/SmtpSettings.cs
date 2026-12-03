namespace EmailAutomation.Api.Models;

public class SmtpSettings
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string SenderEmail { get; set; } = "pnilima2909@gmail.com";
    public string SenderName { get; set; } = "Nilima Patil";
    public string Password { get; set; } = string.Empty; // App password or SMTP key
    public bool EnableSsl { get; set; } = true;
    public bool UseDefaultCredentials { get; set; } = false;
}

public class SmtpTestResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
