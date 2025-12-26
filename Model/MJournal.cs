namespace RestApplication1.Model
{
    public class MJournal
    {
        public long Id { get; set; }
        public long EventId { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
