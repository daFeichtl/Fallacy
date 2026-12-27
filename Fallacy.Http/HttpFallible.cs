using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace Feichtlbauer.Fallacy.Http
{
    /// <summary>
    /// Fallible with http status code included.
    /// </summary>
    public class HttpFallible : Fallible
    {
        private readonly HttpStatusCode _httpStatusCode;

        protected internal HttpFallible(HttpStatusCode httpStatusCode, ProblemDetails? problemDetails) : base(
            problemDetails)
        {
            _httpStatusCode = httpStatusCode;
        }

        /// <summary>
        /// Tries to fetch the set <see cref="ProblemDetails"/>.
        /// </summary>
        /// <param name="httpStatusCode">Outputs the resulted <see cref="HttpStatusCode"/>.</param>
        /// <param name="problemDetails">If false, outputs the resulted <see cref="ProblemDetails"/>.</param>
        /// <returns>True, if the <see cref="HttpFallible"/> is successful, otherwise false.</returns>
        public bool TryGetResult(out HttpStatusCode httpStatusCode,
#if !NETSTANDARD2_0
            [NotNullWhen(false)]
#endif
            out ProblemDetails? problemDetails
        )
        {
            httpStatusCode = _httpStatusCode;
            return base.TryGetResult(out problemDetails);
        }
    }

    /// <summary>
    /// Typed fallible with http status code included.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class HttpFallible<T> : Fallible<T>
    {
        private readonly HttpStatusCode _httpStatusCode;
        protected internal HttpFallible(HttpStatusCode httpStatusCode, T value) : base(value)
        {
            if (httpStatusCode == null)
                throw new ArgumentNullException(nameof(httpStatusCode));
            _httpStatusCode = httpStatusCode;
        }

        protected internal HttpFallible(HttpStatusCode httpStatusCode, ProblemDetails problemDetails) : base(problemDetails)
        {
            if (httpStatusCode == null)
                throw new ArgumentNullException(nameof(httpStatusCode));
            _httpStatusCode = httpStatusCode;
        }

        /// <summary>
        /// Tries to fetch the set <typeparamref name="T"/> or <see cref="ProblemDetails"/>.
        /// </summary>
        /// <param name="httpStatusCode">Outputs the resulted <see cref="HttpStatusCode"/>.</param>
        /// <param name="value">If true, it outputs the result with the given type.</param>
        /// <param name="problemDetails">If false, outputs the resulted <see cref="ProblemDetails"/>.</param>
        /// <returns>True, if the <see cref="HttpFallible{T}"/> is successful, otherwise false.</returns>
        public bool TryGetResult(out HttpStatusCode httpStatusCode,
#if !NETSTANDARD2_0
            [NotNullWhen(true)]
#endif
            out T? value,
#if !NETSTANDARD2_0
            [NotNullWhen(false)]
#endif
            out ProblemDetails? problemDetails
        )
        {
            httpStatusCode = _httpStatusCode;
            return base.TryGetResult(out value, out problemDetails);
        }
    }
}