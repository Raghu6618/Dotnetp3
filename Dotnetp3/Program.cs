using System;
using System.Collections.Generic;

class Expense
{
    public string Category { get; set; }
    public double Amount { get; set; }

    public Expense(string category, double amount)
    {
        Category = category;
        Amount = amount;
    }
}

class ExpenseTracker
{
    static List<Expense> expenses = new List<Expense>();

    static void AddExpense()
    {
        try
        {
            Console.Write("Enter expense category: ");
            string category = Console.ReadLine();

            Console.Write("Enter expense amount: ₹");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            expenses.Add(new Expense(category, amount));

            Console.WriteLine("Expense added successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid amount.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ViewExpenses()
    {
        try
        {
            if (expenses.Count == 0)
                throw new Exception("No expenses recorded.");

            double total = 0;

            Console.WriteLine("\n--- Expense List ---");

            for (int i = 0; i < expenses.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {expenses[i].Category} - ₹{expenses[i].Amount:F2}"
                );

                total += expenses[i].Amount;
            }

            Console.WriteLine("--------------------");
            Console.WriteLine($"Total Expense: ₹{total:F2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void DeleteExpense()
    {
        try
        {
            if (expenses.Count == 0)
                throw new Exception("No expenses available to delete.");

            ViewExpenses();

            Console.Write("Enter expense number to delete: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice < 1 || choice > expenses.Count)
                throw new IndexOutOfRangeException("Invalid expense number.");

            expenses.RemoveAt(choice - 1);

            Console.WriteLine("Expense deleted successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid number.");
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== EXPENSE TRACKER =====");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View Expenses");
            Console.WriteLine("3. Delete Expense");
            Console.WriteLine("4. Exit");

            try
            {
                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddExpense();
                        break;

                    case 2:
                        ViewExpenses();
                        break;

                    case 3:
                        DeleteExpense();
                        break;

                    case 4:
                        Console.WriteLine("Thank you for using Expense Tracker!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please select 1-4.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid menu number.");
            }
        }
    }
}