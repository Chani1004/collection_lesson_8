using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;


namespace collection_lesson_8
{

    
    internal class Program
    {/*תרגיל 3*/
        public static bool Parentheses_validity(string s) {
            Stack<string> history = new Stack<string>();
            foreach (char i in s)
            {
                if (i == '(' || i == '{' || i == '[')
                {
                    history.Push(i.ToString());
                }
                else if (i == ')' || i == '}' || i == ']')
                {
                    if (history.Count == 0)
                    {
                        return false;
                    }
                    string last = history.Pop();
                    if ((i == ')' && last != "(") || (i == '}' && last != "{") || (i == ']' && last != "["))
                    {
                        return false;
                    }
                }
            } 
            if(history.Count != 0)
            {
                return false;
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("enter string");
            string input = Console.ReadLine();
            Console.WriteLine( Parentheses_validity(input));
            /*תרגיל 2*/
            string s = "Hello, World!";
            Stack<char> revers = new Stack<char>() ;
            foreach (char i in s)
            {
                revers.Push(i);
            
            string reversed = "";
            while (revers.Count > 0)
            {
                reversed += revers.Pop();
            }
            Console.WriteLine(reversed);
}
            /*תרגיל 1*/
            Dictionary<char, List<Student>> school = new Dictionary<char, List<Student>> { };
            for(int i = 0; i<5;i++) { 
            Console.WriteLine("enter classrom student");
            char c = Console.ReadLine()[0];
            Console.WriteLine("enter name student");
            string name =Console.ReadLine();
            Console.WriteLine("enter id student");
            int id=int.Parse (Console.ReadLine());
            Console.WriteLine("enter age student");
            int age=int.Parse (Console.ReadLine());
            
            Student.AddStudent(school, new Student(id, name, age, c));
            }

            foreach (var classrom in school)
            {
                Student youngest = classrom.Value.OrderBy(static s => s.age).First();
                Console.WriteLine($"classrom {classrom.Key}: {youngest.Name}");

            }
        
        }
    }
}
