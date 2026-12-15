using BestHTTP.SecureProtocol.Org.BouncyCastle.Security;

namespace BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto.Parameters;

public class DHKeyGenerationParameters : KeyGenerationParameters
{
	private readonly DHParameters parameters;

	public DHParameters Parameters => parameters;

	public DHKeyGenerationParameters(SecureRandom random, DHParameters parameters)
		: base(random, GetStrength(parameters))
	{
		this.parameters = parameters;
	}

	internal static int GetStrength(DHParameters parameters)
	{
		return (parameters.L != 0) ? parameters.L : parameters.P.BitLength;
	}
}
