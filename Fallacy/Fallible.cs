using System;
#if !NETSTANDARD2_0
using System.Diagnostics.CodeAnalysis;
#endif

namespace Feichtlbauer.Fallacy
{
    /// <summary>
    /// Default implementation of a result pattern.
    /// </summary>
    public class Fallible
    {
        /// <summary>
        /// Field to store the problem details.
        /// </summary>
        private readonly ProblemDetails? _problemDetails;

        protected internal Fallible(ProblemDetails? problemDetails = null)
        {
            _problemDetails = problemDetails;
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
            problemDetails = _problemDetails;
            return _problemDetails == null;
        }

        /// <summary>
        /// Implicit conversion from problem details to a <see cref="Fallible"/> wrapping a <see cref="ProblemDetails"/>.
        /// </summary>
        /// <param name="problemDetails">Problem details for the <see cref="Fallible"/>.</param>
        /// <returns>A problem <see cref="Fallible"/>.</returns>
        public static implicit operator Fallible(ProblemDetails problemDetails) => new(problemDetails);
    }

    /// <summary>
    /// Default implementation of a typed result pattern.
    /// </summary>
    /// <typeparam name="T">Type for the successful result.</typeparam>
    public class Fallible<T> : Fallible
    {
        private readonly T? _value;

        protected internal Fallible(T value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));
            _value = value;
        }

        protected internal Fallible(ProblemDetails problemDetails) : base(problemDetails)
        {
            if (problemDetails == null)
                throw new ArgumentNullException(nameof(problemDetails));
        }

        /// <summary>
        /// Tries to fetch the set <typeparamref name="T"/> or <see cref="ProblemDetails"/>.
        /// </summary>
        /// <param name="value">If true, it outputs the result with the given type.</param>
        /// <param name="problemDetails">If false, outputs the resulted <see cref="ProblemDetails"/>.</param>
        /// <returns>True, if the <see cref="Fallible{T}"/> is successful, otherwise false.</returns>
        public bool TryGetResult(
#if !NETSTANDARD2_0
            [NotNullWhen(true)]
#endif
            out T? value,
#if !NETSTANDARD2_0
            [NotNullWhen(false)]
#endif
            out ProblemDetails? problemDetails)
        {
            var baseSuccessful = base.TryGetResult(out var problem);
            if (_value != null && baseSuccessful)
            {
                problemDetails = problem;
                value = _value;
                return baseSuccessful;
            }

            if (!baseSuccessful && _value == null)
            {
                problemDetails = problem;
                value = _value;
                return baseSuccessful;
            }

            throw FallibleExtensions.InvalidCreationException();
        }

        /// <summary>
        /// Implicit conversion from a value to a value wrapped in a result.
        /// </summary>
        /// <param name="value">Value for the successful <see cref="Fallible{T}"/>.</param>
        /// <returns>A successful <see cref="Fallible{T}"/> wrapping the given value.</returns>
        public static implicit operator Fallible<T>(T value) => new(value);

        /// <summary>
        /// Implicit conversion from problem details to a <see cref="Fallible{T}"/> wrapping a <see cref="ProblemDetails"/>.
        /// </summary>
        /// <param name="problemDetails">Problem details for the <see cref="Fallible{T}"/>.</param>
        /// <returns>A problem <see cref="Fallible{T}"/>.</returns>
        public static implicit operator Fallible<T>(ProblemDetails problemDetails) => new(problemDetails);
    }
}