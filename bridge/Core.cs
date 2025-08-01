using WTelegram;
using DotNetEnv;
using Telegram.Bot;

using LunaBot.Bridge.Tools;

namespace LunaBot.Bridge;

public class Core {
    private Logger _logger;
    private DataBase<Language> _langProvider;
    private TelegramBotClient _bot;
    private Client _botClient;

    public Logger Logger { get { return _logger; } }
    public DataBase<Language> LangProvider { get { return _langProvider; }}
    public TelegramBotClient Bot { get { return _bot; } }
    public Client BotClient { get { return _botClient; } }
    public CancellationTokenSource CancellationToken;

    public Core() {
        List<KeyValuePair<string, string>> env = Env.Load(".env").ToList();
        CancellationToken = new CancellationTokenSource();

        _logger = new Logger(CancellationToken.Token, $"luna-{DateTime.UtcNow.ToString("MM_dd_yy-HH_mm_ss", System.Globalization.CultureInfo.InvariantCulture)}.log");
        if (env.Count > 0) {
            _logger.Info("Initialization");
            foreach (KeyValuePair<string, string> envPair in env)
                Environment.SetEnvironmentVariable(envPair.Key, envPair.Value);
        } else {
            _logger.Error(".env is empty, work wasn't initialized");
            Environment.Exit(-1);
        }
    }
}