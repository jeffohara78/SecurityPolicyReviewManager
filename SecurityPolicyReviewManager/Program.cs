/* Jeff O'Hara
 * 6/5/2026
 * 
 * Helps organizations create, track, review, and maintain internal security policies by monitoring policy status, ownership, 
 * review dates, and documentation notes. It provides dashboard reporting, overdue review tracking, JSON data persistence, 
 * and user-friendly workflows for managing the security policy lifecycle.
 */

using System;

namespace SecurityPolicyReviewManager
{
    class Program
    {
        static void Main(string[] args)
        {
            PolicyManager manager = new PolicyManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("       SECURITY POLICY REVIEW MANAGER");
                Console.WriteLine("==========================================");
                Console.WriteLine("Track internal security policies, approval");
                Console.WriteLine("status, review dates, notes, and overdue items.");
                Console.WriteLine();
                Console.WriteLine("1. Add security policy");
                Console.WriteLine("2. View all policies");
                Console.WriteLine("3. View policies due soon");
                Console.WriteLine("4. View overdue policies");
                Console.WriteLine("5. Update policy status");
                Console.WriteLine("6. Add policy note");
                Console.WriteLine("7. View policy notes");
                Console.WriteLine("8. View policy dashboard");
                Console.WriteLine("9. Exit");
                Console.Write("\nChoose an option 1 through 9: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.AddPolicy();
                }
                else if (choice == "2")
                {
                    manager.ViewAllPolicies();
                }
                else if (choice == "3")
                {
                    manager.ViewPoliciesDueSoon();
                }
                else if (choice == "4")
                {
                    manager.ViewOverduePolicies();
                }
                else if (choice == "5")
                {
                    manager.UpdatePolicyStatus();
                }
                else if (choice == "6")
                {
                    manager.AddPolicyNote();
                }
                else if (choice == "7")
                {
                    manager.ViewPolicyNotes();
                }
                else if (choice == "8")
                {
                    manager.ViewPolicyDashboard();
                }
                else if (choice == "9")
                {
                    running = false;
                    Console.WriteLine("Exiting Security Policy Review Manager.");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please choose 1 through 9.");
                }
            }
        }
    }
}