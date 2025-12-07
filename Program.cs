using System;

namespace CSProjectGroup7
{
    class Program
    {
        static void Main(string[] args)
        {
            Patient p1 = new Patient
            {
                FirstName = "Justin",
                LastName = "Reid",
                Weight = 75,   // kg
                Height = 180   // cm
            };

            p1.CalculateBMI();
            p1.CheckBloodPressure(125, 82);

            Console.ReadLine();
        }
    }
}
