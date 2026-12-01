using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.DataTransferObjects.JsonObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class PlanetService : IPlanetService
    {
        private readonly HttpClientService _httpClientService;

        public PlanetService(HttpClientService httpClientService)
        {
            _httpClientService = httpClientService;
        }

        public IEnumerable<Planet> GetAllPlanets()
        {
            var allPlanetsWithTheirMoons = new Collection<Planet>();

            var response = _httpClientService.Client
                .GetAsync(UriPath.GetAllPlanetsWithMoonsQueryParameters)
                .Result;

            //If the status code isn't 200-299, then the function returns an empty collection.
            if (!response.IsSuccessStatusCode)
            {
                Logger.Instance.Warn($"{LoggerMessage.GetRequestFailed}{response.StatusCode}");
                return allPlanetsWithTheirMoons;
            }

            var content = response.Content.ReadAsStringAsync().Result;

            //The JSON converter uses DTO's, that can be found in the DataTransferObjects folder, to deserialize the response content.
            var results = JsonConvert.DeserializeObject<JsonResult<PlanetDto>>(content);

            //The JSON converter can return a null object. 
            if (results == null) return allPlanetsWithTheirMoons;

            //If the planet doesn't have any moons, then it isn't added to the collection.
            foreach (var planet in results.Bodies)
            {
                if(planet.Moons != null)
                {
                    var newMoonsCollection = new ConcurrentBag<MoonDto>();

                    // Each moon requires an independent API request. Fetching moon details
                    // sequentially can significantly increase execution time for planets
                    // with many moons. Parallel execution reduces the overall waiting time,
                    // while limiting concurrency to 10 to avoid overwhelming the external API.

                    Parallel.ForEach(
                        planet.Moons,
                        new ParallelOptions
                        {
                            MaxDegreeOfParallelism = 10
                        },
                        moon =>
                        {
                            using var moonResponse = _httpClientService.Client
                                .GetAsync(UriPath.GetMoonByIdQueryParameters + moon.URLId)
                                .Result;

                            if (!moonResponse.IsSuccessStatusCode)
                            {
                                var message = $"Failed to fetch moon: {moon.Id}. " +
                                              $"HTTP status: {moonResponse.StatusCode}";

                                Logger.Instance.Warn(message);
                                Console.WriteLine(message);

                                return;
                            }

                            var moonContent = moonResponse.Content
                                .ReadAsStringAsync().Result;

                            var moonDto =
                                JsonConvert.DeserializeObject<MoonDto>(moonContent);

                            if (moonDto != null)
                                newMoonsCollection.Add(moonDto);
                        });

                    planet.Moons = new Collection<MoonDto>(
                        newMoonsCollection.ToList());

                }
                allPlanetsWithTheirMoons.Add(new Planet(planet));
            }

            return allPlanetsWithTheirMoons;
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

            for (int i = 0; i < normalizedString.Length; i++)
            {
                char c = normalizedString[i];
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder
                .ToString()
                .Normalize(NormalizationForm.FormC);
        }
    }
}
