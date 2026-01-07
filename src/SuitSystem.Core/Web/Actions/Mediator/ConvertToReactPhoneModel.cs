using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToReactPhoneModel : RequestHandler<ConvertToReactPhoneModel.Request, ReactPhoneModel>
    {
        private static ReactPhoneModel Convert([CanBeNull] RavenPhone source)
        {
            var phoneModel = new ReactPhoneModel();
            Populate(source, phoneModel);
            return phoneModel;
        }

        private static void Populate([CanBeNull] RavenPhone source, ReactPhoneModel model)
        {
            model.Number = source?.Number ?? "";
            model.Extension = source?.Extension ?? "";
        }

        private static ReactPhoneModel Convert(Phone phone)
        {
            var phoneModel = new ReactPhoneModel
            {
                Number = phone?.Number ?? "",
                Extension = phone?.Extension ?? ""
            };
            return phoneModel;
        }

        protected override ReactPhoneModel Handle(Request request)
        {
            if (!(request.RavenPhone is null))
            {
                return Convert(request.RavenPhone);
            }

            return Convert(request.Phone);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactPhoneModel>
        {
            // ReSharper disable once NotNullMemberIsNotInitialized
            public Request([CanBeNull] RavenPhone phone)
            {
                RavenPhone = phone;
            }

            public Request([CanBeNull] Phone phone)
            {
                Phone = phone;
            }

            [CanBeNull]
            public RavenPhone RavenPhone { get; }
            [CanBeNull]
            public Phone Phone { get; }
        }
    }
}