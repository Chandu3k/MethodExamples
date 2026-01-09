using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Example usage of methods

            string str1 = "sai";
            string str2 = "chandu";
            string result=string.Concat(str1," " ,str2);
            Console.WriteLine(result);
            string toupper = result.ToUpper();
            Console.WriteLine(toupper);

            string tolower = toupper.ToLower();
            Console.WriteLine(tolower);

            string trim = str1.Trim();// except str1 it will remove all
            Console.WriteLine(trim);

            string phoneNumber = "555-9898-454-654";
            string newphone = phoneNumber.Replace("-", " ");
            Console.WriteLine(newphone);

            string userName = "Amazon Service Ltd";
            string name=userName.Insert(15,"Pvt.");
            Console.WriteLine(name);

            string res2 = string.Concat(trim, str2);
            Console.WriteLine(res2);

            string sentence = "Daddy is home my child do you want to go outside";
            Console.WriteLine(sentence.IndexOf("is"));
            Console.WriteLine(sentence.Contains("home"));
            Console.WriteLine(sentence.Substring(6));
            Console.WriteLine(sentence.Replace("child","wife"));
            Console.WriteLine(string.Copy(sentence));
            Console.WriteLine(str1.Equals(str2));











        }
    }
}
