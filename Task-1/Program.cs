
using System;
using Task_1;

class Program
{
    static void Main(string[] args)
    {
        Person person = new Person();
        person.Greet();

        Student student = new Student();
        student.Greet();
        student.SetAge(21);
        student.ShowAge();
        student.Study();

        Teacher teacher = new Teacher();
        teacher.Greet();
        teacher.Explain();
    }
}