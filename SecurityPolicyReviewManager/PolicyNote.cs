using System;

namespace SecurityPolicyReviewManager
{
    public class PolicyNote
    { 
        public string NoteText { get; set; }

        public DateTime DateAdded { get; set; }

        public PolicyNote()
        { 
        }

        public PolicyNote(string noteText)
        { 
            NoteText = noteText;
            DateAdded = DateTime.Now;
        }
    }
}