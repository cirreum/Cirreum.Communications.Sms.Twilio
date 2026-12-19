namespace Cirreum.Communications.Sms;

using Cirreum.Communications.Sms.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Twilio;

public sealed class TwilioSmsServiceTests {

	private const string To = "+12025550123";
	private const string PassedFrom = "+12025550101";
	private const string ConfiguredFrom = "+12025550102";
	private const string PassedService = "MGpassed";
	private const string ConfiguredService = "MGconfigured";

	// The service sends through the process-wide Twilio client. Tests in one class run one at a time.
	private readonly CapturingTwilioClient _client = new();

	public TwilioSmsServiceTests() {
		TwilioClient.SetRestClient(this._client);
	}

	private static TwilioSmsService CreateService(string from = "", string serviceId = "") =>
		new(new TwilioSmsInstanceSettings { From = from, ServiceId = serviceId }, NullLogger<TwilioSmsService>.Instance);

	[Theory]
	// The caller names the sender
	[InlineData(PassedFrom, null, ConfiguredFrom, ConfiguredService, PassedFrom, null)]
	[InlineData(PassedFrom, null, "", ConfiguredService, PassedFrom, null)]
	[InlineData(PassedFrom, "", "", ConfiguredService, PassedFrom, null)]
	[InlineData(null, PassedService, ConfiguredFrom, ConfiguredService, null, PassedService)]
	[InlineData(PassedFrom, PassedService, ConfiguredFrom, ConfiguredService, null, PassedService)]
	// The configured sender is used
	[InlineData(null, null, ConfiguredFrom, ConfiguredService, null, ConfiguredService)]
	[InlineData(null, null, ConfiguredFrom, "", ConfiguredFrom, null)]
	[InlineData("", "", ConfiguredFrom, "", ConfiguredFrom, null)]
	public async Task SendBulkAsync_UsesTheCallersSenderBeforeTheConfiguredOne(
		string? from,
		string? serviceId,
		string configuredFrom,
		string configuredService,
		string? expectedFrom,
		string? expectedService) {

		var service = CreateService(configuredFrom, configuredService);

		var response = await service.SendBulkAsync("Hello", [To], from, serviceId);

		response.Sent.Should().Be(1);
		var request = this._client.Requests.Should().ContainSingle().Subject;
		request.GetValueOrDefault("From").Should().Be(expectedFrom);
		request.GetValueOrDefault("MessagingServiceSid").Should().Be(expectedService);
	}

	[Fact]
	public async Task SendBulkAsync_NoSenderAnywhere_Throws() {
		var service = CreateService();

		var act = () => service.SendBulkAsync("Hello", [To]);

		await act.Should().ThrowAsync<InvalidOperationException>();
		this._client.Requests.Should().BeEmpty();
	}

}
