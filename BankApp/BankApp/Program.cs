namespace BankApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Program program = new Program();


            string output = program.DisplayOutput("Hello, World!");

            Console.WriteLine(output);
        }

        public string DisplayOutput(string value)
        {
            return value;
        }
    }
}
