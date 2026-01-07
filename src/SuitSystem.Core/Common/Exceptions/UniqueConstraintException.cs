using System;

namespace SuitSystem.Core.Common.Exceptions
{
	/// <summary>
	///     Any exception that occurs while Updating an instance.
	/// </summary>
	[Serializable]
	public class UniqueConstraintException : Exception
	{
		/// <summary>
		///     Initializes a new instance of the <see cref="UniqueConstraintException" /> class.
		/// </summary>
		public UniqueConstraintException()
			: base("A Unique Constraint Exception Occurred.")
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="UniqueConstraintException" /> class.
		/// </summary>
		/// <param name="message">The message that describes the error. </param>
		public UniqueConstraintException(string message)
			: base(message)
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="UniqueConstraintException" /> class.
		/// </summary>
		/// <param name="message">The message that describes the error. </param>
		/// <param name="innerException">
		///     The exception that is the cause of the current exception. If the innerException parameter
		///     is not a null reference, the current exception is raised in a catch block that handles
		///     the inner exception.
		/// </param>
		public UniqueConstraintException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}