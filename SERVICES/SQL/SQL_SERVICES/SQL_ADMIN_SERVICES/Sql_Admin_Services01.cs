using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_MANAGER.SQL_ADMIN_MANAGER;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LOCATION.LOCATION_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LOCATION.LOCATION_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;

namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_SERVICES.SQL_ADMIN_SERVICES
{
    public class Sql_Admin_Services01
    {
        private static Sql_Admin_Manager01 Sql_Admin_M01 = new Sql_Admin_Manager01();
        private string[] data01 = new string[100];
        private bool status = true;
        private static int index_data = 0;
        private int[] index_string = {
    (int)Sql_Admin_Manager01.connection_strings.connection01,
    (int)Sql_Admin_Manager01.connection_strings.connection02};

        public bool find_admin_username_password(string input, string input01, out string output)
        {
            Sql_Admin_Manager01.conn[index_string[index_data]].Open();
            Sql_Admin_Manager01.cmd[(int)Sql_Admin_Manager01.command_strings.find_admin_username_password].CommandType = CommandType.StoredProcedure;
            Sql_Admin_Manager01.cmd[(int)Sql_Admin_Manager01.command_strings.find_admin_username_password].Parameters.Clear();
            Sql_Admin_Manager01.cmd[(int)Sql_Admin_Manager01.command_strings.find_admin_username_password].Parameters.AddWithValue("@username", input);
            Sql_Admin_Manager01.cmd[(int)Sql_Admin_Manager01.command_strings.find_admin_username_password].Parameters.AddWithValue("@password", input01);
            using (SqlDataReader reader = Sql_Admin_Manager01.cmd[(int)Sql_Admin_Manager01.command_strings.find_admin_username_password].ExecuteReader())
            {
                try
                {
                    if (reader.Read())
                    {
                        output = $"success";
                        status = true;
                    }
                    else
                    {
                        output = "fail";
                        status = false;
                    }
                }
                catch (Exception ex)
                {
                    output = $"fail:{ex.ToString()}";
                    status = false;
                }
            }
            Sql_Admin_Manager01.conn[index_string[index_data]].Close();
            return status;
        }
    }
}