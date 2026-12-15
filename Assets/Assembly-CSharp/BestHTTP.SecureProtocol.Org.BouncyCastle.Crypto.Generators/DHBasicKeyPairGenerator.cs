using BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto.Parameters;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Math;

namespace BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto.Generators;

public class DHBasicKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
{
	private DHKeyGenerationParameters param;

	public virtual void Init(KeyGenerationParameters parameters)
	{
		param = (DHKeyGenerationParameters)parameters;
	}

	public virtual AsymmetricCipherKeyPair GenerateKeyPair()
	{
		DHKeyGeneratorHelper instance = DHKeyGeneratorHelper.Instance;
		DHParameters parameters = param.Parameters;
		BigInteger x = instance.CalculatePrivate(parameters, param.Random);
		BigInteger y = instance.CalculatePublic(parameters, x);
		return new AsymmetricCipherKeyPair(new DHPublicKeyParameters(y, parameters), new DHPrivateKeyParameters(x, parameters));
	}
}
