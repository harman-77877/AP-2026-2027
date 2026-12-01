using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using System.Data;

namespace AP_2026_27
{
    public class LoginManager // this class will connect the user(menu) to all the other classes.
    {
        private const string DefaultFileName = "login_dats.json"; 

        //ENCAPSULATION : used private fields, so only this class will change them.
        //These codes will use JSON files,runs security rules,have singleton (one shared logger),login data loaded from file,checaks alerts from last analysis.
        private FileManager fileManager = new FileManager();
        private SecurityAnalyzers analyzer = new SecurityAnalyzers();
        private Logger logger = Logger.Instance;

        private List<LoginAttempts> attempts = new List<LoginAttempts>();
        private List<SecurityAlerts> alerts = new List<SecurityAlerts>();
        private bool hasBeenAnalysed = false;
        private string loadedFileName = "";

        //===================== MAIN MENU LOOP =====================//

        public void Run() // this will start the orogram and keep showing the mneu and running showing options until the user picks 0 (Exit).
        {
            logger.Log("INFO", "Application started."); // this code records that the programa starts.
            bool running = true;

            while (running)
            {
                ShowMenu(); // shows menu and asks to choose from 0 -6.
                int choice = ReadMenuChoice("Select an option (0 - 6): ", 0, 6);

                try
                { 
                    switch (choice)// runs the method that matches the users menu choice.
                    {
                        case 1:
                            LoadData(); // reads JSON file.
                            break;
                        case 2:
                            Analyse(); // run the security rules.
                            break;
                        case 3:
                            Search(); // linear search by username / IP
                            break;
                        case 4:
                            Sort(); // bubble sort the data.
                            break;
                        case 5:
                            ShowReport(); //shoes full scurity report
                            break;
                        case 6:
                            ViewAll(); // lists every login attempt.
                            break;
                        case 0:
                            running = false; //ends with while loop.
                            break;
                    }
                }
                catch (Exception ex) // this code will stop the whole program and will shoe "ERROR" and logs it inetad.
                {
                    Console.WriteLine("Error: An unexpected error occured: " + ex.Message);
                    logger.Log("ERROR", "Unexpected error: " + ex.Message);
                }

                if(running) // this code will pause the program so the user can see the output before continuing the program.
                {
                    Console.WriteLine();
                    Console.Write("Press Enter to return to the menu...");
                    Console.ReadLine();
                }
            }

            // This code will runs when the loop ends. It will log the exit and tell user about log location.
            logger.Log("INFO", "Application closed.");
            Console.WriteLine();
            Console.WriteLine("Goodbye! Monitoring results were saved in " + logger.LogFileName);

        }
        
        // This code will print the main menu and adds  a status line showing what data is loaded.
        private void ShowMenu()
        {
            WriteHeader("LOGIN SECURITY MONITORING SYSTEM");

            if (attempts.Count == 0)
            {
                Console.WriteLine(" Status : no login data loaded");
            }
            else
            {
                string analysedText;
                if (hasBeenAnalysed)
                {
                    analysedText = "analysed, " + alerts.Count + " alerts(s)";
                }
                else
                {
                    analysedText = " not analysed yet ";
                }
                Console.WriteLine(" Status: " + attempts.Count + " attempts loaded from " + loadedFileName + "(" + analysedText + ")");
            }

            // Options the user can choose from menu.

            Console.WriteLine();
            Console.WriteLine(" 1. Load Login data (JSON)");
            Console.WriteLine(" 2. Analyse login activity");
            Console.WriteLine(" 3. Search login attempts");
            Console.WriteLine(" 4. Sort login data");
            Console.WriteLine(" 5. View security report");
            Console.WriteLine(" 6. View all login attempts");
            Console.WriteLine(" 0. Exit");
            Console.WriteLine();
        }

        //==================== 1. LOAD DATA ==========================//

