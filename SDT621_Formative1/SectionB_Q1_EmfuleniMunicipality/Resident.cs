namespace SectionB_Q1_EmfuleniMunicipality
{
    class Resident
    {
        // Properties
        public string Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }
        public double MonthlyUtilityUsage { get; set; }

        // Constructor
        public Resident(string name, string address,
                       string accountNumber, double monthlyUtilityUsage)
        {
            Name = name;
            Address = address;
            AccountNumber = accountNumber;
            MonthlyUtilityUsage = monthlyUtilityUsage;
        }

        // Display resident details
        public string GetDetails()
        {
            return "Name: " + Name +
                   "\nAddress: " + Address +
                   "\nAccount Number: " + AccountNumber +
                   "\nMonthly Utility Usage: " + MonthlyUtilityUsage;
        }
    }
}