using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToUserPreferenceReactModel : RequestHandler<ConvertToUserPreferenceReactModel.Request, UserPreferenceReactModel>
    {
        private UserPreferenceReactModel Convert(RavenUserPreference userPreference)
        {
            var model = new UserPreferenceReactModel
            {
                Id = userPreference.ControlNumber,
                UserKey = userPreference.User,
                DomainId = userPreference.DomainId,
                SettingIds = userPreference.SettingIds,
                Type = userPreference.Type,
                Version = userPreference.Version
            };
            return model;
        }

        protected override UserPreferenceReactModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<UserPreferenceReactModel>
        {
            public Request([NotNull] RavenUserPreference source)
            {
                Source = source;
            }

            [NotNull]
            public RavenUserPreference Source { get; }
        }
    }
}