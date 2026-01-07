using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Service.EnterpriseData
{

    [RavenDbCollectionName("Dataload")]
	public class Dataload : IHaveStringId
	{
		public string JurisdictionKey { get; set; }
		[Obsolete("use FileName")]
        [CanBeNull]
		public string DisplayName  { get; set; }
		public string FileName { get; set; }
		public DateTime? DateReceived { get; set; }
		public string Source { get; set; }
		public string TypeOfFile { get; set; }
		public string LoadComments { get; set; }
		public string WorkflowStatusComments { get; set; }
		public string Status { get; set; }
		public DateTime FileDate { get; set; }
		public DateTime? DateLoaded { get; set; }
		public string YearsInFile { get; set; }
		public string PurposeOfFile { get; set; }
		public bool IsOneOff { get; set; }
		public DateTime? DateValidated { get; set; }
		public IList<string> ValidationMessages { get; set; }
		public string Key { get; set; }

		public string Id
		{
			get
			{
				try
				{
					var fullyQualifiedRavenDbId = Key.ToFullyQualifiedRavenDbId<Dataload>();
					return fullyQualifiedRavenDbId;

				}
				catch (Exception exception)
				{
					Console.WriteLine(exception);
					throw;
				}
			}
		}
		public decimal? TotalBaseTax { get; set; }

		[JsonIgnore]
		public string HashString
		{
			get
			{
				var sb = new StringBuilder();
				foreach (var property in typeof(Dataload).GetProperties().OrderBy(x=>x.Name))
				{
					if (property.Name ==  nameof(HashString) || // this property
					    property.Name ==  nameof(Hash) ) // uses this property
					    // properties that provide duplicate data
					{
						continue;
					}

					sb.Append(JsonReaderWriter.SerializeForComparison(property.GetValue(this)));
				}

				return sb.ToString();
			}
		}
		public int Hash => HashString.GetHashCode();
		[CanBeNull]
		public IList<DataloadLogEntry> VerifyLog { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[CanBeNull]
		public List<DataloadErrorMessage> ErrorMessages { get; set; }
		public bool IsManualEntry { get; set; }
	}
}