using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class BaseTaxType : NamedConstant<BaseTaxType>
	{
		public static readonly BaseTaxType Mois = new BaseTaxType(
			"maint/interest",
			"M&O/I&S",
			CalculateFromMoisTax);
		[DefaultKey]
		public static readonly BaseTaxType Total = new BaseTaxType(
			"base tax",
			"Total",
			CalculateFromBaseTax);

		private BaseTaxType(string key, string description, Func<decimal, decimal, decimal, decimal, MidpointRounding, decimal> calculateAmountOwed)
		{
			Description = description;
			CalculateAmountOwed = calculateAmountOwed;
			Add(key, this);
		}

		public Func<decimal, decimal, decimal, decimal, MidpointRounding, decimal> CalculateAmountOwed { get; }
		public string Description { get; }

		public static decimal CalculateFromBaseTax(decimal rate, decimal baseTax, decimal maintenanceOperationsTax, decimal interestSinkingTax, MidpointRounding midpointRounding)
		{
			return Math.Round(rate * baseTax, 2, midpointRounding);
		}

		public static decimal CalculateFromMoisTax(decimal rate, decimal baseTax, decimal maintenanceOperationsTax, decimal interestSinkingTax, MidpointRounding midpointRounding)
		{
			if (maintenanceOperationsTax == 0 && interestSinkingTax == 0)
			{
				return CalculateFromBaseTax(rate, baseTax, maintenanceOperationsTax, interestSinkingTax, midpointRounding);
			}
			return Math.Round(rate * maintenanceOperationsTax, 2, midpointRounding)
				   + Math.Round(rate * interestSinkingTax, 2, midpointRounding);
		}
	}
}