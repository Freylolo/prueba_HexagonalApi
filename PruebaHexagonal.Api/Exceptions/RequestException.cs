namespace PruebaHexagonal.WebApi.Exceptions
{
    public class RequestException : Exception
    {
        public string Code { get; set; }
        public RequestException(string code, string message) : base(message)
        {
            this.Code = code;
        }
    }
}
