using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetSecretaryOfStateTypesListModel : RequestHandler<GetSecretaryOfStateTypesListModel.Request, ReactResponseListModel<SecretaryOfStateReactModel>>
    {
        protected override ReactResponseListModel<SecretaryOfStateReactModel> Handle(Request request)
        {
            var listItems = SecretaryOfStateType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetModel)
                .ToList();
            return new ReactResponseListModel<SecretaryOfStateReactModel>(listItems, Alert.Empty());
        }

        private static SecretaryOfStateReactModel GetModel(SecretaryOfStateType secretaryOfStateType)
        {
            return new SecretaryOfStateReactModel
            {
                DefendantType = new KeyAndDescriptionReactModel(secretaryOfStateType.DefendantType),
                Description = secretaryOfStateType.Description,
                Key = secretaryOfStateType.Key,
                DisplayOrderNumber = secretaryOfStateType.DisplayOrderNumber
            };
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<SecretaryOfStateReactModel>>
        {
        }
    }
}