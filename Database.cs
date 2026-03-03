using System;
using System.Data.SqlClient;

#pragma warning disable
namespace SedapMakanIOOP
{
    public static class Database
    {
        private static string connectionString = @"Server=BRYAN\MSSQLSERVER01;Database=SedapMakanDBAdmin2;Trusted_Connection=True;Connect Timeout=30;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}