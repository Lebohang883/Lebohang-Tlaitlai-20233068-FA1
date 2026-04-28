using System;

namespace HomeAffairsDigitalIdentityProcessor
{
    public class CitizenProfile
    {
        // Properties
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; set; }
        public string CitizenshipStatus { get; set; }

        // Constructor
        public CitizenProfile(string fullName, string idNumber, string citizenshipStatus)
        {
            FullName = fullName;
            IDNumber = idNumber;
            CitizenshipStatus = citizenshipStatus;
            Age = CalculateAge(idNumber); // Calculate age when object is created
        }

        // Age Calculation Method
        // South African IDs start with YYMMDD (first 6 digits)
        private int CalculateAge(string idNumber)
        {
            // Check if ID is long enough before extracting
            if (idNumber.Length < 6)
                return 0;

            // Extract year, month, day from first 6 digits
            int yy = int.Parse(idNumber.Substring(0, 2)); // e.g. "90" or "02"
            int mm = int.Parse(idNumber.Substring(2, 2)); // e.g. "06"
            int dd = int.Parse(idNumber.Substring(4, 2)); // e.g. "20"

            // Determine century: if yy > current 2-digit year, it's 1900s
            int currentYear = DateTime.Now.Year % 100; // e.g. 2026 → 26
            int fullYear = (yy > currentYear) ? 1900 + yy : 2000 + yy;

            // Build birth date and calculate age
            DateTime birthDate = new DateTime(fullYear, mm, dd);
            int age = DateTime.Now.Year - birthDate.Year;

            // Adjust if birthday hasn't happened yet this year
            if (DateTime.Now < birthDate.AddYears(age))
                age--;

            return age;
        }

        // ValidateID Method
        public string ValidateID()
        {
            // Check 1: Must be exactly 13 digits
            if (IDNumber.Length != 13)
                return "Invalid ID: Must be exactly 13 digits.";

            // Check 2: Must be fully numeric
            foreach (char c in IDNumber)
            {
                if (!char.IsDigit(c))
                    return "Invalid ID: ID number must contain digits only.";
            }

            // Check 3: Age must be valid (greater than 0)
            if (Age <= 0)
                return "Invalid ID: Birth date extracted from ID is not valid.";

            return $"Valid ID. Citizen is {Age} years old.";
        }
    }
}