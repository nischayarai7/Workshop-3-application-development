namespace Task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExceptionHandeling EH = new ExceptionHandeling();
            EH.PerformExceptionHandeling();

            CheckPassword CP = new CheckPassword();
            CP.ValidatePassword();
        }
    }
}
