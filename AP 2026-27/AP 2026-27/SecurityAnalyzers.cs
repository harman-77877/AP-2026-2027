using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This class will run all the security rules on the login data and collects every alert the rules find.
    /// </summary>
    public class SecurityAnalyzers
    {
        private List<ISecurityRules> rules = new List<ISecurityRules>(); 

        public SecurityAnalyzers() // This code runs when new SecurityAnalyzer object is created.
        {
        
            rules.Add(CreateRule("RepeatedFailures"));
            rules.Add(CreateRule("SuccessAfterFailures"));
            rules.Add(CreateRule("HighVolumeIp"));
        }

        public List<ISecurityRules> Rules // This code lets other class see the rules and gives back the list of rules.
        {
            get { return rules; }
        }

        /// <summary>
        /// This is factory pattern ( CreateRule) that will make each rule and write each alert to the log file.
        /// It will throw aan error for an unknown rule name using exception handling.
        /// </summary>
      
        public static ISecurityRules CreateRule(string ruleType) 
        {
            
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
        /// <summary>
        /// This code will run every rule on the login attempts and will return all the alerts in a list.
        /// </summary>
       

        public List<SecurityAlerts> Analyse(List<LoginAttempts> attempts)
        {
            List<SecurityAlerts> allAlerts = new List<SecurityAlerts>();

            if (attempts == null || attempts.Count == 0)
            {
                return allAlerts;
            }

            foreach (ISecurityRules rule in rules) 
            {
                List<SecurityAlerts> found = rule.Evaluate(attempts);

                foreach (SecurityAlerts alert in found) // Thus code goes through each alert find by rule which later on get added in the main list and gets written in log file.
                {
                    allAlerts.Add(alert);

                    Logger.Instance.Log("ALERT", alert.ToString());
                }
            }

            return allAlerts;

        }
    }
}
