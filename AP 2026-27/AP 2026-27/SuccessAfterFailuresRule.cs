using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class SuccessAfterFailuresRule : Analyzer //This class inherits from the Analyzer parent class
    {

        public SuccessAfterFailuresRule(int limit)
            : base("Success After Failed Logins", //This cdeo sends rule's name to parent class
            " a successful login straight after " + limit + " or more failed attempt for the same  user", // This gives rule's description
            limit) // Limit send to parent to store it.
        {
            // Left empty for parent class to set.
        }
          
        public override List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts) // This cdoe replaces the parents,s version (polymorphism)
        {
            List<SecurityAlerts> alerts = new List<SecurityAlerts>(); // creates empty list to store alerts .

            if (attempts == null)
            {
                return alerts;
            }

            foreach (var userGroup in GroupByUsername(attempts)) //Goes through the logina user at a time.
            {
                List<LoginAttempts> userAttempts = userGroup.Value; //Gets al the logins for user.

                SortManager.SortByDate(userAttempts); // Helps to put user's login in time order whihc puts the oldest time at first for login.

                int failedInARow = 0; // Counts the number of fails happening after every login attempt.
                
                foreach (LoginAttempts attempt in userAttempts) //Looks at a users logins in order
                {
                    if (!attempt.IsSuccessful())
                    {
                        failedInARow++; //Adds one to the fail count
                    }
                    else
                    {
                        if (failedInARow >= Limit) //Identifies if there was enough number of fails before getting succeed .
                        {
                            string reason = "Successful login at " + attempt.GetTime() + " from " + attempt.IpAddress + // Tells when login happened and whihc IP Address
                            " came straight after " + failedInARow + " failed attempts ." + //tells number of fails came before success.
                            "The account may have been compromised."; // Gives a warning that someone might have guessed the password

                            alerts.Add(new SecurityAlerts(GetName(), " User '" + userGroup.Key + "'", "Hight", reason)); // Adds the user to list after making high alerts.
                        }

                        failedInARow = 0; // Once succeed the count becomes 0
                    }
                }
            }
            return alerts; //sends alerts .
        }

    }
}
