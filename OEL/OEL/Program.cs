
using System;

namespace OEL
{
    class Program
    {
        static void Main(string[] args)
        {
            ReleaseManager manager = new ReleaseManager();

            while (true)
            {
                Console.WriteLine("\n--- Release Management System ---");
                Console.WriteLine("1. Add Release");
                Console.WriteLine("2. View Releases");
                Console.WriteLine("3. Record Test Result");
                Console.WriteLine("4. Approve Release");
                Console.WriteLine("5. Reject Release");
                Console.WriteLine("6. Exit");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        Console.Write("Enter version: ");
                        string version = Console.ReadLine();

                        manager.AddRelease(version);
                        Console.WriteLine("Release added successfully.");
                    }
                    else if (choice == "2")
                    {
                        foreach (Release r in manager.GetAllReleases())
                        {
                            Console.WriteLine(
                                "Version: " + r.Version +
                                " | Test: " + r.LatestTestResult +
                                " | Status: " + r.Status);
                        }
                    }
                    else if (choice == "3")
                    {
                        Console.Write("Enter version: ");
                        string version = Console.ReadLine();

                        Console.WriteLine("1. Passed");
                        Console.WriteLine("2. Failed");

                        Console.Write("Enter result: ");
                        string result = Console.ReadLine();

                        if (result == "1")
                        {
                            manager.RecordTestResult(version, "Passed");
                            Console.WriteLine("Test passed. Release underreview for approval.");
                        }
                        else if (result == "2")
                        {
                            manager.RecordTestResult(version, "Failed");
                            Console.WriteLine("Test failed. Release rejected.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid test result.");
                        }
                    }
                    else if (choice == "4")
                    {
                        Console.Write("Enter version: ");
                        string version = Console.ReadLine();

                        manager.ApproveRelease(version);
                        Console.WriteLine("Release approved successfully.");
                    }
                    else if (choice == "5")
                    {
                        Console.Write("Enter version: ");
                        string version = Console.ReadLine();

                        manager.RejectRelease(version);
                        Console.WriteLine("Release rejected. Release moved to under review");
                    }
                    else if (choice == "6")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
