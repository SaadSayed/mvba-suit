using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrders
{
    [TestFixture]
    public class When_asked_to_Search : SubcutaneousIntegrationTestBase
    {
        private SuitSystem.Core.Domain.Jurisdiction _jurisdiction1;
        private SuitSystem.Core.Domain.Jurisdiction _jurisdiction2;
        private const string Subjurisdiction1Key = "S1";
        private LetterTemplateModel _letterTemplateA;
        private LetterTemplateModel _letterTemplateB;
        private RavenWorkOrder _workOrder1;
        private RavenWorkOrder _workOrder2;
        private RavenWorkOrder _workOrder3;
        private RavenWorkOrder _workOrder4;
        private RavenWorkOrder[] _allWorkOrders;

        protected override void Before_First_Test()
        {
            base.Before_First_Test();

            _jurisdiction1 = TestObjects.GetOrCreateJurisdiction("L001WoSearch", "J1");
            _jurisdiction2 = TestObjects.GetOrCreateJurisdiction("L002WoSearch", "J2");

            {
                var letterTemplateA = Reference.Mailouts.LetterTemplates.Common.NewLetterTemplate();
                letterTemplateA.Name = "A";
                var request = letterTemplateA.MapToRequest<CreateLetterTemplate.Request>();
                _letterTemplateA = SubcutaneousLetterTemplatesControllerWrapper.Create(request);
            }
            {
                var letterTemplateB = Reference.Mailouts.LetterTemplates.Common.NewLetterTemplate();
                letterTemplateB.Name = "B";
                var request = letterTemplateB.MapToRequest<CreateLetterTemplate.Request>();
                _letterTemplateB = SubcutaneousLetterTemplatesControllerWrapper.Create(request);
            }

            _workOrder1 = new RavenWorkOrder
            {
                Number = "Foo1",
                JurisdictionCode = _jurisdiction1.Key,
                JurisdictionName = _jurisdiction1.ContractSortName,
                LetterTemplate = _letterTemplateA.Id,
                RequestDate = new DateTime(2021, 1, 1),
                LetterDate = new DateTime(2021, 1, 2),
                Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            Status = WorkOrderStatus.Failed.Key,
                            RunType = "first run", // <------------------ legacy key
                            TransactionDate = new DateTime(2021, 1, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            Status = WorkOrderStatus.Processed.Key,
                            RunType = MassMailRunType.AddOn.Key,
                            TransactionDate = new DateTime(2021, 2, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            },
                            LetterCount = 6,
                            PropertyCount = 12
                        },
                        new WorkOrderEvent    // <-------------------------- indexed
                        {
                            Status = WorkOrderStatus.Processed.Key,
                            RunType = "re run", // <------------------ legacy key
                            TransactionDate = new DateTime(2021, 3, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            },
                            LetterCount = 10,
                            PropertyCount = 20
                        },
                        new WorkOrderEvent   // -------------- aggregated with indexed above
                        {
                            Status = WorkOrderStatus.Processed.Key,
                            RunType = MassMailRunType.AddOn.Key,
                            TransactionDate = new DateTime(2021, 4, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            },
                            LetterCount = 3,
                            PropertyCount = 4
                        }
                    }
            };
            _workOrder2 = new RavenWorkOrder
            {
                Number = "Foo2",
                JurisdictionCode = _jurisdiction1.Key,
                JurisdictionName = _jurisdiction1.ContractSortName,
                LetterTemplate = _letterTemplateB.Id,
                RequestDate = new DateTime(2022, 1, 1),
                LetterDate = new DateTime(2022, 1, 2),
                Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            Status = WorkOrderStatus.Processed.Key,
                            RunType = "first run", // <------------------ legacy key
                            TransactionDate = new DateTime(2022, 1, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            },
                            LetterCount = 9,
                            PropertyCount = 18
                        },
                        new WorkOrderEvent
                        {
                            Status = WorkOrderStatus.Failed.Key,
                            RunType = "re run", // <------------------ legacy key
                            TransactionDate = new DateTime(2022, 1, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            }
                        },
                        new WorkOrderEvent  // <-------------------------- indexed
                        {
                            Status = WorkOrderStatus.ReadyForProcessing.Key,
                            RunType = "run", 
                            TransactionDate = new DateTime(2022, 2, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            }
                        }
                    }
            };
            _workOrder3 = new RavenWorkOrder
            {
                Number = "Foo3",
                JurisdictionCode = _jurisdiction2.Key,
                JurisdictionName = _jurisdiction2.ContractSortName,
                LetterTemplate = _letterTemplateA.Id,
                RequestDate = new DateTime(2023, 1, 1),
                LetterDate = new DateTime(2023, 1, 2),
                Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            Status = WorkOrderStatus.Processed.Key,
                            RunType = MassMailRunType.Test.Key,
                            TransactionDate = new DateTime(2023, 1, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            }
                        },
                        new WorkOrderEvent  // <-------------------------- indexed
                        {
                            Status = WorkOrderStatus.ReadyForProcessing.Key,
                            RunType = "run",
                            TransactionDate = new DateTime(2023, 2, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            },
                            LetterCount = 40,
                            PropertyCount = 80
                        }
                    }
            };
            _workOrder4 = new RavenWorkOrder
            {
                Number = "Foo4",
                JurisdictionCode = _jurisdiction2.Key,
                JurisdictionName = _jurisdiction2.ContractSortName,
                LetterTemplate = _letterTemplateB.Id,
                RequestDate = new DateTime(2024, 2, 1),
                LetterDate = new DateTime(2024, 2, 2),
                Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent   // <-------------------------- indexed
                        {
                            Status = WorkOrderStatus.Failed.Key,
                            RunType = "first run",  // <------------------ legacy key
                            TransactionDate = new DateTime(2024, 2, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            Status = WorkOrderStatus.Processed.Key,
                            RunType = MassMailRunType.Test.Key,
                            TransactionDate = new DateTime(2024, 3, 1),
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = Subjurisdiction1Key
                                }
                            }
                        }
                    }
            };

            var saveService = IoCUtility.GetInstance<IRavenDbSaveService>();

            _allWorkOrders = new[] { _workOrder1, _workOrder2, _workOrder3, _workOrder4 };

            foreach (var item in _allWorkOrders)
            {
                saveService.Save(item);
            }
        }

        [Test][Retry(2)]
        public void Given_page_number_0__should_NOT_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 0,
                ItemsPerPage = 100
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request);
        }
        
        [Test][Retry(2)]
        public void Given_invalid_jurisdiction_id__should_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    JurisdictionKeys = new []{"x"}
                }
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_letter_template_id__should_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    LetterTemplateIds = new[] { "x" }
                }
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_status_id__should_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    StatusId = "x"
                }
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_year__should_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    Years = new[] { "x" }
                }
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_year_out_of_range__should_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    Years = new []{"1800"}
                }
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_invalid_month__should_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    Months = new[] { "x" }
                }
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_month_out_of_range__should_get_error_message()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    Months = new []{"13"}
                }
            };
            SubcutaneousWorkOrdersControllerWrapper.Search(request, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_page_number_1_and_page_size_1__should_get_1_result()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 1
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Pagination_CurrentPage()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 1
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Pagination.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            model.Pagination.CurrentPage.ShouldBeEqualTo(request.PageNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AsyncNotifications()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 1
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.AsyncNotifications.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Pagination_ItemsPerPage()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 1
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Pagination.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            model.Pagination.ItemsPerPage.ShouldBeEqualTo(request.ItemsPerPage);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Pagination_TotalPages()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 1
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Pagination.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            model.Pagination.TotalPages.ShouldBeEqualTo(_allWorkOrders.Length);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Pagination_TotalItems()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 1
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Pagination.ShouldNotBeNull();
            // ReSharper disable once PossibleNullReferenceException
            model.Pagination.TotalItems.ShouldBeEqualTo(_allWorkOrders.Length);
        }

        [Test][Retry(2)]
        public void Given_page_size_greater_than_total_available__should_get_all_results()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
        }

        [Test][Retry(2)]
        public void Given_a_jurisdiction_is_selected_in_filter__should_get_a_page_of_results_for_that_jurisdiction()
        {
            var searchJurisdiction = _jurisdiction1;
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    JurisdictionKeys = new []{searchJurisdiction.Key}
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(2);
            model.Items.All(x=>x.JurisdictionCode == searchJurisdiction.Key).ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_a_letter_template_is_selected_in_filter__should_get_a_page_of_results_for_that_letter_template()
        {
            
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    LetterTemplateIds = new []{_letterTemplateA.Id}
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(2);  // 1 and 3
        }

        [Test][Retry(2)]
        public void Given_Processed_status_is_selected_in_filter__should_get_a_page_of_results_for_that_status()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    StatusId = WorkOrderStatus.Processed.Key
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_Ready_for_Processing_status_is_selected_in_filter__should_get_a_page_of_results_for_that_status()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    StatusId = WorkOrderStatus.ReadyForProcessing.Key
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(2);
        }

        [Test][Retry(2)]
        public void Given_work_order_has_event_with_add_on__should_combine_the_counts()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    StatusId = WorkOrderStatus.Processed.Key
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(1);
            var item = model.Items.Single();
            item.LetterCount.ShouldBeEqualTo(10 + 3); // work order 1
            item.PropertyCount.ShouldBeEqualTo(20 + 4); 
        }

        [Test][Retry(2)]
        public void Given_Failed_status_is_selected_in_filter__should_get_a_page_of_results_for_that_status()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    StatusId = WorkOrderStatus.Failed.Key
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_year_is_selected_in_filter__should_get_a_page_of_results_for_that_year()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    Years = new []{"2023"}
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_month_is_selected_in_filter__should_get_a_page_of_results_for_that_month()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                Filter = new WorkOrderFilterRequestModel
                {
                    Months = new []{"1"}
                }
            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(3);
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_Id_and_OrderByDescending_is_true__should_sort_results_by_jurisdiction_name_descending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.Id),
                OrderByDescending = true

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().Id.ShouldBeEqualTo(_workOrder4.Number);
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_Id_and_OrderByDescending_is_false__should_sort_results_by_jurisdiction_name_ascending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.Id),
                OrderByDescending = false

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().Id.ShouldBeEqualTo(_workOrder1.Number);
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_JurisdictionName_and_OrderByDescending_is_true__should_sort_results_by_jurisdiction_name_descending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.JurisdictionCode),
                OrderByDescending = true

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().JurisdictionCode.ShouldBeEqualTo(_jurisdiction2.Key);
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_JurisdictionName_and_OrderByDescending_is_false__should_sort_results_by_jurisdiction_name_ascending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.JurisdictionCode),
                OrderByDescending = false

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().JurisdictionCode.ShouldBeEqualTo(_jurisdiction1.Key);
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_LetterTemplate_and_OrderByDescending_is_true__should_sort_results_by_letter_template_descending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.LetterTemplate),
                OrderByDescending = true

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().LetterTemplateName.ShouldBeEqualTo(_letterTemplateB.Name);
            model.Items.First().LetterTemplate.ShouldBeEqualTo(_letterTemplateB.Id.Split('/').Last());
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_LetterTemplate_and_OrderByDescending_is_false__should_sort_results_by_letter_template_ascending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.LetterTemplate),
                OrderByDescending = false

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().LetterTemplateName.ShouldBeEqualTo(_letterTemplateA.Name);
            model.Items.First().LetterTemplate.ShouldBeEqualTo(_letterTemplateA.Id.Split('/').Last());
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_Status_and_OrderByDescending_is_true__should_sort_results_by_status_descending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.Status),
                OrderByDescending = true

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().Status.ShouldBeEqualTo(WorkOrderStatus.ReadyForProcessing.Description);
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_Status_and_OrderByDescending_is_false__should_sort_results_by_status_ascending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.Status),
                OrderByDescending = false

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().Status.ShouldBeEqualTo(WorkOrderStatus.Failed.Description); // work order 4
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_LetterDate_and_OrderByDescending_is_true__should_sort_results_by_letter_date_descending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.LetterDate),
                OrderByDescending = true

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().LetterDate.ShouldBeEqualTo(_workOrder4.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_LetterDate_and_OrderByDescending_is_false__should_sort_results_by_letter_date_ascending()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 100,
                SortBy = nameof(WorkOrderListItemModel.LetterDate),
                OrderByDescending = false

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(_allWorkOrders.Length);
            model.Items.First().LetterDate.ShouldBeEqualTo(_workOrder1.LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_LetterDate_and_OrderByDescending_is_false_and_page_size_is_smaller_than_total_available__should_sort_results_by_letter_date_ascending_and_first_work_order_should_have_least_recent_date()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 2,
                SortBy = nameof(WorkOrderListItemModel.LetterDate),
                OrderByDescending = false

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(2);
            model.Items.First().LetterDate.ShouldBeEqualTo(_workOrder1.LetterDate.ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_LetterDate_and_OrderByDescending_is_true_and_page_size_is_smaller_than_total_available__should_sort_results_by_letter_date_descending_and_first_work_order_should_have_least_recent_date()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber= 1,
                ItemsPerPage = 2,
                SortBy = nameof(WorkOrderListItemModel.LetterDate),
                OrderByDescending = true

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(2);
            model.Items.First().LetterDate.ShouldBeEqualTo(_allWorkOrders.OrderByDescending(x => x.LetterDate).First().LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_SortBy_is_LetterDate_and_OrderByDescending_is_true_and_page_size_is_one_less_than_total_available_and_page_number_is_1__should_sort_results_by_letter_date_ascending_and_first_work_order_should_have_least_recent_date()
        {
            var request = new SearchWorkOrders.Request
            {
                PageNumber = 1,
                ItemsPerPage = _allWorkOrders.Length - 1,
                SortBy = nameof(WorkOrderListItemModel.LetterDate),
                OrderByDescending = true

            };
            var model = SubcutaneousWorkOrdersControllerWrapper.Search(request);
            model.Items.Count.ShouldBeEqualTo(request.ItemsPerPage);
            model.Items.First().LetterDate.ShouldBeEqualTo(_allWorkOrders.OrderByDescending(x=>x.LetterDate).First().LetterDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToIso8601String());
        }
    }
}