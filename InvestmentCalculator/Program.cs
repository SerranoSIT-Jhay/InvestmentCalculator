class Program
{
    static void Main(string[] args)
    {
        
        PersonalInvestmentCalculator();
        StudentGradeClassifier();
        InventoryBatchProcessor();
    }

 
    static void PersonalInvestmentCalculator()
    {
        decimal monthlySavings;
        double interestRate;
        decimal principal;


        Console.WriteLine("---PERSONAL INVESTMENT CALCULATOR---");

        Console.Write("Enter your monthly savings: ");
        monthlySavings = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Enter annual interest rate (e.g., 0.05 for 5%): ");
        interestRate = Convert.ToDouble(Console.ReadLine());

        principal = monthlySavings * 12 * 5;
        decimal totalSavings = principal + ((principal * (decimal)interestRate) * 100);

        Console.WriteLine("Total savings after 5 years: " + totalSavings);
        Console.WriteLine();
    }

 
    
private void StudentGradeClassifier()
    {
        
            try
            {
                Console.Write("Enter a grade (0-100): ");
                int grade = int.Parse(Console.ReadLine());

                if (grade < 0 || grade > 100)
                {
                    Console.WriteLine("Invalid grade. Enter a number between 0 and 100.");
                }
                else if (grade >= 90)
                {
                    Console.WriteLine("Excellent");
                }
                else if (grade >= 80)
                {
                    Console.WriteLine("Very Good");
                }
                else if (grade >= 70)
                {
                    Console.WriteLine("Satisfactory");
                }
                else
                {
                    Console.WriteLine("Re-take Required");
                }
            }
            catch
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }

            Console.WriteLine();
        }
       

   
    private void InventoryBatchProcessor()
    {
        Console.WriteLine("Inventory Batch Processor");

        int[] stock = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Enter stock for product " + (i + 1) );
            stock[i] = Convert.ToInt32(Console.ReadLine());
        }

        int total = 0;

       
        for (int i = 0; i < 5; i++)
        {
            total = total + stock[i];
        }

        double average = total / 5.0;

        Console.WriteLine("Total Stock: " + total);
        Console.WriteLine("Average Stock: " + average);

        Console.WriteLine();
    }
}