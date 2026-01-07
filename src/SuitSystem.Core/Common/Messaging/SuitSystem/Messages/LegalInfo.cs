using System;
using System.Collections.Generic;
using System.Text;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    public class LegalInfo : IEquatable<LegalInfo>
	{
		public decimal? Acres { get; set; }
        [CanBeNull]
		public string Lot { get; set; }
        [CanBeNull]
		public string Block { get; set; }
        [CanBeNull]
		public string Tract { get; set; }
        [CanBeNull]
		public string Addition { get; set; }
		public decimal? MineralInterest { get; set; }
        [CanBeNull]
		public string TypeInterest { get; set; }
		public decimal? DecimalInterest { get; set; }
        [CanBeNull]
		public string LeaseType { get; set; }
        [CanBeNull]
		public string MineralLeaseNumber { get; set; }

		public string AddToLegalDescription(string legalDescription)
		{
			return Utility.AddToLegalDescription(legalDescription,
				Acres.HasValue ? Acres.ToString() : null,
				Lot,
				Block,
				Tract,
				Addition,
				MineralInterest.HasValue ? MineralInterest.ToString() : null,
				TypeInterest,
				DecimalInterest.HasValue ? DecimalInterest.ToString() : null,
				LeaseType,
				MineralLeaseNumber
			);
		}

		public int Hash => GetHashCode();

		public override int GetHashCode()
		{
			return HashString.GetHashCode();
		}

		public static IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder([CanBeNull] LegalInfo legalInfo)
		{
			yield return new Tuple<string, string, string>("Acres", "A", !(legalInfo?.Acres is null) ? legalInfo.Acres.GetHashCode().ToString() : "");
			yield return new Tuple<string, string, string>("Lot", "L", !(legalInfo is null) ? legalInfo.Lot??"" : "");
			yield return new Tuple<string, string, string>("Block", "B", !(legalInfo is null) ? legalInfo.Block ?? "" : "");
			yield return new Tuple<string, string, string>("Tract", "T", !(legalInfo is null) ? legalInfo.Tract??"" : "");
			yield return new Tuple<string, string, string>("Addition", "Ad", !(legalInfo is null) ? legalInfo.Addition??"" : "");
			yield return new Tuple<string, string, string>("MineralInterest", "MI", !(legalInfo?.MineralInterest is null) ? legalInfo.MineralInterest.GetHashCode().ToString() : "");
			yield return new Tuple<string, string, string>("TypeInterest", "TI", !(legalInfo is null) ? legalInfo.TypeInterest??"" : "");
			yield return new Tuple<string, string, string>("DecimalInterest", "DI", !(legalInfo?.DecimalInterest is null) ? legalInfo.DecimalInterest.GetHashCode().ToString() : "");
			yield return new Tuple<string, string, string>("LeaseType", "LT", !(legalInfo is null) ? legalInfo.LeaseType??"" : "");
			yield return new Tuple<string, string, string>("MineralLeaseNumber", "MLN", !(legalInfo?.MineralLeaseNumber is null) ? legalInfo.MineralLeaseNumber.GetHashCode().ToString() : "");
		}

		private string HashString
		{
			get
			{
				var sb = new StringBuilder();
				foreach (var (_, item2, item3) in GetHashFieldValuesInOrder(this))
				{
					sb.AppendFormat("{0}:{1}\r\n", item2, item3);
				}
				return sb.ToString();
			}
		}

		public override string ToString()
		{
			var sb = new StringBuilder();
			foreach (var field in GetHashFieldValuesInOrder(this))
			{
				sb.AppendLine(field.Item3);
			}
			return sb.ToString();
		}

		public bool Equals(LegalInfo other)
		{
			if (other is null) return false;
			if (ReferenceEquals(this, other)) return true;
			return Acres == other.Acres && 
			       string.Equals(Lot, other.Lot, StringComparison.CurrentCultureIgnoreCase) && 
			       string.Equals(Block, other.Block, StringComparison.CurrentCultureIgnoreCase) && 
			       string.Equals(Tract, other.Tract, StringComparison.CurrentCultureIgnoreCase) && 
			       string.Equals(Addition, other.Addition, StringComparison.CurrentCultureIgnoreCase) && 
			       MineralInterest == other.MineralInterest && 
			       string.Equals(TypeInterest, other.TypeInterest, StringComparison.CurrentCultureIgnoreCase) && 
			       DecimalInterest == other.DecimalInterest && 
			       string.Equals(LeaseType, other.LeaseType, StringComparison.CurrentCultureIgnoreCase) && 
			       MineralLeaseNumber == other.MineralLeaseNumber;
		}

		public override bool Equals(object obj)
		{
			if (obj is null) return false;
			if (ReferenceEquals(this, obj)) return true;
			if (obj.GetType() != GetType()) return false;
			return Equals((LegalInfo) obj);
		}
	}
}