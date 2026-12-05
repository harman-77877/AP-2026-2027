using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This class wil let the user search the login attempts by username or IP address.
    /// It uses linear search that checks on each attempt one by one until it has looaked at them all from start to end.
    /// </summary>
    public static class SearchManager 
    {
        /// <summary>
        /// This will find every login attempt made by a single user.
        /// </summary>
       
        public static List<LoginAttempts> SearchByUsername(List<LoginAttempts> attempts, string username) 
        {
            List<LoginAttempts> results = new List<LoginAttempts>(); // This code will create an empty list that holds the result of the search.

            if (attempts == null || username ==null || username.Trim() == "") 
            {
                return results;
            }

            string target = username.Trim().ToLower();

            for (int i = 0;  i < attempts.Count; i++) 
            {
                if (attempts[i].Username.ToLower() == target) // This code will check if the username of the login attempt is the same we are looking for.
                {
                    results.Add(attempts[i]); // if the username matches, the attempt will get added to the results list.
                }
            }

            return results; 
        }

        /// <summary>
        /// This will fins every login attempt done by an IP address.
        /// </summary>
       
        public static List<LoginAttempts> SearchByIpAddress(List<LoginAttempts> attempts, string ipAddress) 
        {
            List<LoginAttempts> results = new List<LoginAttempts>(); // Thi code will hold all the matching login attempts from IpAddress.

            if (attempts == null || ipAddress == null || ipAddress.Trim()== "") 
            {
                return results; 
            }

            string target = ipAddress.Trim();

            for (int i = 0; i < attempts.Count; i++) 
            {
                if (attempts[i].IpAddress == target) // This code checks the targeted IP Address we are looking for. 
                {
                    results.Add(attempts[i]); // the attempt will get added in the list if it matches.
                }
            }
            return results; 
        }
    }
}
