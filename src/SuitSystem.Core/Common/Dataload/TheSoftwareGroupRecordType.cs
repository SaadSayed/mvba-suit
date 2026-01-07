using System;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public class TheSoftwareGroupRecordType : NamedConstant<TheSoftwareGroupRecordType>
	{
		public static readonly TheSoftwareGroupRecordType Intro = new TheSoftwareGroupRecordType("intro", (l, ln) => ln == 1 && TheSoftwareGroupDataColumn.IsEndOfLineIndex(l.Length) && l[767] == '1', 1);
		public static readonly TheSoftwareGroupRecordType TaxRecord = new TheSoftwareGroupRecordType("tax-record", (l, ln) =>
		{
//			if (Totals.IsMatch(l, ln))
//			{
//				return false;
//			}
//
//			if (Intro.IsMatch(l, ln))
//			{
//				return false;
//			}
//
//			if (Summary.IsMatch(l, ln))
//			{
//				return false;
//			}

			var subType = TheSoftwareGroupDataColumn.GetSubType(l);
			if (subType == TheSoftwareGroupDataColumn.SubType.Unknown)
			{
				return false;
			}
			var isType2 = new DataloadFileLine(l, 0, y=>TheSoftwareGroupDataColumn.GetField(subType, y)).GetValue(TheSoftwareGroupDataColumn.FieldNames.RecordType).StringValue == "2";
			if (TheSoftwareGroupDataColumn.IsEndOfLineIndex(l.Length))
			{
				return isType2;
			}
			var cleaned = l.Replace((char)0xC6 + "", "").Replace((char)0xC3 + "", "");

			if (!TheSoftwareGroupDataColumn.IsEndOfLineIndex(cleaned.Length))
			{
				return false;
			}

			return isType2;
		}, 2);
		public static readonly TheSoftwareGroupRecordType Totals = new TheSoftwareGroupRecordType("totals", (l, ln) => l.StartsWith("TOTALS ") && l[l.LastIndexOfAny(new []{'0','1','2','3','4','5','6','7','8','9'})] == '3', 3);
		public static readonly TheSoftwareGroupRecordType Summary = new TheSoftwareGroupRecordType("summary", (l, ln) => TheSoftwareGroupDataColumn.IsEndOfLineIndex(l.Length) && l[20] == '4', 4);

		public Func<string, int, bool> IsMatch { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int Order { get; }

		private TheSoftwareGroupRecordType(string key, Func<string, int, bool> isMatch, int order)
		{
			IsMatch = isMatch;
			Order = order;
			Add(key, this);
		}
	}
}