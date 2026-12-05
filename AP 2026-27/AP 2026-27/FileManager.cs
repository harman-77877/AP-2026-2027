using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace AP_2026_27
{
    /// <summary>
    /// This class will load the login data from the JSON file and checks each record before it is used.
    /// Any kind of bad records such as missing data, wrong IP or unknown results are skipped which gives a 
    /// message that gets added in the warnings list for the user to see what is skipped.
    /// </summary>
    public class FileManager
    {
        public List<string> Warnings { get; private set; } 

        public FileManager() // This code start with an empty warnings list so it is ready to use.
        {
            Warnings = new List<string>();
        }
        
        /// <summary>
        /// This is a generic method that reads a JSON file and turns it into a list of any type of object.
        /// </summary>
  
        public List<T> LoadFromJson<T>(string fileName) 
        {
            string json = File.ReadAllText(fileName); 

            List<T> items = JsonSerializer.Deserialize<List<T>>(json); 

            if (items == null) 
            {
                items = new List<T>();
            }

            return items;

        }
        
        /// <summary>
        /// This code loads the login attempts and keeps only those ones that pass the checks.
        /// </summary>
        
        public List<LoginAttempts> LoadLoginAttempts(string fileName) 
        {
            Warnings.Clear(); // will remove the old warnings to see warnings for this file only.

            List<LoginAttempts> records = LoadFromJson<LoginAttempts>(fileName); 
            List<LoginAttempts> validAttempts = new List<LoginAttempts>(); 

            for (int i = 0; i < records.Count; i++) // goes through record one by one. 
            {
                string problem = CheckAttempt(records[i]);

               if (problem == "") 
               {
                   validAttempts.Add(records[i]);
                }
               else 
               {
                    Warnings.Add("Record " + (i + 1) + " skipped: " + problem);
               }

            }

            return validAttempts;
        }

        /// <summary>
        /// This checks a record for missing or wrong data.It will retunr an empty message if the record is fine.
        /// </summary>
        
        public static string CheckAttempt(LoginAttempts attempt) 
        {
            if (attempt == null) 
            {
                return "the record is empty.";
            }

            if (attempt.Username == null || attempt.Username.Trim() == "") 
            {
                return "username is missing.";
            }

            if (attempt.DateTime == null || attempt.DateTime.Trim() == "") 
            {
                return "DateTime is missing";
            }

            DateTime time;
            if (!DateTime.TryParse(attempt.DateTime, out time)) 
            {
                return "timestamp '" + attempt.DateTime + " ' is not valid date/time. ";
            }

            if (attempt.IpAddress == null || attempt.IpAddress.Trim() == "") 
            {
                return "IP address is missing.";
            }

            if (!IsValidIpAddress(attempt.IpAddress)) 
            {
                return "IP address '" + attempt.IpAddress + "' is not a valid IPv4 address .";
            }

            if (attempt.Result == null || attempt.Result.Trim() == "")
            {
                return " result is missing (it must be Success or Failed).";
            }

            string result = attempt.Result.TrimEnd().ToLower();
            if (result != "success" && result != "failed")
            {
                return "result '" + attempt.Result + "' must be Success or Failed.";
            }

            return "";
        }

        /// <summary>
        /// Checks if the IPaddress has 4 parts of its number (for ex :192.168.1.10) and that each IP address is between 0 - 25.
        /// </summary>
    
        public static bool IsValidIpAddress(string ipAddress) 
        {
            if (ipAddress == null || ipAddress.Trim() == "")
            {
                return false;
            }

            string[] parts = ipAddress.Trim().Split('.');

            if (parts.Length != 4)
            {
                return false;
            }

            foreach (string part in parts)// Checks each part one by one makes sure each part must be 1 to 3 characters long.
            {
                if (part.Length == 0 || part.Length > 3)
                {
                    return false;
                }


                foreach (char c in part)// each character must be from 0 to 9.
                {
                    if (c < '0' || c > '9')
                    {
                        return false;
                    }
                }

                int value = int.Parse(part); // change text into number and check if it is more than 255.
                if (value > 255)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
