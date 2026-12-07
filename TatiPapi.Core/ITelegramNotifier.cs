namespace TatiPapi.Core.Services;

public interface ITelegramNotifier
{
    Task SendMessageAsync(string chatId, string message);
}
