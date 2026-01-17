using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ClassroomReservationSystem.Helpers
{
    public static class EmailHelper
    {
        public static void SendEmail(IConfiguration config, string toEmail, string subject, string body)
        {
            var smtpServer = config["EmailSettings:SmtpServer"];
            var smtpPort = int.Parse(config["EmailSettings:SmtpPort"]);
            var senderName = config["EmailSettings:SenderName"];
            var senderEmail = config["EmailSettings:SenderEmail"];
            var senderPassword = config["EmailSettings:SenderPassword"];

            using (var message = new MailMessage())
            {
                message.From = new MailAddress(senderEmail, senderName);
                message.To.Add(new MailAddress(toEmail));
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = false;

                using (var client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.Credentials = new NetworkCredential(senderEmail, senderPassword);
                    client.EnableSsl = true;

                    try
                    {
                        client.Send(message);
                        Console.WriteLine($"✅ Email sent to {toEmail}");
                    }
                    catch (SmtpException ex)
                    {
                        Console.WriteLine($"❌ SMTP Error: {ex.Message}");
                        throw; 
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ General Error: {ex.Message}");
                        throw;
                    }
                }
            }
        }
    }
}
