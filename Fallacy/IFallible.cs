using System;
#if !NETSTANDARD2_0
using System.Diagnostics.CodeAnalysis;
#endif

namespace Feichtlbauer.Fallacy
{
    /// <summary>
    /// Interface for holding <see cref="ProblemDetails"/> if not successful.
    /// </summary>
    [Obsolete]
    public interface IFallible
    {
        /// <summary>
        /// Tries to fetch the result or the <see cref="ProblemDetails"/>. 
        /// </summary>
        /// <param name="problemDetails">If false, it outputs the <see cref="ProblemDetails"/>.</param>
        /// <returns>True if the result is successful, otherwise false.</returns>
        bool TryGetResult(
#if !NETSTANDARD2_0
            [NotNullWhen(true)]
#endif
            out ProblemDetails? problemDetails);
    }

    /// <summary>
    /// Interface for holding either a successful result of a given type or a <see cref="ProblemDetails"/>.
    /// </summary>
    /// <typeparam name="TResult">Type of the successful result.</typeparam>
    [Obsolete]
    public interface IFallible<TResult> : IFallible
    {
        /// <summary>
        /// Tries to fetch the set <typeparamref name="TResult"/> or <see cref="ProblemDetails"/>.
        /// </summary>
        /// <param name="result">If true, it outputs the result with the given type.</param>
        /// <param name="problemDetails"></param>
        /// <returns></returns>
        bool TryGetResult(
#if !NETSTANDARD2_0
            [NotNullWhen(true)]
#endif
            out TResult? result,
#if !NETSTANDARD2_0
            [NotNullWhen(false)]
#endif
            out ProblemDetails? problemDetails);
    }
}