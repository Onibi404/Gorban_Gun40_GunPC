// See https://aka.ms/new-console-template for more information

public class Program
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine();

        if (input == "exit")
        {
            return;
        }

        if (input == "1")
        {
            ListTasks task = new ListTasks();
            task.TaskLoop();
        }
        else if (input == "2")
        {
            DictionaryTask task = new DictionaryTask();
            task.TaskLoop();
        }
        else if (input == "3")
        {
            DoubleList task = new DoubleList();
            task.TaskLoop();
        }
    }
}

public class ListTasks
{
    public void TaskLoop()
    {
        List<string> num = new List<string>();
        
        num.Add("1");
        num.Add("22");
        num.Add("89");
        num.Add("11");
        num.Add("9");
        
        Console.WriteLine("Введите что угодно");
        
        string input = Console.ReadLine();
        
        num.Add(input);

        for (int i = 0; i < num.Count; i++)
        {
            Console.WriteLine(num[i]);
        }
        
        Console.WriteLine("Введите что угодно");
        
        input = Console.ReadLine();
        
        num.Insert(num.Count/2, input); // конец 1 
        
    }
    
}

public class DictionaryTask()
{
    public void TaskLoop()
    {
        Dictionary<string,int> magazine = new Dictionary<string,int>();
        
        Console.WriteLine("Введите exit для выхода или продолжайте работу");
        
        while (Console.ReadLine() != "exit")
        {
            Console.WriteLine("Введите имя ученика");
            
            string name = Console.ReadLine();
            
            Console.WriteLine("Выведите оценку ученика");
            
            string markInput = Console.ReadLine();

            if (int.TryParse(markInput, out int num))
            {
                if (num > 2 && num <= 5)
                {
                    magazine[name] = num;
                }
                else
                {
                    Console.WriteLine("некорректная оценка");
                }
            }
            else
            {
                Console.WriteLine("некорректный ввод");
            }
            
            Console.WriteLine("введите имя студента для проверки оценки");
            string input = Console.ReadLine();
            if (magazine.ContainsKey(input))
            {
                Console.WriteLine($"оценка студента: {magazine[input]}");
            }
            else
            {
                Console.WriteLine("такого студента не существует");
            }
            Console.WriteLine("Введите exit для выхода или продолжайте работу");// конец 2 
        }
        
    }
}

public class DoubleList
    {
        private class Node
        {
            public string Value;
            public Node Next;
            public Node Previous;

            public Node(string value)
            {
                this.Value = value;
            }
        }
        
        private Node head;
        private Node tail;
        
        public void TaskLoop()
        {
            Console.WriteLine("Введите exit для выхода или продолжайте работу");

            while (Console.ReadLine() != "exit")
            {
                Console.WriteLine("Введите количество элементов от 3 до 6");
                
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int count))
                {
                    Console.WriteLine("неккоректный ввод");
                }

                if (count < 3 || count > 6)
                {
                    continue;
                }

                head = null;
                tail = null;
                
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine($"введите элемент {i + 1}");

                    string value = Console.ReadLine();

                    Add(value);
                }

                Console.WriteLine("\nпрямой порядок:");
                PrintForward();

                Console.WriteLine("\nобратный порядок:");
                PrintBackward();

                Console.WriteLine("\nВведите exit для выхода или продолжайте работу");
            }
        }
        private void Add(string value)
        {
            Node newNode = new Node(value);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
        }

        private void PrintForward()
        {
            Node current = head;

            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Next;
            }
        }

        private void PrintBackward()
        {
            Node current = tail;

            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Previous;
            }
        }
    }