using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SecurityPolicyReviewManager
{
    public class PolicyManager
    {
        private List<SecurityPolicy> policies = new List<SecurityPolicy>();

        private int nextPolicyId = 1001;

        private string policyFilePath = "securityPolicies.json";

        public PolicyManager()
        {
            LoadDataFromFile();
        }


        public void AddPolicy()
        {
            // UPDATED 06/05/2026:
            // Improved the Add Policy user interface so a non-technical user
            // understands what a security policy is and what kind of name to enter.
            Console.WriteLine("\n======================================");
            Console.WriteLine("          ADD SECURITY POLICY");
            Console.WriteLine("======================================");
            Console.WriteLine("A security policy is a written rule or guideline");
            Console.WriteLine("that explains how people, systems, or company data");
            Console.WriteLine("should be protected.");
            Console.WriteLine();
            Console.WriteLine("Use this screen to add a policy that your organization");
            Console.WriteLine("needs to create, review, approve, update, or maintain.");
            Console.WriteLine();
            Console.WriteLine("Examples of security policies:");
            Console.WriteLine("- Password Policy: rules for password length, complexity, and changes");
            Console.WriteLine("- Acceptable Use Policy: rules for using company computers and systems");
            Console.WriteLine("- Incident Response Policy: steps to follow after a security incident");
            Console.WriteLine("- Remote Work Security Policy: rules for working securely from home");
            Console.WriteLine("- Data Backup Policy: rules for backing up and recovering important data");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            string policyName = GetTextOrCancel("Policy name, such as Password Policy or Remote Work Security Policy: ");

            if (policyName == "0")
            {
                Console.WriteLine("Add policy cancelled.");
                return;
            }

            string category = GetPolicyCategoryFromUser();

            if (category == "cancel")
            {
                Console.WriteLine("Add policy cancelled.");
                return;
            }

            string owner = GetTextOrCancel("Policy owner, such as IT, HR, Compliance or Security Team: ");

            if (owner == "0")
            {
                Console.WriteLine("Add Policy Cancelled.");
                return;
            }

            DateTime nextReviewDate = GetDateOrCancel("Next review date, such as 12/15/2026, or 0 to cancel: ");

            if (nextReviewDate == DateTime.MinValue)
            {
                Console.WriteLine("Add policy cancelled.");
                return;
            }

            SecurityPolicy policy = new SecurityPolicy(nextPolicyId, policyName, category, owner, nextReviewDate);

            policies.Add(policy);

            SaveDataToFile();

            Console.WriteLine("\nSecurity policy added successfully.");
            Console.WriteLine($"Policy ID: {nextPolicyId}");
            Console.WriteLine($"Policy Name: {policyName}");
            Console.WriteLine($"Category: {category}");
            Console.WriteLine($"Status: Draft");

            nextPolicyId++;

        }

        public void ViewAllPolicies()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          ALL SECURITY POLICIES");
            Console.WriteLine("======================================");

            if (policies.Count == 0)
            {
                Console.WriteLine("No security policies have been added yet.");
                return;
            }

            foreach (SecurityPolicy policy in policies)
            {
                DisplayPolicy(policy);
            }
        }

        public void ViewPoliciesDueSoon()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          POLICIES DUE SOON");
            Console.WriteLine("======================================");
            Console.WriteLine("Showing policies due for review within 60 days.");
            Console.WriteLine();

            bool found = false;

            foreach (SecurityPolicy policy in policies)
            {
                int daysUntilReview = policy.GetDaysUntilReview();

                if (daysUntilReview >= 0 && daysUntilReview <= 60)
                {
                    DisplayPolicy(policy);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No policies are due for review within 60 days.");
            }
        }

        public void ViewOverduePolicies()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          OVERDUE POLICIES");
            Console.WriteLine("======================================");

            bool found = false;

            foreach (SecurityPolicy policy in policies)
            {
                if (policy.GetDaysUntilReview() < 0)
                {
                    DisplayPolicy(policy);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No overdue policies found.");
            }
        }

        public void UpdatePolicyStatus()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("        UPDATE POLICY STATUS");
            Console.WriteLine("======================================");
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            if (policies.Count == 0)
            {
                Console.WriteLine("No policies are available.");
                return;
            }

            DisplayPolicySummary();

            int policyId = GetIdOrCancel("\nEnter Policy ID to update, or 0 to cancel: ");

            if (policyId == 0)
            {
                Console.WriteLine("Status update cancelled.");
                return;
            }

            SecurityPolicy policy = policies.Find(item => item.PolicyId == policyId);

            if (policy == null)
            {
                Console.WriteLine("No policy with that ID was found.");
                return;
            }

            string status = GetPolicyStatusFromUser();

            if (status == "Cancel")
            {
                Console.WriteLine("Status update cancelled.");
                return;
            }

            policy.Status = status;

            SaveDataToFile();

            Console.WriteLine($"Policy {policy.PolicyId} updated to {policy.Status}");

        }

        public void AddPolicyNote()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("            ADD POLICY NOTE");
            Console.WriteLine("======================================");
            Console.WriteLine("Use notes to document review comments,");
            Console.WriteLine("approval concerns, requested changes,");
            Console.WriteLine("or policy maintenance decisions.");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            if (policies.Count == 0)
            {
                Console.WriteLine("No policies are available.");
                return;
            }

            DisplayPolicySummary();

            int policyId = GetIdOrCancel("\nEnter Policy ID for this note, or 0 to cancel: ");

            if (policyId == 0)
            {
                Console.WriteLine("Add note cancelled.");
                return;
            }

            SecurityPolicy policy = policies.Find(item => item.PolicyId == policyId);

            if (policy == null)
            {
                Console.WriteLine("No policy with that ID was found.");
                return;
            }

            if (policy.Notes == null)
            {
                policy.Notes = new List<PolicyNote>();
            }

            string noteText = GetTextOrCancel("Note text, or 0 to cancel: ");

            if (noteText == "0")
            {
                Console.WriteLine("Add note cancelled.");
                return;
            }

            policy.AddNote(new PolicyNote(noteText));

            SaveDataToFile();

            Console.WriteLine("Policy note added successfully.");

        }

        public void ViewPolicyNotes()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("            POLICY NOTES");
            Console.WriteLine("======================================");

            if (policies.Count == 0)
            {
                Console.WriteLine("No policies are available.");
                return;
            }

            DisplayPolicySummary();

            int policyId = GetIdOrCancel("\nEnter Policy ID to view notes, or 0 to cancel: ");

            if (policyId == 0)
            {
                Console.WriteLine("View notes cancelled.");
                return;
            }

            SecurityPolicy policy = policies.Find(item => item.PolicyId == policyId);

            if (policy == null)
            {
                Console.WriteLine("No policy with that ID was found.");
                return;
            }

            if (policy.Notes == null || policy.Notes.Count == 0)
            {
                Console.WriteLine("No notes have been added for this policy.");
                return;
            }

            Console.WriteLine($"\nPolicy: {policy.PolicyName}");

            foreach (PolicyNote note in policy.Notes)
            {
                Console.WriteLine($"\n{note.DateAdded}");
                Console.WriteLine(note.NoteText);

            }

        }


        public void ViewPolicyDashboard()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          POLICY DASHBOARD");
            Console.WriteLine("======================================");

            int draftCount = 0;
            int inReviewCount = 0;
            int approvedCount = 0;
            int retiredCount = 0;
            int dueSoonCount = 0;
            int overdueCount = 0;

            foreach (SecurityPolicy policy in policies)
            {
                if (policy.Status == "Draft") draftCount++;
                else if (policy.Status == "In Review") inReviewCount++;
                else if (policy.Status == "Approved") approvedCount++;
                else if (policy.Status == "Retired") retiredCount++;

                int daysUntilReview = policy.GetDaysUntilReview();

                if (daysUntilReview >= 0 && daysUntilReview <= 60)
                {
                    dueSoonCount++;
                }
                else if (daysUntilReview < 0)
                {
                    overdueCount++;
                }

            }

            Console.WriteLine($"Total Policies: {policies.Count}");
            Console.WriteLine();

            Console.WriteLine("--- Status Counts ---");
            Console.WriteLine($"Draft: {draftCount}");
            Console.WriteLine($"In Review: {inReviewCount}");
            Console.WriteLine($"Approved: {approvedCount}");
            Console.WriteLine($"Retired: {retiredCount}");
            Console.WriteLine();

            Console.WriteLine("--- Review Timing ---");
            Console.WriteLine($"Due within 60 days: {dueSoonCount}");
            Console.WriteLine($"Overdue: {overdueCount}");

        }

        private string GetPolicyCategoryFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose policy category:");
                Console.WriteLine("1. Access Control");
                Console.WriteLine("2. Incident Response");
                Console.WriteLine("3. Data Protection");
                Console.WriteLine("4. Acceptable Use");
                Console.WriteLine("5. Business Continuity");
                Console.WriteLine("6. Vendor / Third-Party Risk");
                Console.WriteLine("0. Cancel and return to main menu");
                Console.Write("Choose option 0 through 6: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "Access Control";
                if (choice == "2") return "Incident Response";
                if (choice == "3") return "Data Protection";
                if (choice == "4") return "Acceptable Use";
                if (choice == "5") return "Business Continuity";
                if (choice == "6") return "Vendor / Third-Party Risk";
                if (choice == "0") return "Cancel";

                Console.WriteLine("Invalid option. Please choose 0 through 6.");
            }
        }

        private string GetPolicyStatusFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose policy status:");
                Console.WriteLine("1. Draft");
                Console.WriteLine("2. In Review");
                Console.WriteLine("3. Approved");
                Console.WriteLine("4. Retired");
                Console.WriteLine("0. Cancel and return to main menu");
                Console.Write("Choose option 0 through 4: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "Draft";
                if (choice == "2") return "In Review";
                if (choice == "3") return "Approved";
                if (choice == "4") return "Retired";
                if (choice == "0") return "Cancel";

                Console.WriteLine("Invalid option. Please choose 0 through 4.");
            }
        }

        private void DisplayPolicySummary()
        {
            Console.WriteLine("\n--- Current Policies ---");

            foreach (SecurityPolicy policy in policies)
            { 
                Console.WriteLine($"ID {policy.PolicyId} | {policy.PolicyName} | Status: {policy.Status}");
            }
        }

        private string GetTextOrCancel(string prompt)
        {
            Console.Write(prompt);

            return Console.ReadLine().Trim();
        }

        private int GetIdOrCancel(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine().Trim();

                bool isValidNumber = int.TryParse(input, out int id);

                if (isValidNumber)
                { 
                    return id;
                }

                Console.WriteLine("Invalid input, enter a number, or 0 to cancel.");
            }
        }

        private DateTime GetDateOrCancel(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine().Trim();

                if (input == "0")
                {
                    return DateTime.MinValue;
                }

                bool isValidDate = DateTime.TryParse(input, out DateTime date);

                if (isValidDate)
                { 
                    return date;
                }

                Console.WriteLine("Invalid date. Enter a date like /12/15/2026, or press 0 to cancel.");
            }
        }

        private void DisplaySummary()
        {
            Console.WriteLine("\n--- Current Policies ---");

            foreach (SecurityPolicy policy in policies)
            { 
                Console.WriteLine($"ID: {policy.PolicyId} | {policy.PolicyName} | Status: {policy.Status}");
            }
        }

        private void DisplayPolicy(SecurityPolicy policy)
        { 
            int noteCount = policy.Notes == null ? 0 : policy.Notes.Count;

            int daysUntilReview = policy.GetDaysUntilReview();

            string reviewTiming = daysUntilReview >= 0 ? $"{daysUntilReview} days(s) until next review" : $"{Math.Abs(daysUntilReview)} days(s) overdue";

            Console.WriteLine("\n------------------------------");
            Console.WriteLine($"Policy ID: {policy.PolicyId}");
            Console.WriteLine($"Policy Name: {policy.PolicyName}");
            Console.WriteLine($"Category: {policy.PolicyCategory}");
            Console.WriteLine($"Owner: {policy.Owner}");
            Console.WriteLine($"Status: {policy.Status}");
            Console.WriteLine($"Date Created: {policy.DateCreated}");
            Console.WriteLine($"Next Review Date: {policy.NextReviewDate.ToShortDateString()}");
            Console.WriteLine($"Review Timing: {reviewTiming}");
            Console.WriteLine($"Notes: {noteCount}");

        }

        private void SaveDataToFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };

            string policyJson = JsonSerializer.Serialize(policies, options);

            File.WriteAllText(policyFilePath, policyJson);
        }

        private void LoadDataFromFile()
        {
            if (File.Exists(policyFilePath))
            { 
                string policyJson = File.ReadAllText(policyFilePath);

                if (!string.IsNullOrWhiteSpace(policyJson))
                {
                    policies = JsonSerializer.Deserialize<List<SecurityPolicy>>(policyJson);

                    if (policies == null)
                    { 
                        policies = new List<SecurityPolicy>();
                    }
                }
            }

            foreach (SecurityPolicy policy in policies)
            {
                if (policy.PolicyId >= nextPolicyId)
                {
                    nextPolicyId = policy.PolicyId + 1;
                }

                if (policy.Notes == null)
                {
                    policy.Notes = new List<PolicyNote>();
                }

            }

        }


    }
}