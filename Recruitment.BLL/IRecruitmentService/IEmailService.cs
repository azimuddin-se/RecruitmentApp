using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.IRecruitmentService
{
    public interface IEmailService
    {
        public Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody);
        public Task<bool> SendSMSAsync(string toSMS, string subject, string htmlBody);
        public string GenerateRandomPassword(int length);
    }
}
