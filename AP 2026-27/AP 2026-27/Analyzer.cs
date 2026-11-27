using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public abstract class Analyzer : ISecurityRules // Abstract class that applies the ISecurityRules interface.
    {
        private string name; // Private rules name for only this class to make changes.
        private string description; // Private rules description for only this class

        public int Limit { get; private set; } // Threshold that triggers the rule and anyone read it and only this class can set it.

        public Analyzer(string name, string description, int limit)
        {

            if (limit < 1) // Check for invalid limit.
            {
                throw new ArgumentException("Limit must be at least 1."); // Stops object creation and report the error.
            }

            this.name = name; //Store parameetr in the private field.
            this.description = description; // Store description in private field.
            Limit = limit; // Set the Limit property.

        }

        public string GetName()
        {
            return name; // Gives back the privaet name field.
        }

        public string GetDescription()
        {
            return description; // Gives back the privaet description field.
        }

        public abstract List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts); // As there is no body here each child cklass ovverride it with its own check.

        public static Dictionary<string, List<LoginAttempts>> GroupByUsername(List<LoginAttempts> attempts) // This code sorts attempts into a list per user with static. 
        {
            Dictionary<string, List<LoginAttempts>> groups = new Dictionary<string, List<LoginAttempts>>();

            foreach (LoginAttempts attempt in attempts) // Goes through every login attempt.
            {
                string key = attempt.Username.ToLower(); // Used lowercase for username so each username counts as same with same name.

                if (!groups.ContainsKey(key)) // This code checks if the user has appeared for the first time.
                {
                    groups[key] = new List<LoginAttempts>(); // It creates an empty list if the username comes for the first time.

                }

                groups[key].Add(attempt); //Find the users list  in the dictionary and add the current attempt to it.

            }

            return groups; // Returns finished dictionary of grouped attempts.
        }
    }
}
