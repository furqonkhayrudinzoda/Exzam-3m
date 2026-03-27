using System;

namespace Exzam_3;

public abstract class Animal
{
public string _name{get;set;}
public Animal(string name)
    {
        _name = name;
    }
    public abstract void Greets();
}
