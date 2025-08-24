using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace isp
{

    public interface IReadable
    {
        string Read();
    }

    public interface IWritable
    {
        void Write(string content);
    }

    public class FileReport : IReadable, IWritable
    {
        public string Read() => File.ReadAllText("file.txt");
        public void Write(string content) => File.WriteAllText("file.txt", content);
    }

}

