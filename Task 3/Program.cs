namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CheckAge CA = new CheckAge();
            CA.PerformCheckAge();

            CheckAgeSwitch CAS = new CheckAgeSwitch();
            CAS.PerformCheckAgeSwitch();
        }
    }
}
