using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;

namespace Statlocker
{
    public static class Utility
    {
        /// <summary>
        /// Will return the values of the first found header from <paramref name="possible"/>.
        /// </summary>
        /// <param name="headers"></param>
        /// <param name="possible"></param>
        /// <returns>
        /// The result found of the first header provided, or null if none of the headers were found.
        /// </returns>
        public static IEnumerable<string> GetValueOfOneOf(this HttpResponseHeaders headers, params string[] possible)
        {
            IEnumerable<string> result;
            foreach (string possibleValue in possible)
            {
                if (!headers.TryGetValues(possibleValue, out result))
                {
                    continue;
                }
                if (result == null || !result.Any())
                {
                    continue;
                }
                return result;
            }
            return null;
        }

        /// <summary>
        /// Will return the values of the first found header from <paramref name="possible"/>.
        /// </summary>
        /// <param name="headers"></param>
        /// <param name="possible"></param>
        /// <returns>
        /// The first result of result found of the first header provided, or null if none of the headers were found.
        /// </returns>
        public static string GetValueOfOneOfAsSingle(this HttpResponseHeaders headers, params string[] possible)
        {
            IEnumerable<string> result;
            foreach (string possibleValue in possible)
            {
                if (!headers.TryGetValues(possibleValue, out result))
                {
                    continue;
                }
                if (result == null || !result.Any())
                {
                    continue;
                }
                return result.First();
            }
            return null;
        }
    }
}
