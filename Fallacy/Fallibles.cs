namespace Feichtlbauer.Fallacy
{
    /// <summary>
    /// Static class for the default factory methods for <see cref="Fallible"/>s.
    /// <br/>
    /// Allows the consumer to create <see cref="Fallible"/>/<see cref="Fallible{T}"/> types.
    /// </summary>
    public static class Fallibles
    {
        /// <summary>
        /// Creates a successful <see cref="Fallible"/>.
        /// </summary>
        /// <returns>A successful <see cref="Fallible"/>.</returns>
        public static Fallible Success() => new();

        /// <summary>
        /// Creates a successful <see cref="Fallible{T}"/> with the given value.
        /// </summary>
        /// <param name="value">Value of the successful <see cref="Fallible{T}"/>.</param>
        /// <typeparam name="T">Type of the value.</typeparam>
        /// <returns>A successful <see cref="Fallible{T}"/> with the given value.</returns>
        public static Fallible<T> Success<T>(T value) => new(value);

        /// <summary>
        /// Creates a problem <see cref="Fallible"/>.
        /// </summary>
        /// <param name="problemDetails">Problem details for the created <see cref="Fallible"/>.</param>
        /// <returns>A failed <see cref="Fallible"/> with the given <see cref="ProblemDetails"/>.</returns>
        public static Fallible Problem(ProblemDetails problemDetails) => new(problemDetails); 
        
        /// <summary>
        /// Creates a problem <see cref="Fallible{T}"/>.
        /// </summary>
        /// <param name="problemDetails">Problem details for the created <see cref="Fallible{T}"/>.</param>
        /// <typeparam name="T">Type of the typed <see cref="Fallible{T}"/>.</typeparam>
        /// <returns>A failed <see cref="Fallible{T}"/> with the given <see cref="ProblemDetails"/>.</returns>
        public static Fallible<T> Problem<T>(ProblemDetails problemDetails) => new(problemDetails);
    }
}