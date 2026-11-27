using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public interface ISecurityRules
    {
        string GetName(); // Every rule needs a GetName method that return its name as text.

        string GetDescription(); // Every rule needs a GetDescription method that returns a shoert explanantion.

        List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts); // This method takes a list of login attempts, if any suspicious activities occurs it gives back the alert. If nothin is find it will return empty list.
    }
}
