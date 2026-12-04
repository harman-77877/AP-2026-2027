using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This interface if for secuirity rules . Each rule class will implement this interface. Every rule also needs to have a name, description and an evaluate method that takes a list of login attempts and returns a list of security alerts.
    /// </summary>
    
    public interface ISecurityRules
    {
        string GetName(); 

        string GetDescription(); 

        List<SecurityAlerts> Evaluate(List<LoginAttempts> attempts); 
    }
}
