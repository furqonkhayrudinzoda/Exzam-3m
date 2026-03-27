using System;

namespace Exzam_3;

public abstract class Cat : Animal
{
    protected Cat(string name) : base(name)
    {
    }

    public override void Greets()
    {
        Console.WriteLine("Meow");
    }
}
