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

        //----------------------------------Constructor No 1-----------------------------------//

        public LoginAttempts()
        {

        }

        //-------------------------------Constructor No 2---------------------------------------//

        public LoginAttempts(string username, string datetime, string ipAddress, string result)
        {
            Username = username;
            DateTime = datetime;
            IpAddress = ipAddress;
            Result = result;

        }

        //-------------------------------GetTime Method---------------------------------------//

        public DateTime GetTime() // Method used to get the correct time when user do login attempt.
        {
            System.DateTime time;
            System.DateTime.TryParse(DateTime, out time);
            return time;
        }

        //-------------------------------Is Successful Method------------------------------//
        
        public bool IsSuccessful() // This method is used to see if the login attempt succed or not
        {
            if (Result == null)
            {
                return false;
            }
            return Result.Trim().ToLower() == "success"; //This code helps to tell if the code succeds
        }
        
        //-------------------------------ToString Method----------------------------------//

        public override string ToString()
        {
            string resultText; //This code shows if the login attempt succeded or not.

            if (IsSuccessful())
            {
                resultText = "Success";
            }
            else
            {
                resultText = "Failed";
            }
            return GetTime() + " | " + Username + " | " + IpAddress + " | " + resultText;  // This code shoows the username, ipaddress,
        }

    }
}
