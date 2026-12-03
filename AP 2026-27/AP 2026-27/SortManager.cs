using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public static class SortManager
    {

        public static void SortByUsername(List<LoginAttempts> attempts)
        {
            if (attempts == null) // This code checks if the list is empty
            {
                return; 
            }

            for (int i =0; i < attempts.Count - 1; i++) //The outer loop makes one full pass through the list each time it runs.
            {
                for (int j = 0; j <attempts.Count - i - 1; j++) // The inner loop compares each pair of neighbours.
                {
                    string first = attempts[j].Username.ToLower(); // These code gets the first username and next username in lowercase.
                    string second = attempts[j + 1].Username.ToLower(); 

                    if (first.CompareTo(second) > 0) // CompareTo gives a number above 0 to check if first comes after second username alphabet.
                    {
                        LoginAttempts temp = attempts[j]; // saves the first attempt in temporary variable
                        attempts[j] = attempts[j + 1]; // moves second attempt to first place.
                        attempts[j + 1] = temp; // this code puts the saved first attempt into second position.
                    } 
                }
            }
        }
        public static void SortByDate(List<LoginAttempts> attempts) // This method will sort the login attempts by date and time.
        {
            if (attempts == null)
            {
                return;
            }
            
            for (int i = 0; i < attempts.Count - 1; i++)
            {
                for (int j = 0; j < attempts.Count - i - 1; j++)
                {
                    if (attempts[j].GetTime().CompareTo(attempts[j + 1].GetTime()) > 0) // CompareTo gives a number above 0 if the first date is later than later one
                    {
                        LoginAttempts temp = attempts[j]; 
                        attempts[j] = attempts[j + 1];
                        attempts[j + 1] = temp;

                    }
                }
            }
        }
        public static void SortUserByFailures(List<string> username, Dictionary<string, int> failedCounts) // This code sorts usernames sp the user with the most failed attempts is at first place.
        {
            if (username == null || failedCounts == null) // This code checks if the username list or the failed attempt counts are missing
            {
                return; //Stops the method on time to prevent crash.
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
