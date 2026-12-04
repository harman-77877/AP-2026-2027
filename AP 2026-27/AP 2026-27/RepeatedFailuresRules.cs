using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This security rule class inherits from Analyzer.It writes its own Evaluate version
    /// This class  looks for users who have failed to access 3 or more times.
    /// It will create alert when reaches the limit.
    /// </summary>
    public class RepeatedFailuresRules : Analyzer // A class that inherits from Analyzer parent class.
    {
        public RepeatedFailuresRules(int limit) 
            : base("Repeated Failed Logins", //Sends the rules name to the parent class.
                   limit + " or more failed login attempts for the same user",
                   limit)
        {
            // This is empty as the parent class will set it up.
        }
        /// <summary>
        /// This will count the failed login fro each user and creates an alert fo the user who reaches the limit. 
        /// It will also give high alert if the users log in attempt is double.
        /// </summary>
   
        public override List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts) // This code rule's own Evaluate that cehcks  attempts
        {
            List<SecurityAlerts> alerts = new List<SecurityAlerts>(); // make empty list to store found alerts.
            
            if (attempts == null)
            {
                return alerts;
            }

            foreach (var userGroup in GroupByUsername(attempts)) 
            {

                int failedCount = 0;
                foreach (LoginAttempts attempt in userGroup.Value)
                {
                    if (!attempt.IsSuccessful()) 
                    {
                        failedCount++;
                    }
                }
                if (failedCount >= Limit) 
                {
                    string severity = failedCount >= Limit * 2 ? "High" : "Medium"; 

                    string reason = failedCount + " failed llogin attempts were recorded for this user " +
                        "(limit is " + Limit + "). This could be a password guessing attcak. "; 

                    string target = "User '" + userGroup.Key + "'"; // gives  text showing which user it is.

                    alerts.Add(new SecurityAlerts(GetName(), target, severity, reason)); // Creates a new alert with all the details and get added in the list.

                }
            }
            return alerts; 
        }
    }
}
