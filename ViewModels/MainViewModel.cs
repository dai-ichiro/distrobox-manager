using System;
using System.Diagnostics;
using System.IO;
using MyGuiApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MyGuiApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly AppConfig _config = AppConfig.Load();

    [ObservableProperty]
    private string _containerName;

    public MainViewModel()
    {
        _containerName = _config.ContainerName;
    }

    private string StartCommand => $"distrobox enter {_config.ContainerName} -- {_config.Command}";
    private string StopCommand => $"distrobox stop {_config.ContainerName} -Y";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonText))]
    private bool _isRunning;

    public string ButtonText => IsRunning ? "stop" : "start";

    [RelayCommand]
    private void Toggle()
    {
        if (IsRunning)
        {
            RunCommand(StopCommand);
            IsRunning = false;
        }
        else
        {
            LaunchInTerminal(StartCommand);
            IsRunning = true;
        }
    }

    private void LaunchInTerminal(string command)
    {
        (string name, string[] pre)[] terminals =
        [
            ("gnome-terminal", ["--"]),
            ("konsole", ["-e"]),
            ("xfce4-terminal", ["-e"]),
            ("alacritty", ["-e"]),
            ("kitty", []),
            ("xterm", ["-e"]),
            ("lxterminal", ["-e"]),
            ("tilix", ["-e"]),
            ("kgx", ["--"]),
            ("xdg-terminal-exec", []),
            ("x-terminal-emulator", ["--"]),
            ("sensible-terminal", ["--"]),
        ];

        foreach (var (term, pre) in terminals)
        {
            if (FindExecutable(term) is null)
                continue;
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = term,
                    UseShellExecute = false,
                };
                foreach (var arg in pre)
                    psi.ArgumentList.Add(arg);
                psi.ArgumentList.Add("bash");
                psi.ArgumentList.Add("-lc");
                psi.ArgumentList.Add(command);
                Process.Start(psi);
                return;
            }
            catch
            {
                // fall through to next terminal
            }
        }

        // Fallback: run the command directly (no console window)
        RunCommand(command);
    }

    private void RunCommand(string command)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "bash",
            UseShellExecute = false,
        };
        psi.ArgumentList.Add("-lc");
        psi.ArgumentList.Add(command);
        Process.Start(psi);
    }

    private static string? FindExecutable(string name)
    {
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in path.Split(Path.PathSeparator))
        {
            var candidate = Path.Combine(dir, name);
            if (File.Exists(candidate))
                return candidate;
        }
        return null;
    }
}
