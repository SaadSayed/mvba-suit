using System.Reflection;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.Actions
{
    [UsedImplicitly]
    public sealed class GetFooterAngularModel : RequestHandler<GetFooterAngularModel.Request, FooterAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFooterAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FooterAngularModel ShowFooter()
        {
            return new FooterAngularModel
            {
                CopyrightYear = $"2008-{_mediator.CurrentDateTime().Year}",
                CompanyName = $"{SystemDefaults.CompanyName} Attorneys at Law.",
                BuildInfo = $"Build: {((AssemblyInformationalVersionAttribute)Assembly.GetAssembly(typeof(SaleController)).GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)[0]).InformationalVersion}"
            };
        }

        protected override FooterAngularModel Handle(Request request)
        {
            return ShowFooter();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FooterAngularModel>
        {
        }
    }
}