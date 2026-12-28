using System.Net.Http.Json;
using Barandaz.Application.SmsService;
using Barandaz.Domian.Framework;
using Microsoft.Extensions.Options;

namespace Barandaz.Application.SmsService
{
    public class ParsGreenSmsService : IParsGreenSmsService
    {
        private readonly HttpClient _httpClient;
        private readonly ParsGreenOptions _options;

        public ParsGreenSmsService(
            HttpClient httpClient,
            IOptions<ParsGreenOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<Result<string?>> SendOtpAsync(
    string mobile,
    string otpCode,
    CancellationToken cancellationToken = default)
        {
            var requestBody = new
            {
                Mobile = mobile,
                SmsCode = otpCode,
                AddName = true
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_options.BaseUrl}/Apiv2/Message/SendOtp");

            request.Headers.TryAddWithoutValidation(
                "Authorization",
                $"basic apikey:{_options.ApiKey}");

            request.Headers.Add("Accept", "application/json");

            request.Content = JsonContent.Create(requestBody);

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            var responseContent = await response.Content.ReadAsStringAsync(
                cancellationToken);

            Console.WriteLine($"HTTP Status: {(int)response.StatusCode}");
            Console.WriteLine($"ParsGreen Response: {responseContent}");

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"ParsGreen Error: {(int)response.StatusCode} - {responseContent}");
            }

            return Result.Success(responseContent);
        }
    }
}