using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This class sorts the login attempts by username or date, sand sorts the users by the times they failed to get access.
    /// It aslo used bubble sort which comapres two items next toeach other and swaps them if
    /// they are in wrong order, until the whole list is sorted.
    /// </summary>
    public static class SortManager
    {
        /// <summary>
        /// This code sorts the login attempts by username from A - Z.
        /// </summary>
        
        public static void SortByUsername(List<LoginAttempts> attempts)
        {
            if (attempts == null) 
            {
                return; 
            }

            for (int i =0; i < attempts.Count - 1; i++) 
            {
                for (int j = 0; j <attempts.Count - i - 1; j++) 
                {
                    string first = attempts[j].Username.ToLower(); // These code gets the first username and next username in lowercase.
                    string second = attempts[j + 1].Username.ToLower(); 

                    if (first.CompareTo(second) > 0) 
                    {
                        LoginAttempts temp = attempts[j]; // saves the first attempt in temporary variable
                        attempts[j] = attempts[j + 1]; // moves second attempt to first place.
                        attempts[j + 1] = temp; // this code puts the saved first attempt into second position.
                    } 
                }
            }
        }
        /// <summary>
        /// This code sorts the login attempts by date and time.
        /// </summary>
        
        public static void SortByDate(List<LoginAttempts> attempts) 
        {
            if (attempts == null)
            {
                return;
            }
            
            for (int i = 0; i < attempts.Count - 1; i++)
            {
                for (int j = 0; j < attempts.Count - i - 1; j++)
                {
                    if (attempts[j].GetTime().CompareTo(attempts[j + 1].GetTime()) > 0) 
                    {
                        LoginAttempts temp = attempts[j];  // this keeps the login saved temporarily.
                        attempts[j] = attempts[j + 1]; // This will move the older attempt forward.
                        attempts[j + 1] = temp; // Puts the saved username after them.

                    }
                }
            }
        }
        /// <summary>
        /// This method will sort the user so the one with lost login attempt fails comes first.
        /// </summary>
   
        public static void SortUserByFailures(List<string> username, Dictionary<string, int> failedCounts) // This code sorts usernames sp the user with the most failed attempts is at first place.
        {
            if (username == null || failedCounts == null) 
            {
                return; 
            }

            for (int i = 0; i < username.Count - 1; i++) // This code runs one full pass though teh usernames each time.
            {
                for (int j = 0; j < username.Count - i -1; j++)
                {
                    int firstCount = failedCounts[username[j]]; // This code helps to get the number of failed attempts for the present user.
                    int secondCount = failedCounts[username[j + 1]]; // This code helps to get the number of failed attempts for the next user.

                    if (firstCount < secondCount) // Checks if the next user have more failures.Stores the first username temporarily, moves the second username to first position and puts the stored username into second position to complete swap.
                    {
                        string temp = username[j]; 
                        username[j] = username[j + 1]; 
                        username[j + 1] = temp; 
                    }
                }
            }
        }
    }
}
