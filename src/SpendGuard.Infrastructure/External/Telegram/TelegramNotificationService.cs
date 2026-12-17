// =============================================================================
// File: TelegramNotificationService.cs
// Mục đích: Dịch vụ gửi thông báo và phản hồi giao dịch qua Telegram Bot API.
// Tác dụng: Tách biệt giao tiếp mạng với Telegram khỏi tầng UseCases thông qua cổng ITelegramNotificationService.
// =============================================================================

using SpendGuard.UseCases.Abstractions;

namespace SpendGuard.Infrastructure.External.Telegram;

public sealed class TelegramNotificationService : ITelegramNotificationService
{
    public Task SendMessageAsync(string chatId, string message, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
