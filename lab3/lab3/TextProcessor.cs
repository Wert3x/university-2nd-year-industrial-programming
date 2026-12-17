using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Laba3
{
    public class TextProcessor
    {
        private readonly HashSet<string> _stopWords;

        public TextProcessor(IEnumerable<string> stopWordsFilePaths)
        {
            _stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            LoadStopWords(stopWordsFilePaths);
        }

        private void LoadStopWords(IEnumerable<string> filePaths)
        {
            if (filePaths == null)
            {
                return;
            }

            foreach (var path in filePaths)
            {
                if (!File.Exists(path))
                {
                    continue;
                }

                foreach (var line in File.ReadAllLines(path))
                {
                    var cleaned = line.Trim().ToLowerInvariant();
                    if (!string.IsNullOrWhiteSpace(cleaned))
                    {
                        _stopWords.Add(cleaned);
                    }
                }
            }
        }

        public List<string> GetFilteredWords(Text text)
        {
            if (text == null || text.Words == null)
            {
                return new List<string>();
            }

            return text.Words
                .Where(w => !_stopWords.Contains(w))
                .ToList();
        }

        public Dictionary<string, int> GetWordFrequencies(Text text)
        {
            var filtered = GetFilteredWords(text);
            return filtered
                .GroupBy(w => w)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public int GetTotalWordCount(Text text)
        {
            return text?.Words?.Count ?? 0;
        }

        public int GetSentenceCount(Text text)
        {
            return text?.Sentences?.Count ?? 0;
        }

        public void ExportToXml(Text text, string outputPath)
        {
            var frequencies = GetWordFrequencies(text);
            var concordance = text?.BuildConcordance() ?? new Dictionary<string, ConcordanceEntry>();

            var root = new XElement("AnalysisResult",
                new XElement("SentenceCount", GetSentenceCount(text)),
                new XElement("TotalWords", GetTotalWordCount(text)),
                new XElement("FilteredWordsCount", GetFilteredWords(text).Count),
                new XElement("Words",
                    frequencies.Select(pair =>
                        new XElement("Word",
                            new XAttribute("value", pair.Key),
                            new XAttribute("count", pair.Value)
                        )
                    )
                ),
                new XElement("Concordance",
                    concordance
                        .OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
                        .Select(pair =>
                            new XElement("Entry",
                                new XAttribute("word", pair.Key),
                                new XAttribute("count", pair.Value.Count),
                                new XAttribute("lines", string.Join(" ", pair.Value.LineNumbers))
                            )
                        )
                )
            );

            var document = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
            document.Save(outputPath);
        }
    }
}