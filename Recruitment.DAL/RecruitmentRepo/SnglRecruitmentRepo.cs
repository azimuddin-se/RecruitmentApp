using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using Recruitment.BLL.Entity;
using Recruitment.DAL.IRecruitmentRepo;
using Oracle.ManagedDataAccess.Types;
using System.Windows.Input;

namespace Recruitment.DAL.RecruitmentRepo
{
    public class SnglRecruitmentRepo : ISnglRecruitmentRepo
    {
        private readonly DataAccessManager _dataAccessManager;
        public SnglRecruitmentRepo(DataAccessManager dataAccessManager)
        {
            _dataAccessManager = dataAccessManager;
        }
        public List<LocationCV> GetLocationList()
        {
            List<LocationCV> locationCVList = new List<LocationCV>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("PRESULT_SET_CUR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "HRIS.DROPDOWNDATA_FETCH", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        LocationCV locationCV = new LocationCV();

                        locationCV.ID = dr["ID"].ToString();
                        locationCV.CountryId = Convert.ToInt32(dr["COUNTRYID"]);
                        locationCV.LocationCode = dr["LOCATIONCODE"].ToString();
                        locationCV.LocationName = dr["LOCATIONNAME"].ToString();
                        locationCV.Address = dr["ADDRESS"].ToString();

                        locationCVList.Add(locationCV);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return locationCVList;
        }
        public TempEmployee SaveTempEmployee(TempEmployee tempEmployee)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted);
            try
            {
                dbCommand.Parameters.Clear();
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("pINTERVIEWSERIAL", OracleDbType.Int32, tempEmployee.InterviewSerial, ParameterDirection.Input),
                    new OracleParameter("pSTAFFID", OracleDbType.Varchar2, tempEmployee.StaffId, ParameterDirection.Input),
                    new OracleParameter("pLOCATIONID", OracleDbType.Int32, tempEmployee.LocationId, ParameterDirection.Input),
                    new OracleParameter("pCATEGORYID", OracleDbType.Varchar2, tempEmployee.CategoryId, ParameterDirection.Input),
                    new OracleParameter("pDESIGNATIONID", OracleDbType.Int32, tempEmployee.DesignationId, ParameterDirection.Input),
                    new OracleParameter("pFATHERSNAME", OracleDbType.Varchar2, tempEmployee.FathersName, ParameterDirection.Input),
                    new OracleParameter("pMOTHERSSNAME", OracleDbType.Varchar2, tempEmployee.MotherssName, ParameterDirection.Input),
                    new OracleParameter("pEMPLOYEENAME", OracleDbType.Varchar2, tempEmployee.EmployeeName, ParameterDirection.Input),
                    new OracleParameter("pMOBILE", OracleDbType.Varchar2, tempEmployee.Mobile, ParameterDirection.Input),
                    new OracleParameter("pEMAIL", OracleDbType.Varchar2, tempEmployee.Email, ParameterDirection.Input),
                    new OracleParameter("pRELIGIONID", OracleDbType.Varchar2, tempEmployee.ReligionId, ParameterDirection.Input),
                    new OracleParameter("pGENDERID", OracleDbType.Varchar2, tempEmployee.GenderId, ParameterDirection.Input),
                    new OracleParameter("pDOB", OracleDbType.Date, tempEmployee.Dob ?? (object)DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("pBIRTHCERTIFICATE", OracleDbType.Varchar2, tempEmployee.BirthCertificate, ParameterDirection.Input),
                    new OracleParameter("pNID", OracleDbType.Varchar2, tempEmployee.Nid, ParameterDirection.Input),
                    new OracleParameter("pBLOODGROUP", OracleDbType.Varchar2, tempEmployee.BloodGroup, ParameterDirection.Input),
                    new OracleParameter("pMARITALSTATUS", OracleDbType.Varchar2, tempEmployee.MaritalStatus, ParameterDirection.Input),
                    new OracleParameter("pREF1NAME", OracleDbType.Varchar2, tempEmployee.Ref1Name, ParameterDirection.Input),
                    new OracleParameter("pREF1RELATION", OracleDbType.Varchar2, tempEmployee.Ref1Relation, ParameterDirection.Input),
                    new OracleParameter("pREF1MOBILE", OracleDbType.Varchar2, tempEmployee.Ref1Mobile, ParameterDirection.Input),
                    new OracleParameter("pREF1PROFESSION", OracleDbType.Varchar2, tempEmployee.Ref1Profession, ParameterDirection.Input),
                    new OracleParameter("pREF2NAME", OracleDbType.Varchar2, tempEmployee.Ref2Name, ParameterDirection.Input),
                    new OracleParameter("pREF2RELATION", OracleDbType.Varchar2, tempEmployee.Ref2Relation, ParameterDirection.Input),
                    new OracleParameter("pREF2MOBILE", OracleDbType.Varchar2, tempEmployee.Ref2Mobile, ParameterDirection.Input),
                    new OracleParameter("pREF2PROFESSION", OracleDbType.Varchar2, tempEmployee.Ref2Profession, ParameterDirection.Input),
                    new OracleParameter("pPRESENTADDRESS", OracleDbType.Varchar2, tempEmployee.PresentAddress, ParameterDirection.Input),
                    new OracleParameter("pPRESENTCO", OracleDbType.Varchar2, tempEmployee.PresentCo, ParameterDirection.Input),
                    new OracleParameter("pPRESENTTHANAID", OracleDbType.Int32, tempEmployee.PresentThanaId, ParameterDirection.Input),
                    new OracleParameter("pPRESENTDISTRICTID", OracleDbType.Int32, tempEmployee.PresentDistrictId, ParameterDirection.Input),
                    new OracleParameter("pPRESENTPOSTCODE", OracleDbType.Varchar2, tempEmployee.PresentPostCode, ParameterDirection.Input),
                    new OracleParameter("pPRESENTCOUNTRY", OracleDbType.Varchar2, tempEmployee.PresentCountry, ParameterDirection.Input),
                    new OracleParameter("pPERMANENTADDRESS", OracleDbType.Varchar2, tempEmployee.PermanentAddress, ParameterDirection.Input),
                    new OracleParameter("pPERMANENTCO", OracleDbType.Varchar2, tempEmployee.PermanentCo, ParameterDirection.Input),
                    new OracleParameter("pPERMANENTTHANAID", OracleDbType.Int32, tempEmployee.PermanentThanaId, ParameterDirection.Input),
                    new OracleParameter("pPERMANENTDISTRICTID", OracleDbType.Int32, tempEmployee.PermanentDistrictId, ParameterDirection.Input),
                    new OracleParameter("pPERMANENTPOSTCODE", OracleDbType.Varchar2, tempEmployee.PermanentPostCode, ParameterDirection.Input),
                    new OracleParameter("pPERMANENTCOUNTRY", OracleDbType.Varchar2, tempEmployee.PermanentCountry, ParameterDirection.Input),
                    new OracleParameter("pCREATEDBY", OracleDbType.Varchar2, tempEmployee.CreatedBy, ParameterDirection.Input),
                    new OracleParameter("pUPDATEDBY", OracleDbType.Varchar2, tempEmployee.UpdatedBy, ParameterDirection.Input),
                    new OracleParameter("pSTATUS", OracleDbType.Int32, tempEmployee.Status, ParameterDirection.Input),
                    new OracleParameter("pGCID", OracleDbType.Varchar2, tempEmployee.Gcid, ParameterDirection.Input),
                    new OracleParameter("pOTHERS", OracleDbType.Varchar2, tempEmployee.Others, ParameterDirection.Input),
                    new OracleParameter("pEXAMID", OracleDbType.Int32, tempEmployee.ExamId, ParameterDirection.Input),
                    new OracleParameter("pBOARD", OracleDbType.Varchar2, tempEmployee.Board, ParameterDirection.Input),
                    new OracleParameter("pSUBJECT", OracleDbType.Varchar2, tempEmployee.Subject, ParameterDirection.Input),
                    new OracleParameter("pROLLNO", OracleDbType.Varchar2, tempEmployee.RollNo, ParameterDirection.Input),
                    new OracleParameter("pPASSYEAR", OracleDbType.Varchar2, tempEmployee.PassYear, ParameterDirection.Input),
                    new OracleParameter("pGPA", OracleDbType.Varchar2, tempEmployee.Gpa, ParameterDirection.Input),
                    new OracleParameter("pGRADE", OracleDbType.Varchar2, tempEmployee.Grade, ParameterDirection.Input),
                    new OracleParameter("pEQUIVALENT", OracleDbType.Varchar2, tempEmployee.Equivalent, ParameterDirection.Input),
                    new OracleParameter("pPERMANENTDIVID", OracleDbType.Int32, tempEmployee.PermanentDivId, ParameterDirection.Input),
                    new OracleParameter("pPRESENTDIVID", OracleDbType.Int32, tempEmployee.PresentDivId, ParameterDirection.Input),
                    new OracleParameter("pPHOTO", OracleDbType.Varchar2, tempEmployee.Photo, ParameterDirection.Input),
                    new OracleParameter("pSIGNATURE", OracleDbType.Varchar2, tempEmployee.Signature, ParameterDirection.Input),
                    new OracleParameter("pBKASHNO", OracleDbType.Varchar2, tempEmployee.BkashNo, ParameterDirection.Input),
                    new OracleParameter("pNNAME", OracleDbType.Varchar2, tempEmployee.NName, ParameterDirection.Input),
                    new OracleParameter("pNPHONENO", OracleDbType.Varchar2, tempEmployee.NPhoneNo, ParameterDirection.Input),
                    new OracleParameter("pNRELATIONID", OracleDbType.Varchar2, tempEmployee.NRelationId, ParameterDirection.Input),
                    new OracleParameter("pNGENDERID", OracleDbType.Varchar2, tempEmployee.NGenderId, ParameterDirection.Input),
                    new OracleParameter("pNDOB", OracleDbType.Date, tempEmployee.NDob, ParameterDirection.Input),
                    new OracleParameter("pNADDRESS", OracleDbType.Varchar2, tempEmployee.NAddress, ParameterDirection.Input),
                    new OracleParameter("pNFATHERNAME", OracleDbType.Varchar2, tempEmployee.NFatherName, ParameterDirection.Input),
                    new OracleParameter("pACTYPE", OracleDbType.Varchar2, tempEmployee.AcType, ParameterDirection.Input),
                    new OracleParameter("pID", OracleDbType.Int32, DBNull.Value, ParameterDirection.Output)
                };

                _dataAccessManager.ExecuteNonQuery(dbCommand, "HRIS.SAVE_REC_TEMPEMPLOYEE", CommandType.StoredProcedure, parameters);
                tempEmployee.Id = ((OracleDecimal)parameters.First(p => p.ParameterName == "pID").Value).ToInt32();
                if (tempEmployee.Id > 0)
                {
                    dbCommand.Transaction.Commit();
                }
                else
                {
                    dbCommand.Transaction.Rollback();
                }
            }
            catch (Exception ex)
            {
                tempEmployee.ErrorMsg = ex.Message;
                dbCommand.Transaction.Rollback();
            }
            _dataAccessManager.Terminate(dbCommand);
            return tempEmployee;
        }
    }
}
