using System;
using System.Collections.Generic;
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
    public class SR_ManagementRepo : ISR_ManagementRepo
    {
        private readonly DataAccessManager _dataAccessManager;
        public SR_ManagementRepo(DataAccessManager dataAccessManager)
        {
            _dataAccessManager = dataAccessManager;
        }
        public async Task<SR_RECTempEmployee> SaveSRTempEmployee(SR_RECTempEmployee employee)
        {
            var dbCommand = _dataAccessManager.GetDBCommand(true, IsolationLevel.ReadCommitted, "HRIS");

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("p_flag", OracleDbType.Int32, employee.isAdd == true ? 1 : 2, ParameterDirection.Input),
                    new OracleParameter("p_id", OracleDbType.Int32, employee.ID == "0" ? DBNull.Value : employee.ID, ParameterDirection.InputOutput),
                    new OracleParameter("p_staffid", OracleDbType.NVarchar2, employee.STAFFID , ParameterDirection.Input),
                    new OracleParameter("p_employeename", OracleDbType.NVarchar2, employee.EMPLOYEENAME , ParameterDirection.Input),
                    new OracleParameter("p_father_name", OracleDbType.NVarchar2, employee.FatherName , ParameterDirection.Input),
                    new OracleParameter("p_mother_name", OracleDbType.NVarchar2, employee.MotherName , ParameterDirection.Input),
                    new OracleParameter("p_religionid", OracleDbType.Int32, employee.RELIGIONID , ParameterDirection.Input),
                    new OracleParameter("p_genderid", OracleDbType.Int32, employee.GENDERID , ParameterDirection.Input),
                    new OracleParameter("p_maritalstatus", OracleDbType.NVarchar2, employee.MARITALSTATUS , ParameterDirection.Input),
                    new OracleParameter("p_bloodgroup", OracleDbType.NVarchar2, employee.BLOODGROUP , ParameterDirection.Input),
                    new OracleParameter("p_nationalityid", OracleDbType.NVarchar2, employee.NATIONALITYID, ParameterDirection.Input),
                    //new OracleParameter("p_dob", OracleDbType.Date, ToOracleDateFormat(employee.DOB).ToString() , ParameterDirection.Input),
                    new OracleParameter("p_dob", OracleDbType.Date, employee.DOB ?? (object)DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("p_nid", OracleDbType.NVarchar2, employee.NID , ParameterDirection.Input),
                    new OracleParameter("p_mobile", OracleDbType.NVarchar2, employee.MOBILE , ParameterDirection.Input),
                    new OracleParameter("p_email", OracleDbType.NVarchar2, employee.Email , ParameterDirection.Input),
                    new OracleParameter("p_bmobile", OracleDbType.NVarchar2, employee.BMOBILE , ParameterDirection.Input),
                    new OracleParameter("p_per_districtid", OracleDbType.Int32, employee.PER_DISTRICTID , ParameterDirection.Input),
                    new OracleParameter("p_per_thanaid", OracleDbType.Int32, employee.PER_THANAID , ParameterDirection.Input),
                    new OracleParameter("p_per_manentpostcode", OracleDbType.NVarchar2, employee.PER_MANENTPOSTCODE , ParameterDirection.Input),
                    new OracleParameter("p_per_address", OracleDbType.NVarchar2, employee.PER_ADDRESS , ParameterDirection.Input),
                    new OracleParameter("p_pre_districtid", OracleDbType.Int32, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_pre_thanaid", OracleDbType.Int32, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_pre_postcode", OracleDbType.NVarchar2, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_pre_address", OracleDbType.NVarchar2, employee.PRE_ADDRESS , ParameterDirection.Input),
                    new OracleParameter("p_examid", OracleDbType.Int32, employee.EXAMID , ParameterDirection.Input),
                    new OracleParameter("p_board", OracleDbType.NVarchar2, employee.BOARD , ParameterDirection.Input),
                    new OracleParameter("p_subject", OracleDbType.NVarchar2, employee.SUBJECT , ParameterDirection.Input),
                    new OracleParameter("p_rollno", OracleDbType.NVarchar2, employee.ROLLNO , ParameterDirection.Input),
                    new OracleParameter("p_passyear", OracleDbType.Int32, employee.PASSYEAR , ParameterDirection.Input),
                    new OracleParameter("p_gpa", OracleDbType.NVarchar2, employee.GPA , ParameterDirection.Input),
                    new OracleParameter("p_grade", OracleDbType.NVarchar2, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_equivalent", OracleDbType.NVarchar2, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_nname", OracleDbType.NVarchar2, employee.NNAME , ParameterDirection.Input),
                    new OracleParameter("p_nfathername", OracleDbType.NVarchar2, employee.NFATHERNAME , ParameterDirection.Input),
                    new OracleParameter("p_nrelationid", OracleDbType.Int32, employee.NRELATIONID , ParameterDirection.Input),
                    new OracleParameter("p_nphoneno", OracleDbType.NVarchar2, employee.NPHONENO , ParameterDirection.Input),
                    new OracleParameter("p_locationid", OracleDbType.Int32, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_zoneid", OracleDbType.Int32, employee.ZONEID , ParameterDirection.Input),
                    new OracleParameter("p_buid", OracleDbType.Int32, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_sectionid", OracleDbType.Int32, employee.SECTIONID , ParameterDirection.Input),
                    new OracleParameter("p_subunitid", OracleDbType.Int32, DBNull.Value , ParameterDirection.Input),
                    new OracleParameter("p_photo", OracleDbType.NVarchar2, employee.PHOTO , ParameterDirection.Input),
                    new OracleParameter("p_signature", OracleDbType.NVarchar2, employee.SIGNATURE , ParameterDirection.Input),
                    new OracleParameter("p_livephoto", OracleDbType.NVarchar2, employee.LivePhoto , ParameterDirection.Input),
                    new OracleParameter("P_LiveImage", OracleDbType.Blob, employee.LiveImage , ParameterDirection.Input),
                    new OracleParameter("P_PhotoImg", OracleDbType.Blob, employee.PhotoImage , ParameterDirection.Input),
                    new OracleParameter("P_SignatureImg", OracleDbType.Blob, employee.SignatureImage , ParameterDirection.Input),
                    new OracleParameter("p_param1", OracleDbType.NVarchar2, DBNull.Value , ParameterDirection.Input)
                };

                _dataAccessManager.ExecuteNonQuery(dbCommand, "HRIS.SR_TEMPEMPLOYEE_MANAGE", CommandType.StoredProcedure, parameters);

                // Retrieve the output ID
                var outputParam = parameters.First(p => p.ParameterName == "p_id").Value;
                if (outputParam != DBNull.Value)
                {
                    employee.ID = ((OracleDecimal)outputParam).ToString();
                }

                dbCommand.Transaction.Commit();
            }
            catch (Exception ex)
            {
                employee.ErrorMsg = ex.Message;
                dbCommand.Transaction.Rollback();
            }
            finally
            {
                _dataAccessManager.Terminate(dbCommand);
            }

            return employee;
        }
        private string ToOracleDateFormat(DateTime? date)
        {
            if (date == null)
                return string.Empty;

            return date.Value.ToString("ddMMMyy").ToUpper(); // Example: 09OCT25
        }
        public async Task<List<SRZone>> GetZoneList()
        {
            List<SRZone> listOfZone = new List<SRZone>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "HRIS");
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ID", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_FLAG", OracleDbType.Varchar2, "ZONE", ParameterDirection.Input),
                    new OracleParameter("P_CURSOR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "HRIS.USP_GET_DROUPDOWNLIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        SRZone zone = new SRZone();
                        
                        zone.ZoneId = dr["ZONEID"].ToString();
                        zone.ZoneName = dr["ZONENAME"].ToString();
                        zone.ZoneCode = dr["CODE"].ToString();

                        listOfZone.Add(zone);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch(Exception ex)
            {

            }
            return listOfZone;
        }
        public async Task<List<SR_Section>> GetSectionList()
        {
            List<SR_Section> listOfSection = new List<SR_Section>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "HRIS");
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ID", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_FLAG", OracleDbType.Varchar2, "SECTION", ParameterDirection.Input),
                    new OracleParameter("P_CURSOR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "HRIS.USP_GET_DROUPDOWNLIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        SR_Section section = new SR_Section();

                        section.SectionID = dr["SECTIONID"].ToString();
                        section.SectionName = dr["SECNAME"].ToString();
                        //section.SectionCode = dr["SECCODE"].ToString();

                        listOfSection.Add(section);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch(Exception ex)
            {

            }
            return listOfSection;
        }
        public async Task<List<District>> GetDistrictList()
        {
            List<District> listOfDistrict = new List<District>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "HRIS");
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ID", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_FLAG", OracleDbType.Varchar2, "DISTRICT", ParameterDirection.Input),
                    new OracleParameter("P_CURSOR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "HRIS.USP_GET_DROUPDOWNLIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        District district = new District();

                        district.Id = Convert.ToInt32(dr["DISTRICTID"].ToString());
                        district.Name = dr["DISTRICTNAME"].ToString();

                        listOfDistrict.Add(district);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch(Exception ex)
            {

            }
            return listOfDistrict;
        }
        public async Task<List<Thana>> GetThanaList(int? districtId)
        {
            List<Thana> listOfThana = new List<Thana>();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "HRIS");
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ID", OracleDbType.Varchar2, districtId, ParameterDirection.Input),
                    new OracleParameter("P_FLAG", OracleDbType.Varchar2, "THANA", ParameterDirection.Input),
                    new OracleParameter("P_CURSOR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };
                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "HRIS.USP_GET_DROUPDOWNLIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        Thana thana = new Thana();

                        thana.Id = Convert.ToInt32(dr["THANAID"].ToString());
                        thana.Name = dr["THANANAME"].ToString();

                        listOfThana.Add(thana);
                    }
                }
                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {

            }
            return listOfThana;
        }
        public async Task<SR_RECTempEmployee> GetTempEmployeeByMobile(string mobile)
        {
            SR_RECTempEmployee emp = new SR_RECTempEmployee();
            try
            {
                var dbCommand = _dataAccessManager.GetDBCommand(false, IsolationLevel.ReadCommitted, "HRIS");

                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_ID", OracleDbType.Varchar2, mobile, ParameterDirection.Input),
                    new OracleParameter("P_FLAG", OracleDbType.Varchar2, "EMP", ParameterDirection.Input),
                    new OracleParameter("P_CURSOR", OracleDbType.RefCursor, DBNull.Value, ParameterDirection.Output)
                };

                using (DbDataReader dr = _dataAccessManager.ExecuteReader(dbCommand, "HRIS.USP_GET_DROUPDOWNLIST", CommandType.StoredProcedure, parameters))
                {
                    while (dr.Read())
                    {
                        emp.ID = dr["ID"]?.ToString();
                        emp.STAFFID = dr["STAFFID"]?.ToString();
                        emp.EMPLOYEENAME = dr["EMPLOYEENAME"]?.ToString();                       
                        emp.RELIGIONID = dr["RELIGIONID"]?.ToString();
                        emp.GENDERID = dr["GENDERID"]?.ToString();
                        emp.MARITALSTATUS = dr["MARITALSTATUS"]?.ToString();
                        emp.BLOODGROUP = dr["BLOODGROUP"]?.ToString();
                        emp.NATIONALITYID = dr["NATIONALITYID"]?.ToString();
                        emp.DOB = dr["DOB"] == DBNull.Value ? null : Convert.ToDateTime(dr["DOB"]);
                        emp.NID = dr["NID"]?.ToString();
                        emp.MOBILE = dr["MOBILE"]?.ToString();                        
                        emp.BMOBILE = dr["BMOBILE"]?.ToString();
                        emp.PER_DISTRICTID = dr["PER_DISTRICTID"] == DBNull.Value ? null : Convert.ToInt32(dr["PER_DISTRICTID"]);
                        emp.PER_THANAID = dr["PER_THANAID"] == DBNull.Value ? null : Convert.ToInt32(dr["PER_THANAID"]);
                        emp.PER_MANENTPOSTCODE = dr["PER_MANENTPOSTCODE"]?.ToString();
                        emp.PER_ADDRESS = dr["PER_ADDRESS"]?.ToString();
                        //emp.PRE_DISTRICTID = dr["PRE_DISTRICTID"]?.ToString();
                        //emp.PRE_THANAID = dr["PRE_THANAID"]?.ToString();
                        //emp.PRE_POSTCODE = dr["PRE_POSTCODE"]?.ToString();
                        emp.PRE_ADDRESS = dr["PRE_ADDRESS"]?.ToString();
                        emp.EXAMID = dr["EXAMID"]?.ToString();
                        emp.BOARD = dr["BOARD"]?.ToString();
                        emp.SUBJECT = dr["SUBJECT"]?.ToString();
                        emp.ROLLNO = dr["ROLLNO"]?.ToString();
                        emp.PASSYEAR = dr["PASSYEAR"]?.ToString();
                        emp.GPA = dr["GPA"]?.ToString();
                        //emp.GRADE = dr["GRADE"]?.ToString();
                        //emp.EQUIVALENT = dr["EQUIVALENT"]?.ToString();
                        emp.NNAME = dr["NNAME"]?.ToString();
                        emp.NFATHERNAME = dr["NFATHERNAME"]?.ToString();
                        emp.NRELATIONID = dr["NRELATIONID"]?.ToString();
                        emp.NPHONENO = dr["NPHONENO"]?.ToString();
                        emp.LOCATIONID = dr["LOCATIONID"]?.ToString();
                        emp.ZONEID = dr["ZONEID"]?.ToString();
                        emp.BUID = dr["BUID"]?.ToString();
                        emp.SECTIONID = dr["SECTIONID"]?.ToString();
                        emp.SUBUNITID = dr["SUBUNITID"]?.ToString();
                        emp.PHOTO = dr["PHOTO"]?.ToString();
                        emp.SIGNATURE = dr["SIGNATURE"]?.ToString();
                        emp.LivePhoto = dr["LIVEPHOTO"]?.ToString();
                        emp.Email = dr["EMAIL"]?.ToString();
                        emp.MotherName = dr["MOTHERNAME"]?.ToString();
                        emp.FatherName = dr["FATHERNAME"]?.ToString();
                        emp.LiveImage = (byte[])dr["LIVEIMAGE"];
                        emp.PhotoImage = (byte[])dr["PHOTOIMG"];
                        emp.SignatureImage = (byte[])dr["SIGNATUREIMG"];

                        emp.MarkOld();
                    }
                }

                _dataAccessManager.Terminate(dbCommand);
            }
            catch (Exception ex)
            {
                // handle or log exception
            }
            return emp;
        }
    }
}
