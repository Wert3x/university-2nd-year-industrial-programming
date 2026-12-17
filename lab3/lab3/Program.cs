using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Laba3
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string inputPath = args.Length > 0 ? args[0] : "input.txt";
            string outputPath = args.Length > 1 ? args[1] : "result.xml";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                return;
            }

            string content = File.ReadAllText(inputPath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(content))
            {
                Console.WriteLine("Input file is empty.");
                return;
            }

            var text = new Text(content);

            var parser = new TextParser();
            parser.Parse(text);

            var stopWordFiles = new List<string>
            {
                "stopwords_en.txt",
                "stopwords_ru.txt"
            };

            var processor = new TextProcessor(stopWordFiles);
            var frequencies = processor.GetWordFrequencies(text);

            Console.WriteLine($"Sentences: {processor.GetSentenceCount(text)}");
            Console.WriteLine($"Total words: {processor.GetTotalWordCount(text)}");
            Console.WriteLine($"Unique filtered words: {frequencies.Count}");
            Console.WriteLine("Top words:");

            foreach (var item in frequencies.Take(10))
            {
                Console.WriteLine($"  {item.Key}: {item.Value}");
            }

            processor.ExportToXml(text, outputPath);
            Console.WriteLine($"Saved results to {outputPath}");

            Console.WriteLine();
            Console.WriteLine("Concordance:");
            Console.Write(text.FormatConcordance());
        }
    }
}