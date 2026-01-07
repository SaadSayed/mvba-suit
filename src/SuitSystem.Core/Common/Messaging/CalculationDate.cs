using System;

using JetBrains.Annotations;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Common.Messaging
{
	[Serializable]
	public class CalculationDate : IComparable<CalculationDate>, IEquatable<CalculationDate>
	{
		public CalculationDate(int month, int year)
		{
			Month = month;
			Year = year;
		}

        public CalculationDate([NotNull] RequestCalculationDate requestCalculationDate)
        {
            Month = requestCalculationDate.Month.ToInt32(); // not checked
            Year = requestCalculationDate.Year.ToInt32(); // not checked
        }

        public int Month { get; }
		public int Year { get; }

		public DateTime Date => new DateTime(Year, Month, 1);
        [JsonIgnore] // otherwise you get a StackOverflow exception due to infinite depth
		public CalculationDate NextMonth
		{
			get
			{
				var nextMonth = Date.AddMonths(1);
				return new CalculationDate(nextMonth.Month, nextMonth.Year);
			}
		}

		public static implicit operator CalculationDate(DateTime date)
		{
			return new CalculationDate(year: date.Year, month:date.Month);
		}

		public override string ToString()
		{
			return DisplayString;
		}

		public string DisplayString => $"{Month:D2}/{Year}";

		public static CalculationDate FromDate(DateTime dateTime)
		{
			return dateTime;
		}

		public int CompareTo(CalculationDate other)
		{
			if (ReferenceEquals(this, other))
			{
				return 0;
			}

			if (ReferenceEquals(null, other))
			{
				return 1;
			}

			var monthComparison = Month.CompareTo(other.Month);
			if (monthComparison != 0)
			{
				return monthComparison;
			}

			return Year.CompareTo(other.Year);
		}

		public bool Equals(CalculationDate other)
		{
			if (ReferenceEquals(null, other))
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return Month == other.Month && Year == other.Year;
		}

		public override bool Equals(object obj)
		{
			if (ReferenceEquals(null, obj))
			{
				return false;
			}

			if (ReferenceEquals(this, obj))
			{
				return true;
			}

			if (obj.GetType() != GetType())
			{
				return false;
			}

			return Equals((CalculationDate)obj);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Month, Year);
		}
	}

    public class RequestCalculationDate : IAmValidatable
    {
        public RequestCalculationDate()
        {
            // for Json
            Year = "";
            Month = "";
        }

        public RequestCalculationDate(int month, int year)
        {
            Year = year.ToString();
            Month = $"{month:D2}";
        }
        public RequestCalculationDate([NotNull] string month, [NotNull] string year)
        {
            Year = year;
            Month = month;
        }

        [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
        public string Year { get; set; }
        [TsNotNull, NotNull, ValidationType(FieldValidationType.Month)]
        public string Month { get; set; }

        public override string ToString()
        {
            return $"{Month}/{Year}";
        }
    }
}