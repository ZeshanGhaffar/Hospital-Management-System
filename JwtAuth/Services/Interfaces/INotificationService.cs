using Hospital.Shared.Models;

namespace JwtAuth.Services.Interfaces;

public interface INotificationService
{
    Task<bool> SendSmsAsync(string phoneNumber, string message, string recipientName, string eventTrigger);
    Task<bool> SendEmailAsync(string email, string subject, string htmlMessage, string recipientName, string eventTrigger);
    Task<IEnumerable<NotificationLog>> GetAllLogsAsync();
    Task<IEnumerable<NotificationTemplate>> GetAllTemplatesAsync();
    Task<bool> SaveTemplateAsync(NotificationTemplate template);
}