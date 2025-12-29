using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TickNoteViewer
{
    class Program
    {
        static string filePath = @"C:\sample.txt";           // Path file log Anda
        static int intervalSeconds = 30;                     // Buka ulang setiap 30 detik (ubah sesuai interval service)



        static void Main(string[] args)
        {

      
            OpenNotepad();
           
            // Loop: buka ulang setiap interval (agar refresh isi file)
            while (true)
            {
                Thread.Sleep(intervalSeconds * 1000);
                OpenNotepad();
            }
          
        }

     


        static void OpenNotepad()
        {
            Process[] processes = Process.GetProcessesByName("notepad");

            try
            {
                
                Process.Start("notepad.exe", filePath);
                string namaKomputer = Environment.MachineName;
                //Console.WriteLine("Nama komputer: " + namaKomputer);





            }
            catch (Exception ex)
            {
               // Console.WriteLine("Error: " + ex.Message);
            }

              System.Environment.Exit(1);


        }





    }
}
