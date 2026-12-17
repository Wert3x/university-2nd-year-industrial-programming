using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Laba3
{
    public class Text
    {
        public string RawContent { get; set; }
        public List<string> Lines { get; set; }
        public List<string> Sentences { get; set; }
        public List<string> Words { get; set; }

        public Text()
        {
            RawContent = string.Empty;
            Lines = new List<string>();
            Sentences = new List<string>();
            Words = new List<string>();
        }

        public Text(string rawContent) : this()
        {
            RawContent = rawContent ?? string.Empty;
        }

        public Dictionary<string, ConcordanceEntry> BuildConcordance()
        {
            var concordance = new Dictionary<string, ConcordanceEntry>(StringComparer.OrdinalIgnoreCase);

            var lines = Lines != null && Lines.Count > 0
                ? Lines
                : (RawContent ?? string.Empty)
                    .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)
                    .ToList();

            for (int i = 0; i < lines.Count; i++)
            {
                int lineNumber = i + 1;
                string line = lines[i];

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var wordsInLine = Regex.Split(line.ToLowerInvariant(), @"[^a-zа-яё]+")
                    .Where(w => !string.IsNullOrEmpty(w));

                foreach (var word in wordsInLine)
                {
                    if (!concordance.TryGetValue(word, out var entry))
                    {
                        entry = new ConcordanceEntry();
                        concordance[word] = entry;
                    }

                    entry.Count++;
                    entry.LineNumbers.Add(lineNumber);
                }
            }

            return concordance;
        }

        public string FormatConcordance(int columnWidth = 30)
        {
            var concordance = BuildConcordance();
            var builder = new StringBuilder();

            foreach (var pair in concordance.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
            {
                string word = pair.Key;
                string paddedWord = word.Length < columnWidth
                    ? word.PadRight(columnWidth, '.')
                    : word + "...";
                string lines = string.Join(" ", pair.Value.LineNumbers);
                builder.AppendLine($"{paddedWord}{pair.Value.Count}: {lines}");
            }

            return builder.ToString();
        }
    }
}