using System;
using System.IO;
using System.Text.Json;

namespace MyGuiApp.Models;

public class AppConfig
{
    public string ContainerName { get; set; } = "";
    public string Command { get; set; } = "";

    public static AppConfig Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "config.json");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        }) ?? new AppConfig();
    }
}
