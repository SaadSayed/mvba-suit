using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public interface IHaveControlNumber
	{
		string ControlNumber { get; set; }
	}

    [DomainEntityUIDescription("Batch")]
    [RavenDbCollectionName("Batch")]
	public class RavenBatch : IHaveStringId, IHaveControlNumber
	{
        [CanBeNull]
        private List<RavenBatchHistory> _history = new List<RavenBatchHistory>();
        public const int MaxNameLength = 30;
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int CreatedById { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int OwnerId { get; set; }
		public string OwnerLoginName { get; set; }
		public string CreatedByLoginName { get; set; }
		public bool IsDefault { get; set; }
		public DateTime? DateCreated { get; set; }
		public string WorkOrderNumber { get; set; }
		[NotNull]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(MaxNameLength)]
        public string Name { get; set; } = "";
        public string Description { get; set; }
		public List<RavenBatchPropertyAccount> PropertyAccounts { get; } = new List<RavenBatchPropertyAccount>();
        public string[] EnterprisePropertyAccountIds => PropertyAccounts.Select(x => x.EnterprisePropertyAccountId).ToArray();
        [NotNull]
        public List<RavenBatchHistory> History
        {
            get => _history ?? (_history = new List<RavenBatchHistory>());
            set => _history = value;
        }
        public string Id => BatchId.ToFullyQualifiedRavenDbId<RavenBatch>();
		public string BatchId => GetBatchId(CreatedByLoginName, ControlNumber);
		public string ControlNumber { get; set; }

		[JsonIgnore]
		public string HashString
		{ 			
			get
			{
				var sb = new StringBuilder();
				foreach (var property in typeof(RavenBatch).GetProperties().OrderBy(x=>x.Name))
				{
					if (property.Name ==  nameof(HashString) ||// this property
					    property.Name ==  nameof(Hash)) // calls this property
					{
						continue;
					}

					sb.Append(JsonReaderWriter.SerializeForComparison(property.GetValue(this)));
				}
				return sb.ToString();
			}
		}

		public int Hash => HashString.GetHashCode();

		// ReSharper disable once MemberCanBePrivate.Global
		public static string GetBatchId(string loginName, string controlNumber)
		{
			return $"{loginName}_{controlNumber}";
		}
	}

	public class RavenBatchPropertyAccount : IDisplayOrder
	{
		public string EnterprisePropertyAccountId { get; set; }
		public int DisplayOrderNumber { get; set; }
	}

	public class RavenBatchHistory
	{
		public DateTime EventDate { get; set; }
		public string UserLoginName { get; set; }
		public string OtherUser { get; set; }
		public BatchHistoryType HistoryType { get; set; }
		public string Comment { get; set; }
	}
}