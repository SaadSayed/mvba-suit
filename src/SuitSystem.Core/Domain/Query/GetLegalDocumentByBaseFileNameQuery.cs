using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetLegalDocumentByBaseFileNameQuery : IDomainQuery<LegalDocument>
	{
		public GetLegalDocumentByBaseFileNameQuery(string fileName)
		{
			FileName = fileName;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public string FileName { get; }

        public Expression<Func<LegalDocument, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.BaseFileName == FileName;
        }
    }
}