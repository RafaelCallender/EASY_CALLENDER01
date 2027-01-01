using EASYPROJECT01.EASY_CALLENDER01.MODEL.SCIENCE_MODEL.CHEMISTRY_MODEL.CHEMISTRY_GET_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using System.Threading.Tasks;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;

namespace EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_HELPER
{
    public class Chemistry_Helper01
    {

        public List<int> atomic_number = new List<int>();
        public List<string> element_name = new List<string>();
        public List<string> element_symboles = new List<string>();
        public List<double> atomic_mass = new List<double>();
        public List<string> Alkali_Metals = new List<string>();
        public List<string> Alkaline_Earth_Metals = new List<string>();
        public List<string> Transition_Metals = new List<string>();
        public List<string> Lanthanides_Rare_Earth_Metals = new List<string>();
        public List<string> Noble_Gases = new List<string>();
        public List<string> Actinides = new List<string>();
        public List<string> Nonmetal_Gases_at_Room_Temperature = new List<string>();
        public List<int> protons = new List<int>();
        public List<int> electons = new List<int>();
        public List<int> neutrons = new List<int>();

        private static string string_array = "Alkali Metals\n" +//0
                                          "Alkaline Earth Metals\n" +//1
                                          "Transition Metals\n" +//2
                                          "Lanthanides Rare Earth Metals\n" +//3
                                          "Noble Gases\n" +//4
                                          "Actinides\n" +//5
                                          "Nonmetal Gases at Room Temperature\n";//6
        public string[] data_array = string_array.Split("\n");

        public Chemistry_Helper01()
        {
            load_elements();
            load_category_elements();
        }


        private void load_elements()
        {

            var cleanedElements = File_Manger01.Chemistry.Split("\n")
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .Select(line => line.Trim())
                            .ToList();
            int count = 0;

            for (int i = 0; i < cleanedElements.Count; i++)
            {
                if (i % 3 == 0)
                {
                    count++;

                    atomic_number.Add(count);
                    protons.Add(count);
                    electons.Add(count);
                    element_name.Add(cleanedElements[i].ToLower());
                }
                else if (i % 3 == 1)
                {
                    element_symboles.Add(cleanedElements[i].ToLower());
                }
                else if (i % 3 == 2)
                {
                    string massString = cleanedElements[i]
                        .Replace("[", "")
                        .Replace("]", "")
                        .Replace(",", ".")
                        .Trim();
                    atomic_mass.Add(double.Parse(massString));
                    if (double.TryParse(massString, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double mass))
                    {
                        int roundedMass = (int)Math.Round(mass);
                        int neutronCount = Math.Max(0, roundedMass - count);
                        neutrons.Add(neutronCount);
                    }
                    else
                    {

                        neutrons.Add(0);
                    }
                }
            }
        }

        public string read_catagory_element()
        {
            string res = $"{File_Manger01.Chemistry01}\n";
            return res;
        }
        private void load_category_elements()
        {

            string currentCategory = string.Empty;
            string[] resArray01 = File_Manger01.Chemistry01.Split("\n");
            for (int i = 0; i < resArray01.Length; i++)
            {
                string line = resArray01[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string categoryLine = line.Replace("(", "").Replace(")", "");
                if (categoryLine.Contains("Alkali Metals"))
                {
                    currentCategory = "Alkali Metals";
                    continue;
                }
                else if (categoryLine.Contains("Alkaline Earth Metals"))
                {
                    currentCategory = "Alkaline Earth Metals";
                    continue;
                }
                else if (categoryLine.Contains("Transition Metals"))
                {
                    currentCategory = "Transition Metals";
                    continue;
                }
                else if (categoryLine.Contains("Lanthanides Rare Earth Metals"))
                {
                    currentCategory = "Lanthanides Rare Earth Metals";
                    continue;
                }
                else if (categoryLine.Contains("Actinides"))
                {
                    currentCategory = "Actinides";
                    continue;
                }
                else if (categoryLine.Contains("Noble Gases"))
                {
                    currentCategory = "Noble Gases";
                    continue;
                }
                else if (categoryLine.Contains("Nonmetal Gases at Room Temperature"))
                {
                    currentCategory = "Nonmetal Gases at Room Temperature";
                    continue;
                }


                switch (currentCategory)
                {
                    case "Alkali Metals":
                        Alkali_Metals.Add(line);
                        break;
                    case "Alkaline Earth Metals":
                        Alkaline_Earth_Metals.Add(line);
                        break;
                    case "Transition Metals":
                        Transition_Metals.Add(line);
                        break;
                    case "Lanthanides Rare Earth Metals":
                        Lanthanides_Rare_Earth_Metals.Add(line);
                        break;
                    case "Actinides":
                        Actinides.Add(line);
                        break;
                    case "Noble Gases":
                        Noble_Gases.Add(line);
                        break;
                    case "Nonmetal Gases at Room Temperature":
                        Nonmetal_Gases_at_Room_Temperature.Add(line);
                        break;
                }


            }

        }

    }

}
