using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recruitment.BLL.Entity
{
    public class SR_RECTempEmployee : ModelBase
    {
        public string ID { get; set; }
        public string STAFFID { get; set; }
        public string EMPLOYEENAME { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string RELIGIONID { get; set; }
        public string GENDERID { get; set; }
        public string MARITALSTATUS { get; set; }
        public string BLOODGROUP { get; set; }
        public string NATIONALITYID { get; set; }
        public DateTime? DOB { get; set; }
        public string NID { get; set; }
        public string MOBILE { get; set; }
        public string Email { get; set; }
        public string BMOBILE { get; set; }
        public int? PER_DISTRICTID { get; set; }
        public int? PER_THANAID { get; set; }
        public string PER_MANENTPOSTCODE { get; set; }
        public string PER_ADDRESS { get; set; }
        public string PRE_DISTRICTID { get; set; }
        public string PRE_THANAID { get; set; }
        public string PRE_POSTCODE { get; set; }
        public string PRE_ADDRESS { get; set; }
        public string EXAMID { get; set; }
        public string BOARD { get; set; }
        public string SUBJECT { get; set; }
        public string ROLLNO { get; set; }
        public string PASSYEAR { get; set; }
        public string GPA { get; set; }
        public string GRADE { get; set; }
        public string EQUIVALENT { get; set; }
        public string NNAME { get; set; }
        public string NFATHERNAME { get; set; }
        public string NRELATIONID { get; set; }
        public string NPHONENO { get; set; }
        public string LOCATIONID { get; set; }
        public string ZONEID { get; set; }
        public string BUID { get; set; }
        public string SECTIONID { get; set; }
        public string SUBUNITID { get; set; }
        public string PHOTO { get; set; }
        public string SIGNATURE { get; set; }
        public string LivePhoto { get; set; }
        public byte[] LiveImage { get; set; }
        public byte[] PhotoImage { get; set; }
        public byte[] SignatureImage { get; set; }
    }
}
