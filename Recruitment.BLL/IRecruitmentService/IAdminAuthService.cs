using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.IRecruitmentService
{
    public interface IAdminAuthService
    {
        public Task<bool> ValidateAdminLoginAsync(string StaffId, string password);
    }
}
