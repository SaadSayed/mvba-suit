using System;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ReturnIndicatorType : NamedConstant<ReturnIndicatorType>
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public const string TextReturn = "Return";
		// ReSharper disable once MemberCanBePrivate.Global
		public const string TextReturnColonSpace = "Returned: ";
		public static readonly ReturnIndicatorType WithDate = new ReturnIndicatorType("WithDate", "With Date", x => x.HasValue ? TextReturnColonSpace + x.Value.ToShortDateString() : "");
		public static readonly ReturnIndicatorType WithoutDate = new ReturnIndicatorType("WithoutDate", "Without Date", x => x.HasValue ? TextReturn : "");
		private readonly Func<DateTime?, string> _getDisplayText;

		private ReturnIndicatorType(string key, string description, Func<DateTime?, string> getDisplayText)
		{
			Description = description;
			_getDisplayText = getDisplayText;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }

		public string GetDisplayText(EnterprisePropertyAccount propertyAccount)
		{
			return _getDisplayText(GetReturnDate(propertyAccount));
		}

		public string GetDisplayText(PropertyAccount propertyAccount)
		{
			return _getDisplayText(GetReturnDate(propertyAccount));
		}

		private static DateTime? GetReturnDate(IHaveAccountData propertyAccount)
		{
			var mostRecentAddress = propertyAccount.CurrentOwner?.Address;
			return mostRecentAddress?.ReturnDate;
		}

		private static DateTime? GetReturnDate(PropertyAccount propertyAccount)
		{
			var mostRecentAddress = propertyAccount.MostRecentAddress();
			return mostRecentAddress?.ReturnDate;
		}
	}
}