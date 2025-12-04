using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PMP_ZHGYAK
{
    class Program
    {
        static void Main(string[] args)
        {
            Dataset dataset = null;
            while (true)
            {
                Console.WriteLine("1. Load data file");
                Console.WriteLine("2. Get average monthly revenue");
                Console.WriteLine("3. List non-paying users");
                Console.WriteLine("4. Show distribution of devices");
                Console.WriteLine("5. Exit");
                Console.Write("Your choice: ");
                string choice = Console.ReadLine();

                Console.Clear();

                if (choice == "1")
                {
                    Console.Write("Enter filename: ");
                    string filename = Console.ReadLine();
                    try
                    {
                        dataset = new Dataset(filename);
                        Console.WriteLine("Data loaded. User count: " + dataset.Count);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error loading file: " + ex.Message);
                    }
                }
                else if (choice == "2")
                {
                    if (dataset == null)
                    {
                        Console.WriteLine("No data loaded.");
                    }
                    else
                    {
                        Console.Write("Enter subscription type (Basic, Premium, Standard): ");
                        string typeStr = Console.ReadLine();
                        SubscriptionType type;
                        if (Enum.TryParse(typeStr, out type))
                        {
                            double avg = dataset.AverageMonthlyRevenue(type);
                            Console.WriteLine($"Average monthly revenue for {type}: {avg:F2}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid subscription type.");
                        }
                    }
                }
                else if (choice == "3")
                {
                    if (dataset == null)
                    {
                        Console.WriteLine("No data loaded.");
                    }
                    else
                    {
                        Console.Write("Enter minimum days since last payment: ");
                        int days;
                        if (int.TryParse(Console.ReadLine(), out days))
                        {
                            var users = dataset.CollectNonPayers(days);
                            foreach (var u in users)
                                Console.WriteLine(u.DataAsText());
                            if (users.Length == 0)
                                Console.WriteLine("No users found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid number.");
                        }
                    }
                }
                else if (choice == "4")
                {
                    if (dataset == null)
                    {
                        Console.WriteLine("No data loaded.");
                    }
                    else
                    {
                        Console.Write("Enter device type (Laptop, SmartTV, Smartphone, Tablet): ");
                        string devStr = Console.ReadLine();
                        DeviceType devType;
                        if (Enum.TryParse(devStr, out devType))
                        {
                            Console.WriteLine(dataset.DistributionOfDeviceType(devType));
                        }
                        else
                        {
                            Console.WriteLine("Invalid device type.");
                        }
                    }
                }
                else if (choice == "5")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
