using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class Requisition
    {
        public int Id { get; set; }
        public int? BUID { get; set; }
        public int? LocationID { get; set; }
        public int SUID { get; set; }
        public int SectionID { get; set; }
        public int? DISGID { get; set; }
        public int? DEPTID { get; set; }
        public int DEPTUNITID { get; set; }
        public int ZONEID { get; set; }
        public string RequisitionDate { get; set; }
        public string RequiredJoinDate { get; set; }
        public int ReqNumber { get; set; }
        public string Urgency { get; set; }
        public int ExamID { get; set; }
        public int EduVersion { get; set; }
        public int MinExperience { get; set; }
        public int MaxExperience { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public decimal MinAge { get; set; }
        public decimal MaxAge { get; set; }
        public int JobTypeID { get; set; }
        public int GenderID { get; set; }
        public string Details { get; set; }
        public string CreatedBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdateDate { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedDate { get; set; }
        public string ApvRemarks { get; set; }
        public string RejectedBy { get; set; }
        public string RejectDate { get; set; }
        public string RejectRemarks { get; set; }
        public string ForwardedBy { get; set; }
        public string ForwardDate { get; set; }
        public string ForwardRemarks { get; set; }
        public string ForwardedTo { get; set; }
        public string ApprovalDoc { get; set; }
        public string Organogram { get; set; }
        public int Status { get; set; }
        public string ExpFinishDate { get; set; }
        public string FinishDate { get; set; }
        public string AssignDate { get; set; }
        public string Skills { get; set; }
        public string Trainings { get; set; }
        public string Experienced { get; set; }
        public string Company { get; set; }
        public int TeamID { get; set; }
        public int CategoryID { get; set; }
        public string TRemarks { get; set; }
        public string RDate { get; set; }
        public string JobDescription { get; set; }
        public string ReqType { get; set; }
        public string RepStaffID { get; set; }
        public string ReqRemarks { get; set; }
        public string ReqStatus { get; set; }

        // Additional joined display properties (if coming from joins or views)
        public string GCName { get; set; }
        public string ExamName { get; set; }
        public string VersionName { get; set; }
        public string ApplyDate { get; set; }
        public string BUName { get; set; }
        public string SubUnitName { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public string LocationName { get; set; }
        public string TeamName { get; set; }
        public string CategoryName { get; set; }
        public string GenderName { get; set; }
        public string JobTypeName { get; set; }
        public string ApplyLastDate { get; set; }
        public int HeightFlag { get; set; }
        public int WeightFlag { get; set; }
        public int SalaryFlag { get; set; }
        public int ExperianceFlag { get; set; }
    }
}
