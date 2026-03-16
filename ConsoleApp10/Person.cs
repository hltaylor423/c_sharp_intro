using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public class Person
    {
     // Members (instance fields (data) or methods)
     // all instance fields have default val when class is instantiated
    protected string _firstName; 
    protected string _lastName; 
    protected int _age;
    //Constructator 
    public Person(string firstName, string lastName, int age)
        {
            _firstName = firstName;
            _lastName = lastName;
            _age = age;
        }

    public Person()
        {
            
        }


    //Access and Mutator Methods 
    public string GetFirstName()
    {
        return _firstName;
    }

     public string GetLastName()
    {
        return _lastName;
    }
    public int GetAge()
    {
        return _age;
    }

    public void SetFirstName(string firstName)
    {
        _firstName = firstName;
    }

    public void SetLastName(string lastName)
    {
        _lastName = lastName;
    }

    public void SetAge(int age)
    {
        _age = age;
    }

    public int CalcDaysOld()
        {
            return _age * 365;
        }

    override public string ToString()
    {
        return $"The person's name is {_firstName} {_lastName} ({_age})";
    }
    }
}