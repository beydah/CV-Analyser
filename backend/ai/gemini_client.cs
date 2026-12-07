#region HEADER
// File: gemini_client.cs
// Project: CV_Analyser
// Description: Secure REST client for Gemini 3.8 Flash generateContent API with TLS 1.2, header-based auth, and legacy model rejection
#endregion

#region LIBRARIES
using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endregion

namespace CV_Analyser.Backend.AI
{
    #region CLASSES
    /// <summary>
    /// Calls the Google Gemini v1beta generateContent endpoint over TLS 1.2 using x-goog-api-key header authentication,
    /// enforcing Gemini 3.8 Flash as the default model and rejecting legacy 1.5/2.0/2.5 model identifiers.
    /// </summary>
    public sealed class C_Gemini_Client : IDisposable
    {
        #region CONSTANTS
        public const string DefaultModel = "gemini-3.8-flash";
        private const string BaseEndpointFormat = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";
        #endregion

        #region FIELDS
        private readonly string _apiKey;
        private readonly string _model;
        private readonly HttpClient _httpClient;
        private readonly bool _ownsHttpClient;
        private bool _disposed;
        #endregion

        #region CONSTRUCTORS
        static C_Gemini_Client()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }

        /// <summary>
        /// Creates a Gemini client configured from GEMINI_API_KEY and GEMINI_MODEL environment variables.
        /// </summary>
        public C_Gemini_Client()
            : this(null, null, null)
        {
        }

        /// <summary>
        /// Creates a Gemini client with an injected HttpMessageHandler for unit testing.
        /// </summary>
        public C_Gemini_Client(HttpMessageHandler handler)
            : this(handler, null, null)
        {
        }

        /// <summary>
        /// Creates a Gemini client with an injected HttpMessageHandler and optional API key and model overrides.
        /// </summary>
        public C_Gemini_Client(HttpMessageHandler handler, string apiKey, string model = null)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            _apiKey = apiKey != null ? apiKey.Trim() : (Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty).Trim();
            string requestedModel = !string.IsNullOrWhiteSpace(model)
                ? model
                : Environment.GetEnvironmentVariable("GEMINI_MODEL");
            _model = ResolveModel(requestedModel);