        // This code will ask for a file name and loads the login attempts from using FileManger, and takes care of error of any kind safely.
        private void LoadData()
        {
            WriteHeader("LOAD LOGIN DATA");
            Console.WriteLine("Sample files:");
            Console.WriteLine("  - login_data.json  (main data)");
            Console.WriteLine("  - invalid_records_login_data.json(same bad records)");
            Console.WriteLine("  - malformed_login_data.json  (broken JSON)");
            Console.WriteLine();

            Console.Write("Enter a file name (press Entyer for " + DefaultFileName + "): ");
            string fileName = Console.ReadLine();

            // This code will be used to use default file if the user press ENTER.
            if (fileName == null || fileName.Trim() == "")
            {
                fileName = DefaultFileName;
            }
            fileName = fileName.Trim();

            try // FileManager will use this code to read the file and inly return the valid records.
            {
                List<LoginAttempts> loaded = fileManager.LoadLoginAttempts(fileName);

                if (loaded.Count == 0) // this will give output when the file opened and there was nothing valid .
                {
                    Console.WriteLine("ERROR: The file does not contain any valid login attempts.");
                    logger.Log("ERROR", "No valid login attempts in " + fileName + ".");
                    return;
                }
                // this will update the new data successfully by replacing it with old data when the new file is accepted.
                attempts = loaded;
                alerts = new List<SecurityAlerts>(); // olsdata would not match new data
                hasBeenAnalysed = false; // new data will get analysed again.
                loadedFileName = fileName;

                Console.WriteLine("Loaded " + loaded.Count + " valid login attempt(s) from " + fileName + ".");
                logger.Log("LOAD", "Loaded" + loaded.Count + "attempt(s) from " + fileName + ".");

                if (fileManager.Warnings.Count > 0) // show and log any bad records that were skipped.
                {
                    Console.WriteLine("WARNING: " + fileManager.Warnings.Count + " invalid record(s) were skipped: ");
                    foreach (string warning in fileManager.Warnings)
                    {
                        Console.WriteLine("  - " + warning);
                        logger.Log("WARNING", warning);
                    }
                }
            }
            catch (FileNotFoundException) // The catch code here will handle a different file problem with a message because of which the program does not crash because of a bad file.
            {
                Console.WriteLine("ERROR: File not found: " + fileName);
                logger.Log("ERROR", "File not found: " + fileName);
            }  
            catch (JsonException ex) // This code will show the JSNON file is broken or empty.
            {
                Console.WriteLine("ERROR : The file contains malformed JSON. " + ex.Message);
                logger.Log("ERROR", "Malformed Json in " + fileName);
            }
            catch (IOException ex) // This code will give message regarding any other problem in reading file.
            {
                Console.WriteLine("ERROR: The file could not be read. " + ex.Message);
                logger.Log("ERROR", "Could not read " + fileName + ": " + ex.Message);

            }
        }

        //============================ 2. ANALYSE ==========================//
        private void Analyse() // This code wil run every security rule on the loaded data( with SecurityAnalyzer) and shows a one-line summery of each alert found.
        {
            if (!IsDataLoaded())
            {
                return;
            }

            WriteHeader("ANALYSE LOGIN ACTIVITY");
            Console.WriteLine("Applying " + analyzer.Rules.Count + " security rules to " + attempts.Count + " login attempts...");
            logger.Log("Analysis", "Analysis started on " + attempts.Count + " attempts(s).");

            alerts = analyzer.Analyse(attempts); // the analyser in this cdoe checks attempts agaimst all rules and return the alerts. 
            hasBeenAnalysed = true;

            //Will show each alert found.
            Console.WriteLine();
            foreach (SecurityAlerts alert in alerts)
            {
                Console.WriteLine(" ALERT -> [" + alert.Severity + "] " + alert.RuleName + ": " + alert.Subject);
            }

            //Final summary message will show through this code.
            Console.WriteLine();
            if (alerts.Count == 0)
            {
                Console.WriteLine("Analysis complete: no suspicious activity found.");
            }
            else
            {
                Console.WriteLine("Analysis complete: " + alerts.Count + " suspicious activity alert(s) found.");
                Console.WriteLine("Choose option 5 to see the full security report with explanation.");
            }

            logger.Log("ANALYSIS", "Analysis complete: " + alerts.Count + " alert(s) found.");

        }
        //====================== 3.SEARCH ====================//

