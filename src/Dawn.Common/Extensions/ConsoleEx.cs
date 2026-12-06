namespace Dawn.Common.Extensions;

public static class ConsoleEx
{
    extension(Console)
    {
        /// <summary>
        /// Refreshes the console's input and output handles
        /// </summary>
        public static void Refresh()
        {
            Console.SetIn(new StreamReader(Console.OpenStandardInput(), Console.InputEncoding));
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), Console.OutputEncoding) { AutoFlush = true });
            Console.SetError(new StreamWriter(Console.OpenStandardError(), Console.OutputEncoding) { AutoFlush = true });
        }
    }
}