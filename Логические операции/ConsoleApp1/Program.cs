// See https://aka.ms/new-console-template for more information
public partial class Program
{
    public static void Main(string[] args)
    {
        int[] fibonachiNumbers = {0,1,1,2,3,5,8,13}; // 1 задание

        string[] months = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"};
        //2 задание
        int[,] matrix = new int[3,3] //3 задание
        {
            {2,3,4},
            {4,9,16},
            {8,27,64}
        };

        double[][] jagged = new double[][] //4 задание
        {
            new double[] {1,2,3,4,5},
            new double[] {Math.E,Math.PI},
            new double[] {Math.Log10(1),Math.Log10(10),Math.Log10(100),Math.Log10(1000)}
        };


        int[] numbers1 = new int[] {1,2,3,4,5}; // 5 задание
        int[] numbers2 = new int[] {7,8,9,10,11,12,13};

        Array.Copy(numbers1,numbers2,3);

        Array.Resize(ref numbers2,10); //6 задание
    }
}

