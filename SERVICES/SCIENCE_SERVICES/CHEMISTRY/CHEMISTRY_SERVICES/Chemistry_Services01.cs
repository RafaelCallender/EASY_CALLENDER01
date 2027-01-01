using EASYPROJECT01.EASY_CALLENDER01.MODEL.SCIENCE_MODEL.CHEMISTRY_MODEL.CHEMISTRY_GET_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.MODEL.WEB_MODEL.SCIENCE_VIEW_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_SERVICES.SQL_SCIENCE_SERVICES.SQL_CHEMISTRY_SERVICES;
namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_SERVICES
{
    public class Chemistry_Services01
    {
        private static Chemistry_Helper01 Chemistry_H01 = new Chemistry_Helper01();
        private static Sql_Chemistry_Services01 Sql_Serv01 = new Sql_Chemistry_Services01();
        public bool insert_element_using_textfiles()
        {
            return false;
        }
        public bool find_element_using_textfile(string input, out string output)
        {

            int index = Chemistry_H01.element_name.IndexOf(input.ToLower());
            int index01 = Chemistry_H01.element_symboles.IndexOf(input.ToLower());
            if (index != -1)
            {
                output = $"{Chemistry_H01.atomic_number[index]}\n" +
                           $"{Chemistry_H01.element_name[index]}\n" +
                           $"{Chemistry_H01.element_symboles[index]}\n" +
                           $"{Chemistry_H01.atomic_mass[index]}\n" +
                           $"{Chemistry_H01.electons[index]}\n" +
                           $"{Chemistry_H01.protons[index]}\n" +
                           $"{Chemistry_H01.neutrons[index]}\n";

                var collection_set = new Chemistry_Get_Model01
                {

                    atomic_number = Chemistry_H01.atomic_number[index],
                    element_name = Chemistry_H01.element_name[index],
                    element_symboles = Chemistry_H01.element_symboles[index],
                    atomic_mass = Chemistry_H01.atomic_mass[index],
                    electons = Chemistry_H01.electons[index],
                    protons = Chemistry_H01.protons[index],
                    neutrons = Chemistry_H01.neutrons[index],
                };

                return true;

            }
            else if (index01 != -1)
            {
                output = $"{Chemistry_H01.atomic_number[index01]}\n" +
                           $"{Chemistry_H01.element_name[index01]}\n" +
                           $"{Chemistry_H01.element_symboles[index01]}\n" +
                           $"{Chemistry_H01.atomic_mass[index01]}\n" +
                           $"{Chemistry_H01.electons[index01]}\n" +
                           $"{Chemistry_H01.protons[index01]}\n" +
                           $"{Chemistry_H01.neutrons[index01]}\n";

                var collection_set = new Chemistry_Get_Model01
                {

                    atomic_number = Chemistry_H01.atomic_number[index01],
                    element_name = Chemistry_H01.element_name[index01],
                    element_symboles = Chemistry_H01.element_symboles[index01],
                    atomic_mass = Chemistry_H01.atomic_mass[index01],
                    electons = Chemistry_H01.electons[index01],
                    protons = Chemistry_H01.protons[index01],
                    neutrons = Chemistry_H01.neutrons[index01],
                };

                return true;

            }
            else if (int.TryParse(input, out int number))
            {
                index = Chemistry_H01.atomic_number.IndexOf(number);
                if (index >= 0 && index < Chemistry_H01.atomic_number.Count)
                {
                    output = $"{Chemistry_H01.atomic_number[index]}\n" +
                                $"{Chemistry_H01.element_name[index]}\n" +
                                $"{Chemistry_H01.element_symboles[index]}\n" +
                                $"{Chemistry_H01.atomic_mass[index]}\n" +
                                $"{Chemistry_H01.electons[index]}\n" +
                                $"{Chemistry_H01.protons[index]}\n" +
                                $"{Chemistry_H01.neutrons[index]}\n";
                    var collection_set = new Chemistry_Get_Model01
                    {

                        atomic_number = Chemistry_H01.atomic_number[index],
                        element_name = Chemistry_H01.element_name[index],
                        element_symboles = Chemistry_H01.element_symboles[index],
                        atomic_mass = Chemistry_H01.atomic_mass[index],
                        electons = Chemistry_H01.electons[index],
                        protons = Chemistry_H01.protons[index],
                        neutrons = Chemistry_H01.neutrons[index],
                    };
                    return true;
                }
                else
                {
                    output = "not such atomic number";
                    return false;
                }
            }
            else
            {
                output = "cant find element";
                return false;
            }


        }

        public string find_category_elements_using_textfile(int input)
        {
            if (input == -1)
            {
                return "select an item";
            }

            List<string>? elements = input switch
            {
                0 => Chemistry_H01.Alkali_Metals,
                1 => Chemistry_H01.Alkaline_Earth_Metals,
                2 => Chemistry_H01.Transition_Metals,
                3 => Chemistry_H01.Lanthanides_Rare_Earth_Metals,
                4 => Chemistry_H01.Noble_Gases,
                5 => Chemistry_H01.Actinides,
                6 => Chemistry_H01.Nonmetal_Gases_at_Room_Temperature,
                _ => null
            };

            if (elements is null)
            {
                return "IDK";
            }

            return string.Join(
                Environment.NewLine,
                elements
                    .Where(element => !string.IsNullOrWhiteSpace(element))
                    .Select(element => element.Split('(')[0].Trim().ToLowerInvariant()));

        }
        public string insert_element_table_using_sqlexpress()
        {
            string output = string.Empty;
            string result = string.Empty;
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
                result = "no data";
            }
            return result;
        }
        public string view_all_elements_using_textfile()
        {
            string res = string.Empty;
            for (int i = 0; i < Chemistry_H01.atomic_number.Count; i++)
            {
                res += $"{Chemistry_H01.atomic_number[i]}\n" +
                             $"{Chemistry_H01.element_name[i]}\n" +
                             $"{Chemistry_H01.element_symboles[i]}\n" +
                             $"{Chemistry_H01.atomic_mass[i]}\n" +
                             $"{Chemistry_H01.electons[i]}\n" +
                            $"{Chemistry_H01.protons[i]}\n" +
                           $"{Chemistry_H01.neutrons[i]}\n";

                var collection_set = new Chemistry_Get_Model01
                {

                    atomic_number = Chemistry_H01.atomic_number[i],
                    element_name = Chemistry_H01.element_name[i],
                    element_symboles = Chemistry_H01.element_symboles[i],
                    atomic_mass = Chemistry_H01.atomic_mass[i],
                    electons = Chemistry_H01.electons[i],
                    protons = Chemistry_H01.protons[i],
                    neutrons = Chemistry_H01.neutrons[i],
                };

            }
            return res;
        }
        public string view_category_elements_using_textfile()
        {
            string res = Chemistry_H01.read_catagory_element();
            return res;
        }
    }
}