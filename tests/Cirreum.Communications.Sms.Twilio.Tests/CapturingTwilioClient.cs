namespace Cirreum.Communications.Sms;

using System.Net;
using Twilio.Clients;
using Twilio.Exceptions;
using Twilio.Http;

/// <summary>
/// Stands in for the Twilio API: records the form values of each request and answers that the
/// message was queued. Exceptions queued in <see cref="Failures"/> are thrown first, as the real client throws
/// for an error status.
/// </summary>
internal sealed class CapturingTwilioClient : ITwilioRestClient {

	public List<Dictionary<string, string>> Requests { get; } = [];

	public Queue<Exception> Failures { get; } = [];

	/// <summary>What the real client throws for a 429.</summary>
	public static ApiException RateLimited() => new(20429, 429, "Too Many Requests", "");

	public string AccountSid => "ACtest";

	public string Region => "us1";

	public Twilio.Http.HttpClient HttpClient => throw new NotSupportedException();

	public Response Request(Request request) {
		lock (this.Requests) {
			this.Requests.Add(request.PostParams.ToDictionary(p => p.Key, p => p.Value));
			if (this.Failures.TryDequeue(out var failure)) {
				throw failure;
			}
			return new Response(HttpStatusCode.Created, """{"sid":"SMtest","status":"queued"}""");
		}
	}

	public Task<Response> RequestAsync(Request request) => Task.FromResult(this.Request(request));

}
