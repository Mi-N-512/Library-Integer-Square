namespace SquareNumber
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


        }

        public static int GetSquareNumber(int n)
        {
            int totalSquare = n * n;
            //Console.WriteLine($"Square value is {totalSquare}");

            return totalSquare;
        }
    }
}
