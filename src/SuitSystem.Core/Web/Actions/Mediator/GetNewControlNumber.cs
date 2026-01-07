using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetNewControlNumber : RequestHandler<GetNewControlNumber.Request, string>
    {
        public const int ControlNumberLength = 6;
        private static readonly Random Rand = new Random();
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNewControlNumber(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get()
        {
            var controlNumber = CreateRandomControlNumber();
            while (_mediator.Send(new GetControlNumberIsInUse.Request(controlNumber)).Result ||
                   _mediator.Send(new GetCauseListControlNumberIsInUse.Request(controlNumber)).Result)
            {
                controlNumber = CreateRandomControlNumber();
            }

            return controlNumber;
        }

        public static string CreateRandomControlNumber()
        {
            var array = Enumerable.Range(1, ControlNumberLength)
                .Select(x => Rand.Next(0, Int32Extensions.Base21Tokens.Length))
                .Select(x => Int32Extensions.Base21Tokens[x])
                .ToArray();
            return new string(array);
        }

        protected override string Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
        }
    }

    [UsedImplicitly]
    public sealed class GetNewEnterprisePropertyAccountControlNumber : RequestHandler<GetNewEnterprisePropertyAccountControlNumber.Request, string>
    {
        private const int ControlNumberLength = 7;
        private static readonly Random Rand = new Random();
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNewEnterprisePropertyAccountControlNumber(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private string Get()
        {
            var controlNumber = CreateRandomControlNumber();
            while (ControlNumberIsInUse(controlNumber))
            {
                controlNumber = CreateRandomControlNumber();
            }

            return controlNumber;
        }

        private bool ControlNumberIsInUse(string controlNumber)
        {
            var isInUse = !(_ravenDbRepository.Get<EnterprisePropertyAccount>(controlNumber) is null);
            return isInUse;
        }

        private static string CreateRandomControlNumber()
        {
            var array = Enumerable.Range(1, ControlNumberLength)
                .Select(x => Rand.Next(0, Int32Extensions.Base21Tokens.Length))
                .Select(x => Int32Extensions.Base21Tokens[x])
                .ToArray();

            // dash in position 4
            return new string(array, 0, 3) + "-" + new string(array, 3, 4); // i.e. KQR-MBXP
        }

        protected override string Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
        }
    }
    [UsedImplicitly]
    public sealed class GetNewOneOffEnterprisePropertyAccountControlNumber : RequestHandler<GetNewOneOffEnterprisePropertyAccountControlNumber.Request, string>
    {
        private const int ControlNumberLength = 5;
        private static readonly Random Rand = new Random();
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNewOneOffEnterprisePropertyAccountControlNumber(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private string Get()
        {
            var controlNumber = CreateRandomControlNumber();
            while (ControlNumberIsInUse(controlNumber))
            {
                controlNumber = CreateRandomControlNumber();
            }

            return controlNumber;
        }

        private bool ControlNumberIsInUse(string controlNumber)
        {
            var isInUse = !(_ravenDbRepository.Get<OneOffEnterprisePropertyAccount>(controlNumber) is null);
            return isInUse;
        }

        private static string CreateRandomControlNumber()
        {
            var array = Enumerable.Range(1, ControlNumberLength)
                .Select(x => Rand.Next(0, Int32Extensions.Base21Tokens.Length))
                .Select(x => Int32Extensions.Base21Tokens[x])
                .ToArray();

            // always starts with 'O', dash, then 5 characters
            return "O-" + new string(array); // i.e.: O-KQRMB 
        }

        protected override string Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
        }
    }
}