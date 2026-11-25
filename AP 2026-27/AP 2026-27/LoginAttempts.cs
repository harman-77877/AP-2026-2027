using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class LoginAttempts // Public login attempt class so other classes can access it.
    {
        // Properties of the login attempt class to save the username, date and time, Ip address and result
        public string Username { get; set; } // String username to store the username.
        public string DateTime { get; set; } // String DateTime to store the date and time.
        public string IpAddress { get; set; }// String IpAddress to store the IP address.
        public string Result { get; set;} // String Result to store te result of the result.
    }
}
