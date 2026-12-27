using System;

namespace Feichtlbauer.Fallacy
{
    /// <summary>
    /// Extension methods for the Fallible library.
    /// </summary>
    public static class FallibleExtensions
    {
        /// <summary>
        /// Throws an exception for invalid creation.
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public static InvalidOperationException InvalidCreationException()
        {
            return new InvalidOperationException(
                "Either both: 'value' and 'problemDetails' or none fields are set. Only one of them may be set.");
        }
    }
}