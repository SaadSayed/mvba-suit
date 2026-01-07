using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    public sealed class ParseSearchTerms : RequestHandler<ParseSearchTerms.Request, List<string[]>>
    {
        private static readonly HashSet<string> StopWords = new HashSet<string>(new[]
        {
            "a", "an", "and", "are", "as", "at", "be", "but", "by",
            "for", "if", "in", "into", "is", "it",
            "no", "not", "of", "on", "or", "such",
            "that", "the", "their", "then", "there", "these",
            "they", "this", "to", "was", "will", "with"
        });

        public static string RemoveStopWords(string searchString)
        {
            return searchString
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(x => !StopWords.Contains(x.ToLowerInvariant()))
                .Where(x => x.Any(char.IsLetterOrDigit)) // allows G&P but blocks & by itself
                .Join(" ");
        }

        public static string RemovePunctuation(string searchString)
        {
            return new string(searchString.Where(x => char.IsLetterOrDigit(x) || char.IsWhiteSpace(x) || x == '*' || x == '&' || x == '\'').ToArray());
        }

        public static string RemovePunctuationAndStopWords(string searchString)
        {
            return RemoveStopWords(RemovePunctuation(searchString));
        }

        public static List<string[]> Parse(string searchTerms, bool ignoreLastCommaSeparatedTermIfNotAllDigits = false)
        {
            var searchQueries = new List<string[]>();

            var entries = searchTerms.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(RemoveStopWords);
            foreach (var entry in entries)
            {
                if (HasQuotes(entry))
                {
                    searchQueries.Add(new[]
                    {
                        entry
                    });
                    continue;
                }

                var commaLoc = entry.IndexOf(',');
                var searchEntry = entry;
                if (ignoreLastCommaSeparatedTermIfNotAllDigits && commaLoc != -1 && entry.Substring(commaLoc).Any(char.IsLetter))
                {
                    searchEntry = entry.Substring(0, commaLoc);
                }

                searchEntry = new string(searchEntry.ToCharArray().Select(x => char.IsLetterOrDigit(x) || x == '-' || x == '\'' || x == '.' || char.IsWhiteSpace(x) ? x : x == '"' ? ' ' : '*').ToArray());
                searchEntry = searchEntry.TrimStart('-', '.', '*');
//// ReSharper disable PossibleNullReferenceException
// ReSharper disable PossibleNullReferenceException
                var splits = searchEntry.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => new string(x.SkipWhile(y => y == '*').ToArray()))
                    .Where(x =>
                    {
                        var endsWithStar = x.EndsWith("*");
                        return !endsWithStar || x.Length > 1;
                    })
                    .Where(x => !x.Equals("AND", StringComparison.InvariantCultureIgnoreCase))
                    .Where(x => !x.Equals("OR", StringComparison.InvariantCultureIgnoreCase))
                    .ToArray();
// ReSharper restore PossibleNullReferenceException
//// ReSharper restore PossibleNullReferenceException
                if (splits.Length > 0)
                {
                    searchQueries.Add(splits);
                }
            }

            return searchQueries;
        }

        private static bool HasQuotes(string text)
        {
            return !string.IsNullOrEmpty(text) && text.Length > 1 && text.StartsWith("\"") && text.EndsWith("\"");
        }

        protected override List<string[]> Handle(Request request)
        {
            return Parse(request.SearchTerms, request.IgnoreLastCommaSeparatedTermIfNotAllDigits);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<List<string[]>>
        {
            public Request(string searchTerms, bool ignoreLastCommaSeparatedTermIfNotAllDigits = false)
            {
                SearchTerms = searchTerms;
                IgnoreLastCommaSeparatedTermIfNotAllDigits = ignoreLastCommaSeparatedTermIfNotAllDigits;
            }

            public string SearchTerms { get; }
            public bool IgnoreLastCommaSeparatedTermIfNotAllDigits { get; }
        }
    }
}