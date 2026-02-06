using System;
using System.Text.RegularExpressions;

while (true)
{
    Console.Clear();

    Console.Write("Please enter a password: ");
    string password;
    bool notPassword = string.IsNullOrWhiteSpace(password = Console.ReadLine());
    if (notPassword || password.Contains(" "))
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Please enter a valid password!");
        Console.ReadKey();
        Console.ResetColor();
        continue;
    }

    else if(password.Length < 8)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Minimum password length must be 8.");
        Console.ReadKey();
        Console.ResetColor(); 
        continue;
    }

    else
    {
        bool containsLetter = Regex.IsMatch(password, "[a-zA-Z]");
        bool containsDigit = Regex.IsMatch(password, @"\d");
        bool containsSpecialChar = Regex.IsMatch(password, @"[^a-zA-Z0-9]");

        if  (containsDigit && containsLetter && containsSpecialChar)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("This is a strong password.");
            Console.ResetColor();
            break;
        }

        else if ((containsDigit && containsSpecialChar) || (containsDigit && containsLetter) || (containsLetter && containsSpecialChar))
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("This is a medium password.");
            Console.ResetColor();
            break;
        }

        else if (containsDigit || containsLetter || containsSpecialChar)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("This is a weak password.");
            Console.ResetColor();
            break;
        }
    }
}