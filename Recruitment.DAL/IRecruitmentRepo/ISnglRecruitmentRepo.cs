using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recruitment.BLL.Entity;

namespace Recruitment.DAL.IRecruitmentRepo
{
    public interface ISnglRecruitmentRepo
    {
        public List<LocationCV> GetLocationList();
        public TempEmployee SaveTempEmployee(TempEmployee tempEmployee);
    }
}
