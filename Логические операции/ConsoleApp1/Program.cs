// See https://aka.ms/new-console-template for more information

using System.Text;

public class Strings
{
    void Execute()
    {
        Console.WriteLine("Введите первое слово:");
        string input1 = Console.ReadLine();
        Console.WriteLine("Введите второе слово:");
        string input2 = Console.ReadLine();
        Console.WriteLine(input1 + input2);
    }
    
    void GreetUser(string name, int age)
    {
        Console.WriteLine($"Hello, {name}!\n You are {age} years old.");
    }

    void Tree(string name)
    {
        Console.WriteLine($"{name.Length}\n{name.ToUpper()}\n{name.ToLower()}");
    }

    void Four(string name)
    {
        if (name.Length >= 5)
        {
            Console.WriteLine(name.Substring(0,5));
        }
        else
        {
            Console.WriteLine(name);
        }
    }

    void Five(string[] array)
    {
        StringBuilder array1 = new StringBuilder();
        for (int i = 0; i < array.Length; i++)
        {
            array1.Append(array[i]);
            array1.Append(" ");
        }
    }

    void Six(string name1, string find, string replace)
    {
        Console.WriteLine(name1.Replace(find, replace));
    }
}