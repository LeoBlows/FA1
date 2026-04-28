using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeAffairSystem
{
    public class CitizenProfile
    {
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; set; }
        public string CitizenshipStatus { get; set; }
        public CitizenProfile(string name, string id, string status)
        {
            FullName = name;
            IDNumber = id;
            CitizenshipStatus = status;
            Age = CalculateAge();
        }

        private int CalculateAge()
        {
            try
            {
                string birthPart = IDNumber.Substring(0, 6);

                string yearPart = birthPart.Substring(0, 2);
                string monthPart = birthPart.Substring(2, 2);
                string dayPart = birthPart.Substring(4, 2);

                int year = int.Parse(yearPart);
                int month = int.Parse(monthPart);
                int day = int.Parse(dayPart);

                int currentYearShort = DateTime.Now.Year % 100;
                int fullYear = (year <= currentYearShort) ? 2000 + year : 1900 + year;

                DateTime birthDate = new DateTime(fullYear, month, day);

                int age = DateTime.Now.Year - birthDate.Year;

                if (DateTime.Now < birthDate.AddYears(age))
                {
                    age--;
                }

                return age;
            }
            catch
            {
                return 0;
            }
        }
        public string ValidateID()
        {
            if (IDNumber.Length != 13)
                return "Invalid: ID must be 13 digits. ";
            if (!long.TryParse(IDNumber, out _))
                return "Invalid: ID must be a number. ";
            if (Age <= 0 || Age > 120)
                return "Invalid: Age from ID is not valid. ";
            return "ID is valid. ";
        }
    }
}
