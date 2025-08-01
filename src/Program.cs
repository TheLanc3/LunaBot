using System.Linq.Expressions;

using LunaBot.Bridge;

namespace LunaBot;

static class Program {
    private static Core _core;
    public static Core Core { get { return _core; } }

    public static async Task Main() {
        Thread.CurrentThread.Name = "LunaBot.Main";
        Console.Clear();

        // Init directories
        if (!Directory.Exists("Data"))
            Directory.CreateDirectory("Data");

        if (!Directory.Exists("Temp"))
            Directory.CreateDirectory("Temp");

        if (!Directory.Exists("Update"))
            Directory.CreateDirectory("Update");

        _core = new();
    }
}