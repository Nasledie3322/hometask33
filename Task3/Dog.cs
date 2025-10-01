using System;

namespace Task3;

public class Dog
{
     string _name;
   string _breed;
     int _age;
    public Dog(string name, string breed, int age)
    {
        _name = name;
        _breed = breed;
        _age = age;
    }
    public string GetInfo()
    {
        return $"Кличка: {_name} Порода: {_breed} Лет: {_age} ";
     }
}
