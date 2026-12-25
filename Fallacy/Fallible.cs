using System;
#if !NETSTANDARD2_0
using System.Diagnostics.CodeAnalysis;
#endif

namespace Feichtlbauer.Fallacy
{
    /// <summary>
    /// Default implementation for the result pattern <see cref="IFallible"/>
    /// </summary>
    public class Fallible
    {
        /// <summary>
        /// Field to store the problem details.
        /// </summary>
        private readonly ProblemDetails? _error;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="error"></param>
        internal Fallible(ProblemDetails? error = null)
        {
            _error = error;
        }

        /// <summary>
        /// Tries to fetch the result or the <see cref="ProblemDetails"/>. 
        /// </summary>
        /// <param name="problemDetails">If false, it outputs the <see cref="ProblemDetails"/>.</param>
        /// <returns>True if the result is successful, otherwise false.</returns>
        public bool TryGetResult(
#if !NETSTANDARD2_0
            [NotNullWhen(false)]
#endif
            out ProblemDetails? problemDetails)
        {
            problemDetails = _error;
            return _error == null;
        }
    }

    /// <summary>
    /// Default implementation for the <see cref="IFallible{TResult}"/> interface.
    /// </summary>
    /// <typeparam name="T">Type for the successful result.</typeparam>
    public sealed class Fallible<T> : Fallible
    {
        private readonly T? _value;

        internal Fallible(T? value)
        {
            _value = value;
        }

        internal Fallible(ProblemDetails? error) : base(error)
        {
        }
        
        /// <summary>
        /// Tries to fetch the set <typeparamref name="T"/> or <see cref="ProblemDetails"/>.
        /// </summary>
        /// <param name="result">If true, it outputs the result with the given type.</param>
        /// <param name="problemDetails"></param>
        /// <returns></returns>
        public bool TryGetResult(
#if !NETSTANDARD2_0
            [NotNullWhen(true)]
#endif
            out T? result,
#if !NETSTANDARD2_0
            [NotNullWhen(false)]
#endif
            out ProblemDetails? problemDetails)
        {
            var baseSuccessful = base.TryGetResult(out var error);
            if (_value != null && baseSuccessful)
            {
                problemDetails = error;
                result = _value;
                return baseSuccessful;
            }

            if (!baseSuccessful && _value == null)
            {
                problemDetails = error;
                result = _value;
                return baseSuccessful;
            }

            throw new InvalidOperationException(
                "Either both value and error or none fields are set. Only one of them may be set.");
        }

        /// <summary>
        /// Implicit conversion from a value to a value wrapped in a result.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static implicit operator Fallible<T>(T value) => new(value);
    }
}