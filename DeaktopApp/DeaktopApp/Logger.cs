using System;
using System.Collections.Generic;
using System.Text;

namespace DeaktopApp
{
    internal class Logger
    {
        private static string filename = "log.txt";
        public static void log(string message)
        {
            using (StreamWriter writer = new StreamWriter(filename, true))
            {
                DateTime datetime = DateTime.Now;
                string newmsg = datetime + " " + message;
                writer.WriteLine(newmsg);
            }
        }
    }
}
