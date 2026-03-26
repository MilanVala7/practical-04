namespace BasicConcepts.Exceptions;

internal class InvalidInput: Exception
{
    public InvalidInput(string msg) : base(msg) { }
}
