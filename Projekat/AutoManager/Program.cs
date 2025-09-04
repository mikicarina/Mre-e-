using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AutoManager
{
    internal class Program
    {

        private const int instance_count = 2;
      
        static void Main(string[] args)
        {
            string path = @"";
            
            for (int i = 0;i < instance_count ;i++) 
            {

                Process process = new Process();
                process.StartInfo.FileName = path; 
                process.StartInfo.Arguments = $"{i + 1}";
                process.Start();
                Console.WriteLine($"Pokrenut Garazu #{i + 1}");
                
            }
        }
    }
}
