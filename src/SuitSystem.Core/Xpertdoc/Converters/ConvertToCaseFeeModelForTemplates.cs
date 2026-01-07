using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToCaseFeeModelForTemplates : RequestHandler<ConvertToCaseFeeModelForTemplates.Request, CaseFeeModelForTemplates>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<CaseFeeModelForTemplates>
		{
			public CaseFee CaseFee { get; }

			public Request(CaseFee caseFee)
			{
				CaseFee = caseFee;
			}
		}

		private static CaseFeeModelForTemplates Convert(CaseFee source)
		{
			var caseFee = source.MapTo<CaseFeeModelForTemplates>();
			return caseFee;
		}

		protected override CaseFeeModelForTemplates Handle(Request request)
		{
			return Convert(request.CaseFee);
		}
	}
}