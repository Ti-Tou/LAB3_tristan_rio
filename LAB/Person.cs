using System;

namespace LAB
{
    internal class Person
    {
    private string _fullname;
    private string _email;
    private string _address;
    private int _birthYear;


    public string Fullname
        {
            get =>_fullname;
            set =>_fullname = value;
        }
    public string Email
        {
            get => _email;
            set => _email=value;
        }
    public string Address
        {
            get => _address;
            set => _address=value;
        }

    public int BirthYear
        {
            get => _birthYear;
            set => _birthYear=value;
        }



    public Person(string name , string email,string address, int birthYear)
        {
            
            Fullname = name;
            Email = email;
            Address = address;
            BirthYear = birthYear;

        }

    public void ShowPersonInfo()
        {
            Console.WriteLine("Full name "+_fullname + " Email "+_email + " Address "+_address + " Birth year "+ _birthYear);
        }    




    }
}