        private void Search() // This code will let user find all login attempts for one username or IP  address ande will show the resukts through using SearchManager.
        {
            if (!IsDataLoaded())
            {
                return;
            }

            //This code will show options for searh related to Username or IP address . If the user chooses nothing it will take the user back to menu.
            WriteHeader("SEARCH LOGIN ATTEMPTS (linear search)");
            Console.WriteLine(" 1. Search by username");
            Console.WriteLine(" 2.Search by IP address");
            Console.WriteLine(" 0. Back to main menu");
            Console.WriteLine();

            int choice = ReadMenuChoice("Select an option (0-2): ", 0, 2);
            if (choice == 0)
            {
                return;
            }

            List<LoginAttempts> results; // this code holds the matching attempts .
            string description;

            if (choice == 1)
            {
                // This code will let user search username.
                string username = ReadText("Enter the username to search for: ");
                results = SearchManager.SearchByUsername(attempts, username);
                description = "username '" + username + "'";
            }
            else
            {
                string ip = ReadText("Enter the IP address to search for (e.g. 192.168.1.10): ");

                if (!FileManager.IsValidIpAddress(ip))
                {
                    Console.WriteLine("ERROR: " + ip + "' is not a valid IPv4 address (example : 192.168.1.10).");
                    return;
                }
                results = SearchManager.SearchByIpAddress(attempts, ip);
                description = "IP address " + ip;
            }

            Console.WriteLine();
            if (results.Count == 0)
            {
                Console.WriteLine("No login attempts found for " + description + ".");

            }
            else
            {
                Console.WriteLine("Found " + results.Count + " login attemot(s) for " + description + ":");
                PrintAttempts(results);

                // will show complete results of successful or failed summary.
                int failed = CountFailed(results);
                Console.WriteLine("Successful: " + (results.Count - failed) + " Failed: " + failed);

            }
            logger.Log("SEARCH", "Searched by " + description + ": " + results.Count + "reaults(s).");
        }
        // ======================= 4. SORT ===================//
        private void Sort() // This code will let the user sort the data in 3 ways and display the result . (using bubble sort in SortManager)
        {
            if (!IsDataLoaded())
            {
                return;
            }

            WriteHeader("SORT LOGIN DATA (bubble sort)");
            Console.WriteLine(" 1. Sort by username (A-Z)");
            Console.WriteLine(" 2. Sort by date/time (oldest first)");
            Console.WriteLine(" 3. Sort users by number of failed attempts (most first)");
            Console.WriteLine(" 0. Back to main menu");
            Console.WriteLine();

            int choice = ReadMenuChoice("Select an option (0-3): ", 0, 3);

            //This code sort a copy of list  so the originak loaded order is kept.
            List<LoginAttempts> copy = new List<LoginAttempts>(attempts);

            if (choice == 1)
            {
                // Thus code will sort the username alphabetically.
                SortManager.SortByUsername(copy);
                Console.WriteLine();
                Console.WriteLine(" Login attempts sorted by username: ");
                PrintAttempts(copy);
                logger.Log("SORT", "Sorted login attempts by username.");
            }
            else if ( choice == 2)
            {
                // Thus code wil sort the time order by putting the oldesr attempts on first number.
                SortManager.SortByDate(copy);
                Console.WriteLine();
                Console.WriteLine("lOGIN attempts sorted by date/ time");
                PrintAttempts(copy);
                logger.Log("SORT", "Sorted login attempts by date/time.");
            }
            else if (choice == 3)
            {
                // Thus will checak the most failed counts of login attemots by users and put them onm first number
                Dictionary<string, int> failedCounts = GetFailedCountsByUser();

                List<string> usernames = new List<string>();
                foreach (var entry in failedCounts)
                {
                    usernames.Add(entry.Key);
                }

                SortManager.SortUserByFailures(usernames, failedCounts);

                Console.WriteLine();
                Console.WriteLine("Users sorted by number of failed attempts:");
                Console.WriteLine(" No. | Usernamwe | Failed attempts");
                Console.WriteLine(" --------------------------------");
                for (int i = 0; i < usernames.Count; i++)
                {
                    Console.WriteLine("  " + (i + 1) + ". " + usernames[i] + " | " + failedCounts[usernames[i]]);

                }
                logger.Log("SORT", "Sorted users by number of faield attempts.");

            }
        }
        //========================= 5. SECURITY REPORT ====================//

        private void ShowReport() // This code will show the full security report.
        {
            if (!IsDataLoaded())
            {
                return;
            }

            if (!hasBeenAnalysed) // this code will analyse the data if it is not analysed yet.
            {
                Console.WriteLine("WARNING: The data has not been analysed yet - running the analysis now.");
                Analyse();
            }

            //This code will check how many login attempts failed and how many different users.
            int failed = CountFailed(attempts);
            int uniqueUsers = GetFailedCountsByUser().Count;

            List<string> uniqueIps = new List<string>(); // It will add new IO address that is not in the list and sees how mnay different IP address are there.
            foreach (LoginAttempts attempt in attempts)
            {
                //Add each IP address only once.
                if (!uniqueIps.Contains(attempt.IpAddress))
                {
                    uniqueIps.Add(attempt.IpAddress);
                }
            }

            // Summary Section
            WriteHeader("SECURITY REPORT");
            Console.WriteLine("  Data File        : " + loadedFileName);
            Console.WriteLine("  Report generted  :" + DateTime.Now);
            Console.WriteLine("  Total attempts   :" + attempts.Count);
            Console.WriteLine("  Successful        :" + (attempts.Count - failed));
            Console.WriteLine("  Failed            :" + failed);
            Console.WriteLine("  Unique users      :" + uniqueUsers);
            Console.WriteLine("  Unique IPs        :" + uniqueIps.Count);
            Console.WriteLine("  Alerts raised     :" + alerts.Count);

            foreach (ISecurityRules rule in analyzer.Rules) // shows alerts and tells why it  is flagged.
            {
                Console.WriteLine();
                Console.WriteLine("--- " + rule.GetName() + " --");
                Console.WriteLine("  Rule: flag " + rule.GetDescription() + ".");

                int shown = 0; // this code will count the alerts printed for this rule.
                foreach (SecurityAlerts alert in alerts)
                {
                    if (alert.RuleName == rule.GetName())// only prints the learn that belong to this rule.
                    {
                        shown++;
                        Console.WriteLine(" " + shown + ". [" + alert.Severity + "] " + alert.Subject);
                        Console.WriteLine("     Why flagged: " + alert.Reason);

                    }
                }

                if (shown == 0)
                {
                    Console.WriteLine(" No actib=vity flagged by this rule.");
                }
            }
            logger.Log("REPORT", "Security repor viewes (" + alerts.Count + "alerts(s)).");
        }

