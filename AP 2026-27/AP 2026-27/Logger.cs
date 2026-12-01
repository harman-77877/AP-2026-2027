using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    public class Logger // starts the logger class(Singleton).
    {
        private static Logger instance; // this code is used to hold one instance of the logger class.
        private string logFile = "security_log.txt"; // Here is the name of  log file that will store the security log.
        
        private Logger() //Private constructor to prevent instatiliation of the class from outside.
        { 
        }

        public static Logger Instance // This code will be used to get the logger.
        {
            get // The code in the get method willl check if theinstance is null, if it is null it will create a new instance of the logger.
            {
                if (instance == null)
                {
                    instance = new Logger();
                }

                return instance;
            }
        }

        public string LogFileName // Other classes can read the log file.
        {
            get { return logFile; }
        }

        public void Log(string category, string message) // This code will be used to write to the log file.
        {
            try
            {
                File.AppendAllText(logFile, DateTime.Now + "[" + category + "]" + message + "/n"); // This code will add date and time, category and message at the end of the log file. It will make a new file if it does not exist.
            }
            catch (IOException ex)
            {
                Console.WriteLine("Warning : Could not write to the log file." + ex.Message); // shows warning about log file but would not crash.
            }
        }       
    }
}
