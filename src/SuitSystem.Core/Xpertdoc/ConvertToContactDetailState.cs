using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc
{
    public sealed class ConvertToContactDetailState : RequestHandler<ConvertToContactDetailState.Request, ContactDetailsState>
    {
        private static ContactDetailsState Convert([CanBeNull] string stateCode)
        {
            if (stateCode is null)
            {
                return new ContactDetailsState();
            }

            return Convert(State.GetFor(stateCode));
        }

        public static ContactDetailsState Convert([CanBeNull] State source)
        {
            ContactDetailsState result;
            if (source?.IsState != true)
            {
                result = new ContactDetailsState();
            }
            else
            {
                result = new ContactDetailsState
                {
                    Name = source.TemplateText,
                    StateCode = source.StateCode
                };
            }

            return result;
        }

        protected override ContactDetailsState Handle(Request request)
        {
            if (!(request.State is null))
            {
                return Convert(request.State);
            }

            return Convert(request.StateCode);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<ContactDetailsState>
        {
            public Request([CanBeNull] State state)
            {
                State = state;
            }

            public Request([CanBeNull] string stateCode)
            {
                StateCode = stateCode;
            }

            [CanBeNull]
            public string StateCode { get; }
            [CanBeNull]
            public State State { get; }
        }
    }
}