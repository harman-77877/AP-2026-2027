using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class SecurityAnalyzers
    {
        private List<ISecurityRules> rules = new List<ISecurityRules>(); // This code stores all rules includes interface types that lets hold the rule.

        public SecurityAnalyzers() // This code runs when new SecurityAnalyzer object is created.
        {
            //Adds rules that looks for repeated failures, success after failures and high volums of attempts.
            rules.Add(CreateRule("RepeatedFailures"));
            rules.Add(CreateRule("SuccessAfterFailures"));
            rules.Add(CreateRule("HighVolumeIp"));
        }

        public List<ISecurityRules> Rules // Thus code lets otehr class see the rules and gives back the list of rules.
        {
            get { return rules; }
        }

        public static ISecurityRules CreateRule(string ruleType) // This method make a ruke when a rule name is given and check which rule it is.
        {
            // This code makes a ruke when login failes or success , IP tries to log in more than 10 times and shows tells when the rule name is wrong with error.
            switch (ruleType)
            {
                case "RepeatedFailures":
                    return new RepeatedFailuresRules(3);

                case "SuccessAfterFailures":
                    return new SuccessAfterFailuresRule(3);

                case "HighVolumeIp":
                    return new HighVolumeIpRule(10);

                default:
                    throw new ArgumentException("Unknown rule type: + ruleType);");
            }
        }

        public List<SecurityAlerts> Analyse(List<LoginAttempts> attempts)// This method checks all the login attempts and gives back the alerts.
        {
            List<SecurityAlerts> allAlerts = new List<SecurityAlerts>(); // This code will hold every alert we find during login attempt, if there is none, it will give an emoty list back.

            if (attempts == null || attempts.Count == 0)
            {
                return allAlerts;
            }

            foreach (ISecurityRules rule in rules) // This code checks each rule one by one.
            {
                List<SecurityAlerts> found = rule.Evaluate(attempts);// In thus code, the current rule cchecks the data on its own.

                foreach (SecurityAlerts alert in found) // Thus code goes through each alert find by rule which later on get added in the main list and gets written in log file.
                {
                    allAlerts.Add(alert);

                    Logger.Instance.Log("ALERT", alert.ToString());
                }
            }

            return allAlerts;// returns all the alerts that are found.

        }
    }
}
