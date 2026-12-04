using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This class also inherits from Analyzer parent class.
    /// This is second security rule class that looks for a user who gets access successfully after failing 3 times or more.
    /// It will give message that someone might have guessed the password.
    /// It writes its own version of evaluate to check each users attempt in date order.
    /// </summary>
    public class SuccessAfterFailuresRule : Analyzer 
    {
        /// <summary>
        /// This creates the rule and sends its name, description and limit to the parent class(Analyzer).
        /// </summary>
       
        public SuccessAfterFailuresRule(int limit)
            : base("Success After Failed Logins", 
            " a successful login straight after " + limit + " or more failed attempt for the same  user", // This gives rule's description
            limit) // Limit send to parent to store it.
        {
            // Left empty for parent class to set.
        }

        /// <summary>
        /// This code will go through every users login attempt and create an alert if there is a successful login after limit of failed logins or over limit logins.
        /// </summary>
       
          
        public override List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts) 
        {
            List<SecurityAlerts> alerts = new List<SecurityAlerts>(); // creates empty list to store alerts .

            if (attempts == null)
            {
                return alerts;
            }

            foreach (var userGroup in GroupByUsername(attempts)) 
            {
                List<LoginAttempts> userAttempts = userGroup.Value; 

                SortManager.SortByDate(userAttempts); // Helps to put user's login in time order and puts the oldest time at first for login.

                int failedInARow = 0; 
                
                foreach (LoginAttempts attempt in userAttempts) //Looks at a users logins in order
                {
                    if (!attempt.IsSuccessful())
                    {
                        failedInARow++; 
                    }
                    else
                    {
                        if (failedInARow >= Limit) //Identifies if there was enough number of fails before getting succeed. This tells whne login attempts happened and which IP address it came from. It also tells number of faild before success and gives a warning .
                        {
                            string reason = "Successful login at " + attempt.GetTime() + " from " + attempt.IpAddress + 
                            " came straight after " + failedInARow + " failed attempts ." + 
                            "The account may have been compromised.";

                            alerts.Add(new SecurityAlerts(GetName(), " User '" + userGroup.Key + "'", "High", reason)); // Adds the user to list after making high alerts.
                        }

                        failedInARow = 0; // Once succeed the count becomes 0
                    }
                }
            }
            return alerts; 
        }

    }
}
