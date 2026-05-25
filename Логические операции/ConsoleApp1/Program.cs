// See https://aka.ms/new-console-template for more information
public partial class Program
{
    public static void Main(string[] args)
{
    if (int.TryParse(Console.ReadLine(), out int a))
    {
            
    }
    else
    {
        Console.WriteLine("aboba"); 
        return;
    }

    if (int.TryParse(Console.ReadLine(), out int b))
    {
            
    }
    else
    {
        Console.WriteLine("aboba"); 
        return;
    }
    Console.WriteLine("Введите символ: &, |, ^");
    string symbol = Console.ReadLine();

        int result = 0;
        switch (symbol[0])
        {
            case '&':
            result = a & b;
                break;
            case '|':
            result = a | b;
                break;
            case '^':
            result = a ^ b;
                break;
        } 

        Console.WriteLine(result.ToString(),2);
        Console.WriteLine(result.ToString());
        Console.WriteLine(result.ToString(),16);
}
}

