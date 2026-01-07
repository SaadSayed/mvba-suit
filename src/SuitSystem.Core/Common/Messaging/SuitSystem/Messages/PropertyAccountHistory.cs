using System;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    public class PropertyAccountHistory
	{
        public const string MailReturnRemovedForMessage = "Mail return removed for: ";
        public DateTime CreateDate { get; set; }
		public DateTime? DeletedDate { get; set; }
		public string DeletingUser { get; set; }
		[CanBeNull]
        public string Description { get; set; }

		/// <summary>
		/// used by Enterprise for export
		/// </summary>
		[Obsolete("use EventDate")]
		public DateTime? TransactionDate
		{
			get => EventDate;
			set => EventDate = value;
		}

		public DateTime? EventDate { get; set; }
		public string TypeCode { get; set; }
		public string User { get; set; }
        [CanBeNull]
		public Owner OwnerDetails {get; set; }

		public void Migrate(UserCache userCache)
		{
			if (!TypeCode.Equals(PropertyAccountHistoryType.AddressHistory.Description, StringComparison.CurrentCultureIgnoreCase))
			{
				return;
			}

			if (!Description?.Contains("|") ?? false)
			{
				return;
			}

			if (OwnerDetails is null)
			{
				OwnerDetails = new Owner
				{
					Name = "",
				};
			}

			if (OwnerDetails.Address is null)
			{
				OwnerDetails.Address = new Address();
			}

			var line = Description ?? "";

			//     0                  1                 2        3       4      5         6       7           8          9              10                    11
			// UpdateSource | PreviousAddressName1 |  Name2 | Street | City | State | ZipCode | ZipPlus | ReturnDate | ReturnType | PreviousAddressSource | PreviousAddressAddDate
			var parts = line.Split('|');
			OwnerDetails.Name = parts[1];
			OwnerDetails.Address.CareOf = parts[2];
			OwnerDetails.Address.Street = parts[3];
			OwnerDetails.Address.City = parts[4];
			OwnerDetails.Address.State = parts[5];
			OwnerDetails.Address.ZipCode = parts[6];
			OwnerDetails.Address.ZipPlus = parts[7];
			if (parts[8].Length >= 8)
			{
				if (DateTime.TryParse(parts[8], out var result))
				{
					OwnerDetails.Address.ReturnDate = result;
				}
			}

			if (parts[9].Length > 0)
			{
				OwnerDetails.Address.ReturnType = parts[9];
			}

			OwnerDetails.Address.AddressType = parts[10];
			if (parts[11].Length >= 8)
			{
				if (DateTime.TryParse(parts[11], out var result))
				{
					OwnerDetails.Address.AddressAddDate = result;
				}
			}

			Description = "";
			switch (parts[0])
			{
				case "Return":
					Description = "Mail returned for: ";
					break;
				case "tax office":
					Description = "Address updated by tax office.";
					break;
				case "return processed electronically":
					Description = "Address updated by return processed electronically.";
					break;
				case "manually":
					Description = "Address updated manually";
					if (!string.IsNullOrEmpty(OwnerDetails.Address.ChangedByLoginName))
					{
						Description += " by " + userCache.Get(OwnerDetails.Address.ChangedByLoginName).DisplayName;
					}

					Description += ".";
					break;
			}
		}

		public string GetDescription(UserCache userCache)
		{
			if (!string.Equals(TypeCode, PropertyAccountHistoryType.AddressHistory.Description, StringComparison.CurrentCultureIgnoreCase))
			{
				return Description;
			}

			Migrate(userCache);

			var desc = Description;
			//Address updated by tax office. Previous address: COCHRAN JOE B ETUX KATHY 1018 Hilltop Dr Palestine, TX 75801-5230 (source: tax office, 01/15/2014)
			if (!(OwnerDetails is null))
			{
				var isReturn = Description == "Mail returned for: ";
                var isReturnRemoval = (Description ?? "").Trim() == MailReturnRemovedForMessage.Trim();
                if (!isReturn && !isReturnRemoval)
				{
					desc += " [Previous address: ";
				}

				desc += OwnerDetails.Name;

				if (!(OwnerDetails.Address is null))
				{
					var address = (OwnerDetails.Address.CareOf ?? "")
					           + (OwnerDetails.Address.Street.IsNullOrEmpty(true)
						           ? ""
						           : " " + OwnerDetails.Address.Street)
					           + (OwnerDetails.Address.City.IsNullOrEmpty(true)
						           ? ""
						           : " " + OwnerDetails.Address.City)
					           + (OwnerDetails.Address.State.IsNullOrEmpty(true)
						           ? ", "
						           : ", " + (Common.Constants.State.GetFor(OwnerDetails.Address.State) is null ? OwnerDetails.Address.State : Common.Constants.State.GetFor(OwnerDetails.Address.State).StateCode))
					           + (OwnerDetails.Address.ZipCode.IsNullOrEmpty(true)
						           ? ""
						           : " " + OwnerDetails.Address.ZipCode)
					           + (OwnerDetails.Address.ZipPlus.IsNullOrEmpty(true)
						           ? ""
						           : "-" + OwnerDetails.Address.ZipPlus);
					var source = isReturn || isReturnRemoval ? "(source: " : "- source: ";
					if (string.IsNullOrEmpty(OwnerDetails.Address.AddressType))
					{
						source += "unknown";
					}
					else if (OwnerDetails.Address.AddressType == "taxoffice" ||
                             "Tax Office".Equals(OwnerDetails.Address.AddressType, StringComparison.CurrentCultureIgnoreCase))
					{
						source += "tax office";
					}
					else if (isReturn || isReturnRemoval)
					{
						source += OwnerDetails.Address.AddressType;
					}
					else if (!string.IsNullOrEmpty(OwnerDetails.Address.ReturnedByLoginName))
					{
						source += "return processed by " +
						          userCache.Get(OwnerDetails.Address.ReturnedByLoginName).DisplayName;
					}
					else if (!string.IsNullOrEmpty(OwnerDetails.Address.ChangedByLoginName))
					{
						source += "manual update by " +
						          userCache.Get(OwnerDetails.Address.ChangedByLoginName).DisplayName;
					}
					else if (OwnerDetails.Address.AddressType == "return" && OwnerDetails.Address.ReturnType != "manual")
					{
						source += "return processed electronically";
					}
					else if (OwnerDetails.Address.AddressType == "return")
					{
						source += "return processed manually";
					}
					else
					{
						source += "unknown";
					}
					if (!(OwnerDetails.Address.AddressAddDate is null))
					{
						source += ", "+ OwnerDetails.Address.AddressAddDate.Value.ToString("MM/dd/yyyy");
					}

					source += isReturn || isReturnRemoval ? ")" : "]";
					desc = desc + " "+address.Trim();
					desc += " "+ source;
				}
			}
			return desc;
		}

		public int Hash => GetHashCode();

		public override int GetHashCode()
		{
			return HashCode.Combine(Description, DeletedDate, EventDate, TypeCode);
		}
	}

	public class PropertyAccountHistoryType : NamedConstant<PropertyAccountHistoryType>
	{
		public static readonly PropertyAccountHistoryType AddressHistory = new PropertyAccountHistoryType("Address History");
		public static readonly PropertyAccountHistoryType AccountDataHistory = new PropertyAccountHistoryType("Account Data History");
		public static readonly PropertyAccountHistoryType Bankruptcy = new PropertyAccountHistoryType("Bankruptcy");
		public static readonly PropertyAccountHistoryType Comment = new PropertyAccountHistoryType("Comment");
		public static readonly PropertyAccountHistoryType DataLoad = new PropertyAccountHistoryType("Data Load");
		public static readonly PropertyAccountHistoryType GeneralHistory = new PropertyAccountHistoryType("General History");
		public static readonly PropertyAccountHistoryType HoldHistory = new PropertyAccountHistoryType("Hold History");
		public static readonly PropertyAccountHistoryType LegalStatusInfo = new PropertyAccountHistoryType("Legal Status Info");
		public static readonly PropertyAccountHistoryType Suit = new PropertyAccountHistoryType("Suit");
		public static readonly PropertyAccountHistoryType TaxOfficeComment = new PropertyAccountHistoryType("Tax Office Comment");

		private PropertyAccountHistoryType(string description)
		{
			Description = description;
			Add(description, this);
		}

		public string Description { get; }
	}
}