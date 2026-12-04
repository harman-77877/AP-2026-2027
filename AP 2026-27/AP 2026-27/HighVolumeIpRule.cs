using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This is another security rule class that inherits from Analyzer class.
    /// This security rule class looks at those IP addresses with more than 10 login attempts,
    /// which could mean one computer with an IP address is trying to attack the system.
    /// </summary>
    public class HighVolumeIpRule : Analyzer 
    {
        public HighVolumeIpRule(int limit) // This code will create the rule and send the name, description and limit to the parent class(Analyzer)

            : base("High volume From One IP",
                    "more than" + limit + " login attempts from the IP address",
                    limit)
        {

        }
        /// <summary>
        /// This will count the login attempts from each IP address abd creates an alert because of the IP address that have tried to log in the system more than its limit.
        /// </summary>
        

        public override List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts)  
        {
            List<SecurityAlerts> alerts = new List<SecurityAlerts>(); // empty list for alerts storage that are found.

            if (attempts == null) // this code will return empty list if there is no data.
            {
                return alerts;
            }
            // These dictionary code counts total nuumber of each Ip and its failed attempts.
            Dictionary<string, int> totalByIp = new Dictionary<string, int>();
            Dictionary<string, int> failedByIp = new Dictionary<string, int>();

            foreach (LoginAttempts attempt in attempts) 
            {
                if (!totalByIp.ContainsKey(attempt.IpAddress))
                {
                    totalByIp[attempt.IpAddress] = 0;
                    failedByIp[attempt.IpAddress] = 0;
                }

                totalByIp[attempt.IpAddress]++;

                if (!attempt.IsSuccessful())
                {
                    failedByIp[attempt.IpAddress]++;
                }
            }

            foreach (var entry in totalByIp) 
            {
                if (entry.Value > Limit)
                {
                    string reason = entry.Value + " login attempts came from this IP address " +
                                    "(" + failedByIp[entry.Key] + " failed). The limit is " + Limit + ". " +
                                    " This could be an automated or brute - force attack.";
                    alerts.Add(new SecurityAlerts(GetName(), "IP " + entry.Key, "High", reason));
                }
            }
            return alerts;
        }
    }
}
