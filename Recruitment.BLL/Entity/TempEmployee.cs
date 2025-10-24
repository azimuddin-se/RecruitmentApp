using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class TempEmployee : ModelBase
    {
        public int Id { get; set; }
        public int InterviewSerial { get; set; }
        public string StaffId { get; set; }
        public string LocationId { get; set; }
        public string CategoryId { get; set; }
        public int DesignationId { get; set; }
        public string FathersName { get; set; }
        public string MotherssName { get; set; }
        public string EmployeeName { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string ReligionId { get; set; }
        public string GenderId { get; set; }
        public DateTime? Dob { get; set; }
        public string BirthCertificate { get; set; }
        public string Nid { get; set; }
        public string BloodGroup { get; set; }
        public string MaritalStatus { get; set; }
        public string Ref1Name { get; set; }
        public string Ref1Relation { get; set; }
        public string Ref1Mobile { get; set; }
        public string Ref1Profession { get; set; }
        public string Ref2Name { get; set; }
        public string Ref2Relation { get; set; }
        public string Ref2Mobile { get; set; }
        public string Ref2Profession { get; set; }
        public string PresentAddress { get; set; }
        public string PresentCo { get; set; }
        public int PresentThanaId { get; set; }
        public int PresentDistrictId { get; set; }
        public string PresentPostCode { get; set; }
        public string PresentCountry { get; set; }
        public string PermanentAddress { get; set; }
        public string PermanentCo { get; set; }
        public int PermanentThanaId { get; set; }
        public int PermanentDistrictId { get; set; }
        public string PermanentPostCode { get; set; }
        public string PermanentCountry { get; set; }
        public int Processed { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdateDate { get; set; }
        public int Status { get; set; }
        public string Gcid { get; set; }
        public string Others { get; set; }
        public int ExamId { get; set; }
        public string Board { get; set; }
        public string Subject { get; set; }
        public string RollNo { get; set; }
        public string PassYear { get; set; }
        public string Gpa { get; set; }
        public string Grade { get; set; }
        public string Equivalent { get; set; }
        public int PermanentDivId { get; set; }
        public int PresentDivId { get; set; }
        public Guid Photo { get; set; }
        public Guid Signature { get; set; }
        public string BkashNo { get; set; }
        public string NName { get; set; }
        public string NPhoneNo { get; set; }
        public string NRelationId { get; set; }
        public string NGenderId { get; set; }
        public DateTime NDob { get; set; }
        public string NAddress { get; set; }
        public string NFatherName { get; set; }
        public string AcType { get; set; }
    }
}
