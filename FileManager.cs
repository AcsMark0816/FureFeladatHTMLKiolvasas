using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tzt
{
    public class FileManager
    {
        public static List<Class> ReadFile(string filename)
        {
            List<Class> tags = new List<Class>();

            try
            {
                foreach (string line in File.ReadAllLines(filename))
                {
                    string[] parts = line.Split('<');

                    foreach (string p in parts)
                    {
                        if (p == "" || p.StartsWith("/"))
                            continue;

                        string tag = p.Replace(">", "").Trim();

                        if (tag != "")
                        {
                            tags.Add(new Class(tag));
                        }
                    }
                }
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }

            return tags;
        }
    }
}
