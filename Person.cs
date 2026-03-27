namespace Exzam_3;

public class Person
{
    public string _name { get; set; }
    public string _address { get; set; }
    public Person(string name, string address)
    {
        _name = name;
        _address = address;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetAddress()
    {
        return _address;
    }
    public void SetAddress(string address)
    {
        _address = address;
    }
    public override string ToString()
    {
        return $"Person: {_name}\n{_address}";
    }
}
