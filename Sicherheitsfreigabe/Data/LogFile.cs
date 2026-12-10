
using System.Data;
using System.Text;
using System.Xml.XPath;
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

        public static long[] Digitize(long n) => n.ToString().Select(x => (long)(x - '0')).ToArray();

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