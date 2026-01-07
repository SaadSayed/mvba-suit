using System;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
	public class TdhcaFileColumn : NamedConstant<TdhcaFileColumn>
	{
		public static readonly TdhcaFileColumn LabelNumber = new TdhcaFileColumn("label-number","Label Number", 0, (x,v)=>x.LabelNumber = v);
		public static readonly TdhcaFileColumn SerialNumber = new TdhcaFileColumn("serial-number","Serial Number", 1, (x,v)=>x.SerialNumber = v);
		public static readonly TdhcaFileColumn TaxUnitNumber = new TdhcaFileColumn("tax-unit-number","Tax Unit Nbr", 2, (x,v)=>x.TaxUnitNumber = v);
		public static readonly TdhcaFileColumn TaxUnitName = new TdhcaFileColumn("tax-unit-name","Tax Unit Name", 3, (x,v)=>x.TaxUnitName = v);
		public static readonly TdhcaFileColumn RollAccountNumber = new TdhcaFileColumn("roll-account-number","Roll Accnt Nbr", 4, (x,v)=>x.RollAccountNumber = v);
		public static readonly TdhcaFileColumn TaxYear = new TdhcaFileColumn("tax-year","Year", 5, (x,v)=>x.TaxYear = int.TryParse(v, out var value) ? value : IoCUtility.GetInstance<IMediator>().CurrentDate().Year - 5);
		public static readonly TdhcaFileColumn Reason = new TdhcaFileColumn("reason","Reason", 6, (x,v)=>x.Reason = v);

		private TdhcaFileColumn(string key, string csvColumnHeader, int columnIndex, Action<TdhcaFileRecord, string> setValue)
		{
			Add(key, this);
			CsvColumnHeader = csvColumnHeader;
			ColumnIndex = columnIndex;
			SetValue = setValue;
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string CsvColumnHeader { get; }
		public int ColumnIndex { get; }
		public Action<TdhcaFileRecord, string> SetValue { get; }
	}

    public class TdhcaFileRecord
    {
        public string LabelNumber { get; set; }
        public string SerialNumber { get; set; }
        public string TaxUnitNumber { get; set; }
        public string TaxUnitName { get; set; }
        public string RollAccountNumber { get; set; }
        public int TaxYear { get; set; }
        public string Reason { get; set; }
    }

}