using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

const string THE_MESSAGE = "#вжопунапитки";

using var cts = new CancellationTokenSource();
var bot = new TelegramBotClient("YOUR_BOT_TOKEN", cancellationToken: cts.Token);
var me = await bot.GetMe();
bot.OnError += OnError;
bot.OnMessage += OnMessage;

Console.WriteLine($"@{me.Username} is running... Press Enter to terminate");
Console.ReadLine();
cts.Cancel(); // stop the bot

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
    if (msg.Chat.Type is ChatType.Group or ChatType.Supergroup)
    {
        return;
    }

    if (msg.Text.Contains("напитки", StringComparison.InvariantCulture))
    {
        await bot.SendMessage(msg.Chat, THE_MESSAGE);
    }
}
