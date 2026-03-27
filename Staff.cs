namespace Exzam_3;
public class Staff:Person
{
    public string _school{get;set;}
     public double _pay{get;set;}
    public Staff(string name, string address,string school,double pay) : base(name, address)
    {
        _school = school;
        _pay = pay;
    }
      public string GetSchool()
    {
        return _school;
    }
     public void SetSchool(string school )
    {
         _school = school;
    }
      public double GetPay()
    {
        return _pay;
    }
     public void SetPay(double pay  )
    {
         _pay = pay;
    }
    public override string ToString()
    {
        return $"Staff: {base.ToString()} {_school} {_pay}";
    }
}
