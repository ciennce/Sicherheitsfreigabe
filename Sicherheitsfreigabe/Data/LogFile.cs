
using System.Text;
using Microsoft.VisualBasic;
namespace Sicherheitsfreigabe
{
    public class LogFile : IDisposable
    {
        private readonly FileStream _fileStream;
        private readonly StreamWriter _streamWriter;
        public LogFile()
        {
            _fileStream = new FileStream(GetPath(), FileMode.Open, FileAccess.Write);
            _streamWriter = new StreamWriter(_fileStream);
        }

        public void AddLog(string message)
        {
            _streamWriter.WriteLine($"[{DateTime.Now}] {message}");
        }

/*
private static void CreateLogFile()
        {
            
        }

       private static string Reader()
       {
           var savedWords = new StringBuilder();

           using FileStream start = new FileStream(GetPath(), FileMode.Open, FileAccess.Read);

           byte[] buffer = new byte[2048];
           int bytesRead;

           while((bytesRead = start.Read(buffer, 0 , buffer.Length)) > 0)
           {
               string words = Encoding.UTF8.GetString(buffer, 0, bytesRead);
               savedWords.Append(words);
           }
           return savedWords.ToString();
       } 

       private static void FileWriter(string input)
       {

           DateTime current = DateTime.Today;

           using var writer = new StreamWriter(GetPath(), append: true)
           {
               AutoFlush = true
           };


           writer.WriteLine($"--- {current.ToString()} ---");
           writer.WriteLine(input);
       }

       public static void UpdateLog(string content)
       {
           FileWriter(content);
       }
    */

        private static string GetPath()
        {
            return @"C:\Users\HoppeM\source\repos\ciennce\Sicherheitsfreigabe\Sicherheitsfreigabe\Log\Log.txt";
        }

        public void Dispose()
        {
            _streamWriter.Dispose();
            _fileStream.Dispose();
        }
    }
}