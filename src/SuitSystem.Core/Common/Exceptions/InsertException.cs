using System;

namespace SuitSystem.Core.Common.Exceptions
{
	/// <summary>
	///     Any exception that occurs while Inserting an instance.
	/// </summary>
	[Serializable]
	public class InsertException : Exception
	{
		/// <summary>
		///     Initializes a new instance of the <see cref="InsertException" /> class.
		/// </summary>
		public InsertException()
			: base("An exception occurred during Insert.")
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="InsertException" /> class.
		/// </summary>
		/// <param name="message">The message that describes the error. </param>
		public InsertException(string message)
			: base(message)
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="InsertException" /> class.
		/// </summary>
		/// <param name="message">The message that describes the error. </param>
		/// <param name="innerException">
		///     The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter
		///     is not a null reference, the current exception is raised in a catch block that handles
		///     the inner exception.
		/// </param>
		public InsertException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}