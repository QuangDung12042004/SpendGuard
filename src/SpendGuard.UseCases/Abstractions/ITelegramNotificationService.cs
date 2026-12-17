// =============================================================================
// File: ITelegramNotificationService.cs
// Mục đích: Định nghĩa dịch vụ gửi thông báo tới người dùng qua Telegram Bot.
// Tác dụng: Tách biệt lời gọi Telegram API ở tầng Infrastructure khỏi các UseCase
//           như thông báo giao dịch mới, cảnh báo Burn Rate hoặc tổng kết 21:00.
// =============================================================================
namespace SpendGuard.UseCases.Abstractions;

public interface ITelegramNotificationService
{
    Task SendMessageAsync(string chatId, string message, CancellationToken cancellationToken = default);
}
