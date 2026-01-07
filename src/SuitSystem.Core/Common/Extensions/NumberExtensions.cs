using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Extensions
{
	public static class NumberExtensions
	{
        public static string GroupNumbersAsText([CanBeNull] this IList<int> values)
        {
            if (values is null || values.Count == 0)
            {
                return "";
            }

            var distinctList = values.Distinct().OrderBy(x=>x).ToArray();
            var length = distinctList.Length;

            var formattedString = new StringBuilder();
            var start = distinctList[0];
            var end = start;

            for (var i = 1; i < length; i++)
            {
                if (distinctList[i] == end + 1)
                {
                    // Extend the range to include the current number
                    end = distinctList[i];
                }
                else
                {
                    // Append the current range and start a new range
                    AppendRangeToStringBuilder(formattedString, start, end);
                    start = distinctList[i];
                    end = start;
                }
            }

            // Append the last range
            AppendRangeToStringBuilder(formattedString, start, end);

            // Remove the trailing comma and space
            if (formattedString.Length > 0)
            {
                formattedString.Length -= 2;
            }

            return formattedString.ToString();
        }

        private static void AppendRangeToStringBuilder(StringBuilder stringBuilder, int start, int end)
        {
            if (start == end)
            {
                // Append the single number
                stringBuilder.Append(start);
            }
            else
            {
                // Append the range
                stringBuilder.AppendFormat("{0}-{1}", start, end);
            }
            // Add a comma and space to separate the ranges
            stringBuilder.Append(", ");
        }

        public static string GroupNumbersAsTextLong([CanBeNull] this IEnumerable<int> values)
		{
			if (values is null)
			{
				return "";
			}

			var distinctList = values.Distinct().OrderBy(x => x).ToArray();
            if (distinctList.Length == 0)
            {
                return "";
            }
            if (distinctList.Length == 1)
            {
                return distinctList[0].ToString();
            }

            if (distinctList.Length == 2 && distinctList[0] >= SuitSystem.Core.Constants.Years.MinDateYear)
            {
                return distinctList[0] + " and " + distinctList[1];
            }

            var stringRanges = new List<string>();
            foreach (var (start, end) in GetRanges(distinctList))
            {
                if (start == end)
                {
                    stringRanges.Add(start.ToString());
                    continue;
                }
                stringRanges.Add(start+"-"+end);
            }

            if (stringRanges.Count == 2)
            {
                return stringRanges.Join(" and ");
            }

            if (stringRanges.Count > 1 && distinctList[0] >= SuitSystem.Core.Constants.Years.MinDateYear)
            {
                stringRanges[stringRanges.Count - 1] = "and " + stringRanges[stringRanges.Count - 1];
            }
            var formatted = stringRanges.Join(", ");
			return formatted;

            IEnumerable<Tuple<int,int>> GetRanges(IList<int> list)
            {
                int? rangeStart = null; // index
                var prevValue = list[0]; // value
                var index = -1;
                foreach (var value in list)
                {
                    index += 1;
                    if (!rangeStart.HasValue)
                    {
                        rangeStart = index;
                        prevValue = value;
                        continue;
                    }
                    if (value == prevValue + 1)
                    {
                        prevValue = value;
                        continue;
                    }

                    yield return new Tuple<int, int>(list[rangeStart.Value], prevValue);
                    prevValue = value;
                    rangeStart = index;
                }

                if (rangeStart.HasValue)
                {
                    yield return new Tuple<int, int>(list[rangeStart.Value], prevValue);
                }
            }
        }
	}
}