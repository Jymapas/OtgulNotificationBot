using Serilog;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

const string botTokenEnvironmentVariable = "BOT_TOKEN";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    LoadDotEnv();
    var botToken = Environment.GetEnvironmentVariable(botTokenEnvironmentVariable);
    if (string.IsNullOrWhiteSpace(botToken))
    {
        throw new InvalidOperationException(
            $"Set {botTokenEnvironmentVariable} in environment variables or in a local .env file.");
    }

    using var cancellationTokenSource = new CancellationTokenSource();
    Console.CancelKeyPress += (_, eventArgs) =>
    {
        eventArgs.Cancel = true;
        cancellationTokenSource.Cancel();
    };
    AppDomain.CurrentDomain.ProcessExit += (_, _) => cancellationTokenSource.Cancel();

    var bot = new TelegramBotClient(botToken, cancellationToken: cancellationTokenSource.Token);
    var me = await bot.GetMe();
    bot.OnError += OnError;
    bot.OnMessage += CreateOnMessageHandler(bot);

    Log.Information("Bot @{Username} is running", me.Username);
    await Task.Delay(Timeout.InfiniteTimeSpan, cancellationTokenSource.Token);
    Log.Information("Bot @{Username} stopped", me.Username);
}
catch (OperationCanceledException)
{
    Log.Information("Bot stopped");
}
catch (Exception exception)
{
    Log.Fatal(exception, "Bot terminated unexpectedly");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}
return;

Task OnError(Exception exception, HandleErrorSource source)
{
    Log.Warning(exception, "Telegram bot error from {Source}", source);
    return Task.CompletedTask;
}

TelegramBotClient.OnMessageHandler CreateOnMessageHandler(TelegramBotClient bot)
{
    return async (msg, _) =>
    {
        if (msg.Text is null)
        {
            return;
        }

        if (msg.Chat.Type is not (ChatType.Group or ChatType.Supergroup))
        {
            return;
        }

        if (msg.Text.Contains("напит", StringComparison.OrdinalIgnoreCase))
        {
            Log.Information(
                "Sending notification response to chat {ChatId} for message {MessageId}",
                msg.Chat.Id,
                msg.Id);

            await bot.SendMessage(
                msg.Chat,
                "#вжопунапитки",
                replyParameters: msg.Id);
        }
    };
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
