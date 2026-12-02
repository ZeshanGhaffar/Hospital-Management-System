using Hospital.Shared.Models;
using JwtAuth.Data;
using JwtAuth.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;



namespace HospMSapi.Services;

public class NotificationService : INotificationService
{
    private readonly HospitalManagementSContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(HospitalManagementSContext context, IConfiguration configuration, ILogger<NotificationService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> SendSmsAsync(string phoneNumber, string message, string recipientName, string eventTrigger)
    {
        try
        {
            // 🟢 Phone Number Formatting for SendPK Gateway
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                phoneNumber = phoneNumber.Trim();
                if (phoneNumber.StartsWith("0"))
                {
                    phoneNumber = "92" + phoneNumber.Substring(1);
                }
                else if (phoneNumber.StartsWith("+92"))
                {
                    phoneNumber = phoneNumber.Replace("+", "");
                }
            }

            var apiUrl = _configuration["SmsSettings:ApiUrl"];
            var apiKey = _configuration["SmsSettings:ApiKey"];
            var senderId = _configuration["SmsSettings:SenderId"];

            // Using HttpClient to send SMS via SendPK Gateway API
            using (var httpClient = new HttpClient())
            {
                var parameters = new Dictionary<string, string>
            {
                { "api_key", apiKey },
                { "mobile", phoneNumber }, // Formatted number yahan pass hoga
                { "message", message },
                { "sender", senderId }
            };

                var encodedContent = new FormUrlEncodedContent(parameters);
                var response = await httpClient.PostAsync(apiUrl, encodedContent);

                response.EnsureSuccessStatusCode();
            }

            _logger.LogInformation("SENDPK SMS SENT SUCCESSFULLY To: {PhoneNumber}", phoneNumber);

            // Save Successful SMS Audit Log in Database
            var log = new NotificationLog
            {
                RecipientName = recipientName,
                RecipientContact = phoneNumber,
                NotificationType = "SMS",
                EventTrigger = eventTrigger,
                MessageBody = message,
                Status = "Sent",
                SentDate = DateTime.Now
            };

            _context.NotificationLogs.Add(log);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMS to {PhoneNumber}", phoneNumber);

            var log = new NotificationLog
            {
                RecipientName = recipientName,
                RecipientContact = phoneNumber,
                NotificationType = "SMS",
                EventTrigger = eventTrigger,
                MessageBody = message,
                Status = "Failed",
                SentDate = DateTime.Now
            };

            _context.NotificationLogs.Add(log);
            await _context.SaveChangesAsync();
            return false;
        }
    }


    public async Task<bool> SendEmailAsync(string email, string subject, string htmlMessage, string recipientName, string eventTrigger)
    {
        try
        {
            var smtpHost = _configuration["EmailSettings:Host"];
            var smtpPort = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var senderName = _configuration["EmailSettings:SenderName"] ?? "HIMS Notification";
            var senderPassword = _configuration["EmailSettings:SenderPassword"];

            // Actual Real-World SMTP Email Sending Setup
            using (var client = new SmtpClient(smtpHost, smtpPort))
            {
                client.Credentials = new NetworkCredential(senderEmail, senderPassword);
                client.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail!, senderName),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(email);

                await client.SendMailAsync(mailMessage);
            }

            _logger.LogInformation("LIVE EMAIL SENT SUCCESSFULLY To: {Email} | Subject: {Subject}", email, subject);

            // Audit Log Save to Database
            var log = new NotificationLog
            {
                RecipientName = recipientName,
                RecipientContact = email,
                NotificationType = "Email",
                EventTrigger = eventTrigger,
                Subject = subject,
                MessageBody = htmlMessage,
                Status = "Sent",
                SentDate = DateTime.Now
            };

            _context.NotificationLogs.Add(log);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Live Email to {Email}", email);

            // Record Failed status in Database Audit Log
            var log = new NotificationLog
            {
                RecipientName = recipientName,
                RecipientContact = email,
                NotificationType = "Email",
                EventTrigger = eventTrigger,
                Subject = subject,
                MessageBody = htmlMessage,
                Status = "Failed",
                SentDate = DateTime.Now
            };

            _context.NotificationLogs.Add(log);
            await _context.SaveChangesAsync();
            return false;
        }
    }

    public async Task<IEnumerable<NotificationLog>> GetAllLogsAsync() =>
        await _context.NotificationLogs.OrderByDescending(l => l.SentDate).ToListAsync();

    public async Task<IEnumerable<NotificationTemplate>> GetAllTemplatesAsync() =>
        await _context.NotificationTemplates.Where(t => t.IsActive).ToListAsync();

    public async Task<bool> SaveTemplateAsync(NotificationTemplate template)
    {
        var existing = await _context.NotificationTemplates.FirstOrDefaultAsync(t => t.Id == template.Id);
        if (existing == null)
        {
            _context.NotificationTemplates.Add(template);
        }
        else
        {
            existing.Title = template.Title;
            existing.TemplateContent = template.TemplateContent;
            existing.Channel = template.Channel;
            _context.NotificationTemplates.Update(existing);
        }
        return await _context.SaveChangesAsync() > 0;
    }
}