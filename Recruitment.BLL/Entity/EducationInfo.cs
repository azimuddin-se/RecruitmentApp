using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class EducationInfo : ModelBase
    {
        public int GregId { get; set; }
        public int? ExamId { get; set; }
        public int? ResultID { get; set; }
        public string? ExamName { get; set; }
        public int? InstituteId { get; set; }
        public string? Board { get; set; }//institutename
        //public string? BoardName { get; set; }
        public int? Subject { get; set; }
        public string? SubjectName { get; set; }
        public string RoleNo { get; set; }
        public int? PassingYear { get; set; }
        public int? Type { get; set; }
        public decimal? Gpa { get; set; }
        public decimal? OutOf { get; set; }
        public string Result { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
