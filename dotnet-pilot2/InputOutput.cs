namespace DotnetPilot2
{
    public abstract class InputOutput
    {
        public abstract void Write(string message);
        public abstract void WriteLine(string message = "\n");
        public abstract string? ReadLine();
    }

}
