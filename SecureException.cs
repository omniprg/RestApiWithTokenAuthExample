namespace RestApplication1
{
    public class SecureException : Exception
    {
        public SecureException(string message) : base(message)
        {
        }
    }
}