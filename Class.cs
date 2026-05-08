using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tzt
{
    public class Class
    {
        public string tipus { get; set;}

        public string info { get; set;}

        public Class(string data)
        {
            string[] temp = data.Split(' ');

            tipus = temp[0];

            info = "";

            for (int i = 1; i < temp.Length; i++)
            {
                info += temp[i] + " ";
            }

            info = info.Trim();
        }

        public Class(string tipus, string info)
        {
            this.tipus = tipus;
            this.info = info;
        }

        public override string ToString()
        {
            return $"{tipus},{info}";
        }
    }
}