using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Recruitment.BLL.IRecruitmentService;

namespace Recruitment.BLL.RecruitmentService
{
    public class EmailService : IEmailService
    {
        public EmailService()
        {
            // Optional initialization
        }
        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                string smtpServer = "172.17.2.29";
                string fromAddress = "no-reply@prangroup.com";
                string fromDisplayName = "PRG Notification";
                string username = "";
                string password = "";
                var client = new SmtpClient(smtpServer)
                {
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(username, password),
                    EnableSsl = false, // or true based on your server
                    Port = 25 // or read from config
                };

                var mail = new MailMessage
                {
                    From = new MailAddress(fromAddress, fromDisplayName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };

                mail.To.Add(toEmail);

                await client.SendMailAsync(mail);

                return true;
            }
            catch (Exception ex)
            {
                // Log exception (e.g., to file or database)
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public async Task<bool> SendSMSAsync(string toSMS, string subject, string htmlBody)
        {
            return true;
        }
        public string GenerateRandomPassword(int length)
        {
            //const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
