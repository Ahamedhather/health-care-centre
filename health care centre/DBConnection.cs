using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace health_care_centre
{
    internal class DBConnection
    {
        private MySqlConnection connection;
        private string connectionString;

        // Constructor to initialize the connection string
        public DBConnection()
        {
            // Replace with your actual MySQL details
            connectionString = "SERVER=localhost;DATABASE=db-hms;USERNAME=root;PASSWORD=;";
            connection = new MySqlConnection(connectionString);
        }

        // Method to return the MySQL connection object
        public MySqlConnection GetConnection()
        {
            return connection;
        }

        // Method to open the connection
        public void OpenConnection()
        {
            try
            {
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Could not open connection to the database: " + ex.Message);
            }
        }

        // Method to close the connection
        public void CloseConnection()
        {
            try
            {
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Could not close the connection to the database: " + ex.Message);
            }
        }
    }
}
