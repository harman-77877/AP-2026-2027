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
    public class FileManager
    {
        public List<string> Warnings { get; private set; } // This code will make list of messages about the bad records(missng username, wrong date , wrong IP....) that were skipped

        public FileManager() // This code start with an empty warnings list so it is ready to use.
        {
            Warnings = new List<string>();
        }

        public List<T> LoadFromJson<T>(string fileName) // this code have Generic method which can load any kind of list from JSON file as well as login attempts.
        {
            string json = File.ReadAllText(fileName); // reads text in file

            List<T> items = JsonSerializer.Deserialize<List<T>>(json); // this changes JSON file text into list of object that the program can use.

            if (items == null) 
            {
                items = new List<T>();
            }

            return items;

        }
        
        public List<LoginAttempts> LoadLoginAttempts(string fileName) // this code will load the login attempt and gives back the good ones only.
        {
            Warnings.Clear(); // will remove the old warnings to see warnings for this file only.

            List<LoginAttempts> records = LoadFromJson<LoginAttempts>(fileName); // reads records from file
            List<LoginAttempts> validAttempts = new List<LoginAttempts>(); // this will keep the valid attempts record in file.

            for (int i = 0; i < records.Count; i++) // goes through record one by one. 
            {
                string problem = CheckAttempt(records[i]);

               if (problem == "") // gives empty answer which is fine.
               {
                   validAttempts.Add(records[i]);
                }
               else // when finds problem saves it in warning.
               {
                    Warnings.Add("Record " + (i + 1) + " skipped: " + problem);
               }

            }

            return validAttempts; // sends bcak the valid records.
        }

        public static string CheckAttempt(LoginAttempts attempt) // checks one record at time to confirm if the details are correct.
        {
            if (attempt == null) // checks if the record is empty.
            {
                return "the record is empty.";
            }

            if (attempt.Username == null || attempt.Username.Trim() == "") // chceks username
            {
                return "username is missing.";
            }

            if (attempt.DateTime == null || attempt.DateTime.Trim() == "") // cheacks date and time
            {
                return "DateTime is missing";
            }

            DateTime time;
            if (!DateTime.TryParse(attempt.DateTime, out time)) // cheacks if theh date time is real if not then false.
            {
                return "timestamp '" + attempt.DateTime + " ' is not valid date/time. ";
            }

            if (attempt.IpAddress == null || attempt.IpAddress.Trim() == "") // checks IP.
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

        public static bool IsValidIpAddress(string ipAddress) // checak for an IP Address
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

            foreach (string part in parts)// Checks each part one by one.makes sure each part must be 1 to 3 characters long.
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

                int value = int.Parse(part); // change thext into number and check if it is more than 255.
                if (value > 255)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
