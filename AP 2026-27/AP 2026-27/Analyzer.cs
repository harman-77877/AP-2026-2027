using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    ///  This is a parent class for all security rules classes. It follows the ISecurityRules interface.
    ///  Each of the child classes will write  its own Evaluate method to chcek for suspicious activities.
    /// </summary>
    
    public abstract class Analyzer : ISecurityRules 
    {
        //This code will give name of rule and description of what the rule checked.
        private string name; 
        private string description;

        public int Limit { get; private set; } 

        /// <summary>
        /// Sets up a rule with its name, description and limit.
        /// It will throw an error if the limit is more than one.
        /// </summary>
        
        public Analyzer(string name, string description, int limit)
        {

            if (limit < 1) 
            {
                throw new ArgumentException("Limit must be at least 1."); 
            }
            // these codes stores the name and description in private fied and set limit property.
            this.name = name; 
            this.description = description; 
            Limit = limit; 

        }
        
        /// <summary>
        /// This returns name of the rule.
        /// </summary>
      
        public string GetName() 
        {
            return name; 
        }

        /// <summary>
        /// This will give back a short description of what the rule checked.
        /// </summary>
    
        public string GetDescription()
        {
            return description; 
        }
        /// <summary>
        /// This methods purpose is to check the login attempts and return alerts.
        /// </summary>
       

        public abstract List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts); // As there is no body here each child cklass ovverride it with its own check.

        /// <summary>
        /// This method puts the login attempts into groups , one list per user.
        /// </summary>
       
        public static Dictionary<string, List<LoginAttempts>> GroupByUsername(List<LoginAttempts> attempts) // This code sorts attempts into a list per user with static. 
        {
            Dictionary<string, List<LoginAttempts>> groups = new Dictionary<string, List<LoginAttempts>>();

            foreach (LoginAttempts attempt in attempts)
            {
                string key = attempt.Username.ToLower(); // Used lowecase if "bob is written as "Bob" or "BOB" it wil still be counted.

                if (!groups.ContainsKey(key)) // This code checks if the user has appeared for the first time.
                {
                    groups[key] = new List<LoginAttempts>(); // It creates an empty list if the username comes for the first time.

                }

                groups[key].Add(attempt); //Find the users list  in the dictionary and add the current attempt to it.

            }

            return groups; 
        }
    }
}
