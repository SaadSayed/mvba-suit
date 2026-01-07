using System;

namespace SuitSystem.Core.Common.Exceptions
{
	/// <summary>
	///     Any exception that occurs while Deleting an instance.
	/// </summary>
	[Serializable]
	public class DeleteException : Exception
	{
		/// <summary>
		///     Initializes a new instance of the <see cref="DeleteException" /> class.
		/// </summary>
		public DeleteException()
			: base("An exception occurred during Delete.")
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="DeleteException" /> class.
		/// </summary>
		/// <param name="message">The message that describes the error. </param>
		public DeleteException(string message)
			: base(message)
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="DeleteException" /> class.
		/// </summary>
		/// <param name="message">The message that describes the error. </param>
		/// <param name="innerException">
		///     The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter
		///     is not a null reference, the current exception is raised in a catch block that handles
		///     the inner exception.
		/// </param>
		public DeleteException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}