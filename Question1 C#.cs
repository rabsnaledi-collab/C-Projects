using System;



class Program
{


    static
        void Main(string[] args)
    {

        int numberOfBranches;
        int transactionsPerBranch;

        Console.WriteLine("NovBank - Branch Transaction Tracker");

        try
        {

            // Enter the number of branches 
            Console.WriteLine("Enter the number of branches: ");
            numberOfBranches = Convert.ToInt32(Console.ReadLine());

            if (numberOfBranches <= 0)
            {
                Console.WriteLine("Number of branches must be greater than zero");

                return;
            }

            //Enter the number of transaction per branch 
            Console.WriteLine("Enter the number of transactions per branch: ");
            transactionsPerBranch = Convert.ToInt32(Console.ReadLine());

            if (transactionsPerBranch < 0)
            {
                Console.WriteLine("Number of transactions per branch is greater than 0");
                return;
            }

            // A 2D array to store transaction Data 
            double[,] transactionData = new double[numberOfBranches, transactionsPerBranch];
            Console.WriteLine();


            for (int branch = 0; branch < numberOfBranches; branch++)
            {
                Console.WriteLine($"Enter transactions for the branch {branch + 1}: ");


                for (int transaction = 0; transaction < transactionsPerBranch; transaction++)
                {

                    Console.WriteLine($"Enter the amount for the transaction {transaction + 1} (R): ");
                    transactionData[branch, transaction] = double.Parse(Console.ReadLine());

                    if (transactionData[branch, transaction] < 0)
                    {

                        Console.WriteLine("Warning: Transaction amount is negative, PLease Verify.");
                    }
                }
                Console.WriteLine();
            }
            // Display transaction data and totals
            Console.WriteLine(" \nTransaction Data: ");

            for (int branch = 0; branch < numberOfBranches; branch++)
            {
                double branchTotal = 0;

                Console.Write($"Branch {branch + 1}: ");

                for (int transaction = 0; transaction < transactionsPerBranch; transaction++)
                {
                    Console.Write($"R{transactionData[branch, transaction]:F2} ");
                    branchTotal += transactionData[branch, transaction];
                }

                Console.WriteLine($"\nBranch {branch + 1} Total: R{branchTotal:F2}" );
            }

            Console.WriteLine("Transaction analysis completed.");

        } 



        catch (FormatException)
        {
            Console.WriteLine("\nError: Invalid format, please enter a numeric value");
        }

        catch (OverflowException)
        {
            Console.WriteLine("\nError: The number entered is too large or too small.");
        }

        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");

        }

        finally
        {
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

 
