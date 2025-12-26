using System.ComponentModel;

namespace RestApplication1.Model
{
    public class VJournalFilter
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        [DefaultValue("")]
        public string Search { get; set; } = string.Empty;
    }
}
