namespace Cirreum.Communications.Sms;

using Cirreum.Communications.Sms.Configuration;
using Cirreum.Communications.Sms.Extensions;
using Cirreum.Communications.Sms.Health;
using Cirreum.Providers;
using Cirreum.ServiceProvider;
using Cirreum.ServiceProvider.Health;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registrar responsible for auto-registering any configured sms services for the
/// 'Twilio' Sms Service Providers in the Communications section of application settings.
/// </summary>
public sealed class TwilioSmsRegistrar() :
	ServiceProviderRegistrar<
		TwilioSmsSettings,
		TwilioSmsInstanceSettings,
		TwilioSmsHealthCheckOptions> {

	/// <inheritdoc/>
	public override ProviderType ProviderType => ProviderType.Communications;

	/// <inheritdoc/>
	public override string ProviderName => "Twilio";

	/// <inheritdoc/>
	public override string[] ActivitySourceNames { get; } = [$"{typeof(TwilioClient).Namespace}.*"];

	/// <inheritdoc/>
	public override void ValidateSettings(TwilioSmsInstanceSettings settings) {
		if (string.IsNullOrWhiteSpace(settings.AccountSid)) {
			throw new InvalidOperationException("Twilio AccountSid is required");
		}
		if (string.IsNullOrWhiteSpace(settings.AuthToken)) {
			throw new InvalidOperationException("Twilio AuthToken is required");
		}
		if (string.IsNullOrWhiteSpace(settings.ServiceId) &&
			string.IsNullOrWhiteSpace(settings.From)) {
			throw new InvalidOperationException("Twilio ServiceId or From is required");
		}
		// A health check that sends a real message must not run on every health request.
		if (settings.HealthChecks
			&& settings.HealthOptions is { TestSending: true } health
			&& (health.CachedResultTimeout is null || health.CachedResultTimeout.Value <= TimeSpan.Zero)) {
			throw new InvalidOperationException(
				$"The Twilio health check of instance '{settings.Name}' sends a real message ('TestSending'), so it needs a " +
				"'CachedResultTimeout'. Without one, every health request sends a text.");
		}
	}

	/// <inheritdoc/>
	protected override void AddServiceProviderInstance(
		IServiceCollection services,
		string serviceKey,
		TwilioSmsInstanceSettings settings) {
		services.AddTwilioSmsService(serviceKey, settings);
	}

	/// <inheritdoc/>
	protected override IServiceProviderHealthCheck<TwilioSmsHealthCheckOptions> CreateHealthCheck(
		IServiceProvider serviceProvider,
		string serviceKey,
		TwilioSmsInstanceSettings settings) {
		return serviceProvider.CreateTwilioSmsHealthCheck(serviceKey, settings);
	}

}