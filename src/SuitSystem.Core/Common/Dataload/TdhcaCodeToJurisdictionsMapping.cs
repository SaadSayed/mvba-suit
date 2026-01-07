using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Common.Dataload
{
	public class TdhcaCodeToJurisdictionsMapping : IHaveStringId
	{
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public List<string> JurisdictionKeys { get; set; } = new List<string>();

        public string Code { get; set; }
		public string Id => Code.ToFullyQualifiedRavenDbId<TdhcaCodeToJurisdictionsMapping>();
	}
}