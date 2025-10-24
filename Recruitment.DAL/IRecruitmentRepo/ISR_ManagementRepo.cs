using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recruitment.BLL.Entity;

namespace Recruitment.DAL.IRecruitmentRepo
{
    public interface ISR_ManagementRepo
    {
        public Task<SR_RECTempEmployee> SaveSRTempEmployee(SR_RECTempEmployee employee);
        public Task<List<SRZone>> GetZoneList();
        public Task<List<SR_Section>> GetSectionList();
        public Task<List<District>> GetDistrictList();
        public Task<List<Thana>> GetThanaList(int? districtId);
        public Task<SR_RECTempEmployee> GetTempEmployeeByMobile(string mobile);
    }
}
