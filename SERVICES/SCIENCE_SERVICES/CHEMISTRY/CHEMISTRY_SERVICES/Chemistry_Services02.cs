using EASYPROJECT01.EASY_CALLENDER01.MODEL.SCIENCE_MODEL.CHEMISTRY_MODEL.CHEMISTRY_GET_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_SERVICES.SQL_SCIENCE_SERVICES.SQL_CHEMISTRY_SERVICES;
using System.Threading.Tasks;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_HELPER;


namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_SERVICES
{
    public class Chemistry_Services02
    {
        private static string[] data01 = new string[100];
        private static Sql_Chemistry_Services01 Sql_Serv01 = new Sql_Chemistry_Services01();
        private static Chemistry_Get_Model01 Chemistry_Get_M01 = new Chemistry_Get_Model01();
        private static Chemistry_Helper01 Chemistry_H01 = new Chemistry_Helper01();
        public string insert_element_using_sqlexpress()
        {


            string result = string.Empty;
            string output = string.Empty;
            for (int i = 0; i < Chemistry_H01.atomic_number.Count; i++)
            {
                result += Sql_Serv01.insert_element(
                   Chemistry_H01.atomic_number[i],
                   Chemistry_H01.element_name[i],
                   Chemistry_H01.element_symboles[i],
                   Chemistry_H01.atomic_mass[i],
                   Chemistry_H01.protons[i],
                   Chemistry_H01.electons[i],
                   Chemistry_H01.neutrons[i],
                   out output);
            }
            return result;
        }
        public string insert_category_elements_using_sqlexpress()
        {

            string output = string.Empty;
            string result = string.Empty;
            int minCount = new[]
      {
                       Chemistry_H01.Alkali_Metals.Count,
                       Chemistry_H01.Alkaline_Earth_Metals.Count,
                        Chemistry_H01.Transition_Metals.Count,
                        Chemistry_H01.Lanthanides_Rare_Earth_Metals.Count,
                        Chemistry_H01.Actinides.Count,
                        Chemistry_H01.Noble_Gases.Count,
                        Chemistry_H01.Nonmetal_Gases_at_Room_Temperature.Count
                }.Min();



            if (minCount != 0)
            {
                for (int b = 0; b < minCount; b++)
                {
                    result += Sql_Serv01.insert_element_category(
                           Chemistry_H01.Alkali_Metals[b],
                           Chemistry_H01.Alkaline_Earth_Metals[b],
                           Chemistry_H01.Transition_Metals[b],
                           Chemistry_H01.Lanthanides_Rare_Earth_Metals[b],
                           Chemistry_H01.Actinides[b],
                           Chemistry_H01.Noble_Gases[b],
                           Chemistry_H01.Nonmetal_Gases_at_Room_Temperature[b],
                           out output);


                }
            }
            else
            {
                result = "One or more lists are empty. Cannot insert elements.";
            }
            return result;


        }
    }
}