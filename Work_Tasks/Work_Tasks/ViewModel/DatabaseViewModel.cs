using System.Data;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace Work_Tasks.ViewModel
{
    public class DatabaseViewModel: INotifyPropertyChanged
    {
        private string _configConnectionString_SQLServer = "Server=.;Database=Work_tasks;User Id=sa;Password=123;";
        private string _connectionString { get; set; }
        private SqlConnection _sqlConnection;

        public DatabaseViewModel()
        {
            _connectionString = _configConnectionString_SQLServer;
            _sqlConnection = new SqlConnection(_connectionString);
        }

        //Method to open the database connection
        public SqlConnection OpenConnection()
        {
            try
            {
                _sqlConnection.Open();         
                Debug.WriteLine("SQL Server Connection OK!!!");
            }
            catch(SqlException ex)
            {
                throw new Exception("Error opening SQL connection: " + ex.Message);
            }
            return _sqlConnection;
        }
        //Method to close the database connection
        public void CloseConnection()
        {
            try
            {
                _sqlConnection.CloseAsync();
                Debug.WriteLine("SQL Server Connection Closed!!!");
            }
            catch (SqlException ex)
            {
                throw new Exception("Error closing SQL connection: " + ex.Message);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
