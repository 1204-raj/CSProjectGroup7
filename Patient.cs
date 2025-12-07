using System;

namespace CSProjectGroup7
{
    public class Patient
    {
        // Properties (PascalCase, public with getters/setters)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double Weight { get; set; } // in kilograms
        public double Height { get; set; } // in centimeters

        // Method: Calculate BMI
        public void CalculateBMI()
        {
            // Convert height from cm to meters
            double heightInMeters = Height / 100;

            // BMI formula: weight (kg) / height (m)^2
            double bmi = Weight / (heightInMeters * heightInMeters);

            Console.WriteLine($"BMI for {FirstName} {LastName}: {bmi:F2}");

            // Classification
            if (bmi < 18.5)
                Console.WriteLine("Status: Underweight");
            else if (bmi >= 18.5 && bmi < 24.9)
                Console.WriteLine("Status: Normal weight");
            else if (bmi >= 25 && bmi < 29.9)
                Console.WriteLine("Status: Overweight");
            else
                Console.WriteLine("Status: Obese");
        }

        // Method: Check Blood Pressure (example logic, adapt from lecture)
        public void CheckBloodPressure(int systolic, int diastolic)
        {
            Console.WriteLine($"Blood Pressure for {FirstName} {LastName}: {systolic}/{diastolic} mmHg");

            if (systolic < 120 && diastolic < 80)
                Console.WriteLine("Status: Normal");
            else if (systolic < 130 && diastolic < 80)
                Console.WriteLine("Status: Elevated");
            else if ((systolic >= 130 && systolic <= 139) || (diastolic >= 80 && diastolic <= 89))
                Console.WriteLine("Status: High Blood Pressure (Stage 1)");
            else if (systolic >= 140 || diastolic >= 90)
                Console.WriteLine("Status: High Blood Pressure (Stage 2)");
            else
                Console.WriteLine("Status: Consult a doctor");
        }
    }
}
