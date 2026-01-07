using System;

using MvbaMapper;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Domain.Converters
{
	public class NullableDateTimeToUtcConverter : ITypeConverter
	{
		public Func<Type, Type, bool> CanConvert => (a, b) => a == typeof(DateTime?) && b == typeof(DateTime?);
		public Func<object, object> Convert => o => ((DateTime?)o).TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
	}
}