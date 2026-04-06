using System;

public class Student
{

    public string FirstName { get; set; }
    public string LastName { get; set; }

    private int _age;

    public int Age
    {
        get { return _age; }
        set
        {
            if (value < 6 || value > 100)
            {
                Console.WriteLine("Ошибка: возраст должен быть в диапазоне от 6 до 100!");
            }
            else
            {
                _age = value;
            }
        }
    }

    public string FullName
    {
        get { return $"{FirstName} {LastName}"; }
    }

    public Student(string firstName, string lastName, int age)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }
}