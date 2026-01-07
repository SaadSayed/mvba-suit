using System;
using System.IO;
using System.Reflection;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    public static class Common
    {
        public static BankruptcyCase CreateBankruptcyCase([CanBeNull] string caseNumber = null)
        {
            var model = new BankruptcyCaseReactModel();
            PopulateRequiredFields(model);

            if (!(caseNumber is null))
            {
                model.CaseNumber = caseNumber;
            }

            var caseViewModel = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            var @case = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.Get<BankruptcyCase>(caseViewModel.Id.ToInt32());

            return @case;
        }

        public static string ReadPacerDataFile(string fileNameWithoutPath)
        {
            var partialPath = Path.Combine(@"Core\PacerData", fileNameWithoutPath + ".txt");
            // ReSharper disable once AssignNullToNotNullAttribute
            var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);
            var text = File.ReadAllText(fullPath);
            return text;
        }

        public static void PopulateRequiredFields(BankruptcyCaseReactModel caseModel)
        {
            SetDateFiled(caseModel, new DateTime(2012, 2, 1));
            caseModel.CaseNumber = new Random().Next(1000000, 9999999).ToString();

            var chapterType = Accounts.WorkOrders.Common.GetRandomFrom(SubcutaneousListsControllerWrapper.GetBankruptcyChapterTypes());
            SetChapter(caseModel, chapterType);
            
            SetCourtState(caseModel, TestObjects.AnyBankruptcyCourt.State);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void SetCourtState(BankruptcyCaseReactModel caseModel, State state, [CanBeNull] string keySuffix = null)
        {
            caseModel.CourtState = new KeyAndDescriptionReactModel(state);
            if (keySuffix is null)
            {
                return;
            }
        
            // ReSharper disable once PossibleNullReferenceException
            caseModel.CourtState = new KeyAndDescriptionReactModel(state.Key + keySuffix,"");
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void SetChapter(BankruptcyCaseReactModel caseModel, ListItem chapter, [CanBeNull] string keySuffix = null)
        {
            caseModel.ChapterType = new KeyAndDescriptionReactModel(chapter);
            if (keySuffix is null)
            {
                return;
            }
        
            // ReSharper disable once PossibleNullReferenceException
            caseModel.ChapterType = new KeyAndDescriptionReactModel(chapter.Identifier + keySuffix, "");
        }

        private static void SetDateFiled(BankruptcyCaseReactModel caseModel, DateTime date)
        {
            caseModel.DateFiled = date.ToIso8601String();
        }
        
        // public static void SetChapterConversionDate(BankruptcyCaseReactModel caseModel, DateTime date)
        // {
        //     caseModel.ChapterConversionDate = date;
        // }
        //
        // public static void SetStatus(BankruptcyCaseReactModel caseModel, BankruptcyStatusType status, [CanBeNull] string keySuffix = null)
        // {
        //     caseModel.Status.SelectedValue = GetBankruptcyStatusTypesDropDownList.GetItem(status);
        //     if (keySuffix is null)
        //     {
        //         return;
        //     }
        //
        //     // ReSharper disable once PossibleNullReferenceException
        //     caseModel.Status.SelectedValue.Key += keySuffix;
        // }
        //
        // public static void SetAssetType(BankruptcyCaseReactModel caseModel, AssetType assetType, [CanBeNull] string keySuffix = null)
        // {
        //     caseModel.Asset.SelectedValue = GetAssetTypesDropDownList.GetItem(assetType);
        //     if (keySuffix is null)
        //     {
        //         return;
        //     }
        //
        //     // ReSharper disable once PossibleNullReferenceException
        //     caseModel.Asset.SelectedValue.Key += keySuffix;
        // }
        //
        // public static void SetStatusDate(BankruptcyCaseReactModel caseModel, DateTime date)
        // {
        //     caseModel.StatusDate = date;
        // }
        
        // public static void SetCourtDistrict(BankruptcyCaseReactModel caseModel, string district, [CanBeNull] string keySuffix = null)
        // {
        //     caseModel.CourtDistrictKey = district;
        //     if (keySuffix is null)
        //     {
        //         return;
        //     }
        //
        //     caseModel.CourtDistrictKey += keySuffix;
        // }
        //
        // public static void SetCourtDivision(BankruptcyCaseReactModel caseModel, string division, [CanBeNull] string keySuffix = null)
        // {
        //     caseModel.CourtDivisionKey = division;
        //     if (keySuffix is null)
        //     {
        //         return;
        //     }
        //
        //     caseModel.CourtDivisionKey += keySuffix;
        // }
        
        // public static void SetSigningAttorney(BankruptcyCaseReactModel caseModel, Attorney signingAttorney, int? idAdditive = null)
        // {
        //     caseModel.SigningAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
        //     if (idAdditive is null)
        //     {
        //         return;
        //     }
        //
        //     // ReSharper disable once PossibleNullReferenceException
        //     caseModel.SigningAttorney.SelectedValue.Id += idAdditive.Value;
        // }
        //
        // public static void CourtDistrictShouldBe(BankruptcyCaseReactModel editResponse, string district)
        // {
        //     editResponse.CourtDistrictKey.ShouldNotBeNull();
        //     // ReSharper disable once PossibleNullReferenceException
        //     editResponse.CourtDistrictKey.ShouldBeEqualTo(district);
        // }
        //
        // public static void CourtDivisionShouldBe(BankruptcyCaseReactModel editResponse, string division)
        // {
        //     editResponse.CourtDivisionKey.ShouldNotBeNull();
        //     // ReSharper disable once PossibleNullReferenceException
        //     editResponse.CourtDivisionKey.ShouldBeEqualTo(division);
        // }
        //
        // public static void ChapterTypeShouldBe(BankruptcyCaseReactModel editResponse, ChapterType chapterType)
        // {
        //     editResponse.ChapterTypeKey.ShouldNotBeNull();
        //     // ReSharper disable once PossibleNullReferenceException
        //     editResponse.ChapterTypeKey.ShouldBeEqualTo(chapterType.Key);
        // }
        //
        // public static void StatusShouldBe(BankruptcyCaseReactModel editResponse, BankruptcyStatusType status)
        // {
        //     editResponse.StatusTypeKey.ShouldNotBeNull();
        //     // ReSharper disable once PossibleNullReferenceException
        //     editResponse.StatusTypeKey.ShouldBeEqualTo(status.Key);
        // }
        //
        // public static void AssetTypeShouldBe(BankruptcyCaseReactModel editResponse, AssetType assetType)
        // {
        //     editResponse.AssetTypeKey.ShouldNotBeNull();
        //     // ReSharper disable once PossibleNullReferenceException
        //     editResponse.AssetTypeKey.ShouldBeEqualTo(assetType.Key);
        // }
        //
        // public static void CourtStateShouldBe(BankruptcyCaseReactModel editResponse, State state)
        // {
        //     editResponse.CourtStateKey.ShouldNotBeNull();
        //     // ReSharper disable once PossibleNullReferenceException
        //     editResponse.CourtStateKey.ShouldBeEqualTo(state.Key);
        // }
        
        // public static void SigningAttorneyShouldBe(BankruptcyCaseReactModel editResponse, Attorney signingAttorney)
        // {
        //     editResponse.SigningAttorney.SelectedValue.ShouldNotBeNull();
        //     // ReSharper disable once PossibleNullReferenceException
        //     editResponse.SigningAttorney.SelectedValue.Id.ShouldBeEqualTo(signingAttorney.Id);
        // }
        //
        // public static void ChapterTypeShouldBe(BankruptcyCaseViewModel viewModel, ChapterType chapterType)
        // {
        //     viewModel.ChapterType.ShouldBeEqualTo(chapterType.Description);
        // }
        //
        // public static void DateFiledShouldBe(BankruptcyCaseViewModel viewModel, DateTime filedDate)
        // {
        //     viewModel.DateFiled.ShouldBeEqualTo(filedDate);
        // }
        //
        // public static void DateFiledShouldBe(BankruptcyCaseReactModel viewModel, DateTime filedDate)
        // {
        //     viewModel.DateFiled.ShouldBeEqualTo(filedDate.ToIso8601String());
        // }
        
        // public static void StatusShouldBe(BankruptcyCaseViewModel viewModel, BankruptcyStatusType bankruptcyStatusType)
        // {
        //     viewModel.Status.ShouldBeEqualTo(bankruptcyStatusType.Description);
        // }
        //
        // public static void AssetTypeShouldBe(BankruptcyCaseViewModel viewModel, AssetType assetType)
        // {
        //     viewModel.Asset.ShouldBeEqualTo(assetType.Description);
        // }
        //
        // public static void StatusDateShouldBe(BankruptcyCaseViewModel viewModel, DateTime statusDate)
        // {
        //     viewModel.StatusDate.ShouldBeEqualTo(statusDate);
        // }
        //
        // public static void StatusDateShouldBe(BankruptcyCaseReactModel viewModel, DateTime statusDate)
        // {
        //     viewModel.StatusDate.ShouldBeEqualTo(statusDate);
        // }
        //
        // public static void SigningAttorneyShouldBe(BankruptcyCaseViewModel viewModel, Attorney signingAttorney)
        // {
        //     viewModel.SigningAttorney.ShouldBeEqualTo(signingAttorney.Name);
        // }
        
        // public static void CourtShouldBe(BankruptcyCaseReactModel viewModel, BankruptcyCourt bankruptcyCourt)
        // {
        //     viewModel.Court.ShouldBeEqualTo(bankruptcyCourt.GetDescription());
        // }
        
        // public static string ReadPacerDataFile(string fileNameWithoutPath)
        // {
        //     return PacerDataReader.ReadPacerDataFile(fileNameWithoutPath);
        // }
    }
}