using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToLawOfficerListItemModel : RequestHandler<ConvertToLawOfficerListItemModel.Request, LawOfficerListItemModel>
    {
        private static LawOfficerListItemModel Convert(LawOfficer source)
        {
            var lawOfficersModel = new LawOfficerListItemModel
            {
                Id = source.Id.ToString(),
                CountyLawOfficerInfo = source.County.Name + " County " + source.LawOfficerType.Description + (source.PrecinctNumber is null ? "" : " for Precinct " + source.PrecinctNumber),
                Name = source.Name,
                Address = source.Address?.FormatUsingCommaSeparator() ?? "",
                Phone = source.Phone?.ToString() ?? "",
                Fax = source.Fax is null ? "" : $"Fax: {source.Fax}",
                ContactName = source.ContactName is null ? "" : $"Contact: {source.ContactName}",
                DeputyName = source.DeputyName is null ? "" : $"Deputy: {source.DeputyName}",
                Comment = source.Comment is null ? "" : $"Comments: {source.Comment}",
                Selected = false,
                IsServiceOfficer = source.IsServiceOfficer
            };
            return lawOfficersModel;
        }

        protected override LawOfficerListItemModel Handle(Request request)
        {
            return Convert(request.LawOfficer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LawOfficerListItemModel>
        {
            public Request(LawOfficer lawOfficer)
            {
                LawOfficer = lawOfficer;
            }

            public LawOfficer LawOfficer { get; }
        }
    }
}