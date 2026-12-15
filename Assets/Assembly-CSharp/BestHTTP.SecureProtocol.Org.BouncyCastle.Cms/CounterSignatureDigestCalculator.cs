using BestHTTP.SecureProtocol.Org.BouncyCastle.Crypto;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Security;

namespace BestHTTP.SecureProtocol.Org.BouncyCastle.Cms;

internal class CounterSignatureDigestCalculator : IDigestCalculator
{
	private readonly string alg;

	private readonly byte[] data;

	internal CounterSignatureDigestCalculator(string alg, byte[] data)
	{
		this.alg = alg;
		this.data = data;
	}

	public byte[] GetDigest()
	{
		IDigest digestInstance = CmsSignedHelper.Instance.GetDigestInstance(alg);
		return DigestUtilities.DoFinal(digestInstance, data);
	}
}
