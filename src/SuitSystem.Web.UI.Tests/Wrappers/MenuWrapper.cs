using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class MenuWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public MenuWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public WorkingSetNewPageWrapper AddNewWorkingSet()
        {
            var menu = Cases();
            return menu.AddNewWorkingSet();
        }

        public BatchListPageWrapper Batches()
        {
            var menu = Accounts();
            return menu.Batches();
        }

        public AddNewCaseModalWrapper NewSuitCase()
        {
            var menu = Cases();
            return menu.AddNewSuitCase();
        }

        public MenuReferenceWrapper Reference()
        {
            this.UiState("go to Reference menu", x => Controls.Reference(x).Click());
            this.UiState(x => x.WaitForSpinnerToHide());
            return new MenuReferenceWrapper(this);
        }

        public static CommonBankruptcyAttorneyModel CreateCommonBankruptcyAttorney()
        {
            var newGuid = Guid.NewGuid();
            var firm = "Jones " + newGuid;
            var name = "Bob " + newGuid;
            const string phone = " 512 5551212";
            const string phoneExt = "1234";
            const string fax = " 512 6661212";
            const string faxExt = "2345";
            const string email = "abc@bbc.com";
            const string addressCareOf = "Bob's Company";
            const string addressStreet = "700 Jeffrey Way";
            const string addressCity = "Round Rock";
            const string addressZip = "78665";
            const string addressZipPlus = "2413";

            var request = new CreateCommonBankruptcyAttorney.Request
            {
                Address = new RequestUsAddressModel
                {
                    CareOf = addressCareOf,
                    Street = addressStreet,
                    City = addressCity,
                    StateKey = State.Texas.Key,
                    ZipCode = addressZip,
                    ZipPlus = addressZipPlus
                },
                Email = email,
                Fax = new RequestPhoneModel
                {
                    Number = fax,
                    Extension = faxExt
                },
                FirmName = firm,
                Name = name,
                Phone = new RequestPhoneModel
                {
                    Number = phone,
                    Extension = phoneExt
                }
            };
            var createResult = IoCUtility.GetInstance<IMediator>().Send(request).Result;
            createResult.Alert.IsSuccess().ShouldBeTrue();

            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            unitOfWork.Commit();

            return createResult.Item;
        }
        public static CommonBankruptcyTrusteeModel CreateCommonBankruptcyTrustee()
        {
            var name = "Bob " + Guid.NewGuid();
            const string phone = " 512 5551212";
            const string phoneExt = "1234";
            const string fax = " 512 6661212";
            const string faxExt = "2345";
            const string email = "abc@bbc.com";
            const string addressCareOf = "Bob's Company";
            const string addressStreet = "700 Jeffrey Way";
            const string addressCity = "Round Rock";
            const string addressZip = "78665";
            const string addressZipPlus = "2413";

            var request = new CreateCommonBankruptcyTrustee.Request
            {
                Address = new RequestUsAddressModel
                {
                    CareOf = addressCareOf,
                    Street = addressStreet,
                    City = addressCity,
                    StateKey = State.Texas.Key,
                    ZipCode = addressZip,
                    ZipPlus = addressZipPlus
                },
                Email = email,
                Fax = new RequestPhoneModel
                {
                    Number = fax,
                    Extension = faxExt
                },
                Name = name,
                Phone = new RequestPhoneModel
                {
                    Number = phone,
                    Extension = phoneExt
                }
            };
            var createResult = IoCUtility.GetInstance<IMediator>().Send(request).Result;
            createResult.Alert.IsSuccess().ShouldBeTrue();

            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            unitOfWork.Commit();

            return createResult.Item;
        }

        public static void CreateCommonCoPlaintiff(string coPlaintiffName, string countyName)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var coPlaintiffAmountTypes = mediator.GetAllCoPlaintiffTypes();
            var counties = mediator.GetAllCounties();
            var matchingCounty = counties.First(x => x.Name == countyName);
            var createCommonCoPlaintiffRequest = new CreateCommonCoPlaintiff.Request
            {
                Name = coPlaintiffName,
                CoPlaintiffTypeId = coPlaintiffAmountTypes.First().Id.ToString(),
                ContactPersonName = "Person",
                ContactPersonTitle = "Person Title",
                Address = new RequestUsAddressModel
                {
                    Street = "700 Jeffrey way",
                    City = "Round Rock",
                    StateKey = "TX",
                    ZipCode = "78665",
                    ZipPlus = "2413"
                },
                CountyKeys = new List<string> { matchingCounty.Key },
                IncludeInPetition = true,
                IncludeInJudgment = true,
                PetitionLanguage = "Petition Language",
                JudgmentLanguage = "Judgment Language",
                ScheduleDisplayType = ScheduleDisplayType.ShowInTotal.Key
            };
            var createResult = mediator.Send(createCommonCoPlaintiffRequest).Result;
            createResult.Alert.IsSuccess().ShouldBeTrue();

            var addAmountTypeRequest = new AddCoPlaintiffAmountType.Request
            {
                // ReSharper disable once PossibleNullReferenceException
                CoPlaintiffId = createResult.Item.Id,
                Description = Guid.NewGuid().ToString(),
                Fee = 12.ToString()
            };
            var addResult = mediator.Send(addAmountTypeRequest).Result;
            addResult.Alert.IsSuccess().ShouldBeTrue();
            var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
            unitOfWork.Commit();

        }


        public MenuReportsWrapper Reports()
        {
            this.UiState("go to Reports menu", x => Controls.Reports(x).Click());
            this.UiState(x => x.WaitForSpinnerToHide());
            return new MenuReportsWrapper(this);
        }

        public MenuAccountsWrapper Accounts()
        {
            this.UiState("go to Accounts menu", x => Controls.Accounts(x).Click());
            this.UiState(x => x.WaitForSpinnerToHide());
            return new MenuAccountsWrapper(this);
        }

        public MenuCaseWrapper Cases()
        {
            this.UiState("go to Case menu", x => Controls.Case(x).Click());
            this.UiState(x => x.WaitForSpinnerToHide());
            return new MenuCaseWrapper(this);
        }

        public MenuBankruptcyWrapper Bankruptcy()
        {
            this.UiState("go to Bankruptcy Case menu", x => Controls.Bankruptcies(x).Click());
            this.UiState(x => x.WaitForSpinnerToHide());
            return new MenuBankruptcyWrapper(this);
        }

        public BankruptcyCaseSearchPageWrapper SearchBankruptcies(string query = "")
        {
            if (new Random().Next(2) == 0)
            {
                this.UiState("go to Search menu",
                    x => RavenDbRepository.WaitForNonStaleIndexes(0),
                    x => Controls.Search(x).Click(),
                    x => new AngularNavigationControlWrapper(x.LinkWithText("Search Bankruptcies")).Click(),
                    x => x.InputWithId("menuSearchQuery").SetTo(query),
                    x => Controls.SearchMenu(x).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1))
                );
            }
            else
            {
                this.UiState("go to Bankruptcy Search page",
                    x => RavenDbRepository.WaitForNonStaleIndexes(0),
                    x => Controls.Bankruptcy(x).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(100)),
                    x => new AngularNavigationControlWrapper(x.LinkWithText("Search Bankruptcies")).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(100)),
                    x => x.InputWithId("query").SetTo(query),
                    x => new AngularNavigationControlWrapper(x.NavigationControlWithId("btnBankruptcySearch")).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1))
                );
            }

            var newUiUrl = this._browserContext.Browser.Url;
            var oldUiUrl = newUiUrl.Replace("/UI", "/#");
            
            this._browserContext.Browser.Navigate().GoToUrl(oldUiUrl); // get back to the old UI so the tests will work
            return new BankruptcyCaseSearchPageWrapper(this);
        }

        public CaseSearchPageWrapper SearchCases(string query = "")
        {
            if (new Random().Next(2) == 0)
            {
                // search from the menu textbox
                this.UiState("go to Search menu",
                    x => RavenDbRepository.WaitForNonStaleIndexes(0),
                    x => Controls.Search(x).Click(),
                    x => new AngularNavigationControlWrapper(x.LinkWithText("Search Suits")).Click(),
                    x => x.InputWithId("menuSearchQuery").SetTo(query),
                    x => Controls.SearchMenu(x).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1))
                );
            }
            else
            {
                // go to the keyword search page
                this.UiState("go to Case Search page",
                    x => RavenDbRepository.WaitForNonStaleIndexes(0),
                    x => Controls.Case(x).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(100)),
                    x => new AngularNavigationControlWrapper(x.LinkWithText("Search Cases")).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(100)),
                    x => x.InputWithId("query").SetTo(query),
                    x => Controls.SearchMenu(x).Click(),
                    x => new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSearchSuits")).Click(),
                    x => new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1))
                );
            }

            return new CaseSearchPageWrapper(this);
        }

        public SaleSearchPageWrapper SearchSales(string query = "")
        {
            this.UiState("go to Search menu",
                x => Controls.Search(x).Click(),
                x => x.LinkWithText("Search Sales").ClickAndWaitForAngular(),
                x => x.InputWithId("menuSearchQuery").SetTo(query),
                x => Controls.SearchMenu(x).Click());
            return new SaleSearchPageWrapper(this);
        }

        public SettingSearchPageWrapper SearchSettings(string query = "")
        {
            this.UiState("go to Search menu",
                x => Controls.Search(x).Click(),
                x => x.LinkWithText("Search Settings").ClickAndWaitForAngular(),
                x => x.InputWithId("menuSearchQuery").SetTo(query),
                x => Controls.SearchMenu(x).Click());
            return new SettingSearchPageWrapper(this);
        }

        public WorkingSetListWrapper WorkingSets()
        {
            var menu = Cases();
            return menu.MyWorkingSets();
        }

        // --------------------------- alphabetical
        public static class Controls
        {
            public static AngularNavigationControlWrapper Accounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAccounts"));
            }

            public static AngularNavigationControlWrapper Admin(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Admin"));
            }

            public static AngularNavigationControlWrapper Bankruptcy(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Bankruptcy"));
            }

            public static AngularNavigationControlWrapper Bankruptcies(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkBankruptcies"));
            }

            public static AngularNavigationControlWrapper Case(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkCases"));
            }
            
            public static AngularNavigationControlWrapper Reference(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkReference"));
            }

            public static AngularNavigationControlWrapper Reports(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkReports"));
            }

            public static AngularNavigationControlWrapper Search(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSelectSearch"));
            }

            public static AngularNavigationControlWrapper SearchMenu(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSearchMenu"));
            }
        }
    }
}