using System;

using FluentAssert;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    public static class Common
    {
        public static BankruptcyCase CreateBankruptcyCase([CanBeNull] string caseNumber = null)
        {
            var model = new BankruptcyCaseEditAngularModel();
            PopulateRequiredFields(model);

            if (!(caseNumber is null))
            {
                model.CaseNumber = caseNumber;
            }

            var caseViewModel = SubcutaneousBankruptcyCaseControllerWrapper.Save(model);
            var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Get<BankruptcyCase>(caseViewModel.Id.ToInt32());

            // var @case = new BankruptcyCase
            // {
            //     Status = BankruptcyStatusType.Pending
            // };
            // Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Save(@case);
            return @case;
        }

        public static void PopulateRequiredFields(BankruptcyCaseEditAngularModel caseModel)
        {
            SetDateFiled(caseModel, new DateTime(2012, 2, 1));
            caseModel.CaseNumber = new Random().Next(1000000, 9999999).ToString();

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            SetChapter(caseModel, chapterType);
            
            SetCourtState(caseModel, TestObjects.AnyBankruptcyCourt.State);
        }

        public static void SetCourtState(BankruptcyCaseEditAngularModel caseModel, State state, [CanBeNull] string keySuffix = null)
        {
            caseModel.CourtState.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state);
            if (keySuffix is null)
            {
                return;
            }

            // ReSharper disable once PossibleNullReferenceException
            caseModel.CourtState.SelectedValue.Key += keySuffix;
        }

        public static void SetChapter(BankruptcyCaseEditAngularModel caseModel, ChapterType chapter, [CanBeNull] string keySuffix = null)
        {
            caseModel.ChapterType.SelectedValue = GetChapterTypesDropDownList.GetItem(chapter);
            if (keySuffix is null)
            {
                return;
            }

            // ReSharper disable once PossibleNullReferenceException
            caseModel.ChapterType.SelectedValue.Key += keySuffix;
        }

        public static void SetDateFiled(BankruptcyCaseEditAngularModel caseModel, DateTime date)
        {
            caseModel.DateFiled = date;
        }

        public static void SetChapterConversionDate(BankruptcyCaseEditAngularModel caseModel, DateTime date)
        {
            caseModel.ChapterConversionDate = date;
        }

        public static void SetStatus(BankruptcyCaseEditAngularModel caseModel, BankruptcyStatusType status, [CanBeNull] string keySuffix = null)
        {
            caseModel.Status.SelectedValue = GetBankruptcyStatusTypesDropDownList.GetItem(status);
            if (keySuffix is null)
            {
                return;
            }

            // ReSharper disable once PossibleNullReferenceException
            caseModel.Status.SelectedValue.Key += keySuffix;
        }

        public static void SetAssetType(BankruptcyCaseEditAngularModel caseModel, AssetType assetType, [CanBeNull] string keySuffix = null)
        {
            caseModel.Asset.SelectedValue = GetAssetTypesDropDownList.GetItem(assetType);
            if (keySuffix is null)
            {
                return;
            }

            // ReSharper disable once PossibleNullReferenceException
            caseModel.Asset.SelectedValue.Key += keySuffix;
        }

        public static void SetStatusDate(BankruptcyCaseEditAngularModel caseModel, DateTime date)
        {
            caseModel.StatusDate = date;
        }

        public static void SetCourtDistrict(BankruptcyCaseEditAngularModel caseModel, string district, [CanBeNull] string keySuffix = null)
        {
            caseModel.CourtDistrict.SelectedValue = new DropDownListItemModel(district, district);
            if (keySuffix is null)
            {
                return;
            }

            caseModel.CourtDistrict.SelectedValue.Key += keySuffix;
        }

        public static void SetCourtDivision(BankruptcyCaseEditAngularModel caseModel, string division, [CanBeNull] string keySuffix = null)
        {
            caseModel.CourtDivision.SelectedValue = new KeyValue(division, division);
            if (keySuffix is null)
            {
                return;
            }

            caseModel.CourtDivision.SelectedValue.Key += keySuffix;
        }

        public static void SetSigningAttorney(BankruptcyCaseEditAngularModel caseModel, Attorney signingAttorney, int? idAdditive = null)
        {
            caseModel.SigningAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
            if (idAdditive is null)
            {
                return;
            }

            // ReSharper disable once PossibleNullReferenceException
            caseModel.SigningAttorney.SelectedValue.Id += idAdditive.Value;
        }

        public static void CourtDistrictShouldBe(BankruptcyCaseEditAngularModel editResponse, string district)
        {
            editResponse.CourtDistrict.SelectedValue.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            editResponse.CourtDistrict.SelectedValue.Key.ShouldBeEqualTo(district);
        }

        public static void CourtDivisionShouldBe(BankruptcyCaseEditAngularModel editResponse, string division)
        {
            editResponse.CourtDivision.SelectedValue.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            editResponse.CourtDivision.SelectedValue.Key.ShouldBeEqualTo(division);
        }

        public static void ChapterTypeShouldBe(BankruptcyCaseEditAngularModel editResponse, ChapterType chapterType)
        {
            editResponse.ChapterType.SelectedValue.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            editResponse.ChapterType.SelectedValue.Key.ShouldBeEqualTo(chapterType.Key);
        }
        
        public static void StatusShouldBe(BankruptcyCaseEditAngularModel editResponse, BankruptcyStatusType status)
        {
            editResponse.Status.SelectedValue.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            editResponse.Status.SelectedValue.Key.ShouldBeEqualTo(status.Key);
        }

        public static void AssetTypeShouldBe(BankruptcyCaseEditAngularModel editResponse, AssetType assetType)
        {
            editResponse.Asset.SelectedValue.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            editResponse.Asset.SelectedValue.Key.ShouldBeEqualTo(assetType.Key);
        }

        public static void CourtStateShouldBe(BankruptcyCaseEditAngularModel editResponse, State state)
        {
            editResponse.CourtState.SelectedValue.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            editResponse.CourtState.SelectedValue.Key.ShouldBeEqualTo(state.Key);
        }

        public static void SigningAttorneyShouldBe(BankruptcyCaseEditAngularModel editResponse, Attorney signingAttorney)
        {
            editResponse.SigningAttorney.SelectedValue.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            editResponse.SigningAttorney.SelectedValue.Id.ShouldBeEqualTo(signingAttorney.Id);
        }

        public static void ChapterTypeShouldBe(BankruptcyCaseViewModel viewModel, ChapterType chapterType)
        {
            viewModel.ChapterType.ShouldBeEqualTo(chapterType.Description);
        }

        public static void DateFiledShouldBe(BankruptcyCaseViewModel viewModel, DateTime filedDate)
        {
            viewModel.DateFiled.ShouldBeEqualTo(filedDate);
        }

        public static void DateFiledShouldBe(BankruptcyCaseEditAngularModel viewModel, DateTime filedDate)
        {
            viewModel.DateFiled.ShouldBeEqualTo(filedDate);
        }

        public static void StatusShouldBe(BankruptcyCaseViewModel viewModel, BankruptcyStatusType bankruptcyStatusType)
        {
            viewModel.Status.ShouldBeEqualTo(bankruptcyStatusType.Description);
        }

        public static void AssetTypeShouldBe(BankruptcyCaseViewModel viewModel, AssetType assetType)
        {
            viewModel.Asset.ShouldBeEqualTo(assetType.Description);
        }

        public static void StatusDateShouldBe(BankruptcyCaseViewModel viewModel, DateTime statusDate)
        {
            viewModel.StatusDate.ShouldBeEqualTo(statusDate);
        }

        public static void StatusDateShouldBe(BankruptcyCaseEditAngularModel viewModel, DateTime statusDate)
        {
            viewModel.StatusDate.ShouldBeEqualTo(statusDate);
        }

        public static void SigningAttorneyShouldBe(BankruptcyCaseViewModel viewModel, Attorney signingAttorney)
        {
            viewModel.SigningAttorney.ShouldBeEqualTo(signingAttorney.Name);
        }

        public static void CourtShouldBe(BankruptcyCaseViewModel viewModel, BankruptcyCourt bankruptcyCourt)
        {
            viewModel.Court.ShouldBeEqualTo(bankruptcyCourt.GetDescription());
        }

        public static string ReadPacerDataFile(string fileNameWithoutPath)
        {
            return PacerDataReader.ReadPacerDataFile(fileNameWithoutPath);
        }
    }
}