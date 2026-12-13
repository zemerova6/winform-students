using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace variant_8
{
    internal class Database
    {
        SqlConnection sqlConnection = new SqlConnection(@"server=(localdb)\MSSQLLocalDB; database=variant8_bd; trusted_connection=true; trustservercertificate=true;");

        public void openConnection()
        {
            if (sqlConnection.State == ConnectionState.Closed)
            {
                sqlConnection.Open();
            }
        }

        public void closeConnection()
        {
            if (sqlConnection.State == ConnectionState.Open)
            {
                sqlConnection.Close();
            }
        }

        public SqlConnection GetConnection()
        {
            return sqlConnection;
        }

        public void InitializeDatabase()
        {
            CreateDatabaseAndTables("variant8_bd");
        }

        public void CreateDatabaseAndTables(string dbName)
        {
            string masterConnStr = @"server=(localdb)\MSSQLLocalDB; database=master; trusted_connection=true; trustservercertificate=true;";
            using (SqlConnection conn = new SqlConnection(masterConnStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand($"IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{dbName}') CREATE DATABASE [{dbName}];", conn);
                cmd.ExecuteNonQuery();
            }

            sqlConnection = new SqlConnection($@"server=(localdb)\MSSQLLocalDB; database={dbName}; trusted_connection=true; trustservercertificate=true;");

            openConnection();
            string[] tables = { "Group_101", "Group_102", "Group_103" };

            string seqQuery = @"
            IF NOT EXISTS (SELECT * FROM sys.sequences WHERE name = 'GlobalStudentID')
            CREATE SEQUENCE GlobalStudentID START WITH 1 INCREMENT BY 1;";
            new SqlCommand(seqQuery, GetConnection()).ExecuteNonQuery();

            foreach (string table in tables)
            {
                string query = $@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='{table}' and xtype='U')
                CREATE TABLE {table} (
                id INT PRIMARY KEY DEFAULT (NEXT VALUE FOR GlobalStudentID), -- Вот тут магия!
                fio NVARCHAR(100) NOT NULL,
                groupNumber INT NOT NULL,
                numberZapisi INT NOT NULL,
                IsDeleted BIT NOT NULL DEFAULT 0
                )";
                SqlCommand cmd = new SqlCommand(query, GetConnection());
                cmd.ExecuteNonQuery();
            }
            closeConnection();
        }

        public List<string> GetDatabasesList()
        {
            List<string> databases = new List<string>();

            string masterConnStr = @"server=(localdb)\MSSQLLocalDB; database=master; trusted_connection=true; trustservercertificate=true;";

            try
            {
                using (SqlConnection conn = new SqlConnection(masterConnStr))
                {
                    conn.Open();
                    string query = "SELECT name FROM sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb')";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            databases.Add(reader["name"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                new FormWindow("Ошибка загрузки списка БД: " + ex.Message).ShowDialog();
            }

            return databases;
        }
    }
}
