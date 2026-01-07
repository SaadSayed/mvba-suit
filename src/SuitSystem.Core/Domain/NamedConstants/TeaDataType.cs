using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class TeaDataType : NamedConstant<TeaDataType>
	{
		public static readonly TeaDataType Adjustment = new TeaDataType("ADJ");
		public static readonly TeaDataType BeginningBalance = new TeaDataType("BB");
		public static readonly TeaDataType DebtServiceCollection = new TeaDataType("DSC");
		public static readonly TeaDataType EndingBalance = new TeaDataType("EB");
		public static readonly TeaDataType Levy = new TeaDataType("Levy");
		public static readonly TeaDataType MaintenanceCollection = new TeaDataType("MC");
		public static readonly TeaDataType TotalAdjustment = new TeaDataType("Total ADJ");
		public static readonly TeaDataType TotalBeginningBalance = new TeaDataType("Total BB");
		public static readonly TeaDataType TotalDebtServiceCollection = new TeaDataType("Total DSC");
		public static readonly TeaDataType TotalEndingBalance = new TeaDataType("Total EB");
		public static readonly TeaDataType TotalLevy = new TeaDataType("Total Levy");
		public static readonly TeaDataType TotalMaintenanceCollection = new TeaDataType("Total MC");

		private TeaDataType(string key)
		{
			Add(key, this);
		}
	}
}