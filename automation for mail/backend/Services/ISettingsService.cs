using System.Text.Json;
using EmailAutomation.Api.Models;

namespace EmailAutomation.Api.Services;

public interface ISettingsService
{
    SmtpSettings GetSettings();
    void SaveSettings(SmtpSettings settings);
}

public class SettingsService : ISettingsService
{
    private readonly string _settingsFilePath;
    private SmtpSettings _cachedSettings;
    private readonly object _lock = new();

    public SettingsService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDir);
        _settingsFilePath = Path.Combine(dataDir, "smtp_settings.json");

        _cachedSettings = LoadFromFile() ?? new SmtpSettings
        {
            Host = "smtp.gmail.com",
            Port = 587,
            SenderEmail = "pnilima2909@gmail.com",
            SenderName = "Nilima Patil",
            Password = "",
            EnableSsl = true
        };
    }

    public SmtpSettings GetSettings()
    {
        lock (_lock)
        {
            return new SmtpSettings
            {
                Host = _cachedSettings.Host,
                Port = _cachedSettings.Port,
                SenderEmail = _cachedSettings.SenderEmail,
                SenderName = _cachedSettings.SenderName,
                Password = _cachedSettings.Password,
                EnableSsl = _cachedSettings.EnableSsl,
                UseDefaultCredentials = _cachedSettings.UseDefaultCredentials
            };
        }
    }

    public void SaveSettings(SmtpSettings settings)
    {
        lock (_lock)
        {
            _cachedSettings = settings;
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_settingsFilePath, json);
        }
    }

    private SmtpSettings? LoadFromFile()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                var json = File.ReadAllText(_settingsFilePath);
                return JsonSerializer.Deserialize<SmtpSettings>(json);
            }
        }
        catch
        {
            // fallback
        }
        return null;
    }
}
