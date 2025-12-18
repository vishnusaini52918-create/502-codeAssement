/*using System;
/*
Clear variable names (productName,quantity,productCost)
Inline comments explain each step
Proper indentation and spacing
User-friendly console prompts
*/



/*class GSTCalculator
{
    static void Main()
    {
        // Step 1: Declare variables (datatype correctnes)
        string productName;
        int quantity;
        double productCost, totalCost, gstAmount;
        string gstOption;

        // Step 2: Accept inputs (Product name, Quantity, Cost, GST option)
        Console.Write("Enter Product Name: ");
        productName = Console.ReadLine();

        Console.Write("Enter Quantity: ");
        quantity = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Product Cost: ");
        productCost = Convert.ToDouble(Console.ReadLine());

        Console.Write("Is GST already included? (yes/no): ");
        gstOption = Console.ReadLine().ToLower();



      double totalproductcost = productCost * quantity;
                // Step 3: Selection control statement (conditional logic)
                if (gstOption == "yes")
                {
                    // Add GST (15%)
                    gstAmount = productCost * 0.15;
                    totalCost = productCost + gstAmount;
                    Console.WriteLine("\nProduct: " + productName + ", Quantity: " + quantity);
                    Console.WriteLine("Original Cost: " + productCost);
                    Console.WriteLine("GST Added: " + gstAmount);
                    Console.WriteLine("Total Cost (incl. GST): " + totalCost);
                }
                else if (gstOption == "no")
                {
                    // Remove GST using formula (cost * 3 / 23)
                    gstAmount = (productCost * 3) / 23;
                    double originalCost = productCost - gstAmount;
                    Console.WriteLine("\nProduct: " + productName + ", Quantity: " + quantity);
                    Console.WriteLine("Cost (incl. GST): " + productCost);
                    Console.WriteLine("GST Portion: " + gstAmount);
                    Console.WriteLine("Original Cost (excl. GST): " + originalCost);
                }
                else
                {
                    Console.WriteLine("Invalid option entered. Please type 'yes' or 'no'.");
                }

                // Step 4: Display correct result 
            } 
        }*/

using System;

namespace GradeCalculator
{
   
    class Student  // Class to encapsulate grade calculation logic
    {
        private int maths, physics, chemistry, compSci;

       
        public Student(int m, int p, int c, int cs)  // Constructor
        {
            maths = m;
            physics = p;
            chemistry = c;
            compSci = cs;
        }

        
        public double CalculateAverage() // Function to calculate average marks
        {
            return (maths + physics + chemistry + compSci) / 4.0;
        }

        
        public char CalculateGrade(double avg) // Function to determine grade based on average
        {
            if (avg >= 80) return 'A';
            else if (avg >= 70) return 'B';
            else if (avg >= 60) return 'C';
            else if (avg >= 50) return 'D';
            else return 'F';
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter marks for Maths, Physics, Chemistry, Computer Science (0–100):");

                int maths = int.Parse(Console.ReadLine());
                int physics = int.Parse(Console.ReadLine());
                int chemistry = int.Parse(Console.ReadLine());
                int compSci = int.Parse(Console.ReadLine());

                
                Student s = new Student(maths, physics, chemistry, compSci); // Create Student object

                double avg = s.CalculateAverage();
                char grade = s.CalculateGrade(avg);

                
                switch (grade) // Switch statement for remarks
                {
                    case 'A': Console.WriteLine("Excellent! Your grade is A"); break;
                    case 'B': Console.WriteLine("Good! Your grade is B"); break;
                    case 'C': Console.WriteLine("Satisfactory. Your grade is C"); break;
                    case 'D': Console.WriteLine("Pass. Your grade is D"); break;
                    case 'F': Console.WriteLine("Fail. Your grade is F"); break;
                }

                Console.WriteLine($"Average Marks: {avg}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: Invalid input. Please enter numeric values only.");
                Console.WriteLine(ex.Message);
            }
        }
    }
}








