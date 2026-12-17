using System.Collections.Generic;

namespace Laba3
{
    public class ConcordanceEntry
    {
        public int Count { get; set; }
        public SortedSet<int> LineNumbers { get; set; }

        public ConcordanceEntry()
        {
            Count = 0;
            LineNumbers = new SortedSet<int>();
        }
    }
}