using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace construct_abstract
{
    abstract class person
    {
        protected string name;
        private int age;
        public person(string name,int age)
        {
            this.name = name;
            this.age = age;
            Console.WriteLine("person constructor is called");
        }
        public void display()
        {
            Console.WriteLine($"name:{name},age:{age}");

        }
        public abstract void role();
    }
    class student : person
    {
        public int rollno;
        public student(string name,int age,int rollno):base(name,age)
        {
            this.rollno = rollno;
            Console.WriteLine("student constructor called");

        }
        public override void role()
        {
            Console.WriteLine("i am a student");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student s = new student("sai", 22, 101);
            s.display();
            s.role();
        }
    }
}
