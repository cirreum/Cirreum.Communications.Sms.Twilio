namespace Cirreum.Communications.Sms;

using System.Net;
using Twilio.Clients;
using Twilio.Http;

/// <summary>
/// Stands in for the Twilio API: records the form values of each request and answers that the
/// message was queued.
/// </summary>
internal sealed class CapturingTwilioClient : ITwilioRestClient {

	public List<Dictionary<string, string>> Requests { get; } = [];

	public string AccountSid => "ACtest";

	public string Region => "us1";

	public Twilio.Http.HttpClient HttpClient => throw new NotSupportedException();

	public Response Request(Request request) {
		this.Requests.Add(request.PostParams.ToDictionary(p => p.Key, p => p.Value));
		return new Response(HttpStatusCode.Created, """{"sid":"SMtest","status":"queued"}""");
	}

	public Task<Response> RequestAsync(Request request) => Task.FromResult(this.Request(request));

}
