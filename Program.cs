using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

using var cancellationTokenSource = new CancellationTokenSource();
var bot = new TelegramBotClient("BOT_TOKEN", cancellationToken: cancellationTokenSource.Token);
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