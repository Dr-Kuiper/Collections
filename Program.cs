using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string,string> countriesCapitals = new Dictionary<string,string>();
            countriesCapitals.Add("Австралия", "Канберра");
            countriesCapitals.Add("Россия", "Москва");
            countriesCapitals.Add("Франция", "Париж");

            foreach(var value in countriesCapitals.Values)
            {
                Console.WriteLine($"Столица - {value}");
            }

        }

    }
}
