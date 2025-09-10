namespace BankomatV2;
using AllMethods;
using static System.Console;
class Program
{
    static void Main(string[] args)
    {
        
        const string pin = "0806";
        decimal balance = 580_000m;
        Bankomat.CheckPin(pin);
        Bankomat.MainMenu();
        WriteLine(Bankomat.stateOfMenu);
        Bankomat.CashMenu();
        WriteLine(Bankomat.stateOfMenu);
        
        
    }
}