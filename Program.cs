using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

const string BotTokenEnvironmentVariable = "BOT_TOKEN";

LoadDotEnv();
var botToken = Environment.GetEnvironmentVariable(BotTokenEnvironmentVariable);
if (string.IsNullOrWhiteSpace(botToken))
{
    throw new InvalidOperationException(
        $"Set {BotTokenEnvironmentVariable} in environment variables or in a local .env file.");
}

using var cancellationTokenSource = new CancellationTokenSource();
var bot = new TelegramBotClient(botToken, cancellationToken: cancellationTokenSource.Token);
var me = await bot.GetMe();
bot.OnError += OnError;
bot.OnMessage += OnMessage;

Console.WriteLine($"@{me.Username} is running... Press Enter to terminate");
Console.ReadLine();
cancellationTokenSource.Cancel(); // stop the bot
return;

// method to handle errors in polling or in your OnMessage/OnUpdate code
async Task OnError(Exception exception, HandleErrorSource source)
{
    Console.WriteLine(exception); // just dump the exception to the console
}

// method that handle messages received by the bot:
async Task OnMessage(Message msg, UpdateType type)
{
    if (msg is null || msg.Text is null)
    {
        return;
    }
    if (msg.Chat.Type is not (ChatType.Group or ChatType.Supergroup))
    {
        return;
    }

    if (msg.Text.Contains("напит", StringComparison.OrdinalIgnoreCase))
    {
        await bot.SendMessage(
            msg.Chat,
            "#вжопунапитки",
            replyParameters: msg.Id);
    }
}

static void LoadDotEnv()
{
    const string fileName = ".env";

    if (!File.Exists(fileName))
    {
        return;
    }

    foreach (var line in File.ReadLines(fileName))
    {
        var trimmedLine = line.Trim();
        if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith('#'))
        {
            continue;
        }

        var separatorIndex = trimmedLine.IndexOf('=');
        if (separatorIndex <= 0)
        {
            continue;
        }

        var key = trimmedLine[..separatorIndex].Trim();
        if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)))
        {
            continue;
        }

        var value = trimmedLine[(separatorIndex + 1)..].Trim().Trim('"', '\'');
        Environment.SetEnvironmentVariable(key, value);
    }
}
