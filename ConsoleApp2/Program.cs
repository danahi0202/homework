using System;

class CaesarCipher
{
    static string Process(string text, int shift, bool encrypt)
    {
        if (!encrypt) shift = -shift;
        char[] result = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (char.IsLetter(c))
            {
                char baseChar = char.IsUpper(c) ? 'A' : 'a';
                result[i] = (char)((c - baseChar + shift + 26) % 26 + baseChar);
            }
            else result[i] = c;
        }
        return new string(result);
    }

    static void Main()
    {
        Console.Write("Введіть рядок: ");
        string text = Console.ReadLine();

        Console.Write("Зсув: ");
        int shift = int.Parse(Console.ReadLine());

        string encrypted = Process(text, shift, true);
        string decrypted = Process(encrypted, shift, false);

        Console.WriteLine($"Зашифровано: {encrypted}");
        Console.WriteLine($"Розшифровано: {decrypted}");
    }
}

using System;

class Calculator
{
    static void Main()
    {
        Console.Write("Введіть вираз (наприклад 5+3-2): ");
        string expr = Console.ReadLine().Replace(" ", "");

        double result = 0;
        string current = "";

        for (int i = 0; i < expr.Length; i++)
        {
            char c = expr[i];

            if ((c == '+' || c == '-') && i != 0)
            {
                result += double.Parse(current);
                current = c.ToString();
            }
            else current += c;
        }

        result += double.Parse(current); 

        Console.WriteLine($"Результат: {result}");
    }
}