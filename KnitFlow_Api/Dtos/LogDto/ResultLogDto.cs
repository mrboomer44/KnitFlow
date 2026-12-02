namespace KnitFlow_Api.Dtos.LogDto
{
    public class ResultLogDto
    {
        public long LogId { get; set; }
        public string UserFullName { get; set; } = null!;
        public string LogType { get; set; } = null!;
        public string Message { get; set; } = null!;
        public long? OrderId { get; set; }
        public long? BagId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
