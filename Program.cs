using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Program {
static void Main(string[] args)
{

    User user = new User();
        user.Login("USERNAME", "PASSWORD");
        user.Name = "HI";
        Console.WriteLine(user.Name);

    }
}

interface ILogin
{
    void Login(string username, string password);
}

public class User : ILogin
{
  public void  Login(string username, string password)
    {

        Console.WriteLine(username + ":" + password);
    }
    string name;
    public string Name
    {
        get;set;
    }
    int spondulix;
    public int Spondluix
    {
        get; set;
    } 
}

