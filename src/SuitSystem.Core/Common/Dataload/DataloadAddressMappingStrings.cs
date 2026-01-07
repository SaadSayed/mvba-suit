using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Common.Dataload
{
    public class DataloadAddressMappingStrings : IHaveStringId
	{
		public string Id => FieldType.ToFullyQualifiedRavenDbId<DataloadAddressMappingStrings>();
		public string FieldType { get; set; }
        [CanBeNull]
		public IList<StringMatch> StringMatches { get; set; }
	}
}