using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class ExperianceInfo : ModelBase
    {
        public int GREGID { get; set; }
        public string Oraganization { get; set; }
        public string Designation { get; set; }
        public string? FormDate { get; set; }
        public string? ToDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int ApplicantId { get; set; }
        public string Responsibility { get; set; }
        public string KeySkill { get; set; }
        public string Location { get; set; }
        public string Department { get; set; }
        public string Business_Area { get; set; }
        public int IsContinuing { get; set; }
    }
}
