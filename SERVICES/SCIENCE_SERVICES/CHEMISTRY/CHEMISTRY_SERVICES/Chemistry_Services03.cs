using EASYPROJECT01.EASY_CALLENDER01.MODEL.SCIENCE_MODEL.CHEMISTRY_MODEL.CHEMISTRY_GET_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQLITE.SQLITE_SERVICES.SQLITE_CHEMISTRY_SERVICES;
using System.Threading.Tasks;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_HELPER;

namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_SERVICES
{

    public class Chemistry_Services03
    {
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static Sqlite_Chemistry_Services01 Sqlite_Serv01 = new Sqlite_Chemistry_Services01();
        private static Chemistry_Helper01 Chemistry_H01 = new Chemistry_Helper01();
        private static Chemistry_Get_Model01 Chemistry_Get_M01 = new Chemistry_Get_Model01();
        public string[] data_array = {"Alkali Metals",//0
                                      "Alkaline Earth Metals",//1
                                      "Transition Metals",//2
                                      "Lanthanides Rare Earth Metals",//3
                                      "Noble Gases",//4
                                      "Actinides",//5
                                      "Nonmetal Gases at Room Temperature"//6
                                      };
    }
}