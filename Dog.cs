using System;

namespace Exzam_3;

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }
    public override void Greets()
    {
        Console.WriteLine("Woooof");
    }
    public virtual void Greets2()
    {
        Console.WriteLine("Woooooof");
    }
}
