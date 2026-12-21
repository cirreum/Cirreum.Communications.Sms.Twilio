namespace Cirreum.Communications.Sms;

using Cirreum.Communications.Sms.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using System.Globalization;

public sealed class TwilioSmsServiceTests {

	private const string To = "+12025550123";
	private const string PassedFrom = "+12025550101";
	private const string ConfiguredFrom = "+12025550102";
	private const string PassedService = "MGpassed";
	private const string ConfiguredService = "MGconfigured";

	private readonly CapturingTwilioClient _client = new();

	private readonly List<TimeSpan> _waits = [];

	private TwilioSmsService CreateService(string from = "", string serviceId = "", int maxRetries = 3) =>
		new(new TwilioSmsInstanceSettings { From = from, ServiceId = serviceId, MaxRetries = maxRetries },
			this._client,
			NullLogger<TwilioSmsService>.Instance) {
			Wait = (delay, _) => {
				this._waits.Add(delay);
				return Task.CompletedTask;
			}
		};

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

		var service = this.CreateService(configuredFrom, configuredService);

		var response = await service.SendBulkAsync("Hello", [To], from, serviceId);

		response.Sent.Should().Be(1);
		var request = this._client.Requests.Should().ContainSingle().Subject;
		request.GetValueOrDefault("From").Should().Be(expectedFrom);
		request.GetValueOrDefault("MessagingServiceSid").Should().Be(expectedService);
	}

	[Theory]
	[InlineData(ConfiguredFrom, "")]
	[InlineData("", ConfiguredService)]
	public async Task SendBulkAsync_RateLimited_RetriesAndSends(string from, string serviceId) {
		var service = this.CreateService(from, serviceId, maxRetries: 2);
		this._client.Failures.Enqueue(CapturingTwilioClient.RateLimited());
		this._client.Failures.Enqueue(CapturingTwilioClient.RateLimited());

		var response = await service.SendBulkAsync("Hello", [To]);

		response.Sent.Should().Be(1);
		response.Failed.Should().Be(0);
		this._client.Requests.Should().HaveCount(3);
		this._waits.Should().HaveCount(2);
	}

	[Fact]
	public async Task SendBulkAsync_RateLimitedEveryTime_FailsAfterMaxRetries() {
		var service = this.CreateService(ConfiguredFrom, maxRetries: 1);
		this._client.Failures.Enqueue(CapturingTwilioClient.RateLimited());
		this._client.Failures.Enqueue(CapturingTwilioClient.RateLimited());

		var response = await service.SendBulkAsync("Hello", [To]);

		response.Failed.Should().Be(1);
		response.Results.Should().ContainSingle().Which.ErrorMessage.Should().Contain("Too Many Requests");
		this._client.Requests.Should().HaveCount(2);
	}

	[Fact]
	public async Task SendFromAsync_RateLimited_ReturnsAFailedResultWithoutRetrying() {
		var service = this.CreateService(maxRetries: 3);
		this._client.Failures.Enqueue(CapturingTwilioClient.RateLimited());

		var result = await service.SendFromAsync(PassedFrom, To, "Hello");

		result.Success.Should().BeFalse();
		this._client.Requests.Should().ContainSingle();
		this._waits.Should().BeEmpty();
	}

	// These prove something only on a machine whose time zone is not UTC; on UTC they pass either way.
	[Fact]
	public async Task SendFromAsync_LocalScheduledTime_IsSentInUtc() {
		var service = this.CreateService();
		var local = DateTime.Now.AddHours(2);

		var result = await service.SendFromAsync(PassedFrom, To, "Hello", new SmsOptions { ScheduledSendTime = local });

		result.Success.Should().BeTrue();
		var sentAt = this._client.Requests.Should().ContainSingle().Subject["SendAt"];
		DateTime.Parse(sentAt, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal)
			.Should().BeCloseTo(local.ToUniversalTime(), TimeSpan.FromSeconds(1));
	}

	[Fact]
	public async Task SendBulkAsync_LocalScheduledTimeTenMinutesAhead_IsAccepted() {
		var service = this.CreateService(ConfiguredFrom);
		var options = new SmsOptions { ScheduledSendTime = DateTime.Now.AddMinutes(10) };

		var response = await service.SendBulkAsync("Hello", [To], options: options);

		response.Sent.Should().Be(1);
	}

	[Fact]
	public async Task SendFromAsync_UtcScheduledTime_IsSentAsItIs() {
		var service = this.CreateService();
		var utc = DateTime.UtcNow.AddHours(2);

		await service.SendFromAsync(PassedFrom, To, "Hello", new SmsOptions { ScheduledSendTime = utc });

		var sentAt = this._client.Requests.Should().ContainSingle().Subject["SendAt"];
		DateTime.Parse(sentAt, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal)
			.Should().BeCloseTo(utc, TimeSpan.FromSeconds(1));
	}

	[Fact]
	public async Task SendBulkAsync_ValidateOnly_NeedsNoSenderAndSendsNothing() {
		var service = this.CreateService();

		var response = await service.SendBulkAsync("Hello", [To], validateOnly: true);

		response.Sent.Should().Be(1);
		this._client.Requests.Should().BeEmpty();
	}

	[Fact]
	public async Task SendBulkAsync_CancelledWhileWaitingToRetry_Throws() {
		using var cancellation = new CancellationTokenSource();
		var service = new TwilioSmsService(
			new TwilioSmsInstanceSettings { From = ConfiguredFrom },
			this._client,
			NullLogger<TwilioSmsService>.Instance) {
			Wait = (_, token) => {
				cancellation.Cancel();
				return Task.Delay(Timeout.Infinite, token);
			}
		};
		this._client.Failures.Enqueue(CapturingTwilioClient.RateLimited());

		var act = () => service.SendBulkAsync("Hello", [To], cancellationToken: cancellation.Token);

		await act.Should().ThrowAsync<OperationCanceledException>();
	}

	[Fact]
	public async Task SendBulkAsync_ReturnsTheResultsInTheOrderOfTheNumbers() {
		var service = this.CreateService(ConfiguredFrom);
		string[] numbers = ["+12025550111", "not a number", "+12025550112", "+12025550113", "+12025550114"];

		var response = await service.SendBulkAsync("Hello", numbers);

		response.Results.Select(r => r.Success).Should().Equal(true, false, true, true, true);
		response.Results[1].PhoneNumber.Should().Be("not a number");
		response.Results[4].PhoneNumber.Should().Be("+12025550114");
	}

	[Fact]
	public async Task SendBulkAsync_NoSenderAnywhere_Throws() {
		var service = this.CreateService();

		var act = () => service.SendBulkAsync("Hello", [To]);

		await act.Should().ThrowAsync<InvalidOperationException>();
		this._client.Requests.Should().BeEmpty();
	}

}
