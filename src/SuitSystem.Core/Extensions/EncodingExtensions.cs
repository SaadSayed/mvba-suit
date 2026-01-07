using System.Text;

namespace SuitSystem.Core.Extensions
{
	public static class EncodingExtensions
	{
		private static Encoding _utf8WithoutBom;
		private static Encoding _asciiEncodingWithRecovery;
		public static Encoding UTF8EncodingWithoutByteOrderMarker => _utf8WithoutBom ?? (_utf8WithoutBom = new UTF8Encoding(false));
		public static Encoding AsciiEncodingWithRecovery => _asciiEncodingWithRecovery ?? (_asciiEncodingWithRecovery = Encoding.GetEncoding(
			                                                    Encoding.ASCII.EncodingName,
			                                                    new EncoderReplacementFallback(string.Empty),
			                                                    new DecoderExceptionFallback()
		                                                    ));
	}
}
