using System;

namespace Exzam_3;

public class Student : Person
{
    public string _program{get;set;}
    public int _year{get;set;}
    public double _fee{get;set;}
    public Student(string name, string address,string program,int year,double fee) : base(name, address)
    {
        _program = program;
        _year = year;
        _fee = fee;
    }
    public string GetProgram()
    {
        return _program;
    }
     public void SetProgram(string program)
    {
         _program = program;
    }
    public int GetYear()
    {
        return _year;
    }
     public void SetYear(int year)
    {
         _year = year;
    }
     public double GetFee()
    {
        return _fee;
    }
     public void SetFee(double fee)
    {
         _fee = fee;
    }
    public override string ToString()
    {
        return $"Student: {_name}\n{_address}\n{_program}\n{_year}\n{_fee}";
    }

}
