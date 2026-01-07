using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetMenuModel : RequestHandler<GetMenuModel.Request, MenuModel>
    {
        public const int PageSize = 100;
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMenuModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public MenuModel ShowMenu()
        {
            BatchListModel batchModel;
            var user = _mediator.CurrentUser();
            try
            {
                batchModel = _mediator.Send(new ListBatchesForUserAngular.Request(user)).Result;
            }
            catch (Exception exception)
            {
                aeridyAndDeveloperLogger.Error(user.LoginName + " is unable to get their batches for the menu - /menu/ShowMenu/ - " + exception.Message, exception);
                batchModel = new BatchListModel();
            }

            var systemSettings = _mediator.Send(new GetSystemSettings.Request()).Result;

            var menu = new MenuModel
            {
                BatchList = batchModel,
                PageSize = new DropDownListModel
                {
                    SelectedValue = new KeyValue(PageSize, PageSize.ToString()),
                    Values = new List<KeyValue>
                    {
                        new KeyValue(25, 25.ToString()),
                        new KeyValue(50, 50.ToString()),
                        new KeyValue(PageSize, PageSize.ToString()),
                        new KeyValue(200, 200.ToString()),
                        new KeyValue(500, 500.ToString())
                    }
                },
                SuitType = _mediator.Send(new GetSuitTypesRadioButtonList.Request(SuitType.Suit)).Result,
                SuitTypes = _mediator.Send(new GetSuitTypesRadioButtonList.Request()).Result,
                Permission = _mediator.CurrentUserPermissions(),
                LoginName = user.LoginName,
                IsTestServer = systemSettings.IsTestServer,
                UserId = user.Id,
                SaleSearchTerms = _mediator.Send(new GetSaleSearchHelpStringListModel.Request()).Result.Values,
                SettingSearchTerms = _mediator.Send(new GetSettingSearchHelpStringListModel.Request()).Result.Values,
            };
            try
            {
                menu.WorkingSetList = _mediator.Send(new GetWorkingSetsForUserAngular.Request(user)).Result;
            }
            catch (Exception exception)
            {
                aeridyAndDeveloperLogger.Error(user.LoginName + " is unable to get their working sets for the menu - /menu/ShowMenu/ - " + exception.Message);
            }

            return menu;
        }

        protected override MenuModel Handle(Request request)
        {
            return ShowMenu();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MenuModel>
        {
        }
    }
}