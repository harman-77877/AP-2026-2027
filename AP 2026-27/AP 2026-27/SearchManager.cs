using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public static class SearchManager 
    {
        public static List<LoginAttempts> SearchByUsername(List<LoginAttempts> attempts, string username) // This method will search all the login attempts that matches the username.
        {
            List<LoginAttempts> results = new List<LoginAttempts>(); // This code will create an empty list that holds the result of the search.

            if (attempts == null || username ==null || username.Trim() == "") // This code checks of the list is null/empty or the username is null/empty. Incase if it is null/empty it will return the empty list.
            {
                return results; // This code returns the empty list.
            }

            string target = username.Trim().ToLower();

            for (int i = 0;  i < attempts.Count; i++) // The for loop will go through all the login attempts from the first one to last one.
            {
                if (attempts[i].Username.ToLower() == target) // This code will check if the username of the login attempt is the same we are looking for.
                {
                    results.Add(attempts[i]); // if the username matches, the attempt will get added to the results list.
                }
            }

            return results; // Shows the matching list.
        }

        public static List<LoginAttempts> SearchByIpAddress(List<LoginAttempts> attempts, string ipAddress) // This method will search all the login attempts that matches the IpAddress that is entered.
        {
            List<LoginAttempts> results = new List<LoginAttempts>(); // Thi code will hold all the matching login attempts from IpAddress.

            if (attempts == null || ipAddress == null || ipAddress.Trim()== "") // This code checks if the list is null/empty or the IpAddress is entered or not.
            {
                return results; // This code will return the empty list if there is nothing to search.
            }

            string target = ipAddress.Trim(); //This code removed any extra spaces from the start and end of the IP Address.

            for (int i = 0; i < attempts.Count; i++) // This for loop goes through all the login attempt from first to last.
            {
                if (attempts[i].IpAddress == target) // This code checks the targeted IP Address we are looking for. 
                {
                    results.Add(attempts[i]); // the attempt will get added in the list if it matches.
                }
            }
            return results; // Shows the matched list.
        }
    }
}
