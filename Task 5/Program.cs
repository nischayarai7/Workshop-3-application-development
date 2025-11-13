namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ForLoopTAsk CS = new ForLoopTAsk();
            CS.PerformForLoopTask();

            WhileLoopTask PN = new WhileLoopTask();
            PN.PerformWhileLoopTask();

            ArraySum AS = new ArraySum();
            AS.CalculateArraySum();
        }
    }
}
