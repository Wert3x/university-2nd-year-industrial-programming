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
            if (text == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(text.RawContent))
            {
                text.Lines = new List<string>();
                text.Sentences = new List<string>();
                text.Words = new List<string>();
                return;
            }

            text.Lines = text.RawContent
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)
                .ToList();

            var rawSentences = Regex.Split(text.RawContent.Trim(), @"(?<=[.!?…])\s+");
            text.Sentences = rawSentences
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .ToList();

            var tokens = Regex.Split(text.RawContent.ToLowerInvariant(), @"[^a-zа-яё]+");
            text.Words = tokens
                .Where(w => !string.IsNullOrEmpty(w))
                .ToList();
        }
    }
}