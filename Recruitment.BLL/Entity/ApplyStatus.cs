using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class ApplyStatus : ModelBase
    {
        public int Id { get; set; }
        public int ApplicantId { get; set; }
        public int REId { get; set; }
        public DateTime? ApplyDate { get; set; }
        public int ReqStatus { get; set; }
        public int ExpectedSalary { get; set; }
        public int ApSalary { get; set; }
        public DateTime? JoinDate { get; set; }
    }
}
