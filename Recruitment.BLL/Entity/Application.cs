using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class Application : ModelBase
    {
        public int Id { get; set; }
        public int? PrId { get; set; }
        public string Name { get; set; }
        public DateTime? Dob { get; set; }
        public string Nid { get; set; }
        public string BirthCertificate { get; set; }
        public string MobileNo { get; set; }
        public string Password { get; set; }
        public string? Email { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string PresentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public int? LeduId { get; set; }
        public string Result { get; set; }
        public int? GenderId { get; set; }
        public string ReligionId { get; set; }
        public string BloodGroup { get; set; }
        public int? Height { get; set; }
        public int? Weight { get; set; }
        public string CreatedBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdateDate { get; set; }
        public int? Status { get; set; }
		public string Skill { get; set; }
        public decimal? PresentSalary { get; set; }
        public decimal? ExpectedSalary { get; set; }
        public decimal? AskingSalary { get; set; }
        public string NoticePeriod { get; set; }
        public string Nationality { get; set; }
        public string MaritalStatus { get; set; }
        public string StaffId { get; set; }
        public DateTime? JoiningDate { get; set; }
        public int? DesignationId { get; set; }
        public int? DepartmentId { get; set; }
        public int? ReqId { get; set; }
        public string Signature { get; set; }
        public string Photo { get; set; }
        public int? PerDistrictId { get; set; }
        public string PerDistrictName { get; set; }
        public int? PerThanaId { get; set; }
        public string PerThanaName { get; set; }
        public int? PrDistrictId { get; set; }
        public string PrDistrictName { get; set; }
        public int? PrThanaId { get; set; }
        public string PrThanaName { get; set; }
        public string EmergencyContactNo { get; set; }
        public int? SExamId { get; set; }
        public string PreBy { get; set; }
        public int? PreStatus { get; set; }
        public string CheBy { get; set; }
        public string RecBy { get; set; }
        public string AppBy { get; set; }
        public string WorkingArea { get; set; }
        public string Cv { get; set; }
        //
        public string ApplicationStatus { get; set; }
        public string ApplicantUserId { get; set; }
        public string NewPassword { get; set; }
        public int IsVarified { get; set; }
        public int RegisterMode { get; set; }
        public int profileCompletion { get; set; }



        //
        public bool addressFlag { get; set; }
        public bool updateFlag { get; set; }

        public List<EducationInfo> EducationList { get; set; }
        public List<ExperianceInfo> ExperianceList { get; set; }
        public ApplyStatus objApplyStatus { get; set; }


        public string AgeGroup { get; set; }
        public int TotalCount {  get; set; }
    }
}
