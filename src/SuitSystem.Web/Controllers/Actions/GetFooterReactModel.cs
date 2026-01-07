using System.Reflection;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions
{
    [UsedImplicitly]
    public sealed class GetFooterReactModel : RequestHandler<GetFooterReactModel.Request, ReactResponseModel<FooterReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFooterReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<FooterReactModel> ShowFooter()
        {
            var model = new FooterReactModel
            {
                CopyrightYear = $"2008-{_mediator.CurrentDateTime().Year}",
                CompanyName = $"{SystemDefaults.CompanyName} Attorneys at Law.",
                BuildInfo = $"Build: {((AssemblyInformationalVersionAttribute)Assembly.GetAssembly(typeof(SaleController)).GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false)[0]).InformationalVersion}"
            };
            return new ReactResponseModel<FooterReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<FooterReactModel> Handle(Request request)
        {
            return ShowFooter();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<FooterReactModel>>
        {
        }
    }
}