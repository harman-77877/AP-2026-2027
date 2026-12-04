using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    ///  Stores the login attempt from the JSON file and saves username, date/time, IP address and result.
    /// </summary>
    /// <remarks>  
    /// Stores the username, DateTime, IpAddress and result of the login attempt.
    /// </remarks>

    public class LoginAttempts // Public login attempt class so other classes can access it.
    {
       
        public string Username { get; set; } 
        public string DateTime { get; set; } 
        public string IpAddress { get; set; }
        public string Result { get; set;} 

        //----------------------------------Constructor No 1-----------------------------------//

        public LoginAttempts() // Empty constructor to get used by the JSON file when it reads the file .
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

        /// <summary>
        /// This turns the DateTime text into real DateTime format so data can be compared.
        /// </summary>
        
        public DateTime GetTime() // Method used to get the correct time when user do login attempt.
        {
            System.DateTime time;
            System.DateTime.TryParse(DateTime, out time);
            return time;
        }

        //-------------------------------Is Successful Method------------------------------//

        /// <summary>
        /// This method checks if this login attempt was successful.
        /// </summary>
        
        
        public bool IsSuccessful() // This method is used to see if the login attempt succed or not
        {
            if (Result == null)
            {
                return false;
            }
            return Result.Trim().ToLower() == "success"; //This code helps to tell if the code succeeds
        }
        
        //-------------------------------ToString Method----------------------------------//

        /// <summary>
        /// This method shows the login attempt in text which includes data, surname , IP Address and results .
        /// </summary>
        
        public override string ToString()
        {
            string resultText; 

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
