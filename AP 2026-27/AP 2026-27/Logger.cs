using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP_2026_27
{
    /// <summary>
    /// This class writes to a TXT log file n which it tells what happened such as regarding to loadind data, alerts, errors.
    /// It also uses the singleton pattern, so the whole program shoares onelogger and writes to the same log file.
    /// </summary>
    public class Logger // starts the logger class(Singleton).
    {
      
        private static Logger instance; // this code is used to hold one instance of the logger class.
        private string logFile = "security_log.txt";

        private Logger() // This private logger will not be used by any other class to make a new logger.
        { 
        }

        /// <summary>
        /// This private constructor give access to the one shared logger . It will get created when needed.
        /// </summary>

        public static Logger Instance // This code will be used to get the logger.
        {
            get 
            {
                if (instance == null)
                {
                    instance = new Logger();
                }

                return instance;
            }
        }

        public string LogFileName 
        {
            get { return logFile; }
        }


        public void Log(string category, string message) // This code will be used to write to the time, a category and a message in log file.
        {
            try
            {
                File.AppendAllText(logFile, DateTime.Now + "[" + category + "]" + message + "/n"); 
            }
            catch (IOException ex)
            {
                Console.WriteLine("Warning : Could not write to the log file." + ex.Message);
            }
        }       
    }
}
