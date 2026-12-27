using System;
using System.Net;

namespace Feichtlbauer.Fallacy.Http
{
    /// <summary>
    /// Factory to create quick http fallibles.
    /// </summary>
    public static class HttpFallibles
    {
        
        /// <summary>
        /// Base create class to create all types of <see cref="HttpFallible{T}"/>
        /// </summary>
        /// <param name="httpStatusCode"></param>
        /// <param name="problemDetails"></param>
        /// <returns></returns>
        public static HttpFallible Create(HttpStatusCode httpStatusCode, ProblemDetails? problemDetails) => 
            new(httpStatusCode,  problemDetails);

        /// <summary>
        /// Base create class to create all types of <see cref="HttpFallible{T}"/>
        /// </summary>
        /// <param name="httpStatusCode">Http status code.</param>
        /// <param name="value">Value if it is a success.</param>
        /// <param name="problemDetails"></param>
        /// <typeparam name="T">Type of the value.</typeparam>
        /// <returns><see cref="HttpFallible{T}"/> wrapping the given value.</returns>
        /// <exception cref="InvalidOperationException">Throws when <paramref name="value"/> and <paramref name="problemDetails"/> are both set or null.</exception>
        public static HttpFallible<T> Create<T>(HttpStatusCode httpStatusCode, T? value, ProblemDetails? problemDetails)
        {
            if (value != null && problemDetails == null)
                return new(httpStatusCode, value);

            if (problemDetails != null && value == null)
                return new(httpStatusCode, problemDetails);

            throw FallibleExtensions.InvalidCreationException();
        }
    }
}