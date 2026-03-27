using System;

namespace Exzam_3;

public class BigDog : Dog
{
    public BigDog(string name) : base(name)
    {
    }
    public override void Greets()
    {
        System.Console.WriteLine("Wooooooooooooooooow");
    }
    public override void Greets2()
    {
        System.Console.WriteLine("Woooooooooooooooooooooow");
    }
    public virtual void Greets3()
    {
        System.Console.WriteLine("Woooooooooooooooooooooooooooooooof");
    }
}
