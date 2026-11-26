using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class SecurityAlerts // This class will store suspicious rule that it will found and reason as well.
    {
        public string RuleName { get; private set; } // which rule found it
        public string Subject { get; private set; } // which subjcet refers to who and what ip address
        public string Severity { get; private set; } //whihc severity level it is, low , medium or high
        public string Reason { get; private set; } //Why it was flagged

        public SecurityAlerts(string ruleName, string subject, string severity,string reason) 
        
        {
            RuleName = ruleName;
            Subject = subject;
            Severity = severity;
            Reason = reason;
        }

        public override string ToString()
        {
            return "[" + Severity + "]" + RuleName + " - " + Subject + ": " + Reason;
        }
    }

}
