using System;
using System.Collections.Generic;

namespace SecurityPolicyReviewManager
{
    public class SecurityPolicy
    { 
        public int PolicyId { get; set; }

        public string PolicyName { get; set; }

        public string PolicyCategory { get; set; }

        public string Owner { get; set; }

        public string Status { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime NextReviewDate { get; set; }

        public List<PolicyNote> Notes { get; set; }

        public SecurityPolicy()
        {
            Notes = new List<PolicyNote>();
        }

        public SecurityPolicy(int policyId, string policyName, string policyCategory, string owner, DateTime nextReviewDate)
        { 
            PolicyId = policyId;
            PolicyName = policyName;
            PolicyCategory = policyCategory;
            Owner = owner;
            Status = "Draft";
            DateCreated = DateTime.Now;
            NextReviewDate = nextReviewDate;
            Notes = new List<PolicyNote>();
        }

        public int GetDaysUntilReview()
        {
            return (NextReviewDate.Date - DateTime.Today).Days;
        }

        public void AddNote(PolicyNote note)
        {
            Notes.Add(note);
        }

    }
}