using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace collection_lesson_8
{
    public class Student
    {
        private int id;
        private string name;
        public int age;
        private char classroom;

        public Student()
        {
            this.id = 0;
            this.name = "";
            this.age = 0;
            this.classroom = ' ';

        }
        public Student(int id, string name, int age, char classroom)
        {
            this.id = id;
            this.name = name;
            this.age = age;
            this.classroom = classroom;

        }
        public string Name { get { return name; } }
        public static void AddStudent(Dictionary<char, List<Student>> school, Student a)
        {
            if (school.ContainsKey(a.classroom))
            {
                school[a.classroom].Add(a);
            }
            else
            {
                school[a.classroom]= new List<Student>();
                school[a.classroom].Add(a);
            }
        }

    }
}