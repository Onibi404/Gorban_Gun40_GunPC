// See https://aka.ms/new-console-template for more information

using System.Text;

public class Program
{
    static void Main(string[] args)
    {
        Strings strings = new Strings();
        Console.WriteLine(strings.Execute("afafafa","fgfgffg"));
        Console.WriteLine(strings.GreetUser("tttt",21));
        Console.WriteLine(strings.GetStringInfo("rtrtrttr"));
        Console.WriteLine(strings.GetFirstFiveChars("jkjkjkjk"));
        Console.WriteLine(strings.JoinWithSpaces(new string []{"tututu","fjfjfj","fjfjfp"}));
        Console.WriteLine(strings.ReplaceWords("rtrtr", "ioioioioi", "opopopop"));
    }
}

public class Strings
{
    public string Execute(string input1, string input2)
    {
        return input1+input2;
    }
    
    public string GreetUser(string name, int age)
    {
        return $"Hello, {name}!\n You are {age} years old.";
    }

    public string GetStringInfo(string name)
    {
        return $"{name.Length}\n{name.ToUpper()}\n{name.ToLower()}";
    }

    public string GetFirstFiveChars(string name)
    {
        if (name.Length >= 5)
        {
            return name.Substring(0,5);
        }
        else
        {
            return name;
        }
    }

    public string JoinWithSpaces(string[] array)
    {
        StringBuilder array1 = new StringBuilder();
        for (int i = 0; i < array.Length; i++)
        {
            array1.Append(array[i]);
            array1.Append(" ");
        }
        return array1.ToString();
    }

    public string ReplaceWords(string name1, string find, string replace)
    {
        return name1.Replace(find, replace);
    }
}