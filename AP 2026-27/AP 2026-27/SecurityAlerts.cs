using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class SecurityAlerts
    {
        public string RuleName { get; private set; }
        public string Subject { get; private set; }
        public string Severity { get; private set; }
        public string Reason { get; private set; }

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
