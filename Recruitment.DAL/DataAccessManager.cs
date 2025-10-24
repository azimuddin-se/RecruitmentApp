using System.Data.Common;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace Recruitment.DAL
{
    public class DataAccessManager
    {

        //string x = "DATA SOURCE=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=172.17.8.78)(PORT=1521))(CONNECT_DATA=" +
        //    "(SERVICE_NAME=PRAN)));PASSWORD=mis#2025#hris;USER ID=HRIS;pooling=False;";
        string y = "User Id=HRIS;Password=mis#2025#hris;Data Source=172.17.8.78:1521/PRAN";
        private IConfiguration Configuration;

        public DataAccessManager(IConfiguration _configuration)
        {
            Configuration = _configuration;
        }

        public DbConnection GetConnection()
        {
            return new OracleConnection(Configuration.GetConnectionString("OracleDb"));
        }
        public DbConnection GetConnection(string constr)
        {
            if (constr == "ConnStr")
            {
                return new OracleConnection("User Id=HRIS;Password=HRISW19PRG;Data Source=172.17.2.134:1521/PRAN");
            }
            else if (constr == "HRIS")
            {
                return new OracleConnection("User Id=HRIS;Password=mis#2025#hris;Data Source=172.17.8.78:1521/PRAN");
            }
            else
            {
                return new OracleConnection(Configuration.GetConnectionString("OracleDb"));
            }
        }

        public DbCommand GetDBCommand(bool beginTransaction, IsolationLevel isolationLevel)
        {
            var connection = GetConnection();
            connection.Open();

            var command = connection.CreateCommand();
            if (beginTransaction)
            {
                var transaction = connection.BeginTransaction(isolationLevel);
                command.Transaction = transaction;
            }
            return command;
        }
        public DbCommand GetDBCommand(bool beginTransaction, IsolationLevel isolationLevel, string constr)
        {
            var connection = GetConnection(constr);
            connection.Open();

            var command = connection.CreateCommand();
            if (beginTransaction)
            {
                var transaction = connection.BeginTransaction(isolationLevel);
                command.Transaction = transaction;
            }
            return command;
        }

        public void ExecuteNonQuery(DbCommand command, string procedureName, CommandType commandType, List<OracleParameter> parameters)
        {
            command.CommandText = procedureName;
            command.CommandType = commandType;

            foreach (var param in parameters)
            {
                command.Parameters.Add(param);
            }

            command.ExecuteNonQuery();
        }
        public DbDataReader ExecuteReader(DbCommand command, string procedureName, CommandType commandType, List<OracleParameter> parameters)
        {
            command.CommandText = procedureName;
            command.CommandType = commandType;

            foreach (var param in parameters)
            {
                command.Parameters.Add(param);
            }

            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        public void Terminate(DbCommand command)
        {
            try
            {
                command?.Connection?.Close();
                command?.Dispose();
            }
            catch (Exception ex)
            {
                // Optionally log exception
            }
        }
    }
}
