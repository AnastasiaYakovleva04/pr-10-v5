using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yakovleva_pr10_v5.Models
{
    public class Note
    {
        public enum LogStatus { Info, Error, Warning}


        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Message { get; set; }
        public LogStatus Status { get; set; }

        public Note(string message, LogStatus status)
        {
            Message = message;
            Status = status;
        }
    }
}
