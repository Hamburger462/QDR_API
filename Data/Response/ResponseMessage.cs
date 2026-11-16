namespace QDR_Server.Data.Response
{
    public class ResponseMessage
    {
        public string Message { get; set; }
        public ResponseMessage(string message)
        {
            Message = message;
        }
    }
}
