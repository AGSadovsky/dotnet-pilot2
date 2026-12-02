using System.Text;

namespace DotnetPilot2
{
    public sealed class ConsoleInputOutput : InputOutput
    {
        public Encoding OutputEncoding { get; set; } = Encoding.UTF8;
        public Encoding InputEncoding { get; set; } = Encoding.UTF8;
        public ConsoleInputOutput()
        {
            Console.OutputEncoding = OutputEncoding;
            Console.InputEncoding = InputEncoding;
        }

        public override void Write(string message)
        {
            Console.Write(message);
        }

        public override void WriteLine(string message = "\n")
        {
            Console.WriteLine(message);
        }

        public override string? ReadLine()
        {
            return Console.ReadLine();
        }
    }
}
