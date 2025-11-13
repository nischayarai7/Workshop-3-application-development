namespace test_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operators op = new Operators();
            op.Add(5, 3);
            op.Subtract(10, 4);
            op.Multiply(2, 6);
            op.Divide(3, 4);
            op.OddEvenFinder(7);

        }
    }
}
