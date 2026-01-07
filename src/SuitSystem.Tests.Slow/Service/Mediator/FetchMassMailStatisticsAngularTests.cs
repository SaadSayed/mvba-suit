using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Service.ControllerService.Service;
using SuitSystem.Web.Tests.Service.ControllerService;
using SuitSystem.Web.Tests.Subcutaneous;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Tests.Slow.Service.Mediator
{
    [UsedImplicitly]
    public class FetchMassMailStatisticsAngularTests
    {
        [TestFixture]
        public class When_asked_to_get_JurisdictionDetailStatistics_including_history : SubcutaneousIntegrationTestBase
        {
            [Test][Retry(2)]
            public void Should_return_all_the_runs_including_TestRun_for_every_Jurisdiction_WorkOrder_Combinations()
            {
                const string jurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key
                        }
                    }
                };
                const string jurisdictionId2 = "2";
                var workOrder2 = new RavenWorkOrder
                {
                    Number = "Foo2",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = "run"
                        }
                    }
                };
                var workOrder3 = new RavenWorkOrder
                {
                    Number = "Foo3",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key
                        },
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        }
                    }
                };
                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder1, workOrder2, workOrder3 }, true);
                result.Count().ShouldBeEqualTo(9);
            }

            [Test][Retry(2)]
            public void Should_sort_the_JurisdictionDetailStatistics_using_Ordinal_Compare()
            {
                const string jurisdictionId1 = "1";
                const string jurisdictionId2 = "2";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "123",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            TransactionDate = Convert.ToDateTime("1/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key,
                            TransactionDate = Convert.ToDateTime("2/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            TransactionDate = Convert.ToDateTime("2/1/2010")
                        }
                    }
                };
                var workOrder2 = new RavenWorkOrder
                {
                    Number = "456",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            TransactionDate = Convert.ToDateTime("3/2/2010")
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder1, workOrder2 }, true).ToList();

                result.Count.ShouldBeEqualTo(4);

                result[0].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[0].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[0].TransactionDate.ShouldBeEqualTo(workOrder1.Events[0].TransactionDate);

                result[1].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[1].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[1].TransactionDate.ShouldBeEqualTo(workOrder1.Events[1].TransactionDate);

                result[2].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[2].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[2].TransactionDate.ShouldBeEqualTo(workOrder1.Events[2].TransactionDate);

                result[3].JurisdictionCode.ShouldBeEqualTo(jurisdictionId1);
                result[3].WorkOrder.Number.ShouldBeEqualTo(workOrder2.Number);
                result[3].TransactionDate.ShouldBeEqualTo(workOrder2.Events[0].TransactionDate);
            }
        }

        [TestFixture]
        public class When_asked_to_get_JurisdictionDetailStatistics_without_including_history : SubcutaneousIntegrationTestBase
        {
            [Test][Retry(2)]
            public void Should_not_return_TestRun_for_any_Jurisdiction_WorkOrder_Combinations()
            {
                const string jurisdictionId2 = "2";
                var workOrder3 = new RavenWorkOrder
                {
                    Number = "333",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key
                        },
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        }
                    }
                };
                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder3 }, false).ToList();

                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(1);
                result.Count(x => x.Event.IsRunTypeTestRun()).ShouldBeEqualTo(0);
                result.Count.ShouldBeEqualTo(1);
            }

            [Test][Retry(2)]
            public void Should_return_empty_list_if_there_are_only_Test_Runs_for_all_Jurisdiction_WorkOrder_Combinations()
            {
                const string jurisdictionId2 = "2";
                var workOrder3 = new RavenWorkOrder
                {
                    Number = "333",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder3 }, false).ToList();

                result.Count(x => x.Event.IsRunTypeTestRun()).ShouldBeEqualTo(0);
                result.Count.ShouldBeEqualTo(0);
            }

            [Test][Retry(2)]
            public void Should_return_only_FirstRun_for_a_Jurisdiction_WorkOrder_Combination_if_there_is_no_AddOn_after_the_FirstRun()
            {
                const string jurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(1);
                result.Count.ShouldBeEqualTo(1);
            }

            [Test][Retry(2)]
            public void Should_return_only_ReRun_for_a_Jurisdiction_WorkOrder_Combination_without_a_AddOn_after_the_final_ReRun()
            {
                const string jurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = "run"
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(0);
                result.Count(x => x.Event.RunType == "re run").ShouldBeEqualTo(0);
                result.Count(x => x.Event.RunType == "run").ShouldBeEqualTo(1);
                result.Count.ShouldBeEqualTo(1);
            }

            [Test][Retry(2)]
            public void Should_return_the_FirstRun_and_AddOn_for_a_Jurisdiction_WorkOrder_Combination_if_there_is_a_AddOn_after_the_FirstRun()
            {
                const string jurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.IsRunTypeAddOn()).ShouldBeEqualTo(1);
                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(1);
                result.Count.ShouldBeEqualTo(2);
            }

            [Test][Retry(2)]
            public void Should_return_the_ReRun_and_AddOn_for_a_Jurisdiction_WorkOrder_Combination_if_there_is_a_AddOn_after_the_ReRun()
            {
                const string jurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run"
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.RunType == "re run").ShouldBeEqualTo(1);
                result.Count(x => x.Event.IsRunTypeAddOn()).ShouldBeEqualTo(1);
                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(0);
                result.Count.ShouldBeEqualTo(2);
            }

            [Test][Retry(2)]
            public void Should_sort_the_JurisdictionDetailStatistics_using_EventStatisticsCompare()
            {
                const string jurisdictionId1 = "1";
                const string jurisdictionId2 = "2";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "123",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            TransactionDate = Convert.ToDateTime("1/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key,
                            TransactionDate = Convert.ToDateTime("2/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            TransactionDate = Convert.ToDateTime("2/1/2010")
                        }
                    }
                };
                var workOrder2 = new RavenWorkOrder
                {
                    Number = "456",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            TransactionDate = Convert.ToDateTime("3/2/2010")
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetJurisdictionDetailStatistics(new[] { workOrder1, workOrder2 }, false).ToList();

                result.Count.ShouldBeEqualTo(3);

                result[0].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[0].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[0].TransactionDate.ShouldBeEqualTo(workOrder1.Events[0].TransactionDate);

                result[1].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[1].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[1].TransactionDate.ShouldBeEqualTo(workOrder1.Events[1].TransactionDate);

                result[2].JurisdictionCode.ShouldBeEqualTo(jurisdictionId1);
                result[2].WorkOrder.Number.ShouldBeEqualTo(workOrder2.Number);
                result[2].TransactionDate.ShouldBeEqualTo(workOrder2.Events[0].TransactionDate);
            }
        }

        [TestFixture]
        public class When_asked_to_get_JurisdictionSummaryStatistics : SubcutaneousIntegrationTestBase
        {
            private List<StatisticEvent> _jurisdictionDetailStatistics;
            private Jurisdiction _jurisdiction1;
            private Jurisdiction _jurisdiction2;
            private RavenWorkOrder _workOrder1;
            private RavenWorkOrder _workOrder2;
            private FetchMassMailStatisticsAngular _service;
            private RavenLetterTemplate _letterTemplate2;

            protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_service = IoCUtility.GetInstance<FetchMassMailStatisticsAngular>();
				_jurisdiction1 =TestObjects.GetOrCreateJurisdiction();
				_jurisdiction1.ContractSortName = "A13";
				_jurisdiction2 =TestObjects.GetOrCreateJurisdiction();
				_jurisdiction2.ContractSortName = "B24";
				_workOrder1 = new RavenWorkOrder
				{
					Number = "111",
					JurisdictionCode = _jurisdiction1.JurisdictionCode,
					LetterTemplate = "ABC"
				};
				_workOrder2 = new RavenWorkOrder
				{
					Number = "222",
					JurisdictionCode = _jurisdiction2.JurisdictionCode,
					LetterTemplate = "BCD"
				};
                _letterTemplate2 = new RavenLetterTemplate
                {
                    ControlNumber = _workOrder2.LetterTemplate,
                    Name = "Mary"
                };
                IoCUtility.GetInstance<IRavenDbSaveService>().Save(_letterTemplate2);

                _jurisdictionDetailStatistics = new List<StatisticEvent>
                {
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder1,
                        Event = new WorkOrderEvent
                        {
                            PropertyCount = 3,
                            TotalBaseTax = 3.01m,
                            TotalCalculatedTax = 3.02m
                        }
                    },
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder1,
                        Event = new WorkOrderEvent
                        {
                            PropertyCount = 5,
                            TotalBaseTax = 5.01m,
                            TotalCalculatedTax = 5.02m
                        }
                    },
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder2,
                        Event = new WorkOrderEvent
                        {
                            PropertyCount = 7,
                            TotalBaseTax = 7.01m,
                            TotalCalculatedTax = 7.02m
                        }
                    }
                };
            }

            [Test][Retry(2)]
            public void Should_return_a_list_of_JurisdictionSummaryStatistics_grouped_by_ContractSortName_and_LetterTemplateType()
            {

                var result = _service.GetJurisdictionSummaryStatistics(_jurisdictionDetailStatistics);
                result.Count.ShouldBeEqualTo(2);
            }

            [Test][Retry(2)]
            public void Should_return_a_list_of_JurisdictionSummaryStatistics_ordered_by_JurisdictionName_and_then_by_LetterTemplateType()
            {
                var result = _service.GetJurisdictionSummaryStatistics(_jurisdictionDetailStatistics);
                var first = result.First();
                first.JurisdictionName.ShouldBeEqualTo(_jurisdiction1.ContractSortName);
                first.LetterTypeName.ShouldBeEqualTo(WriteMassMailReportOptionsFile.GetTemplateName(_workOrder1.LetterTemplate));
                first.PropertyCount.ShouldBeEqualTo(8);
                first.TotalBaseTax.ShouldBeEqualTo(8.02m);
                first.TotalCalculatedTax.ShouldBeEqualTo(8.04m);

                var last = result.Last();
                last.JurisdictionName.ShouldBeEqualTo(_jurisdiction2.ContractSortName);
                last.LetterTypeName.ShouldBeEqualTo(_letterTemplate2.Name);
                last.PropertyCount.ShouldBeEqualTo(7);
                last.TotalBaseTax.ShouldBeEqualTo(7.01m);
                last.TotalCalculatedTax.ShouldBeEqualTo(7.02m);
            }
        }

        [TestFixture]
        public class When_asked_to_get_SubjurisdictionDetailStatistics_including_history : SubcutaneousIntegrationTestBase
        {
            [Test][Retry(2)]
            public void Should_return_all_the_runs_including_TestRun_for_every_Jurisdiction_WorkOrder_Combinations()
            {
                const string jurisdictionId1 = "1";
                const string subjurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo1",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };
                const string jurisdictionId2 = "2";
                var workOrder2 = new RavenWorkOrder
                {
                    Number = "Foo2",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };
                var workOrder3 = new RavenWorkOrder
                {
                    Number = "Foo3",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder1, workOrder2, workOrder3 }, true).ToList();
                result.Count.ShouldBeEqualTo(9);
            }

            [Test][Retry(2)]
            public void Should_sort_the_SubjurisdictionDetailStatistics_using_OrdinalCompare()
            {
                const string jurisdictionId1 = "1";
                const string jurisdictionId2 = "2";
                const string subjurisdictionId1 = "1";
                const string subjurisdictionId2 = "2";
                const string subjurisdictionId3 = "33";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo1",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId2
                                }
                            },
                            TransactionDate = Convert.ToDateTime("1/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId3
                                }
                            },
                            TransactionDate = Convert.ToDateTime("2/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId3
                                }
                            },
                            TransactionDate = Convert.ToDateTime("2/1/2010")
                        }
                    }
                };
                var workOrder2 = new RavenWorkOrder
                {
                    Number = "Foo2",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            },
                            TransactionDate = Convert.ToDateTime("3/2/2010")
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder1, workOrder2 }, true).ToList();

                result.Count.ShouldBeEqualTo(4);

                result[0].SubjurisdictionCode.ShouldBeEqualTo(subjurisdictionId2);
                result[0].JurisdictionCode.ShouldBeEqualTo(jurisdictionId1);
                result[0].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[0].Event.TransactionDate.ShouldBeEqualTo(workOrder1.Events[0].TransactionDate);

                result[1].SubjurisdictionCode.ShouldBeEqualTo(subjurisdictionId3);
                result[1].JurisdictionCode.ShouldBeEqualTo(jurisdictionId1);
                result[1].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[1].Event.TransactionDate.ShouldBeEqualTo(workOrder1.Events[1].TransactionDate);

                result[2].SubjurisdictionCode.ShouldBeEqualTo(subjurisdictionId3);
                result[2].JurisdictionCode.ShouldBeEqualTo(jurisdictionId1);
                result[2].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[2].Event.TransactionDate.ShouldBeEqualTo(workOrder1.Events[2].TransactionDate);

                result[3].SubjurisdictionCode.ShouldBeEqualTo(subjurisdictionId1);
                result[3].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[3].WorkOrder.Number.ShouldBeEqualTo(workOrder2.Number);
                result[3].Event.TransactionDate.ShouldBeEqualTo(workOrder2.Events[0].TransactionDate);
            }
        }

        [TestFixture]
        public class When_asked_to_get_SubjurisdictionDetailStatistics_without_including_history : SubcutaneousIntegrationTestBase
        {
            [Test][Retry(2)]
            public void Should_empty_list_if_there_are_only_Test_Runs_for_all_Subjurisdiction_WorkOrder_Combinations()
            {
                const string jurisdictionId1 = "1";
                const string subjurisdictionId1 = "1";
                const string jurisdictionId2 = "2";
                var workOrder2 = new RavenWorkOrder
                {
                    Number = "Foo2",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };
                var workOrder3 = new RavenWorkOrder
                {
                    Number = "Foo3",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder2, workOrder3 }, false).ToList();

                result.Count(x => x.Event.IsRunTypeTestRun()).ShouldBeEqualTo(0);
                result.Count.ShouldBeEqualTo(0);
            }

            [Test][Retry(2)]
            public void Should_not_return_TestRun_for_any_Subjurisdiction_WorkOrder_Combination()
            {
                const string jurisdictionId1 = "1";
                const string subjurisdictionId1 = "1";
                const string subjurisdictionId2 = "2";
                var workOrder3 = new RavenWorkOrder
                {
                    Number = "Foo3",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId2
                                }
                            }
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder3 }, false).ToList();

                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(1);
                result.Count(x => x.Event.IsRunTypeTestRun()).ShouldBeEqualTo(0);
                result.Count.ShouldBeEqualTo(1);
            }

            [Test][Retry(2)]
            public void Should_return_only_FirstRun_for_a_Subjurisdiction_WorkOrder_Combination_without_a_AddOn_after_the_FirstRun()
            {
                const string jurisdictionId1 = "1";
                const string subjurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo1",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };
                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(1);

                result.Count.ShouldBeEqualTo(1);
            }

            [Test][Retry(2)]
            public void Should_return_only_ReRun_for_a_Subjurisdiction_WorkOrder_Combination_without_a_AddOn_after_the_final_ReRun()
            {
                const string jurisdictionId1 = "1";
                const string subjurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo1",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(0);
                result.Count(x => x.Event.RunType == "re run").ShouldBeEqualTo(0);
                result.Count(x => x.Event.RunType == "run").ShouldBeEqualTo(1);

                result.Count.ShouldBeEqualTo(1);
            }

            [Test][Retry(2)]
            public void Should_return_the_FirstRun_and_AddOn_for_a_Subjurisdiction_WorkOrder_Combination_if_there_is_a_AddOn_after_the_FirstRun()
            {
                const string jurisdictionId1 = "1";
                const string subjurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };
                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.IsRunTypeAddOn()).ShouldBeEqualTo(1);
                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(1);
                result.Count.ShouldBeEqualTo(2);
            }

            [Test][Retry(2)]
            public void Should_return_the_ReRun_and_AddOn_for_a_Subjurisdiction_WorkOrder_Combination_if_there_is_a_AddOn_after_the_ReRun()
            {
                const string jurisdictionId1 = "1";
                const string subjurisdictionId1 = "1";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "Foo1",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = "re run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.AddOn.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            }
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder1 }, false).ToList();

                result.Count(x => x.Event.RunType == "re run").ShouldBeEqualTo(1);
                result.Count(x => x.Event.IsRunTypeAddOn()).ShouldBeEqualTo(1);
                result.Count(x => x.Event.RunType == "first run").ShouldBeEqualTo(0);

                result.Count.ShouldBeEqualTo(2);
            }

            [Test][Retry(2)]
            public void Should_sort_the_SubjurisdictionDetailStatistics_using_EventStatisticsCompare()
            {
                const string jurisdictionId1 = "1";
                const string jurisdictionId2 = "2";
                const string subjurisdictionId1 = "1";
                const string subjurisdictionId2 = "2";
                const string subjurisdictionId3 = "33";
                var workOrder1 = new RavenWorkOrder
                {
                    Number = "123",
                    JurisdictionCode = jurisdictionId2,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId2
                                }
                            },
                            TransactionDate = Convert.ToDateTime("1/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId3
                                }
                            },
                            TransactionDate = Convert.ToDateTime("2/2/2010")
                        },
                        new WorkOrderEvent
                        {
                            RunType = MassMailRunType.Test.Key,
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId3
                                }
                            },
                            TransactionDate = Convert.ToDateTime("2/1/2010")
                        }
                    }
                };

                var workOrder2 = new RavenWorkOrder
                {
                    Number = "234",
                    JurisdictionCode = jurisdictionId1,
                    Events = new List<WorkOrderEvent>
                    {
                        new WorkOrderEvent
                        {
                            RunType = "first run",
                            EventTotals = new List<WorkOrderEventTotal>
                            {
                                new WorkOrderEventTotal
                                {
                                    SubjurisdictionCode = subjurisdictionId1
                                }
                            },
                            TransactionDate = Convert.ToDateTime("3/2/2010")
                        }
                    }
                };

                var result = FetchMassMailStatisticsAngular.GetSubjurisdictionDetailStatistics(new[] { workOrder1, workOrder2 }, false).ToList();

                result.Count.ShouldBeEqualTo(3);

                result[0].SubjurisdictionCode.ShouldBeEqualTo(subjurisdictionId2);
                result[0].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[0].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[0].TransactionDate.ShouldBeEqualTo(workOrder1.Events[0].TransactionDate);

                result[1].SubjurisdictionCode.ShouldBeEqualTo(subjurisdictionId3);
                result[1].JurisdictionCode.ShouldBeEqualTo(jurisdictionId2);
                result[1].WorkOrder.Number.ShouldBeEqualTo(workOrder1.Number);
                result[1].TransactionDate.ShouldBeEqualTo(workOrder1.Events[1].TransactionDate);

                result[2].SubjurisdictionCode.ShouldBeEqualTo(subjurisdictionId1);
                result[2].JurisdictionCode.ShouldBeEqualTo(jurisdictionId1);
                result[2].WorkOrder.Number.ShouldBeEqualTo(workOrder2.Number);
                result[2].TransactionDate.ShouldBeEqualTo(workOrder2.Events[0].TransactionDate);
            }
        }

        [TestFixture]
        public class When_asked_to_get_SubjurisdictionSummaryStatistics : SubcutaneousIntegrationTestBase
        {
            private List<StatisticEvent> _subjurisdictionDetailStatistics;
            private Jurisdiction _jurisdictionA13;
            private Jurisdiction _jurisdictionB24;
            private RavenWorkOrder _workOrder1;
            private Subjurisdiction _subjurisdiction1;
            private Subjurisdiction _subjurisdiction2;
            private RavenWorkOrder _workOrder2;
            private Subjurisdiction _subjurisdiction3;
            private FetchMassMailStatisticsAngular _service;
            private RavenLetterTemplate _letterTemplate1;

            protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_service = IoCUtility.GetInstance<FetchMassMailStatisticsAngular>();
				_jurisdictionA13 =TestObjects.GetOrCreateJurisdiction(contractSortName:"A13");
				_jurisdictionB24 =TestObjects.GetOrCreateJurisdiction(contractSortName: "B24");
				_subjurisdiction1 =TestObjects.GetNewSubjurisdiction(jurisdiction: _jurisdictionA13);
				_subjurisdiction1.ContractSortName = "AA1";
				_subjurisdiction2 =TestObjects.GetNewSubjurisdiction(jurisdiction:_jurisdictionB24);
				_subjurisdiction2.ContractSortName = "AA2";
				_subjurisdiction3 =TestObjects.GetNewSubjurisdiction(jurisdiction:_jurisdictionA13);
				_subjurisdiction3.ContractSortName = "BA3";

                _workOrder1 = new RavenWorkOrder
                {
                    Number = "111",
                    JurisdictionCode = _jurisdictionA13.JurisdictionCode,
                    LetterTemplate = "ABC"
                };
                _workOrder2 = new RavenWorkOrder
                {
                    Number = "222",
                    JurisdictionCode = _jurisdictionB24.JurisdictionCode,
                    LetterTemplate = "BCD"
                };

                _letterTemplate1 = new RavenLetterTemplate
                {
                    ControlNumber = _workOrder1.LetterTemplate,
                    Name = "Bob"
                };
                IoCUtility.GetInstance<IRavenDbSaveService>().Save(_letterTemplate1);

                _subjurisdictionDetailStatistics = new List<StatisticEvent>
                {
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder1,
                        Event = new WorkOrderEvent(),
                        EventTotal = new WorkOrderEventTotal
                        {
                            SubjurisdictionCode = _subjurisdiction1.SubjurisdictionCode,
                            PropertyCount = 3,
                            TotalBaseTax = 3.01m,
                            TotalCalculatedTax = 3.02m
                        }
                    },
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder1,
                        Event = new WorkOrderEvent(),
                        EventTotal = new WorkOrderEventTotal
                        {
                            SubjurisdictionCode = _subjurisdiction1.SubjurisdictionCode,
                            PropertyCount = 5,
                            TotalBaseTax = 5.01m,
                            TotalCalculatedTax = 5.02m
                        }
                    },
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder2,
                        Event = new WorkOrderEvent(),
                        EventTotal = new WorkOrderEventTotal
                        {
                            SubjurisdictionCode = _subjurisdiction2.SubjurisdictionCode,
                            PropertyCount = 7,
                            TotalBaseTax = 7.01m,
                            TotalCalculatedTax = 7.02m
                        }
                    },
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder1,
                        Event = new WorkOrderEvent(),
                        EventTotal = new WorkOrderEventTotal
                        {
                            SubjurisdictionCode = _subjurisdiction1.SubjurisdictionCode,
                            PropertyCount = 11,
                            TotalBaseTax = 11.01m,
                            TotalCalculatedTax = 11.02m
                        }
                    },
                    new StatisticEvent
                    {
                        WorkOrder = _workOrder1,
                        Event = new WorkOrderEvent(),
                        EventTotal = new WorkOrderEventTotal
                        {
                            SubjurisdictionCode = _subjurisdiction3.SubjurisdictionCode,
                            PropertyCount = 13,
                            TotalBaseTax = 13.01m,
                            TotalCalculatedTax = 13.02m
                        }
                    }
                };
            }

            [Test][Retry(2)]
            public void Should_return_a_list_of_SubjurisdictionSummaryStatistics_grouped_by_ContractSortName_and_LetterTemplateType()
            {
                var result = _service.GetSubjurisdictionSummaryStatistics(_subjurisdictionDetailStatistics);
                result.Count.ShouldBeEqualTo(3);
            }

            [Test][Retry(2)]
            public void Should_return_a_list_of_SubjurisdictionSummaryStatistics_ordered_by_JurisdictionName_SubjurisdictionName_and_then_by_LetterTemplateType()
            {

                var result = _service.GetSubjurisdictionSummaryStatistics(_subjurisdictionDetailStatistics);
                result.Count.ShouldBeEqualTo(3);
                var first = result[0];
                first.JurisdictionName.ShouldBeEqualTo(_jurisdictionA13.ContractSortName);
                first.SubjurisdictionName.ShouldBeEqualTo(_subjurisdiction1.ContractSortName);
                first.LetterTypeName.ShouldBeEqualTo(_letterTemplate1.Name);
                first.PropertyCount.ShouldBeEqualTo(19);
                first.TotalBaseTax.ShouldBeEqualTo(19.03m);
                first.TotalCalculatedTax.ShouldBeEqualTo(19.06m);

                var second = result[1];
                second.JurisdictionName.ShouldBeEqualTo(_jurisdictionA13.ContractSortName);
                second.SubjurisdictionName.ShouldBeEqualTo(_subjurisdiction3.ContractSortName);
                second.LetterTypeName.ShouldBeEqualTo(_letterTemplate1.Name);
                second.PropertyCount.ShouldBeEqualTo(13);
                second.TotalBaseTax.ShouldBeEqualTo(13.01m);
                second.TotalCalculatedTax.ShouldBeEqualTo(13.02m);

                var third = result[2];
                third.JurisdictionName.ShouldBeEqualTo(_jurisdictionB24.ContractSortName);
                third.SubjurisdictionName.ShouldBeEqualTo(_subjurisdiction2.ContractSortName);
                third.LetterTypeName.ShouldBeEqualTo(WriteMassMailReportOptionsFile.GetTemplateName(_workOrder2.LetterTemplate));
                third.PropertyCount.ShouldBeEqualTo(7);
                third.TotalBaseTax.ShouldBeEqualTo(7.01m);
                third.TotalCalculatedTax.ShouldBeEqualTo(7.02m);
            }
        }

        [TestFixture]
        public class When_asked_to_GetStatistics : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            private FetchMassMailStatisticsAngular _service;
            private RavenWorkOrder[] _workOrders;

            protected override void Before_Each_Test()
            {
                base.Before_Each_Test();
                _service = IoCUtility.GetInstance<FetchMassMailStatisticsAngular>();
                _workOrders = new[] { SubcutaneousEnterpriseWorkOrderData.LoadAndersonWorkOrder() };
            }

            [Test][Retry(2)]
            public void Given_report_type_Jurisdiction_and_include_history_is_False__Should_sum_the_Jurisdiction_details_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "jurisdiction", false);
                result.JurisdictionDetails.Count.ShouldBeEqualTo(2);
                var first = result.JurisdictionDetails.First();
                first.PropertyCount.ShouldBeEqualTo(3938);
                first.TotalBaseTax.ShouldBeEqualTo(2073622.08m);
                first.TotalCalculatedTax.ShouldBeEqualTo(4016911.97m);

                var last = result.JurisdictionDetails.Last();
                last.PropertyCount.ShouldBeEqualTo(9270);
                last.TotalBaseTax.ShouldBeEqualTo(5712812.28m);
                last.TotalCalculatedTax.ShouldBeEqualTo(7798573.21m);
            }

            [Test][Retry(2)]
            public void Given_report_type_Jurisdiction_and_include_history_is_False__Should_sum_the_Jurisdiction_summary_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "jurisdiction", false);
                result.JurisdictionSummary.Count.ShouldBeEqualTo(1);
                var first = result.JurisdictionSummary.First();
                first.PropertyCount.ShouldBeEqualTo(13208);
                first.TotalBaseTax.ShouldBeEqualTo(7786434.36m);
                first.TotalCalculatedTax.ShouldBeEqualTo(11815485.18m);
            }

            [Test][Retry(2)]
            public void Given_report_type_Jurisdiction_and_include_history_is_True__Should_sum_the_Jurisdiction_details_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "jurisdiction", true);
                result.JurisdictionDetails.Count.ShouldBeEqualTo(3);
                var first = result.JurisdictionDetails.First();
                first.PropertyCount.ShouldBeEqualTo(3938);
                first.TotalBaseTax.ShouldBeEqualTo(2073622.08m);
                first.TotalCalculatedTax.ShouldBeEqualTo(4016911.97m);

                var second = result.JurisdictionDetails.Skip(1).First();
                second.PropertyCount.ShouldBeEqualTo(9270);
                second.TotalBaseTax.ShouldBeEqualTo(5712812.28m);
                second.TotalCalculatedTax.ShouldBeEqualTo(7798573.21m);

                var last = result.JurisdictionDetails.Last();
                last.PropertyCount.ShouldBeEqualTo(8210);
                last.TotalBaseTax.ShouldBeEqualTo(4212260.71m);
                last.TotalCalculatedTax.ShouldBeEqualTo(6443963.36m);
            }

            [Test][Retry(2)]
            public void Given_report_type_Jurisdiction_and_include_history_is_True__Should_sum_the_Jurisdiction_summary_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "jurisdiction", true);
                result.JurisdictionSummary.Count.ShouldBeEqualTo(1);
                var first = result.JurisdictionSummary.First();
                first.PropertyCount.ShouldBeEqualTo(21418);
                first.TotalBaseTax.ShouldBeEqualTo(11998695.07m);
                first.TotalCalculatedTax.ShouldBeEqualTo(18259448.54m);
            }

            [Test][Retry(2)]
            public void Given_report_type_Subjurisdiction_and_include_history_is_False__Should_sum_the_Subjurisdiction_details_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "subjurisdiction", false);
                result.SubjurisdictionDetails.Count.ShouldBeEqualTo(20);
                var first = result.SubjurisdictionDetails.First();
                first.PropertyCount.ShouldBeEqualTo(3674);
                first.TotalBaseTax.ShouldBeEqualTo(583071.44m);
                first.TotalCalculatedTax.ShouldBeEqualTo(1056790.52m);

                var last = result.SubjurisdictionDetails.Last();
                last.PropertyCount.ShouldBeEqualTo(493);
                last.TotalBaseTax.ShouldBeEqualTo(508.39m);
                last.TotalCalculatedTax.ShouldBeEqualTo(1682.04m);
            }

            [Test][Retry(2)]
            public void Given_report_type_Subjurisdiction_and_include_history_is_False__Should_sum_the_Subjurisdiction_summary_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "subjurisdiction", false);
                result.SubjurisdictionSummary.Count.ShouldBeEqualTo(10);
            }

            [Test][Retry(2)]
            public void Given_report_type_Subjurisdiction_and_include_history_is_True__Should_sum_the_Subjurisdiction_details_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "subjurisdiction", true);
                result.SubjurisdictionDetails.Count.ShouldBeEqualTo(29);
                var first = result.SubjurisdictionDetails.First();
                first.PropertyCount.ShouldBeEqualTo(3674);
                first.TotalBaseTax.ShouldBeEqualTo(583071.44m);
                first.TotalCalculatedTax.ShouldBeEqualTo(1056790.52m);

                var last = result.SubjurisdictionDetails.Last();
                last.PropertyCount.ShouldBeEqualTo(988);
                last.TotalBaseTax.ShouldBeEqualTo(892.32m);
                last.TotalCalculatedTax.ShouldBeEqualTo(2724.15m);
            }

            [Test][Retry(2)]
            public void Given_report_type_Subjurisdiction_and_include_history_is_True__Should_sum_the_Subjurisdiction_summary_correctly()
            {
                var result = _service.GetStatistics(_workOrders, "subjurisdiction", true);
                result.SubjurisdictionSummary.Count.ShouldBeEqualTo(10);
            }
        }
    }
}