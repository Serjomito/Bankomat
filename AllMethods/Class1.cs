namespace AllMethods;
using static System.Console;
public class Bankomat
{
    public static int stateOfMenu = 33;
    public static void MainMenu()
    {
        WriteLine("1. Снять наличные");
        WriteLine("2. Перевод");
        WriteLine("3. Обмен валют");
        WriteLine("4. Выход");
        stateOfMenu = 0;
    }

    public static void CashMenu()
    {
        WriteLine("1. Узнать баланс");
        WriteLine("2. Снять наличные");
        WriteLine("0. Назад");
        stateOfMenu = 1;
    }
    
    public static void ExchangeMenu()
    {
        WriteLine("1. Купить доллары");
        WriteLine("2. Купить евро");
        WriteLine("0. Назад");
        stateOfMenu = 2;

    }

    public static void CheckPin(string pin)
    {
        bool access =  false;
        byte attempt = 0;
        while (attempt < 3 && !access)
        {
            WriteLine("Введите PIN");
            string inputPin = ReadLine()?? "";
            if (inputPin.Length != pin.Length && !IsAllDigits(inputPin) && IsSameNumber(inputPin))
            {
                WriteLine("Некорректный ввод");
                attempt++;
                continue;
            }

            if (inputPin == pin)
            {
                WriteLine("Верный PIN");
                access = true;
            }
            else
            {
                WriteLine($"Неверный PIN. У вас осталось {2-attempt} попытки");
                attempt++;
            }
        }
        if (!access)
        {
            WriteLine("Карта заблокирована");
            Environment.Exit(0);
        }

    }
    static bool IsAllDigits(string str)
    {
        foreach (char c in str)
        {
            if (!char.IsDigit(c))
                return false;
        }
        return true;
    }

    static bool IsSameNumber(string str)
    {
        int tmp = str[0];
        int count = 0;
        for (int i = 0; i < str.Length; i++)
        {
            if (tmp == str[i])
                count++;
            if (count != 3)
                return false;
        }
        return true;
    }

    public static int ChooseOperation(int stateOfMenu)
    {
        WriteLine("Введите номер операции");
        string numberOfOperation = ReadLine()?? "";
        if (numberOfOperation.Length != 1 && IsAllDigits(numberOfOperation))
           if  (stateOfMenu == 0)
            switch (stateOfMenu)
            {
                case 0:
                    
            }
    }
}