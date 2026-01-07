using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Common.Xpertdoc.Model.Extensions
{
	public static class AddressLabelExtensions
	{
		public static string FormatUsingSeparator(this AddressLabel addressLabel, string separator, bool stateCodeInsteadOfStateName = false)
		{
			var labelParts = new List<string>();
			if (addressLabel.HasName)
			{
				labelParts.Add(addressLabel.Name);
			}
			if (addressLabel.HasCompany)
			{
				labelParts.Add(addressLabel.Company);
			}
			labelParts.Add(addressLabel.Address.FormatUsingSeparator(separator, stateCodeInsteadOfStateName));
			return labelParts.Join(separator);
		}

		public static string ToLetterAddress(this AddressLabel addressLabel, bool stateCodeInsteadOfStateName = false)
		{
			var labelParts = new List<string>();
			if (addressLabel.HasName)
			{
				labelParts.Add(addressLabel.Name);
			}
			if (addressLabel.HasCompany)
			{
				labelParts.Add(addressLabel.Company);
			}
			labelParts.Add(addressLabel.Address.ToLetterAddress(stateCodeInsteadOfStateName));
			return labelParts.Join(Environment.NewLine);
		}
	}
}