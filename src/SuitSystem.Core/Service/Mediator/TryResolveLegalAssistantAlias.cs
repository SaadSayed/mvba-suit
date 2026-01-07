using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class TryResolveLegalAssistantAlias : RequestHandler<TryResolveLegalAssistantAlias.Request, LegalAssistant>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public TryResolveLegalAssistantAlias(
			IRepository repository)
		{
			_repository = repository;
		}
		private LegalAssistant ResolveAlias([CanBeNull] LegalAssistant legalAssistant)
		{
			if (legalAssistant?.Alias.IsNullOrEmpty(true) != false)
			{
				return legalAssistant;
			}

			var seen = new HashSet<string>(); // prevents infinite loop
			while (legalAssistant?.Alias.IsNullOrEmpty(true) == false && !seen.Contains(legalAssistant.Alias))
			{
				seen.Add(legalAssistant.LoginName);
				legalAssistant = _repository.TryGet(new TryGetLegalAssistantByLoginNameResolveAlias.Request(legalAssistant.Alias, false/*prevent deep recursion*/));
			}

			return legalAssistant;
		}

		protected override LegalAssistant Handle(Request request)
		{
			return ResolveAlias(request.LegalAssistant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalAssistant>
        {
            public LegalAssistant LegalAssistant { get; }

            public Request([CanBeNull] LegalAssistant legalAssistant)
            {
                LegalAssistant = legalAssistant;
            }
        }
    }
}