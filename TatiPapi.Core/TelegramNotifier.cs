namespace TatiPapi.Core.Services;

public class TelegramNotifier : ITelegramNotifier
{
    public async Task SendMessageAsync(string chatId, string message)
    {
        // Реальная реализация вызывала бы Telegram Bot API
        await Task.Delay(10);
        Console.WriteLine($"[Telegram] To {chatId}: {message}");
    }
}
