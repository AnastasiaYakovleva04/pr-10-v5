using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using yakovleva_pr10_v5.Models;
using static yakovleva_pr10_v5.Models.Note;

namespace yakovleva_pr10_v5
{
    public class Logger
    {
        private static Logger _instance;
        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new Logger();
                return _instance;
            }
        }

        public ObservableCollection<Note> Logs { get; private set; }

        private Logger()
        {
            Logs = new ObservableCollection<Note>();
            Logs.Add(new Note("Приложение запущено", LogStatus.Info));
        }
        public void Add(string message, LogStatus status = LogStatus.Info)
        {
            Logs.Add(new Note(message, status));
        }
        public void SaveToFile(string path)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(path))
                {
                    foreach (var log in Logs)
                        sw.WriteLine($"[{log.Timestamp:yyyy-MM-dd HH:mm:ss}] [{log.Status}] {log.Message}");
                }
            }
            catch (Exception ex)
            {
                Logs.Add(new Note($"Не удалось сохранить профиль: {ex.Message}", Note.LogStatus.Error));
            }
        }
    }
}