        // ========================= 6.VIEW ALL =========================//

        private void ViewAll() // This code will print every loaded login attempt in its original order.
        {
            if (!IsDataLoaded())
            {
                return;
            }

            WriteHeader("ALL LOGIN ATTEMPTS");
            PrintAttempts(attempts);
        }

        //================= HELPER METHODS ======================//

        private int ReadMenuChoice(string prompt, int min, int max) // Used small method that will be used by bigger methods to stop writing the same code again and again.
        {
            while (true)
            {
                Console.Write(prompt); // this code will show thhe question to the user and read what they type.
                string input = Console.ReadLine();

                if (input == null) // no more input
                {
                    return min;
                }

                int choice;// This code will try to turn number into text and will also check if the number is between min or max.
                if (int.TryParse(input, out choice) && choice >= min && choice <= max)
                {
                    return choice;
                }

                Console.WriteLine("ERROR: '" + input + "' is not valid. Please enter a number from " + min + " to " + max + "."); // this will display that the input is wrong.
            }
        }
        private string ReadText(string prompt) // This code will ask the user to type text and keeps asking until they type something that is not blank whihc will be used for searching.
        {
            while (true) 
            {
                Console.Write(prompt); // shows and read the answer.
                string input = Console.ReadLine();

                if (input == null)
                {
                    return "";
                }

                if (input.Trim() != "") // This code will remove spaces from start and end.
                {
                    return input.Trim();
                }

                Console.WriteLine("ERROR: This cannot be blank. Please try again.");

            }
        }

        private bool IsDataLoaded() // This code checks if any login data has been loaded.
        {
            if (attempts.Count == 0) // this wil show that there is no login date for which we have used attempts.count which tells how many login attempts are in the list.
            {
                Console.WriteLine("WARNING : No login data is loaded. Please choose option 1 first.");
                return false;
            }

            return true; 
        }
        private int CountFailed(List<LoginAttempts> list) // This code will show how many attempts in a alist failed abd return the number.
        {
            int failed = 0; 
            foreach (LoginAttempts attempt in list) // count starts from 0 and look at every attempt in list at one time.
            {
                if (!attempt.IsSuccessful())
                {
                    failed++;
                }
            }
            return failed;
        }

        private Dictionary<string, int> GetFailedCountsByUser() // This cdeo will build a dictionary that will link each username to the number of failed logins that user had.
        {
            Dictionary<string, int> failedCounts = new Dictionary<string, int>(); 

            foreach (LoginAttempts attempt in attempts)
            {
                string username = attempt.Username.ToLower(); // used this code so the same user could be identifies even if it written in "HARMAN" Or "harman".

                if (!failedCounts.ContainsKey(username))
                {
                    failedCounts[username] = 0;
                }

                if (!attempt.IsSuccessful()) // This code will add 1 to user's count if the login failed.
                {
                    failedCounts[username]++;
                }
            }
            return failedCounts; // returns the finished dictionary.
        }

        private void WriteHeader(string title) // This will give the heading for the report based on.
        {
            Console.WriteLine();
            Console.WriteLine("=========================================");
            Console.WriteLine("  " + title);
            Console.WriteLine("=========================================");
        }

        private void PrintAttempts(List<LoginAttempts> list) // this code prints a list of login attempts as a numbered table.
        {
            Console.WriteLine();
            Console.WriteLine(" No. | Date/Time | Username | IP Address | Result"); // this code prints column headings and a line under them.
            Console.WriteLine(" -----------------------------------------");

            for (int i = 0; i < list.Count; i++) // prints each attempt on its own line.
            {
                Console.WriteLine(" " + (i + 1) + ". " + list[i]); // Print the row number and the login attempt which get converted into text.
            }

            Console.WriteLine();
        }
    }
}
