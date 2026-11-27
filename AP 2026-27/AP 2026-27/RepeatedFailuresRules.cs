using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class RepeatedFailuresRules : Analyzer // A class that inherits from Analyzer parent class.
    {
        public RepeatedFailuresRules(int limit) 
            : base("Repeated Failed Logins", //Sends the rukes name uo to parent class.
                   limit + " or more failed login attempts for the same user",
                   limit)
        {
            // This is empty as the  parent class will set it up.
        }

        public override List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts) // This code rule's own Evaluate that cehcks  attempts
        {
            List<SecurityAlerts> alerts = new List<SecurityAlerts>(); // make empty list to store found alerts.
            
            if (attempts == null)
            {
                return alerts;
            }

            foreach (var userGroup in GroupByUsername(attempts)) // This code group the attempts by user and it checks each user at a time.
            {

                int failedCount = 0;
                foreach (LoginAttempts attempt in userGroup.Value)
                {
                    if (!attempt.IsSuccessful()) // checks if login failed.
                    {
                        failedCount++;
                    }
                }
                if (failedCount >= Limit) // checks if the user failed many times as limit or over limit.
                {
                    string severity = failedCount >= Limit * 2 ? "High" : "Medium"; // if the limimt is double it will show hight , else  it will show medium.

                    string reason = failedCount + " failed llogin attempts were recorded for this user " +
                        "(limit is " + Limit + "). This could be a password guessing attcak. "; // used to give message for the reason of alert.

                    string target = "User '" + userGroup.Key + "'"; // gives the text showing whisch user it is.

                    alerts.Add(new SecurityAlerts(GetName(), target, severity, reason)); // A new alert gets created with all the details whihc gets addded to the list.

                }
            }
            return alerts; // gives alerts.
        }
    }
}
