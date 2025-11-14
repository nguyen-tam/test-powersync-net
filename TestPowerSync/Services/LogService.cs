using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace TestPowerSync.Services
{
    public class LogService
    {
        private static LogService _instance;
        public static LogService Instance => _instance ??= new LogService();

        public ObservableCollection<string> Logs { get; } = new ObservableCollection<string>();

        private int _maxLogs = 1000; // Giới hạn số dòng log để tránh chiếm quá nhiều bộ nhớ

        public void Log(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            // Thêm timestamp vào log
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            var logEntry = $"[{timestamp}] {message}";

            // Thêm vào collection (thread-safe bằng cách sử dụng Dispatcher nếu cần)
            App.Current?.Dispatcher.Invoke(() =>
            {
                Logs.Add(logEntry);

                // Giữ log không vượt quá _maxLogs
                while (Logs.Count > _maxLogs)
                {
                    Logs.RemoveAt(0);
                }
            });
        }

        public void Clear()
        {
            App.Current?.Dispatcher.Invoke(() =>
            {
                Logs.Clear();
            });
        }
    }
}
