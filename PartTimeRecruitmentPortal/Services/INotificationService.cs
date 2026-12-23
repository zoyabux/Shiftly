using PartTimeRecruitmentPortal.Models;

namespace PartTimeRecruitmentPortal.Services;

public interface INotificationService
{
    Task NotifyAsync(string userId, string title, string message, NotificationType type, string? linkUrl = null);
    Task<int> GetUnreadCountAsync(string userId);
    Task<IReadOnlyList<Notification>> GetRecentAsync(string userId, int take = 30);
    Task MarkReadAsync(string userId, int notificationId);
    Task MarkAllReadAsync(string userId);
}
