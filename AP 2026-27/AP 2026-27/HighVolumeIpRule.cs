using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class HighVolumeIpRule : Analyzer // This class inherits from Analyzer to get limit and Getname() from parent class.
    {
        public HighVolumeIpRule(int limit) // This code will send the rules name. its description and limit to parent class.

            : base("High volume From One IP",
                    "more than" + limit + " login attempts from the IP address",
                    limit)
        {

        }

        public override List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts) // Polymorphism is applied in which this code counts login attempts of each IP and gives back warnings for any IP thattried to login over limit.
        {
            List<SecurityAlerts> alerts = new List<SecurityAlerts>(); // empty list for alerts storage that are found.

            if (attempts == null) // this code will return empty list if there is no data.
            {
                return alerts;
            }
            // These dictionary code counts total nuumber of each Ip and its failed attempts.
            Dictionary<string, int> totalByIp = new Dictionary<string, int>();
            Dictionary<string, int> failedByIp = new Dictionary<string, int>();

            foreach (LoginAttempts attempt in attempts) //counts the attempts for every ip address.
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

            foreach (var entry in totalByIp) // checks each Ip against the limit.
            {
                if (entry.Value > Limit)// Thus code flags the IP if the ettempts are over limit and build a message explaining the reason to flag.
                {
                    string reason = entry.Value + " login attempts came from this IP address " +
                                    "(" + failedByIp[entry.Key] + " failed). The limit is " + Limit + ". " +
                                    " This could be an automated or brute - force attack.";
                    alerts.Add(new SecurityAlerts(GetName(), "IP " + entry.Key, "High", reason)); // Create the alert and add it to the list.
                }
            }
            return alerts;
        }
    }
}
