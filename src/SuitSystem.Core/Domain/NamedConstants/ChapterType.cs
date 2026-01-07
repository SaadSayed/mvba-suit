using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ChapterType : NamedConstant<ChapterType>
	{
        public static readonly ChapterType Chapter7 = new ChapterType("7", "Chapter 7", 70);
        public static readonly ChapterType Chapter9 = new ChapterType("9", "Chapter 9", 90);
		public static readonly ChapterType Chapter11 = new ChapterType("11", "Chapter 11", 110);
		public static readonly ChapterType Chapter11SmallBusiness = new ChapterType("11-small-business", "Chapter 11 Small Business", 113);
		public static readonly ChapterType Chapter11SubV = new ChapterType("11-sub-v", "Chapter 11 Sub V", 115);
		public static readonly ChapterType Chapter12 = new ChapterType("12", "Chapter 12", 120);
		public static readonly ChapterType Chapter13 = new ChapterType("13", "Chapter 13", 130);
		public static readonly ChapterType Chapter15 = new ChapterType("15", "Chapter 15", 150);
        [DefaultKey]
		public static readonly ChapterType Unknown = new ChapterType("x", "Unknown", 200);

		private ChapterType(string key, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(description, this);
			Add(key, this);
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }
	}
}