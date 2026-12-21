namespace Cirreum.Communications.Sms;

using Cirreum.Communications.Sms.Configuration;
using Cirreum.Communications.Sms.Health;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public sealed class TwilioSmsRegistrationTests {

	private static TwilioSmsInstanceSettings Settings(string accountSid) => new() {
		Name = accountSid,
		AccountSid = accountSid,
		AuthToken = "token",
		From = "+12025550102"
	};

	private static string Connection(string accountSid) =>
		$$"""{"accountSid":"{{accountSid}}","authToken":"token","from":"+12025550102"}""";

	[Fact]
	public void Each_instance_sends_with_its_own_account() {
		var builder = Host.CreateEmptyApplicationBuilder(new());
		builder.AddTwilioSmsClient("first", Connection("ACfirst"));
		builder.AddTwilioSmsClient("second", Connection("ACsecond"));
		using var host = builder.Build();

		var first = host.Services.GetRequiredKeyedService<ISmsService>("first");
		var second = host.Services.GetRequiredKeyedService<ISmsService>("second");

		first.Should().BeOfType<TwilioSmsService>().Which.Client.AccountSid.Should().Be("ACfirst");
		second.Should().BeOfType<TwilioSmsService>().Which.Client.AccountSid.Should().Be("ACsecond");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("00:00:00")]
	public void A_health_check_that_sends_a_text_needs_a_cache(string? cache) {
		var settings = Settings("AC");
		settings.Name = "texting";
		settings.HealthChecks = true;
		settings.HealthOptions = new TwilioSmsHealthCheckOptions {
			TestSending = true,
			CachedResultTimeout = cache is null ? null : TimeSpan.Parse(cache)
		};

		var act = () => new TwilioSmsRegistrar().ValidateSettings(settings);

		act.Should().Throw<InvalidOperationException>().WithMessage("*'texting'*CachedResultTimeout*");
	}

	[Fact]
	public void A_health_check_that_sends_a_text_with_a_cache_is_accepted() {
		var settings = Settings("AC");
		settings.HealthChecks = true;
		settings.HealthOptions = new TwilioSmsHealthCheckOptions { TestSending = true, CachedResultTimeout = TimeSpan.FromHours(1) };

		var act = () => new TwilioSmsRegistrar().ValidateSettings(settings);

		act.Should().NotThrow();
	}

}
