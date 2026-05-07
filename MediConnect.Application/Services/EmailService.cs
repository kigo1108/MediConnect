using MailKit.Net.Smtp;
using MailKit.Security;
using MediConnect.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;    

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var emailSettings = _config.GetSection("EmailSettings");
            var email = new MimeMessage();
            email.Sender = MailboxAddress.Parse(emailSettings["SenderEmail"]);
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            smtp.Timeout = 10000;

            try
            {
                await smtp.ConnectAsync(emailSettings["SmtpServer"], int.Parse(emailSettings["SmtpPort"]), SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(emailSettings["SenderEmail"], emailSettings["SenderPassword"]);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Bắt lỗi và in ra Log để chúng ta xem
                Console.WriteLine("======= LỖI GỬI EMAIL =======");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
