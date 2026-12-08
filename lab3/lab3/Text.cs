using System.Collections.Generic;

namespace Laba3
{
    public class Text
    {
        public string RawContent { get; set; }
        public List<string> Sentences { get; set; }
        public List<string> Words { get; set; }

        public Text()
        {
            RawContent = string.Empty;
            Sentences = new List<string>();
            Words = new List<string>();
        }

        public Text(string rawContent) : this()
        {
            RawContent = rawContent ?? string.Empty;
        }
    }
}