using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using Recruitment.BLL.Entity;
using Recruitment.DAL.IRecruitmentRepo;

namespace Recruitment.DAL.RecruitmentRepo
{
    public class RequisitionRepo : IRequisitionRepo
    {
        private readonly DataAccessManager _dataAccessManager;
        public RequisitionRepo(DataAccessManager dataAccessManager)
        {
            _dataAccessManager = dataAccessManager;
        }
        public List<Requisition> GetRequisitionData(int JobCategoryId)
        {
            List<Requisition> requisitionList = new List<Requisition>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pJOB_CATEGORY_ID", OracleDbType.Varchar2, JobCategoryId, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.Get_Requisition_Data", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        Requisition requisition = new Requisition();

                        requisition.Id = Convert.ToInt32(dr["ID"]);
                        requisition.Experienced = dr["EXPERIENCED"].ToString();
                        requisition.GCName = dr["GCNAME"].ToString();
                        requisition.ExamName = dr["EXAMNAME"].ToString();
                        requisition.VersionName = dr["VERSION_NAME"].ToString();
                        requisition.ApplyDate = dr["APPLYDATE"].ToString();
                        requisition.BUName = dr["BUNAME"].ToString();
                        requisition.SubUnitName = dr["SUBUNITNAME"].ToString();
                        requisition.LocationID = Convert.ToInt32(dr["LOCATIONID"].ToString());
                        requisition.DepartmentName = dr["DEPARTMENTNAME"].ToString();
                        requisition.DesignationName = dr["DESIGNATIONNAME"].ToString();
                        requisition.LocationName = dr["LOCATIONNAME"].ToString();
                        requisition.TeamName = dr["TEAM_NAME"].ToString();
                        requisition.CategoryName = dr["CATEGORYNAME"].ToString();
                        requisition.GenderName = dr["GENDERNAME"].ToString();
                        requisition.ReqRemarks = dr["REQ_REMARKS"].ToString();
                        requisition.ExperianceFlag = Convert.ToInt32(dr["ISEXPERIANCE"]);
                        requisition.ApplyLastDate = FormatDateToddMMyyyy(dr["APPLY_LAST_DATE"].ToString());

                        requisitionList.Add(requisition);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return requisitionList;

        }
        public Requisition GetRequisitionDetails(int ID)
        {
            Requisition requisition = new Requisition();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ID", OracleDbType.Int32, ID, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.Get_Requisition_Details", CommandType.StoredProcedure, parameters))
                {
                    if (dr.Read())
                    {
                        requisition.Id = Convert.ToInt32(dr["ID"]);
                        requisition.BUID = Convert.ToInt32(dr["BUID"]);
                        requisition.LocationID = Convert.ToInt32(dr["LOCATIONID"]);
                        requisition.SUID = Convert.ToInt32(dr["SUID"]);
                        requisition.SectionID = Convert.ToInt32(dr["SECTIONID"]);
                        requisition.DISGID = Convert.ToInt32(dr["DISGID"]);
                        requisition.DEPTID = Convert.ToInt32(dr["DEPTID"]);
                        requisition.DEPTUNITID = Convert.ToInt32(dr["DEPTUNITID"]);
                        requisition.ZONEID = Convert.ToInt32(dr["ZONEID"]);
                        requisition.RequisitionDate = dr["REQUISITION_DATE"].ToString();
                        requisition.RequiredJoinDate = dr["REQUIRED_JOIN_DATE"].ToString();
                        requisition.ReqNumber = Convert.ToInt32(dr["REQNUMBER"]);
                        requisition.Urgency = dr["URGENCY"]?.ToString();
                        requisition.ExamID = Convert.ToInt32(dr["EXAM_ID"]);
                        requisition.EduVersion = Convert.ToInt32(dr["EDU_VERSION"]);
                        requisition.MinExperience = Convert.ToInt32(dr["MIN_EXPERIENCE"]);
                        requisition.MaxExperience = Convert.ToInt32(dr["MAX_EXPERIENCE"]);
                        requisition.MinSalary = Convert.ToDecimal(dr["MIN_SALARY"]);
                        requisition.MaxSalary = Convert.ToDecimal(dr["MAX_SALARY"]);
                        requisition.MinAge = Convert.ToDecimal(dr["MIN_AGE"]);
                        requisition.MaxAge = Convert.ToDecimal(dr["MAX_AGE"]);
                        requisition.JobTypeID = Convert.ToInt32(dr["JOB_TYPEID"]);
                        requisition.GenderID = Convert.ToInt32(dr["GENDERID"]);
                        requisition.Details = dr["DETAILS"]?.ToString();
                        requisition.CreatedBy = dr["CREATEDBY"]?.ToString();
                        requisition.CreateDate = dr["CREATEDATE"].ToString();
                        requisition.UpdatedBy = dr["UPDATEDBY"]?.ToString();
                        requisition.UpdateDate = dr["UPDATEDATE"].ToString();
                        requisition.ApprovedBy = dr["APPROVEDBY"]?.ToString();
                        requisition.ApprovedDate = dr["APPROVEDDATE"].ToString();
                        requisition.ApvRemarks = dr["APV_REMARKS"]?.ToString();
                        requisition.RejectedBy = dr["REJECTEDBY"]?.ToString();
                        requisition.RejectDate = dr["REJECTDATE"].ToString();
                        requisition.RejectRemarks = dr["REJECT_REMARKS"]?.ToString();
                        requisition.ForwardedBy = dr["FORWARDEDBY"]?.ToString();
                        requisition.ForwardDate = dr["FORWARDDATE"].ToString();
                        requisition.ForwardRemarks = dr["FORWARD_REMARKS"]?.ToString();
                        requisition.ForwardedTo = dr["FORWARDEDTO"]?.ToString();
                        requisition.ApprovalDoc = dr["APPROVAL_DOC"]?.ToString();
                        requisition.Organogram = dr["ORGANOGRAM"]?.ToString();
                        requisition.Status = Convert.ToInt32(dr["STATUS"]);
                        requisition.ExpFinishDate = dr["EXP_FINISH_DATE"].ToString();
                        requisition.FinishDate = dr["FINISH_DATE"].ToString();
                        requisition.AssignDate = dr["ASSIGN_DATE"].ToString();
                        requisition.Skills = dr["SKILLS"]?.ToString();
                        requisition.Trainings = dr["TRAININGS"]?.ToString();
                        requisition.Experienced = dr["EXPERIENCED"]?.ToString();
                        requisition.Company = dr["COMPANY"]?.ToString();
                        requisition.TeamID = Convert.ToInt32(dr["TEAMID"]);
                        requisition.CategoryID = Convert.ToInt32(dr["CATEGORYID"]);
                        requisition.TRemarks = dr["TREMARKS"]?.ToString();
                        requisition.RDate = dr["RDATE"].ToString();
                        requisition.JobDescription = dr["JOB_DESCRIPTION"]?.ToString();
                        requisition.ReqType = dr["REQ_TYPE"]?.ToString();
                        requisition.RepStaffID = dr["REPSTAFFID"]?.ToString();
                        requisition.ReqRemarks = dr["REQ_REMARKS"]?.ToString();
                        requisition.ReqStatus = dr["REQSTATUS"].ToString();

                        requisition.ExamName = dr["EXAMNAME"].ToString();
                        requisition.DesignationName = dr["DESIGNATIONNAME"].ToString();
                        requisition.LocationName = dr["LOCATIONNAME"].ToString();
                        requisition.BUName = dr["BUNAME"].ToString();
                        requisition.CategoryName = dr["CATEGORYNAME"].ToString();
                        requisition.DepartmentName = dr["DEPARTMENTNAME"].ToString();
                        requisition.GenderName = dr["GENDERNAME"].ToString();
                        requisition.JobTypeName = dr["JOBTYPE_NAME"].ToString();
                        requisition.ApplyLastDate = FormatDateToddMMyyyy(dr["APPLY_LAST_DATE"].ToString());
                        requisition.WeightFlag = Convert.ToInt32(dr["ISWEIGHT"]);
                        requisition.HeightFlag = Convert.ToInt32(dr["ISHEIGHT"]);
                        requisition.SalaryFlag = Convert.ToInt32(dr["ISSALARY"]);
                        requisition.ExperianceFlag = Convert.ToInt32(dr["ISEXPERIANCE"]);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return requisition;
        }
        public List<District> GetAllDistrict()
        {
            List<District> districtList = new List<District>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_DISTRICT_LIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        District district = new District();

                        district.Id = Convert.ToInt32(dr["ID"]);
                        district.Name = dr["DISTRICTNAME"].ToString();
                        district.DivisionId = Convert.ToInt32(dr["DIVISIONID"]);

                        districtList.Add(district);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return districtList;

        }
        public Application GetApplicationDetails(int applicantId)
        {
            Application application = new Application();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pID", OracleDbType.Varchar2, applicantId, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_RC_APPLICATION_INFO", CommandType.StoredProcedure, parameters))
                {
                    if (dr.Read())
                    {
                        application = new Application();

                        application.Id = Convert.ToInt32(dr["ID"]);
                        application.PrId = dr["PR_ID"] != DBNull.Value ? Convert.ToInt32(dr["PR_ID"]) : null;
                        application.Name = dr["NAME"]?.ToString();
                        application.Dob = dr["DOB"] != DBNull.Value ? Convert.ToDateTime(dr["DOB"]) : (DateTime?)null;
                        application.Nid = dr["NID"]?.ToString();
                        application.BirthCertificate = dr["B_CIRTIFICATE"]?.ToString();
                        application.MobileNo = dr["MOBILENO"]?.ToString();
                        application.Email = dr["EMAIL"]?.ToString();
                        application.FatherName = dr["FATHER_NAME"]?.ToString();
                        application.MotherName = dr["MOTHER_NAME"]?.ToString();
                        application.PresentAddress = dr["PRESENT_ADDRESS"]?.ToString();
                        application.PermanentAddress = dr["PERMANET_ADDRESS"]?.ToString();
                        application.LeduId = dr["LEDUID"] != DBNull.Value ? Convert.ToInt32(dr["LEDUID"]) : null;
                        application.Result = dr["RESULT"]?.ToString();
                        application.GenderId = dr["GENDERID"] != DBNull.Value ? Convert.ToInt32(dr["GENDERID"]) : null;
                        application.ReligionId = dr["RELIGIONID"].ToString();
                        application.BloodGroup = dr["BLOODGROUP"]?.ToString();
                        application.Height = dr["HIGHT"] != DBNull.Value ? Convert.ToInt32(dr["HIGHT"]) : null;
                        application.Weight = dr["WEIGHT"] != DBNull.Value ? Convert.ToInt32(dr["WEIGHT"]) : null;
                        application.CreatedBy = dr["CREATEDBY"]?.ToString();
                        application.CreateDate = dr["CREATEDATE"].ToString();
                        application.UpdatedBy = dr["UPDATEDBY"]?.ToString();
                        application.UpdateDate = dr["UPDATEDATE"].ToString();
                        application.Status = dr["STATUS"] != DBNull.Value ? Convert.ToInt32(dr["STATUS"]) : null;
                        application.Skill = dr["SKILL"]?.ToString();
                        application.PresentSalary = dr["P_SALARY"] != DBNull.Value ? Convert.ToDecimal(dr["P_SALARY"]) : null;
                        application.ExpectedSalary = dr["EX_SALARY"] != DBNull.Value ? Convert.ToDecimal(dr["EX_SALARY"]) : null;
                        application.AskingSalary = dr["A_SALARY"] != DBNull.Value ? Convert.ToDecimal(dr["A_SALARY"]) : null;
                        application.NoticePeriod = dr["NOTICE_PRIOD"]?.ToString();
                        application.Nationality = dr["NATIONALITY"].ToString();
                        application.MaritalStatus = dr["MARITAL_STATUS"]?.ToString();
                        application.StaffId = dr["STAFFID"]?.ToString();
                        application.JoiningDate = dr["JOININGDATE"] != DBNull.Value ? Convert.ToDateTime(dr["JOININGDATE"]) : null;
                        application.DesignationId = dr["DESIGNATIONID"] != DBNull.Value ? Convert.ToInt32(dr["DESIGNATIONID"]) : null;
                        application.DepartmentId = dr["DEPARTMENTID"] != DBNull.Value ? Convert.ToInt32(dr["DEPARTMENTID"]) : null;
                        application.ReqId = dr["REQID"] != DBNull.Value ? Convert.ToInt32(dr["REQID"]) : null;
                        application.Signature = dr["SIGNATURE"]?.ToString();
                        application.Photo = dr["PHOTO"]?.ToString();
                        application.PerDistrictId = dr["PERDISTRICTID"] != DBNull.Value ? Convert.ToInt32(dr["PERDISTRICTID"]) : null;
                        application.PerThanaId = dr["PERTHANAID"] != DBNull.Value ? Convert.ToInt32(dr["PERTHANAID"]) : null;
                        application.PrDistrictId = dr["PRDISTRICTID"] != DBNull.Value ? Convert.ToInt32(dr["PRDISTRICTID"]) : null;
                        application.PrThanaId = dr["PRTHANAID"] != DBNull.Value ? Convert.ToInt32(dr["PRTHANAID"]) : null;
                        application.EmergencyContactNo = dr["EMERGENCYCONTACTNO"]?.ToString();
                        application.SExamId = dr["SEXAMID"] != DBNull.Value ? Convert.ToInt32(dr["SEXAMID"]) : null;
                        application.PreBy = dr["PREBY"]?.ToString();
                        application.PreStatus = dr["PRESTATUS"] != DBNull.Value ? Convert.ToInt32(dr["PRESTATUS"]) : null;
                        application.CheBy = dr["CHEBY"]?.ToString();
                        application.RecBy = dr["RECBY"]?.ToString();
                        application.AppBy = dr["APPBY"]?.ToString();
                        application.WorkingArea = dr["WORKINGAREA"]?.ToString();
                        application.Cv = dr["CV"]?.ToString();
                    }
                }

