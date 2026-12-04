using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This class represents a security alert created when a rule finds a problem.
    /// </summary>
    /// <remarks>
    /// It stores the rule name, the user or IP address (flagged), the severity level of aleert and the reason to flag it.
    /// </remarks>
    public class SecurityAlerts 
    {
        public string RuleName { get; private set; } 
        public string Subject { get; private set; } 
        public string Severity { get; private set; } 
        public string Reason { get; private set; } 


        public SecurityAlerts(string ruleName, string subject, string severity,string reason) // A constructor to create a new security alert with the rule name, subject, severity and reason.
        
        {
            RuleName = ruleName;
            Subject = subject;
            Severity = severity;
            Reason = reason;
        }

        public override string ToString() // This code will show the alert in reading format.
        {
            return "[" + Severity + "]" + RuleName + " - " + Subject + ": " + Reason;
        }
    }

}
