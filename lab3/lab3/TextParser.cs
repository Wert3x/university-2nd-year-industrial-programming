using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Laba3
{
    public class TextParser
    {
        public void Parse(Text text)
        {
            if (text == null || string.IsNullOrWhiteSpace(text.RawContent))
            {
                return;
            }

            var rawSentences = Regex.Split(text.RawContent.Trim(), @"(?<=[.!?])\s+");
            text.Sentences = rawSentences
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .ToList();

            var tokens = Regex.Split(text.RawContent.ToLowerInvariant(), @"[^a-zа-яё0-9]+");
            text.Words = tokens
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .ToList();
        }
    }
}