                application.EducationList = GetEducationInfoListById(application.Id);
                application.ExperianceList = GetExperianceInfoListById(application.Id);
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return application;
        }
        public List<Thana> GetAllThanaByDistrictID(int? districtId)
        {
            List<Thana> thanaList = new List<Thana>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pDISTRICT_ID", OracleDbType.Varchar2, districtId, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_THANA_LIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        Thana thana = new Thana();
                        thana.Id = Convert.ToInt32(dr["ID"]);
                        thana.Name = dr["THANANAME"].ToString();
                        thana.DistrictId = Convert.ToInt32(dr["DISTRICTID"]);
                        thanaList.Add(thana);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return thanaList;
        }
        public List<ExamInfo> GetExamListByType(int? pType)
        {
            List<ExamInfo> examList = new List<ExamInfo>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pTYPE", OracleDbType.Varchar2, pType, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_EXAM_LIST_BY_TYPE", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        ExamInfo examInfo = new ExamInfo();
                        examInfo.Id = Convert.ToInt32(dr["ID"]);
                        examInfo.ExamName = dr["EXAMNAME"].ToString();
                        examInfo.Type = Convert.ToInt32(dr["TYPE"]);
                        examList.Add(examInfo);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return examList;
        }
        public List<InstituteInfo> GetInstituteListByType(int? pType)
        {
            List<InstituteInfo> instituteInfoList = new List<InstituteInfo>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pTYPE", OracleDbType.Varchar2, pType, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_INSTITUTE_LIST_BY_TYPE", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        InstituteInfo instituteInfo = new InstituteInfo();
                        instituteInfo.Id = Convert.ToInt32(dr["ID"]);
                        instituteInfo.InstituteName = dr["INSTITUTE_NAME"].ToString();
                        instituteInfo.Type = Convert.ToInt32(dr["TYPE"]);
                        instituteInfoList.Add(instituteInfo);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return instituteInfoList;
        }
        public List<SubjectInfo> GetSubjectListByType(int? pType)
        {
            List<SubjectInfo> subjectInfoList = new List<SubjectInfo>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pTYPE", OracleDbType.Varchar2, pType, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_SUBJECT_LIST_BY_TYPE", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        SubjectInfo subjectInfo = new SubjectInfo();
                        subjectInfo.Id = Convert.ToInt32(dr["ID"]);
                        subjectInfo.SubjectName = dr["SUBJECT_NAME"].ToString();
                        subjectInfo.Type = Convert.ToInt32(dr["TYPE"]);
                        subjectInfoList.Add(subjectInfo);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return subjectInfoList;
        }
        public List<ApplyStatus> GetApplyStatusInfoList(int? pApplicantId)
        {
            List<ApplyStatus> applyStatusInfoList = new List<ApplyStatus>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pAPPLICANTID", OracleDbType.Varchar2, pApplicantId, ParameterDirection.Input),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_APPLY_STATUS_INFO_LIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        ApplyStatus applyStatusInfo = new ApplyStatus();
                        applyStatusInfo.Id = Convert.ToInt32(dr["ID"]);
                        applyStatusInfo.ApplicantId = Convert.ToInt32(dr["APPLICANTID"].ToString());
                        applyStatusInfo.ApplyDate = Convert.ToDateTime(dr["APPLYDATE"]);
                        applyStatusInfo.REId = Convert.ToInt32(dr["REID"].ToString());
                        applyStatusInfo.ReqStatus = Convert.ToInt32(dr["REQSTATUS"].ToString());
                        applyStatusInfo.ExpectedSalary = Convert.ToInt32(dr["EXSALARY"].ToString());
                        applyStatusInfo.ApSalary = Convert.ToInt32(dr["APSALARY"].ToString());
                        applyStatusInfo.JoinDate = dr["JOINDATE"] != DBNull.Value ? Convert.ToDateTime(dr["JOINDATE"].ToString()) : null;
                        applyStatusInfo.MarkOld();
                        applyStatusInfoList.Add(applyStatusInfo);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return applyStatusInfoList;
        }

        public Application CheckApplicantStatus(Application application)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);

            try
            {
                var parameters = new List<OracleParameter>
                {

                    new OracleParameter("pLOGIN_ID", OracleDbType.Varchar2, application.ApplicantUserId, ParameterDirection.Input),
                    new OracleParameter("pPASSWORD", OracleDbType.Varchar2, application.Password, ParameterDirection.Input),
                    new OracleParameter("pSTATUS", OracleDbType.Varchar2, 32000,DBNull.Value,  ParameterDirection.Output),
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.CHECK_APPLICANT_LOGIN_STATUS", CommandType.StoredProcedure, parameters))
                {
                    application.ApplicationStatus = parameters.First(p => p.ParameterName == "pSTATUS").Value.ToString();
                    if (dr.Read())
                    {
                        application.Id = Convert.ToInt32(dr["ID"]);
                        application.Name = dr["NAME"].ToString();
                        application.Photo = dr["PHOTO"].ToString();
                        application.Email = dr["EMAIL"].ToString();
                        application.IsVarified = Convert.ToInt32(dr["IS_VARIFIED"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                //application.ErrorMsg = ex.Message;
                //jk

            }
            _dataAccessManager.Terminate(dbCommand);
            return application;
        }


        public List<EducationInfo> GetEducationInfoListById(int applicationId)
        {
            List<EducationInfo> educationInfoList = new List<EducationInfo>();
            var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
            try
            {
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("pID", OracleDbType.Varchar2, applicationId, ParameterDirection.Input),
                        new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                    };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_EDUCATION_INFO_LIST_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        EducationInfo educationInfo = new EducationInfo();
                        educationInfo.GregId = Convert.ToInt32(dr["GREGID"]);
                        educationInfo.ExamId = Convert.ToInt32(dr["EXAMID"]);
                        educationInfo.ExamName = dr["EXAMNAME"].ToString();
                        educationInfo.Board = dr["BOARD"].ToString();//institutename
                        educationInfo.InstituteId = Convert.ToInt32(dr["INSTITUTEID"]);
                        educationInfo.Subject = Convert.ToInt32(dr["SUBJECTID"]);
                        educationInfo.SubjectName = dr["SUBJECT"].ToString();
                        educationInfo.RoleNo = dr["ROLENO"].ToString();
                        educationInfo.PassingYear = Convert.ToInt32(dr["PASSINGYEAR"]);
                        educationInfo.Gpa = Convert.ToDecimal(dr["GPA"]);
                        educationInfo.OutOf = Convert.ToDecimal(dr["OUTOF"]);
                        educationInfo.ResultID = dr["RESULTID"] == DBNull.Value ? null : Convert.ToInt32(dr["RESULTID"]);
                        educationInfo.Result = dr["RESULT"].ToString();
                        educationInfo.CreatedBy = dr["CREATEDBY"].ToString();
                        educationInfo.CreatedDate = Convert.ToDateTime(dr["CREATEDATE"]);
                        educationInfo.UpdatedBy = dr["UPDATEDBY"].ToString();
                        educationInfo.UpdatedDate = Convert.ToDateTime(dr["UPDATEDATE"]);
                        educationInfo.Type = Convert.ToInt32(dr["TYPE"]);
                        educationInfo.MarkOld();
                        educationInfoList.Add(educationInfo);
                    }
                }

            }
            catch (Exception ex)
            {

            }
            _dataAccessManager.Terminate(dbCommand);
            return educationInfoList;
        }
        public List<ExperianceInfo> GetExperianceInfoListById(int applicationId)
        {
            List<ExperianceInfo> experianceInfoList = new List<ExperianceInfo>();
            var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
            try
            {
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("pID", OracleDbType.Varchar2, applicationId, ParameterDirection.Input),
                        new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                    };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_EXPERIANCE_INFO_LIST_BY_ID", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        ExperianceInfo experianceInfo = new ExperianceInfo();
                        experianceInfo.GREGID = Convert.ToInt32(dr["GREGID"]);
                        experianceInfo.ApplicantId = Convert.ToInt32(dr["ID"]);
                        experianceInfo.Oraganization = dr["ORGANIZATION"].ToString();
                        experianceInfo.Department = dr["DEPARTMENT"].ToString();
                        experianceInfo.Designation = dr["DESIGNATION"].ToString();
                        experianceInfo.FormDate = FormatDateToddMMyyyy(dr["FROMDATE"].ToString());
                        experianceInfo.ToDate = FormatDateToddMMyyyy(dr["TODATE"].ToString());
                        experianceInfo.Responsibility = dr["RESPONSIBILITY"].ToString();
                        experianceInfo.KeySkill = dr["KYESKILL"].ToString();
                        experianceInfo.CreatedBy = dr["CREATEDBY"].ToString();
                        experianceInfo.CreatedDate = dr["CREATEDATE"] != DBNull.Value ? Convert.ToDateTime(dr["CREATEDATE"]) : (DateTime?)null;
                        experianceInfo.UpdatedBy = dr["UPDATEDBY"].ToString();
                        experianceInfo.UpdateDate = dr["UPDATEDATE"] != DBNull.Value ? Convert.ToDateTime(dr["UPDATEDATE"]) : (DateTime?)null;
                        experianceInfo.Location = dr["LOCATION"].ToString();
                        experianceInfo.Business_Area = dr["BUSINESS_AREA"].ToString();
                        experianceInfo.IsContinuing = Convert.ToInt32(dr["ISCONTINUE"]);
                        experianceInfo.MarkOld();
                        experianceInfoList.Add(experianceInfo);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            _dataAccessManager.Terminate(dbCommand);
            return experianceInfoList;
        }


        public List<Category> GetCategoryList()
        {
            List<Category> CategoryList = new List<Category>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_CATEGORY_LIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        Category category = new Category();

                        category.JOBCATEGORYID = Convert.ToInt32(dr["JOBCATEGORYID"]);
                        category.CATEGORY_NAME = dr["CATEGORY_NAME"].ToString();
                        category.CATEGORY_COUNT = Convert.ToInt32(dr["CATEGORY_COUNT"]);
                        CategoryList.Add(category);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return CategoryList;

        }

        //DML
        public List<EducationInfo> SaveAllEducationInfo(List<EducationInfo> educationInfoList)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted);
            try
            {
                foreach (var educationInfo in educationInfoList)
                {
                    if (educationInfo.isAdd == true)
                    {
                        dbCommand.Parameters.Clear();
                        var parameters = new List<OracleParameter>
                        {
                            new OracleParameter("pGREGID", OracleDbType.Varchar2, educationInfo.GregId, ParameterDirection.Input),
                            new OracleParameter("pEXAMID", OracleDbType.Varchar2, educationInfo.ExamId, ParameterDirection.Input),
                            new OracleParameter("pINSTITUTEID", OracleDbType.Varchar2, educationInfo.InstituteId, ParameterDirection.Input),
                            new OracleParameter("pBOARD", OracleDbType.Varchar2, educationInfo.Board, ParameterDirection.Input),
                            new OracleParameter("pSUBJECTID", OracleDbType.Varchar2, educationInfo.Subject, ParameterDirection.Input),
                            new OracleParameter("pSUBJECT", OracleDbType.Varchar2, educationInfo.SubjectName, ParameterDirection.Input),
                            new OracleParameter("pROLENO", OracleDbType.Varchar2, educationInfo.RoleNo, ParameterDirection.Input),
                            new OracleParameter("pPASSINGYEAR", OracleDbType.Varchar2, educationInfo.PassingYear, ParameterDirection.Input),
                            new OracleParameter("pGPA", OracleDbType.Varchar2, educationInfo.Gpa, ParameterDirection.Input),
                            new OracleParameter("pOUTOF", OracleDbType.Varchar2,educationInfo.OutOf, ParameterDirection.Input),
                            new OracleParameter("pRESULTID", OracleDbType.Varchar2, educationInfo.ResultID, ParameterDirection.Input),
                            new OracleParameter("pRESULT", OracleDbType.Varchar2, educationInfo.Result, ParameterDirection.Input),
                            new OracleParameter("pCREATEDBY", OracleDbType.Varchar2, educationInfo.CreatedBy, ParameterDirection.Input),
                            new OracleParameter("pUPDATEDBY", OracleDbType.Varchar2, educationInfo.UpdatedBy, ParameterDirection.Input),
                            new OracleParameter("pTYPE", OracleDbType.Varchar2, educationInfo.Type, ParameterDirection.Input)
                        };
                        _dataAccessManager.ExecuteNonQuery(dbCommand, "RECTR.CREATE_PR_EDUCATION", CommandType.StoredProcedure, parameters);
                        educationInfo.MarkOld();
                    }
                    else if (educationInfo.isOld == true)
                    {
                        dbCommand.Parameters.Clear();
                        var parameters = new List<OracleParameter>
                        {
                            new OracleParameter("pGREGID", OracleDbType.Varchar2, educationInfo.GregId, ParameterDirection.Input),
                            new OracleParameter("pTYPE", OracleDbType.Varchar2, educationInfo.Type, ParameterDirection.Input),
                            new OracleParameter("pINSTITUTEID", OracleDbType.Varchar2, educationInfo.InstituteId, ParameterDirection.Input),
                            new OracleParameter("pEXAMID", OracleDbType.Varchar2, educationInfo.ExamId, ParameterDirection.Input),
                            new OracleParameter("pBOARD", OracleDbType.Varchar2, educationInfo.Board, ParameterDirection.Input),
                            new OracleParameter("pSUBJECTID", OracleDbType.Varchar2, educationInfo.Subject, ParameterDirection.Input),
                            new OracleParameter("pSUBJECT", OracleDbType.Varchar2, educationInfo.SubjectName, ParameterDirection.Input),
                            new OracleParameter("pROLENO", OracleDbType.Varchar2, educationInfo.RoleNo, ParameterDirection.Input),
                            new OracleParameter("pPASSINGYEAR", OracleDbType.Varchar2, educationInfo.PassingYear, ParameterDirection.Input),
                            new OracleParameter("pGPA", OracleDbType.Varchar2, educationInfo.Gpa, ParameterDirection.Input),
                            new OracleParameter("pOUTOF", OracleDbType.Varchar2,educationInfo.OutOf, ParameterDirection.Input),
                            new OracleParameter("pRESULTID", OracleDbType.Varchar2, educationInfo.ResultID, ParameterDirection.Input),
                            new OracleParameter("pRESULT", OracleDbType.Varchar2, educationInfo.Result, ParameterDirection.Input),
                            new OracleParameter("pUPDATEDBY", OracleDbType.Varchar2, educationInfo.UpdatedBy, ParameterDirection.Input),
                        };
                        _dataAccessManager.ExecuteNonQuery(dbCommand, "RECTR.UPDATE_PR_EDUCATION", CommandType.StoredProcedure, parameters);
                    }
                }
                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                dbCommand.Transaction.Rollback();
            }
            _dataAccessManager.Terminate(dbCommand);
            return educationInfoList;
        }
        public ApplyStatus SaveJobApplyStatus(ApplyStatus applyStatus)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted);
            try
            {
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pAPPLICANTID", OracleDbType.Varchar2, applyStatus.ApplicantId, ParameterDirection.Input),
                    new OracleParameter("pREID", OracleDbType.Varchar2, applyStatus.REId, ParameterDirection.Input),
                    //new OracleParameter("pAPPLYDATE", OracleDbType.Varchar2, applyStatus.ApplyDate, ParameterDirection.Input),
                    //new OracleParameter("pREQSTATUS", OracleDbType.Varchar2, applyStatus.ReqStatus, ParameterDirection.Input),
                    new OracleParameter("pEXSALARY", OracleDbType.Varchar2, applyStatus.ExpectedSalary, ParameterDirection.Input),
                    new OracleParameter("pAPSALARY", OracleDbType.Varchar2, applyStatus.ApSalary, ParameterDirection.Input),
                    new OracleParameter("pJOINDATE", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("pID", OracleDbType.Int32, DBNull.Value, ParameterDirection.Output)
                };
                _dataAccessManager.ExecuteNonQuery(dbCommand, "RECTR.SAVE_APPLY_STATUS", CommandType.StoredProcedure, parameters);
                applyStatus.Id = ((OracleDecimal)parameters.First(p => p.ParameterName == "pID").Value).ToInt32();
                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                applyStatus.ErrorMsg = ex.Message;
                dbCommand.Transaction.Rollback();
            }
            _dataAccessManager.Terminate(dbCommand);
            return applyStatus;
        }
        public List<ExperianceInfo> SaveExperianceInfoList(List<ExperianceInfo> experianceInfoList)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted);
            try
            {
                foreach (var experianceInfo in experianceInfoList)
                {
                    if (experianceInfo.isAdd == true)
                    {
                        dbCommand.Parameters.Clear();
                        var parameters = new List<OracleParameter>
                        {
                            new OracleParameter("pAPPLICANTID", OracleDbType.Varchar2, experianceInfo.ApplicantId, ParameterDirection.Input),
                            new OracleParameter("pORGANIZATION", OracleDbType.Varchar2, experianceInfo.Oraganization, ParameterDirection.Input),
                            new OracleParameter("pDESIGNATION", OracleDbType.Varchar2, experianceInfo.Designation, ParameterDirection.Input),
                            new OracleParameter("pDEPARTMENT", OracleDbType.Varchar2, experianceInfo.Department, ParameterDirection.Input),
                            new OracleParameter("pBUSINESS_AREA", OracleDbType.Varchar2, experianceInfo.Business_Area, ParameterDirection.Input),
                            new OracleParameter("pFROMDATE", OracleDbType.Varchar2, FormatDateForOracle(experianceInfo.FormDate), ParameterDirection.Input),
                            new OracleParameter("pTODATE", OracleDbType.Varchar2, FormatDateForOracle(experianceInfo.ToDate), ParameterDirection.Input),
                            new OracleParameter("pCREATEDBY", OracleDbType.Varchar2, experianceInfo.CreatedBy, ParameterDirection.Input),
                            new OracleParameter("pCREATEDATE", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("pUPDATEDBY", OracleDbType.Varchar2, experianceInfo.UpdatedBy, ParameterDirection.Input),
                            new OracleParameter("pUPDATEDATE", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("pRESPONSIBILITY", OracleDbType.Varchar2, experianceInfo.Responsibility, ParameterDirection.Input),
                            new OracleParameter("pKYESKILL", OracleDbType.Varchar2, experianceInfo.KeySkill, ParameterDirection.Input),
                            new OracleParameter("pLOCATION", OracleDbType.Varchar2, experianceInfo.Location, ParameterDirection.Input),
                            new OracleParameter("pISCONTINUE", OracleDbType.Varchar2, experianceInfo.IsContinuing, ParameterDirection.Input),
                            new OracleParameter("pID", OracleDbType.Int32, DBNull.Value, ParameterDirection.Output)
                        };
                        _dataAccessManager.ExecuteNonQuery(dbCommand, "RECTR.SAVE_EXPERIANCE_INFO", CommandType.StoredProcedure, parameters);
                        experianceInfo.GREGID = ((OracleDecimal)parameters.First(p => p.ParameterName == "pID").Value).ToInt32();
                        experianceInfo.MarkOld();
                    }
                    else if (experianceInfo.isOld == true)
                    {
                        dbCommand.Parameters.Clear();
                        var parameters = new List<OracleParameter>
                        {
                            new OracleParameter("pGREGID", OracleDbType.Varchar2, experianceInfo.GREGID, ParameterDirection.Input),
                            new OracleParameter("pORGANIZATION", OracleDbType.Varchar2, experianceInfo.Oraganization, ParameterDirection.Input),
                            new OracleParameter("pDESIGNATION", OracleDbType.Varchar2, experianceInfo.Designation, ParameterDirection.Input),
                            new OracleParameter("pDEPARTMENT", OracleDbType.Varchar2, experianceInfo.Department, ParameterDirection.Input),
                            new OracleParameter("pBUSINESS_AREA", OracleDbType.Varchar2, experianceInfo.Business_Area, ParameterDirection.Input),
                            new OracleParameter("pFROMDATE", OracleDbType.Varchar2, FormatDateForOracle(experianceInfo.FormDate), ParameterDirection.Input),
                            new OracleParameter("pTODATE", OracleDbType.Varchar2, FormatDateForOracle(experianceInfo.ToDate), ParameterDirection.Input),
                            //new OracleParameter("pCREATEDBY", OracleDbType.Varchar2, experianceInfo.CreatedBy, ParameterDirection.Input),
                            //new OracleParameter("pCREATEDATE", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("pUPDATEDBY", OracleDbType.Varchar2, experianceInfo.UpdatedBy, ParameterDirection.Input),
                            new OracleParameter("pUPDATEDATE", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                            new OracleParameter("pRESPONSIBILITY", OracleDbType.Varchar2, experianceInfo.Responsibility, ParameterDirection.Input),
                            new OracleParameter("pKYESKILL", OracleDbType.Varchar2, experianceInfo.KeySkill, ParameterDirection.Input),
                            new OracleParameter("pLOCATION", OracleDbType.Varchar2, experianceInfo.Location, ParameterDirection.Input),
                            new OracleParameter("pISCONTINUE", OracleDbType.Varchar2, experianceInfo.IsContinuing, ParameterDirection.Input),
                            //new OracleParameter("pID", OracleDbType.Int32, DBNull.Value, ParameterDirection.Output)
                        };
                        _dataAccessManager.ExecuteNonQuery(dbCommand, "RECTR.UPDATE_EXPERIANCE_INFO", CommandType.StoredProcedure, parameters);
                        //experianceInfo.GREGID = ((OracleDecimal)parameters.First(p => p.ParameterName == "pID").Value).ToInt32();
                    }
                }
                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                dbCommand.Transaction.Rollback();
            }
            _dataAccessManager.Terminate(dbCommand);
            return experianceInfoList;
        }
        public Application UpdateApplicationForm(Application application)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted);
            try
            {
                var date = FormatDateForOracle(application.Dob);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pID", OracleDbType.Varchar2, application.Id, ParameterDirection.Input),
                    new OracleParameter("pPR_ID", OracleDbType.Varchar2, application.PrId, ParameterDirection.Input),
                    new OracleParameter("pNAME", OracleDbType.Varchar2, application.Name, ParameterDirection.Input),
                    new OracleParameter("pDOB", OracleDbType.Varchar2, FormatDateForOracle(application.Dob), ParameterDirection.Input),
                    new OracleParameter("pNID", OracleDbType.Varchar2, application.Nid, ParameterDirection.Input),
                    new OracleParameter("pB_CIRTIFICATE", OracleDbType.Varchar2, application.BirthCertificate, ParameterDirection.Input),
                    //new OracleParameter("pMOBILENO", OracleDbType.Varchar2, application.MobileNo, ParameterDirection.Input),
                    new OracleParameter("pEMAIL", OracleDbType.Varchar2, application.Email, ParameterDirection.Input),
                    new OracleParameter("pFATHER_NAME", OracleDbType.Varchar2, application.FatherName, ParameterDirection.Input),
                    new OracleParameter("pMOTHER_NAME", OracleDbType.Varchar2, application.MotherName, ParameterDirection.Input),
                    new OracleParameter("pPRESENT_ADDRESS", OracleDbType.Varchar2, application.PresentAddress, ParameterDirection.Input),
                    new OracleParameter("pPERMANET_ADDRESS", OracleDbType.Varchar2, application.PermanentAddress, ParameterDirection.Input),
                    new OracleParameter("pLEDUID", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("pRESULT", OracleDbType.Varchar2, application.Result, ParameterDirection.Input),
                    new OracleParameter("pGENDERID", OracleDbType.Varchar2, application.GenderId, ParameterDirection.Input),
                    new OracleParameter("pRELIGIONID", OracleDbType.Varchar2, application.ReligionId, ParameterDirection.Input),
                    new OracleParameter("pBLOODGROUP", OracleDbType.Varchar2, application.BloodGroup, ParameterDirection.Input),
                    new OracleParameter("pHIGHT", OracleDbType.Varchar2, application.Height, ParameterDirection.Input),
                    new OracleParameter("pWEIGHT", OracleDbType.Varchar2, application.Weight, ParameterDirection.Input),
                    new OracleParameter("pUPDATEDBY", OracleDbType.Varchar2, application.UpdatedBy, ParameterDirection.Input),
                    new OracleParameter("pSTATUS", OracleDbType.Varchar2, application.Status, ParameterDirection.Input),
                    new OracleParameter("pSKILL", OracleDbType.Varchar2, application.Skill, ParameterDirection.Input),
                    new OracleParameter("pP_SALARY", OracleDbType.Varchar2, application.PresentSalary, ParameterDirection.Input),
                    new OracleParameter("pEX_SALARY", OracleDbType.Varchar2, application.ExpectedSalary, ParameterDirection.Input),
                    new OracleParameter("pA_SALARY", OracleDbType.Varchar2, application.AskingSalary, ParameterDirection.Input),
                    new OracleParameter("pNOTICE_PRIOD", OracleDbType.Varchar2, application.NoticePeriod, ParameterDirection.Input),
                    new OracleParameter("pNATIONALITY", OracleDbType.Varchar2, application.Nationality, ParameterDirection.Input),
                    new OracleParameter("pMARITAL_STATUS", OracleDbType.Varchar2, application.MaritalStatus, ParameterDirection.Input),
                    new OracleParameter("pSTAFFID", OracleDbType.Varchar2, application.StaffId, ParameterDirection.Input),
                    new OracleParameter("pJOININGDATE", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("pDESIGNATIONID", OracleDbType.Varchar2, application.DesignationId, ParameterDirection.Input),
                    new OracleParameter("pDEPARTMENTID", OracleDbType.Varchar2, application.DepartmentId, ParameterDirection.Input),
                    new OracleParameter("pREQID", OracleDbType.Varchar2, application.ReqId, ParameterDirection.Input),
                    new OracleParameter("pSIGNATURE", OracleDbType.Varchar2, application.Signature, ParameterDirection.Input),
                    new OracleParameter("pPHOTO", OracleDbType.Varchar2, application.Photo, ParameterDirection.Input),
                    new OracleParameter("pPERDISTRICTID", OracleDbType.Varchar2, application.PerDistrictId, ParameterDirection.Input),
                    new OracleParameter("pPERTHANAID", OracleDbType.Varchar2, application.PerThanaId, ParameterDirection.Input),
                    new OracleParameter("pPRDISTRICTID", OracleDbType.Varchar2, application.PrDistrictId, ParameterDirection.Input),
                    new OracleParameter("pPRTHANAID", OracleDbType.Varchar2, application.PrThanaId, ParameterDirection.Input),
                    new OracleParameter("pEMERGENCYCONTACTNO", OracleDbType.Varchar2, application.EmergencyContactNo, ParameterDirection.Input),
                    new OracleParameter("pSEXAMID", OracleDbType.Varchar2, application.SExamId, ParameterDirection.Input),
                    new OracleParameter("pPREBY", OracleDbType.Varchar2, application.PreBy, ParameterDirection.Input),
                    new OracleParameter("pPRESTATUS", OracleDbType.Varchar2, application.PreStatus, ParameterDirection.Input),
                    new OracleParameter("pCHEBY", OracleDbType.Varchar2, application.CheBy, ParameterDirection.Input),
                    new OracleParameter("pRECBY", OracleDbType.Varchar2, application.RecBy, ParameterDirection.Input),
                    new OracleParameter("pAPPBY", OracleDbType.Varchar2, application.AppBy, ParameterDirection.Input),
                    new OracleParameter("pWORKINGAREA", OracleDbType.Varchar2, application.WorkingArea, ParameterDirection.Input),
                    new OracleParameter("pCV", OracleDbType.Varchar2, application.Cv, ParameterDirection.Input)
                };
                _dataAccessManager.ExecuteNonQuery(dbCommand, "RECTR.UPDATE_RC_APPLICATION_INFO", CommandType.StoredProcedure, parameters);

                //if (application.objApplyStatus != null && application.objApplyStatus.isAdd == true)
                //{
                //    application.objApplyStatus = SaveJobApplyStatus(application.objApplyStatus, dbCommand);
                //}
                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                application.ErrorMsg = ex.Message;
                dbCommand.Transaction.Rollback();
            }
            _dataAccessManager.Terminate(dbCommand);
            return application;
        }
        public Application RegisterApplicant(Application application)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted);
            if (application.RegisterMode == 2)
            {
                application.Password = application.NewPassword;
            }
            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pMODE", OracleDbType.Varchar2, application.RegisterMode, ParameterDirection.Input),
                    new OracleParameter("pNAME", OracleDbType.Varchar2, application.Name, ParameterDirection.Input),
                    new OracleParameter("pEMAIL", OracleDbType.Varchar2, application.Email, ParameterDirection.Input),
                    new OracleParameter("pMOBILENO", OracleDbType.Varchar2, application.MobileNo, ParameterDirection.Input),
                    new OracleParameter("pPASSWORD", OracleDbType.Varchar2, application.Password, ParameterDirection.Input),
                    new OracleParameter("pID", OracleDbType.Int32, DBNull.Value, ParameterDirection.Output)
                };
                _dataAccessManager.ExecuteNonQuery(dbCommand, "RECTR.REGISTER_APPLICANT", CommandType.StoredProcedure, parameters);
                application.Id = ((OracleDecimal)parameters.First(p => p.ParameterName == "pID").Value).ToInt32();

                if (application.Id > 0)
                {
                    dbCommand.Transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                application.ErrorMsg = ex.Message;
                dbCommand.Transaction.Rollback();
            }
            _dataAccessManager.Terminate(dbCommand);
            return application;
        }
        //Helper
        public string FormatDateToddMMyyyy(string? date)
        {
            if (DateTime.TryParse(date, out DateTime parsedDate))
            {
                return parsedDate.ToString("dd/MM/yyyy").ToUpper();
            }
            return string.Empty;
        }
        public static string FormatDateForOracle(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("ddMMMyy").ToUpper() : null;
        }

        public static string FormatDateForOracle(string? date)
        {
            if (DateTime.TryParse(date, out DateTime parsedDate))
            {
                return parsedDate.ToString("ddMMMyy").ToUpper();
            }
            return string.Empty;
        }
        public List<MenuTreeItem> AdminMenuList(string staffId)
        {
            List<MenuTreeItem> menuItemList = new List<MenuTreeItem>();
            var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
            try
            {
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                        new OracleParameter("P_STAFFID", OracleDbType.Varchar2, staffId, ParameterDirection.Input),
                        new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_MENU_TREE_BY_STAFF", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        MenuTreeItem menuItem = new MenuTreeItem();
                        menuItem.Id = Convert.ToInt32(dr["ID"]);
                        menuItem.TextEng = dr["TEXTENG"].ToString();
                        menuItem.TextBan = dr["TEXTBAN"].ToString();
                        menuItem.Url = dr["URL"].ToString();
                        menuItem.ParentId = dr["PARENTID"].ToString();
                        menuItem.OrderColumn = dr["ORDERCOLUMN"].ToString();
                        menuItem.Icon = dr["ICON"].ToString();
                        menuItem.ModuleId = dr["MODULEID"].ToString();
                        menuItem.ModuleName = dr["MODULENAME"].ToString();
                        menuItem.ModuleUrl = dr["MODULE_URL"].ToString();
                        menuItem.ChildCount = dr["CNT"].ToString();
                        menuItem.MarkOld();
                        menuItemList.Add(menuItem);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            _dataAccessManager.Terminate(dbCommand);
            return menuItemList;
        }
        public List<Application> AgeSummery()
        {
            List<Application> objList = new List<Application>();
            var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_CURSOR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "RECTR.GET_AGE_GROUP_SUMMARY", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        Application obj = new Application();
                        obj.AgeGroup = dr["AGE_GROUP"].ToString();
                        obj.TotalCount = Convert.ToInt32(dr["TOTAL_COUNT"].ToString());
                        objList.Add(obj);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return objList;
        }

    }
}
