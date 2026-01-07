using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Extensions
{
	public static class IEnumerableExtensions
	{
		public static string GetSaleNames(this IEnumerable<SaleTract> saleTracts)
		{
			return saleTracts.Select(x => x.Sale).Distinct().Select(x => x.SearchName).ToList().CombineAsEnglishSentence();
		}	
	}
}