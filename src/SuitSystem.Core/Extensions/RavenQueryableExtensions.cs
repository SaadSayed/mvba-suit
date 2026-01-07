using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Queries;

using SuitSystem.Core.Service;

namespace SuitSystem.Core.Extensions
{
    public static class RavenQueryableExtensions
    {
        public static IRavenQueryable<T> SearchTextUsingOr<T>(this IRavenQueryable<T> query, Expression<Func<T, object>> field, string keywords)
        {
            if (string.IsNullOrEmpty(keywords))
            {
                return query;
            }

            var fixedTerms = ParseSearchTerms.RemovePunctuationAndStopWords(keywords);
            if (fixedTerms.Length == 0)
            {
                return query;
            }

            return fixedTerms
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries) //                          vs prev filter         searchTerms
                .Aggregate(query, (q, searchTerms) => q.Search(field, searchTerms, 1, SearchOptions.Or, SearchOperator.And));
        }

        public static IRavenQueryable<T> SearchTextUsingAnd<T>(this IRavenQueryable<T> query, Expression<Func<T, object>> field, string keywords)
        {
            if (string.IsNullOrEmpty(keywords))
            {
                return query;
            }

            var (nonPunctuationTerms, punctuationTermPairs) = GetSearchTermsForWithAndWithoutPunctuationSearch(keywords);
            if (nonPunctuationTerms.Count == 0 && punctuationTermPairs.Count == 0)
            {
                return query;
            }

            // ReSharper disable once ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
            foreach (var term in nonPunctuationTerms)
            {
                // These terms don't have punctuation. We want all of them so we use SearchOperator.And
                //                                          vs prev filter         searchTerms
                query = query.Search(field, term, 1, SearchOptions.And, SearchOperator.And);
            }

            // ReSharper disable once ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
            foreach (var termPair in punctuationTermPairs)
            {
                // term pair has the term, i.e. "7-S" and the term without punctuation, i.e. "7S"
                // in a single string like "7-S 7S"
                // we'll take either, so use SearchOperator.Or
                //                                          vs prev filter         searchTerms
                // ReSharper disable once RedundantArgumentDefaultValue
                query = query.Search(field, termPair.Item1 + " " + termPair.Item2, 1, SearchOptions.And, SearchOperator.Or);
            }

            return query;
        }

        public static (List<string> nonPunctuationTerms, List<ValueTuple<string, string>> punctuationTermPairs) GetSearchTermsForWithAndWithoutPunctuationSearch(string keywords)
        {
            // the original words excluding stop words
            var withoutStopWords = ParseSearchTerms.RemoveStopWords(keywords);
            if (withoutStopWords.Length == 0)
            {
                return new ValueTuple<List<string>, List<ValueTuple<string, string>>>(new List<string>(), new List<ValueTuple<string, string>>());
            }

            // all the non-stop words with (most) punctuation removed
            var withoutPunctuation = ParseSearchTerms.RemovePunctuation(withoutStopWords);

            var termsWithoutStopWords = withoutStopWords.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToHashSet();
            var termsWithoutPunctuation = withoutPunctuation.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToHashSet();

            // words that are in both didn't have punctuation
            var nonPunctuationTerms = termsWithoutStopWords.Where(x => termsWithoutPunctuation.Contains(x)).ToList();
            var remainderWithPunctuation = termsWithoutStopWords.Where(x => !termsWithoutPunctuation.Contains(x)).ToList();
            var punctuationTermPairs = remainderWithPunctuation.Count == 0
                ? new List<ValueTuple<string, string>>()
                : Enumerable.Range(0, remainderWithPunctuation.Count)
                    .Select(x => new ValueTuple<string, string>(remainderWithPunctuation[x], ParseSearchTerms.RemovePunctuation(remainderWithPunctuation[x])))
                    .ToList();
            return (nonPunctuationTerms, punctuationTermPairs);
        }
    }
}