using System;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Common.Dataload
{
	public class MapoutFileColumn : NamedConstant<MapoutFileColumn>
	{
		// ordered by column index


		public static readonly MapoutFileColumn Id = new MapoutFileColumn("ID", 0, (x, v) => x.Id = v, r => r.Id);
		public static readonly MapoutFileColumn TaxRollKey = new MapoutFileColumn("Tax_Roll_Key", 1, (x, v) => x.TaxRollKey = v, r => r.TaxRollKey);
		public static readonly MapoutFileColumn JurisdictionCode = new MapoutFileColumn("Jurisdiction_LNumber", 2, (x, v) => x.JurisdictionCode = v, r => r.JurisdictionCode);
		public static readonly MapoutFileColumn TaxType = new MapoutFileColumn("Type_Tax", 3, (x, v) => x.PropertyType = v, r => r.PropertyType);
		public static readonly MapoutFileColumn AccountNumber = new MapoutFileColumn("Account_Number", 4, (x, v) => x.AccountNumber = v, r => r.AccountNumber);
		public static readonly MapoutFileColumn GeoNumber = new MapoutFileColumn("Geo_Number", 5, (x, v) => x.GeoNumber = v, r => r.GeoNumber);
		public static readonly MapoutFileColumn SubjurisdictionCode = new MapoutFileColumn("Subjurisdiction_Code", 6, (x, v) => x.SubjurisdictionCode = v, r => r.SubjurisdictionCode);
		public static readonly MapoutFileColumn TaxYear = new MapoutFileColumn("Tax_Year", 7, (x, v) => x.TaxYear = v, r => r.TaxYear);
		public static readonly MapoutFileColumn Name1 = new MapoutFileColumn("Name_1", 8, (x, v) => x.Name1 = v, r => r.Name1);
		public static readonly MapoutFileColumn Name2 = new MapoutFileColumn("Name_2", 9, (x, v) => x.Name2 = v, r => r.Name2);
		
		public static readonly MapoutFileColumn MailingAddress1 = new MapoutFileColumn("Mailing_Address_1", 10,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.MailingAddress is null)
					{
						x.MailingAddress = new Address();
					}

					x.MailingAddress.Street = v;
				}
			}, r => r.MailingAddress?.Street);

		public static readonly MapoutFileColumn MailingAddress2 = new MapoutFileColumn("Mailing_Address_2", 11,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.MailingAddress is null)
					{
						x.MailingAddress = new Address();
					}

					x.MailingAddress.CareOf = v;
				}
			}, r => r.MailingAddress?.CareOf);

		public static readonly MapoutFileColumn MailingAddressCity = new MapoutFileColumn("Mailing_Address_City", 12,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.MailingAddress is null)
					{
						x.MailingAddress = new Address();
					}

					x.MailingAddress.City = v;
				}
			}, r => r.MailingAddress?.City);

		public static readonly MapoutFileColumn MailingAddressState = new MapoutFileColumn("Mailing_Address_State", 13,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.MailingAddress is null)
					{
						x.MailingAddress = new Address();
					}

					x.MailingAddress.State = v;
				}
			}, r => r.MailingAddress?.State);

		public static readonly MapoutFileColumn MailingAddressZipCode = new MapoutFileColumn("Mailing_Address_Zipcode", 14,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.MailingAddress is null)
					{
						x.MailingAddress = new Address();
					}

					x.MailingAddress.ZipCode = v;
				}
			}, r => r.MailingAddress?.ZipCode);

		public static readonly MapoutFileColumn MailingAddressZipPlus = new MapoutFileColumn("Mailing_Address_Zipplus", 15,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.MailingAddress is null)
					{
						x.MailingAddress = new Address();
					}

					x.MailingAddress.ZipPlus = v;
				}
			}, r => r.MailingAddress?.ZipPlus);
		public static readonly MapoutFileColumn ReturnIndicator = new MapoutFileColumn("Return_Indicator", 16, (x, v) => x.ReturnIndicator = v, r => r.ReturnIndicator);
		public static readonly MapoutFileColumn LegalPropertyDescription = new MapoutFileColumn("Legal_Property_Description", 17, (x, v) => x.LegalDescription = v, r => r.LegalDescription);
		public static readonly MapoutFileColumn HoldIndicator = new MapoutFileColumn("Hold_Indicator", 18, (x, v) => x.HoldIndicator = v, r => r.HoldIndicator);
		public static readonly MapoutFileColumn SitusAddress1 = new MapoutFileColumn("Situs_Address_1", 19,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.SitusAddress is null)
					{
						x.SitusAddress = new Address();
					}

					x.SitusAddress.Street = v;
				}
			}, r => r.SitusAddress?.Street);

		public static readonly MapoutFileColumn SitusAddress2 = new MapoutFileColumn("Situs_Address_2", 20,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.SitusAddress is null)
					{
						x.SitusAddress = new Address();
					}

					x.SitusAddress.CareOf = v;
				}
			}, r => r.SitusAddress?.CareOf);

		public static readonly MapoutFileColumn SitusAddressCity = new MapoutFileColumn("Situs_Address_City", 21,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.SitusAddress is null)
					{
						x.SitusAddress = new Address();
					}

					x.SitusAddress.City = v;
				}
			}, r => r.SitusAddress?.City);

		public static readonly MapoutFileColumn SitusAddressState = new MapoutFileColumn("Situs_Address_State", 22,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.SitusAddress is null)
					{
						x.SitusAddress = new Address();
					}

					x.SitusAddress.State = v;
				}
			}, r => r.SitusAddress?.State);

		public static readonly MapoutFileColumn SitusAddressZipCode = new MapoutFileColumn("Situs_Address_Zipcode", 23,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.SitusAddress is null)
					{
						x.SitusAddress = new Address();
					}

					x.SitusAddress.ZipCode = v;
				}
			}, r => r.SitusAddress?.ZipCode);
		public static readonly MapoutFileColumn SitusAddressZipPlus = new MapoutFileColumn("Situs_Address_Zipplus", 24,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.SitusAddress is null)
					{
						x.SitusAddress = new Address();
					}

					x.SitusAddress.ZipPlus = v;
				}
			}, r => r.SitusAddress?.ZipPlus);
		public static readonly MapoutFileColumn OriginalTax = new MapoutFileColumn("Original_Tax", 25, 
			(x, v) =>
			{
				if (v.Length > 0 && decimal.TryParse(v, out var value))
				{
					x.OriginalTax = value;
				}				
				else
				{
					if (!x.ColumnsWithErrors.ContainsKey(OriginalTax.Key))
					{
						x.ColumnsWithErrors.Add(OriginalTax.Key, v);
					}
				}
			}, r => r.OriginalTax?.ToString());
		
		public static readonly MapoutFileColumn MaintenanceOperationsTax = new MapoutFileColumn("M_O_Tax", 26, 
			(x, v) =>
			{
				if (v.Length > 0 && decimal.TryParse(v, out var value))
				{
					x.MaintenanceOperationsTax = value;
				}				
				else
				{
					if (!x.ColumnsWithErrors.ContainsKey(MaintenanceOperationsTax.Key))
					{
						x.ColumnsWithErrors.Add(MaintenanceOperationsTax.Key, v);
					}
				}
				
			}, r => r.MaintenanceOperationsTax?.ToString("0.00"));
		public static readonly MapoutFileColumn InterestSinkingTax = new MapoutFileColumn("I_S_Tax", 27, 
			(x, v) =>
			{
				if (v.Length > 0 && decimal.TryParse(v, out var value))
				{
					x.InterestSinkingTax = value;
				}				
				else
				{
					if (!x.ColumnsWithErrors.ContainsKey(InterestSinkingTax.Key))
					{
						x.ColumnsWithErrors.Add(InterestSinkingTax.Key, v);
					}
				}
			}, r => r.InterestSinkingTax?.ToString("0.00"));
		public static readonly MapoutFileColumn BaseTax = new MapoutFileColumn("Base_Tax", 28,
			(x, v) =>
			{
				if (v.Length > 0 && decimal.TryParse(v, out var value))
				{
					x.BaseTax = value;
				}
				else
				{
					if (!x.ColumnsWithErrors.ContainsKey(BaseTax.Key))
					{
						x.ColumnsWithErrors.Add(BaseTax.Key, v);
					}
				}
			}, r => r.BaseTax.ToString("0.00"));
		public static readonly MapoutFileColumn Comment = new MapoutFileColumn("Comment", 29, (x, v) => x.Comment = v, r => r.Comment);
		public static readonly MapoutFileColumn SueIndicator = new MapoutFileColumn("Sue_Indicator", 30, (x, v) => x.SueIndicator = v, r => r.SueIndicator);
		public static readonly MapoutFileColumn CancelIndicator = new MapoutFileColumn("Cancel_Indicator", 31, (x, v) => x.CancelIndicator = v, r => r.CancelIndicator);
		public static readonly MapoutFileColumn PaidIndicator = new MapoutFileColumn("Paid_Indicator", 32, (x, v) => x.PaidIndicator = v, r => r.PaidIndicator);
		public static readonly MapoutFileColumn Cause = new MapoutFileColumn("Cause", 33, (x, v) => x.Cause = v, r => r.Cause);
		public static readonly MapoutFileColumn Bankruptcy = new MapoutFileColumn("Bankruptcy", 34, (x, v) => x.Bankruptcy = v, r => r.Bankruptcy);

		public static readonly MapoutFileColumn JurisCause = new MapoutFileColumn("Juris_Cause", 35, (x, v) => x.JurisCause = v, r => r.JurisCause);
		public static readonly MapoutFileColumn RollbackSupIndicator = new MapoutFileColumn("Rollback_Sup_Indicator", 36, (x, v) => x.RollbackSupIndicator = v, r => r.RollbackSupIndicator);
		public static readonly MapoutFileColumn RollbackSupDate = new MapoutFileColumn("Rollback_Sup_Date", 37, (x, v) => x.RollbackSupDate = v, r => r.RollbackSupDate);
		public static readonly MapoutFileColumn JudgmentDate = new MapoutFileColumn("Judgment_Date", 38, (x, v) => x.JudgmentDate = v, r => r.JudgmentDate);
		public static readonly MapoutFileColumn LastPersonToUpdate = new MapoutFileColumn("Last_Person_to_Update", 39, (x, v) => x.LastPersonToUpdate = v, r => r.LastPersonToUpdate);
		public static readonly MapoutFileColumn FileDate = new MapoutFileColumn("Last_Update", 40, (x, v) => x.FileDate = v, r => r.FileDate);

		public static readonly MapoutFileColumn Acres = new MapoutFileColumn("Acres", 41,
			(x, v) =>
			{
				if (v.Length > 0 && decimal.TryParse(v, out var value))
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.Acres = value;
				}
				else
				{
					if (!x.ColumnsWithErrors.ContainsKey(BaseTax.Key))
					{
						x.ColumnsWithErrors.Add(BaseTax.Key, v);
					}
				}
			}, r => r.LegalInfo?.Acres?.ToString("#0.0000#"));
		public static readonly MapoutFileColumn Tract = new MapoutFileColumn("Tract", 42,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.Tract = v;
				}
			}, r => r.LegalInfo?.Tract);
		public static readonly MapoutFileColumn Block = new MapoutFileColumn("Block", 43,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.Block = v;
				}
			}, r => r.LegalInfo?.Block);
		public static readonly MapoutFileColumn Lot = new MapoutFileColumn("Lot", 44,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.Lot = v;
				}
			}, r => r.LegalInfo?.Lot);
		public static readonly MapoutFileColumn Addition = new MapoutFileColumn("Addition", 45,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.Addition = v;
				}
			}, r => r.LegalInfo?.Addition);

		
		public static readonly MapoutFileColumn MineralInterest = new MapoutFileColumn("Mineral_Interest", 46, 
			(x, v) =>
			{
				if (v.Length > 0 && decimal.TryParse(v, out var value))
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}
					x.LegalInfo.MineralInterest = value;
				}				
				else
				{
					if (!x.ColumnsWithErrors.ContainsKey(MineralInterest.Key))
					{
						x.ColumnsWithErrors.Add(MineralInterest.Key, v);
					}
				}
			}, r => r.LegalInfo?.MineralInterest?.ToString());
		public static readonly MapoutFileColumn TypeInterest = new MapoutFileColumn("Type_Interest", 47, 
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.TypeInterest = v;
				}
			}, r => r.LegalInfo?.TypeInterest);
		public static readonly MapoutFileColumn DecimalInterest = new MapoutFileColumn("Decimal_Interest", 48, 
			(x, v) =>
			{
				if (v.Length > 0 && decimal.TryParse(v, out var value))
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.DecimalInterest = value;
				}				
				else
				{
					if (!x.ColumnsWithErrors.ContainsKey(DecimalInterest.Key))
					{
						x.ColumnsWithErrors.Add(DecimalInterest.Key, v);
					}
				}
			}, r => r.LegalInfo?.DecimalInterest?.ToString());
		public static readonly MapoutFileColumn LeaseType = new MapoutFileColumn("Lease_Type", 49,
			(x, v) =>
			{
				if (v.Length > 0)
				{
					if (x.LegalInfo is null)
					{
						x.LegalInfo = new LegalInfo();
					}

					x.LegalInfo.LeaseType = v;
				}
			}, r => r.LegalInfo?.LeaseType);

		public static readonly MapoutFileColumn MineralLeaseNumber = new MapoutFileColumn("Mineral_Lease_Number", 50, 
			(x, v) =>
			{
				if (x.LegalInfo is null)
				{
					x.LegalInfo = new LegalInfo();
				}

				x.LegalInfo.MineralLeaseNumber = v;
			}, r => r.LegalInfo?.MineralLeaseNumber?.ToString());
		public static readonly MapoutFileColumn Receipt = new MapoutFileColumn("Receipt", 51, (x, v) => x.Receipt = v, r => r.Receipt);
		public static readonly MapoutFileColumn JudgmentFromYear = new MapoutFileColumn("Judgment_From_Yr", 52, (x, v) => x.JudgmentFromYear = v, r => r.JudgmentFromYear);
		public static readonly MapoutFileColumn JudgmentToYear = new MapoutFileColumn("Judgment_To_Yr", 53, (x, v) => x.JudgmentToYear = v, r => r.JudgmentToYear);

		public static readonly MapoutFileColumn PayoutYear = new MapoutFileColumn("Payout_YY", 54, (x, v) => x.PayoutYear = v, r => r.PayoutYear);
		public static readonly MapoutFileColumn PayoutMonth = new MapoutFileColumn("Payout_MM", 55, (x, v) => x.PayoutMonth = v, r => r.PayoutMonth);
		public static readonly MapoutFileColumn PayoutDay = new MapoutFileColumn("Payout_DD", 56, (x, v) => x.PayoutDay = v, r => r.PayoutDay);
		public static readonly MapoutFileColumn Law3311Flag = new MapoutFileColumn("Law_3311_Flag", 57, (x, v) => x.Law3311Flag = v, r => r.Law3311Flag);


		private MapoutFileColumn(string key, int columnIndex,
			Action<MapoutFileRecord, string> setValue,
			Func<MapoutFileRecord,string> getStringValue)
		{
			Add(key, this);
			ColumnIndex = columnIndex;
			SetValue = setValue;
			GetStringValue = getStringValue;
		}

		public int ColumnIndex { get; }

		public Action<MapoutFileRecord, string> SetValue { get; }
		public Func<MapoutFileRecord, string> GetStringValue { get; }
	}
}