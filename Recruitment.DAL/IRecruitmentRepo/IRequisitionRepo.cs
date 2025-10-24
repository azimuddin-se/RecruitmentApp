using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recruitment.BLL.Entity;

namespace Recruitment.DAL.IRecruitmentRepo
{
    public interface IRequisitionRepo
    {
        public List<Requisition> GetRequisitionData(int JobCategoryId);
        public Requisition GetRequisitionDetails(int ID);
        public List<District> GetAllDistrict();
        public List<Thana> GetAllThanaByDistrictID(int? districtId);
        public List<ExamInfo> GetExamListByType(int? pType);
        public List<InstituteInfo> GetInstituteListByType(int? pType);
        public List<SubjectInfo> GetSubjectListByType(int? pType);
        public Application UpdateApplicationForm(Application application);
        public Application RegisterApplicant(Application application);
        public Application CheckApplicantStatus(Application application);
        public Application GetApplicationDetails(int applicantId);
        public List<EducationInfo> SaveAllEducationInfo(List<EducationInfo> educationInfoList);
        public List<ExperianceInfo> SaveExperianceInfoList(List<ExperianceInfo> experianceInfoList);
        public List<ApplyStatus> GetApplyStatusInfoList(int? pApplicantId);
        public List<Category> GetCategoryList();
        public List<MenuTreeItem> AdminMenuList(string staffId);
        public List<Application> AgeSummery();
        public ApplyStatus SaveJobApplyStatus(ApplyStatus applyStatus);
       // public ApplyStatus SaveJobApplyStatus(ApplyStatus applyStatus);


    }
}
