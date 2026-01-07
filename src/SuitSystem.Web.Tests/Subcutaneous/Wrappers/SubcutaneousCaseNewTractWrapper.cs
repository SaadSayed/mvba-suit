using System;

using FluentAssert;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousCaseNewTractWrapper : SubcutaneousCaseWrapperBase
    {
        private SuitCaseTractModel3 _tractModel;

        public SubcutaneousCaseNewTractWrapper(SuitCaseTractModel3 tractModel, string identifier)
            : base(identifier)
        {
            _tractModel = tractModel;
        }

        private SubcutaneousCaseNewTractWrapper SetRequiredFields()
        {
            if (string.IsNullOrEmpty(_tractModel.AccountNumber))
            {
                _tractModel.AccountNumber = NewTestObject.Tract().AccountNumber;
            }
            if (_tractModel.SitusAddress is null)
            {
                _tractModel.SitusAddress = new AngularUsAddressModel();
            }
            return this;
        }

        public SubcutaneousCaseNewTractWrapper Set(Action<SuitCaseTractModel3> action)
        {
            action(_tractModel);
            return this;
        }

        public SubcutaneousCaseEditTractWrapper Save()
        {
            _tractModel.Id.ShouldBeNull("call .Update() instead of .Save() for existing");
            SetRequiredFields();
            var savedModel = SubcutaneousTractControllerWrapper.Save(_tractModel);

            _tractModel = SubcutaneousTractControllerWrapper.Edit(savedModel.Id);
            return new SubcutaneousCaseEditTractWrapper(_tractModel, CaseIdentifier);
        }

        public SubcutaneousCaseNewTractWrapper CreateFromBatch()
        {
            var tract = SubcutaneousTractControllerWrapper.New(CaseIdentifier);
            var account = tract.BatchJurisdiction.Values[new Random().Next(tract.BatchJurisdiction.Values.Count)].Key;
            var model = new PopulateTractFromBatchPropertyAccountAngular.Request
            {
                CaseId = CaseIdentifier,
                EnterprisePropertyAccountId = account
            };
            var tractModel = SubcutaneousTractControllerWrapper.PopulateTract(model);
            return new SubcutaneousCaseNewTractWrapper(tractModel, CaseIdentifier);
        }
    }
}