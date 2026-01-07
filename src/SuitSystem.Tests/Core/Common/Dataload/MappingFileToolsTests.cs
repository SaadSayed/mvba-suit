using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Tests.Core.Common.Dataload
{
	[UsedImplicitly]
	public class MappingFileToolsTests
	{
		[TestFixture]
		public class When_asked_to_fix_geo_numbers
		{
			[Test][Retry(2)]
			public void Given_multiple_records_with_one_common_geo_number__should_make_no_change()
			{
				var input = new List<MapoutFileRecord>
				{
					new MapoutFileRecord
					{
						GeoNumber = "Bob"
					},
					new MapoutFileRecord
					{
						GeoNumber = "Bob"
					}
				};
				var notification = new Notification();
				MappingFileTools.FixMultipleGeoNumbers(input, notification);
				input.ForEach(x => x.GeoNumber.ShouldBeEqualTo("Bob"));
				notification.Infos.Length.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_multiple_records_with_one_common_geo_number_that_is_effectively_blank__should_make_no_change()
			{
				var input = new List<MapoutFileRecord>
				{
					new MapoutFileRecord
					{
						GeoNumber = ""
					},
					new MapoutFileRecord
					{
						GeoNumber = " "
					},
					new MapoutFileRecord
					{
						GeoNumber = null
					}
				};
				var notification = new Notification();
				MappingFileTools.FixMultipleGeoNumbers(input, notification);
				notification.Infos.Length.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Given_multiple_records_with_multiple_geo_numbers_and_one_account_number__should_use_the_most_recent_one()
			{
				var input = new List<MapoutFileRecord>
				{
					new MapoutFileRecord
					{
						GeoNumber = "Able",
						TaxYear = "2010"
					},
					new MapoutFileRecord
					{
						GeoNumber = "Baker",
						TaxYear = "2099"
					},
					new MapoutFileRecord
					{
						GeoNumber = "Charlie",
						TaxYear = "1999"
					},
					new MapoutFileRecord
					{
						GeoNumber = null,
						TaxYear = "1989"
					}
				};
				var notification = new Notification();
				MappingFileTools.FixMultipleGeoNumbers(input, notification);
				input.ForEach(x => x.GeoNumber.ShouldBeEqualTo("Baker"));
				notification.Infos.ShouldContain("Replaced Able");
				notification.Infos.ShouldContain("Replaced Charlie");
				notification.Infos.ShouldContain("Replaced BLANK");
			}

			[Test][Retry(2)]
			public void Given_multiple_records_with_multiple_geo_numbers_and_most_recent_is_blank_and_one_account_number__should_use_the_most_recent_non_blank_one()
			{
				var input = new List<MapoutFileRecord>
				{
					new MapoutFileRecord
					{
						GeoNumber = "Able",
						TaxYear = "2010"
					},
					new MapoutFileRecord
					{
						GeoNumber = "",
						TaxYear = "2099"
					},
					new MapoutFileRecord
					{
						GeoNumber = "Charlie",
						TaxYear = "1999"
					},
					new MapoutFileRecord
					{
						GeoNumber = null,
						TaxYear = "1989"
					}
				};
				var notification = new Notification();
				MappingFileTools.FixMultipleGeoNumbers(input, notification);
				input.ForEach(x => x.GeoNumber.ShouldBeEqualTo("Able"));
				notification.Infos.ShouldContain("Replaced Charlie");
				notification.Infos.ShouldContain("Replaced BLANK");
			}

            [Test][Retry(2)]
            public void Given_multiple_records_with_multiple_geo_numbers_and_multiple_account_numbers__should_use_the_most_recent_non_blank_geo_number_within_each_account_number_group()
            {
                var input = new List<MapoutFileRecord>
                {
                    new MapoutFileRecord
                    {
                        AccountNumber = "A",
                        GeoNumber = "Able",
                        TaxYear = "2010"
                    },
                    new MapoutFileRecord
                    {
                        AccountNumber = "A",
                        GeoNumber = "Baker",
                        TaxYear = "2099"
                    },
                    new MapoutFileRecord
                    {
                        AccountNumber = "B",
                        GeoNumber = "Charlie",
                        TaxYear = "1999"
                    },
                    new MapoutFileRecord
                    {
                        AccountNumber = "B",
                        GeoNumber = null,
                        TaxYear = "1989"
                    }
                };
                var notification = new Notification();
                MappingFileTools.FixMultipleGeoNumbers(input, notification);
                // account A
                input[0].GeoNumber.ShouldBeEqualTo("Baker");
                input[1].GeoNumber.ShouldBeEqualTo("Baker");

                // account B
                input[2].GeoNumber.ShouldBeEqualTo("Charlie");
                input[3].GeoNumber.ShouldBeEqualTo("Charlie");

                notification.Messages.Count().ShouldBeEqualTo(2);
                notification.Infos.ShouldContain("Replaced Able");
                notification.Infos.ShouldContain("Replaced BLANK");
            }

        }
    }
}
