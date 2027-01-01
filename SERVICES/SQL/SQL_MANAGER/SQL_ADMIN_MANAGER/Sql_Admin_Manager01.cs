using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_HELPER;


namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_MANAGER.SQL_ADMIN_MANAGER
{
    internal class Sql_Admin_Manager01
    {

        private static Sql_Helper01 Sql_H01 = new Sql_Helper01();

        private static string[] connection_string ={



Sql_H01.build_connection_string01(
            (int)Sql_Helper01.connectionStringServer.SqlExpress_server,
            (int)Sql_Helper01.connectionStringdatabase.Admin_Database,
            true),

Sql_H01.build_connection_string02(
            (int)Sql_Helper01.connectionStringServer.Azure_server,
            (int)Sql_Helper01.connectionStringdatabase.Admin_Database,
            true)



};

        private static SqlConnection[] conn_ = { new SqlConnection(connection_string[0]),
                                         new SqlConnection(connection_string[1])

                                       };
        private static int index = (int)Sql_Helper01.connectionStringServer.SqlExpress_server;




        private static SqlCommand[] cmd_ = {
       new SqlCommand("find_admin_emailaddress_by_emailaddress", conn_[index]),
            new SqlCommand("find_admin_emailaddress_by_name", conn_[index]),
            new SqlCommand("find_admin_emailaddress_by_phonenumber", conn_[index]),
            new SqlCommand("find_admin_emailaddress_by_username", conn_[index]),
            new SqlCommand("find_admin_name_by_emailaddress", conn_[index]),
            new SqlCommand("find_admin_name_by_name", conn_[index]),
            new SqlCommand("find_admin_name_by_phonenumber", conn_[index]),
            new SqlCommand("find_admin_name_by_username", conn_[index]),
            new SqlCommand("find_admin_phonenumber_by_emailaddress", conn_[index]),
            new SqlCommand("find_admin_phonenumber_by_name", conn_[index]),
            new SqlCommand("find_admin_phonenumber_by_username", conn_[index]),
            new SqlCommand("find_admin_username_by_emailaddress", conn_[index]),
            new SqlCommand("find_admin_username_by_name", conn_[index]),
            new SqlCommand("find_admin_username_by_phonenumber", conn_[index]),
            new SqlCommand("find_admin_username_by_username", conn_[index]),
            new SqlCommand("find_admin_username_password", conn_[index]),
            new SqlCommand("SELECT name FROM sys.procedures ORDER BY name", conn_[index])

        };

        public static SqlCommand[] cmd
        {
            get { return cmd_; }
            set { cmd_ = value; }
        }

        public static SqlConnection[] conn
        {
            get { return conn_; }
            set { conn_ = value; }
        }
        public enum connection_strings
        {
            connection01 = 0,
            connection02 = 1
        }
        public enum command_strings
        {
            find_admin_emailaddress_by_emailaddress = 0,
            find_admin_emailaddress_by_name = 1,
            find_admin_emailaddress_by_phonenumber = 1,
            find_admin_emailaddress_by_username = 2,
            find_admin_name_by_emailaddress = 3,
            find_admin_name_by_name = 4,
            find_admin_name_by_phonenumber = 5,
            find_admin_name_by_username = 6,
            find_admin_phonenumber_by_emailaddress = 7,
            find_admin_phonenumber_by_name = 8,
            find_admin_phonenumber_by_username = 9,
            find_admin_username_by_emailaddress = 10,
            find_admin_username_by_name = 11,
            find_admin_username_by_phonenumber = 12,
            find_admin_username_by_username = 13,
            find_admin_username_password = 14,
            find_all_storage_procedures = 15

        }



    }
}