            _httpClient = handler != null
                ? new HttpClient(handler, false)
                : new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(45);
            _ownsHttpClient = true;
        }

        /// <summary>
        /// Creates a Gemini client with explicit API key and model settings.
        /// </summary>
        public C_Gemini_Client(string apiKey, string model)
            : this(null, apiKey, model)
        {
        }
        #endregion

        #region PROPERTIES
        public string Model { get { return _model; } }
        public bool HasApiKey { get { return !string.IsNullOrWhiteSpace(_apiKey); } }
        #endregion

        #region PUBLIC METHODS
        /// <summary>
        /// Resolves the active Gemini model, rejecting legacy gemini-1.5-*, gemini-2.0-*, and gemini-2.5-* models
        /// in favor of gemini-3.8-flash.
        /// </summary>
        public static string ResolveModel(string requestedModel)
        {
            if (string.IsNullOrWhiteSpace(requestedModel))
            {
                return DefaultModel;
            }

            string trimmed = requestedModel.Trim();
            if (IsLegacyModel(trimmed) || !IsSafeModelToken(trimmed))
            {
                return DefaultModel;
            }

            return trimmed;
        }

        /// <summary>
        /// Sends a structured JSON generation request to Gemini using x-goog-api-key header authentication.
        /// </summary>
        public Task<string> GenerateJsonAsync(
            string systemInstruction,
            string userPrompt,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            return GenerateJsonAsync(systemInstruction, userPrompt, null, cancellationToken);
        }

        /// <summary>
        /// Sends a structured JSON generation request with an optional responseSchema to Gemini using x-goog-api-key header authentication.
        /// </summary>
        public async Task<string> GenerateJsonAsync(
            string systemInstruction,
            string userPrompt,
            JObject responseSchema,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (_disposed)
            {
                throw new ObjectDisposedException("C_Gemini_Client");
            }

            if (!HasApiKey)
            {
                throw new InvalidOperationException("GEMINI_API_KEY is not configured.");
            }

            if (string.IsNullOrWhiteSpace(userPrompt))
            {
                throw new ArgumentException("User prompt cannot be empty.", "userPrompt");
            }

            string endpoint = string.Format(CultureInfo.InvariantCulture, BaseEndpointFormat, _model);
            JObject payload = BuildRequestPayload(systemInstruction, userPrompt, responseSchema);

            using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
            {
                request.Headers.Add("x-goog-api-key", _apiKey);
                request.Content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false))
                {
                    string responseBody = response.Content != null
                        ? await response.Content.ReadAsStringAsync().ConfigureAwait(false)
                        : string.Empty;

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new HttpRequestException(
                            string.Format(
                                CultureInfo.InvariantCulture,
                                "Gemini API request failed with HTTP {0} ({1}).",
                                (int)response.StatusCode,
                                ExtractErrorSummary(responseBody)));
                    }

                    return ExtractCandidateText(responseBody);
                }
            }
        }

        /// <summary>
        /// Synchronous convenience wrapper safe for UI callers.
        /// </summary>
        public string GenerateJson(string systemInstruction, string userPrompt, JObject responseSchema = null)
        {
            return Task.Run(() => GenerateJsonAsync(systemInstruction, userPrompt, responseSchema, CancellationToken.None))
                .GetAwaiter()
                .GetResult();
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                if (_ownsHttpClient)
                {
                    _httpClient.Dispose();
                }
            }
        }
        #endregion

        #region HELPERS
        private static bool IsLegacyModel(string model)
        {
            return model.StartsWith("gemini-1.0", StringComparison.OrdinalIgnoreCase)
                || model.StartsWith("gemini-1.5", StringComparison.OrdinalIgnoreCase)
                || model.StartsWith("gemini-2.0", StringComparison.OrdinalIgnoreCase)
                || model.StartsWith("gemini-2.5", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsSafeModelToken(string model)
        {
            for (int i = 0; i < model.Length; i++)
            {
                char ch = model[i];
                bool allowed = (ch >= 'a' && ch <= 'z')
                    || (ch >= 'A' && ch <= 'Z')
                    || (ch >= '0' && ch <= '9')
                    || ch == '-'
                    || ch == '.'
                    || ch == '_';
                if (!allowed)
                {
                    return false;
                }
            }
            return true;
        }

        private static JObject BuildRequestPayload(string systemInstruction, string userPrompt, JObject responseSchema)
        {
            var generationConfig = new JObject(
                new JProperty("responseMimeType", "application/json"),
                new JProperty("temperature", 0.2));

            if (responseSchema != null)
            {
                generationConfig["responseSchema"] = responseSchema;
            }

            var userContent = new JObject(
                new JProperty("role", "user"),
                new JProperty("parts", new JArray(new JObject(new JProperty("text", userPrompt)))));

            var payload = new JObject(
                new JProperty("contents", new JArray(userContent)),
                new JProperty("generationConfig", generationConfig));

            if (!string.IsNullOrWhiteSpace(systemInstruction))
            {
                payload["systemInstruction"] = new JObject(
                    new JProperty("parts", new JArray(new JObject(new JProperty("text", systemInstruction)))));
            }

            return payload;
        }

        private static string ExtractCandidateText(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                throw new InvalidOperationException("Gemini API returned an empty response body.");
            }

            JObject root = JObject.Parse(responseBody);
            JToken parts = root.SelectToken("candidates[0].content.parts");
            if (parts == null || !parts.HasValues)
            {
                throw new InvalidOperationException("Gemini API response did not contain candidate content parts.");
            }

            var sb = new StringBuilder();
            foreach (JToken part in parts)
            {
                JToken textToken = part["text"];
                string text = textToken != null ? textToken.ToString() : null;
                if (!string.IsNullOrEmpty(text))
                {
                    sb.Append(text);
                }
            }

            string raw = StripMarkdownCodeFences(sb.ToString().Trim());
            if (string.IsNullOrWhiteSpace(raw))
            {
                throw new InvalidOperationException("Gemini API candidate text was empty.");
            }

            return raw;
        }

        private static string StripMarkdownCodeFences(string text)
        {
            if (!text.StartsWith("```", StringComparison.Ordinal))
            {
                return text;
            }

            int firstNewline = text.IndexOf('\n');
            if (firstNewline < 0)
            {
                return text.Trim('`').Trim();
            }

            string withoutHeader = text.Substring(firstNewline + 1);
            int closingIndex = withoutHeader.LastIndexOf("```", StringComparison.Ordinal);
            if (closingIndex >= 0)
            {
                withoutHeader = withoutHeader.Substring(0, closingIndex);
            }

            return withoutHeader.Trim();
        }

        private static string ExtractErrorSummary(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return "Empty error body";
            }

            try
            {
                JObject errorObj = JObject.Parse(responseBody);
                JToken msgToken = errorObj.SelectToken("error.message");
                string message = msgToken != null ? msgToken.ToString() : null;
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return message.Length <= 200 ? message : message.Substring(0, 200);
                }
            }
            catch
            {
                // Ignore parse error on non-JSON error responses
            }

            string trimmed = responseBody.Trim();
            return trimmed.Length <= 200 ? trimmed : trimmed.Substring(0, 200);
        }
        #endregion
    }
    #endregion
}
