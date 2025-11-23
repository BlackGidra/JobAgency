using System;
using System.Text.RegularExpressions;


/// <summary>
/// Program to calculate salary.
/// </summary>
internal class Program
{
    static string emailAdress;

    /// <summary>
    /// Main function
    /// </summary>
    /// <param name="args"></param>
    public static void Main(String[] args)
    {
        Console.WriteLine("Welcome to the job agency");
        Console.WriteLine("");
        Console.WriteLine("****************************************************************");

        enterMailAdrress();
    }

    /// <summary>
    /// Getting user's email address.
    /// </summary>
    public static void enterMailAdrress()
    {
        while (true)
        {
            Console.Write("Plese enter your email address >> ");
            string input = Console.ReadLine();

            if (IsValidEmail(input))
            {
                emailAdress = input;
                Console.WriteLine("");
                secureAccess();
                break;
            }
            else
            {
                Console.WriteLine("Invalid email format. Please try again.\n");
            }
        }
    }

    /// <summary>
    /// Email input validation.
    /// </summary>
    /// <param name="email">Getting email which method has to check</param>
    /// <returns>Returns error if email is invalid.</returns>
    public static bool IsValidEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }

    /// <summary>
    /// Getting user's PIN and verifying if it's correct.
    /// </summary>
    public static void secureAccess()
    {
        int pinNo;
        int count = 0;

        while (count < 3)
        {
            Console.Write("Please enter your pin number to continue >> ");
            string pinInput = Console.ReadLine();

            
            if (pinInput.Length == 4 && int.TryParse(pinInput, out pinNo))
            {
                if (pinNo == 5644)
                {
                    Console.WriteLine("");
                    enterSalaries();
                    return;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. PIN should contain exactly 4 digits.\n");
                count++;
                continue;
            }

            count++;
            Console.WriteLine("Incorrect PIN, please try again.\n");
        }

        Console.WriteLine("You are not allowed to access");
    }

    /// <summary>
    /// Getting user's salaries.
    /// </summary>
    public static void enterSalaries()
    {
        int count = 1;

        double monthSalary = 0;
        double totalSalary;
        double avgSalary;

        Console.WriteLine("To Start with we require you to enter your monthly salaries");
        Console.WriteLine("");

        for (int i = 0; i < 12; i++)
        {
            double currentSalary;

            while (true)
            {
                Console.Write($"Plese enter your salary for the month {count} >> ");
                string salaryInput = Console.ReadLine();

                if (double.TryParse(salaryInput, out currentSalary) &&
                    currentSalary >= 0 &&
                    currentSalary <= 1_000_000)
                {
                    monthSalary += currentSalary;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid salary. Please enter a positive number (up to 1000000).\n");
                }
            }

            count++;
        }

        Console.WriteLine("****************************************************************");
        Console.WriteLine("");

        totalSalary = monthSalary;
        avgSalary = totalSalary / 12;

        displayDetails(totalSalary, avgSalary);
    }

    /// <summary>
    /// Displaying all collected information.
    /// </summary>
    /// <param name="totalSalary">Total salary collected for 12 month.</param>
    /// <param name="avgSalary">Average salary = total salary divided by 12 (month)</param>
    public static void displayDetails(double totalSalary, double avgSalary)
    {
        Console.WriteLine(emailAdress);
        Console.WriteLine($"Total Salary: £{totalSalary}.00");
        Console.WriteLine($"Average Salary: £{avgSalary}");
        Console.WriteLine("");
        Console.WriteLine("****************************************************************");
    }
}
