using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace SrvTicket
{
    [RunInstaller(true)]
    public partial class Service1 : ServiceBase
    {
        // int SchaduleTime = Convert.ToInt32(ConfigurationSettings.AppSettings["ThreadTime"]);

        private System.Timers.Timer _timer;
        private readonly string _filePath = @"C:\sample.txt";
        private readonly int _intervalMinutes; // Dalam menit, lebih masuk akal daripada milidetik kecil
        public Thread Worker = null;

        public Service1()
        {
            InitializeComponent();
            // Baca interval dari app.config, default 1 menit jika tidak ada/tidak valid
            string intervalStr = ConfigurationManager.AppSettings["ThreadTime"];
            if (!int.TryParse(intervalStr, out _intervalMinutes) || _intervalMinutes <= 0)
            {
                _intervalMinutes = 1; // default 1 menit
            }
        }

        protected override void OnStart(string[] args)
        {
            // Buat timer dengan interval dalam milidetik
            _timer = new System.Timers.Timer(_intervalMinutes * 60 * 1000);
            _timer.Elapsed += Timer_Elapsed;
            _timer.AutoReset = true; // Ulangi terus
            _timer.Enabled = true;

            WriteEventLog("Service started successfully.");
        }
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                string message = $"Windows Service is called on {DateTime.Now:dd/MM/yyyy hh:mm:ss tt}";

                // Append ke file (thread-safe)
                File.AppendAllText(_filePath, message + Environment.NewLine);
                OpenNotepadWithFile();


            }
            catch (Exception ex)
            {
                WriteEventLog($"Error writing to file: {ex.Message}");
            }
        }

        private void OpenNotepadWithFile()
        {
            try
            {
                // Jalankan notepad.exe dengan parameter path file
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "notepad.exe",
                    Arguments = _filePath,
                    UseShellExecute = true,           // Penting agar bisa interaksi desktop
                    CreateNoWindow = true
                };

                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                WriteEventLog($"Gagal membuka Notepad: {ex.Message}");
            }
        }



        private void WriteEventLog(string message)
        {
            string source = "SrvT_Service";
            string log = "Application";

            try
            {
                if (!EventLog.SourceExists(source))
                {
                    EventLog.CreateEventSource(source, log);
                }

                EventLog.WriteEntry(source, message, EventLogEntryType.Information);
            }
            catch
            {
                // Silent fail - agar service tidak crash karena logging
            }
        }




        protected override void OnStop()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }

            WriteEventLog("Service stopped successfully.");
        }
    }
}
