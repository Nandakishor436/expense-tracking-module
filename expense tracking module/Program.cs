
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Expense_Tracking_Module
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double totalExpense = 0;

            Console.WriteLine("===== Expense Tracking Module =====");

            try
            {
                Console.Write("Enter the number of expenses: ");
                int n = Convert.ToInt32(Console.ReadLine());

                if (n <= 0)
                {
                    throw new Exception("Number of expenses must be greater than 0.");
                }

                for (int i = 1; i <= n; i++)
                {
                    Console.Write("Enter expense " + i + ": ");
                    double expense = Convert.ToDouble(Console.ReadLine());

                    if (expense < 0)
                    {
                        throw new Exception("Expense amount cannot be negative.");
                    }

                    totalExpense += expense;
                }

                Console.WriteLine("\n----- Expense Summary -----");
                Console.WriteLine("Total Expenses: ₹" + totalExpense);
                Console.WriteLine("Average Expense: ₹" + (totalExpense / n));
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter valid numeric values.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: The entered number is too large or too small.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nThank you for using the Expense Tracking Module.");
            }

            Console.ReadKey();
        }
    }
}

