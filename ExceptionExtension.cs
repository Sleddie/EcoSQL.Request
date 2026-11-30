using System;
using System.Text;

namespace EcoSQL.Request
{
    /// <summary>Provides extension methods for exceptions instances.</summary>
    public static class ExceptionExtension
    {
        /// <summary>Gets the full message of an exception, including inner exceptions.</summary>
        /// <param name="exception">The exception for which to get the full message.</param>
        /// <returns>The full message of the exception.</returns>
        public static string GetExceptionFullMessage(this Exception exception)
        {
            if (exception.InnerException is null)
            {
                return exception.Message;
            }

            var fullMessageBuilder = new StringBuilder(exception.Message);
            Exception? innerEx = exception.InnerException;

            while (!(innerEx is null))
            {
                fullMessageBuilder.Append($"{Environment.NewLine}\t{innerEx.Message}");
                innerEx = innerEx.InnerException;
            }

            return fullMessageBuilder.ToString();
        }
    }
}