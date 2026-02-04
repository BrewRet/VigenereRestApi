namespace RestApi.Models
{
    public class RequestHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Endpoint { get; set; }
        public string Method { get; set; }
        public string? Parameters { get; set; }
        public DateTime Timestamp { get; set; }
    }
}