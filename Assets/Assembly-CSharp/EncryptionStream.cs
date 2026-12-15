using System.IO;
using System.Text;

public class EncryptionStream : FileStream
{
	private readonly byte m_Key;

	private readonly long m_ReservedPos;

	private const byte kKey = 124;

	private static readonly int[] s_Hash = new int[128]
	{
		140, 232, 147, 235, 209, 240, 130, 207, 154, 187,
		239, 184, 199, 168, 142, 219, 150, 128, 173, 194,
		134, 216, 129, 250, 230, 175, 208, 158, 149, 254,
		246, 136, 248, 133, 228, 188, 182, 164, 203, 227,
		224, 159, 211, 167, 163, 255, 156, 157, 238, 222,
		201, 176, 213, 190, 137, 244, 191, 237, 217, 186,
		165, 206, 148, 197, 204, 144, 200, 189, 146, 183,
		247, 151, 155, 171, 180, 233, 166, 172, 169, 178,
		193, 229, 161, 160, 196, 220, 236, 253, 192, 243,
		210, 179, 152, 139, 214, 181, 231, 174, 195, 225,
		177, 245, 162, 226, 242, 170, 249, 153, 212, 132,
		252, 141, 241, 223, 185, 215, 218, 145, 202, 131,
		234, 143, 205, 221, 198, 135, 251, 138
	};

	public EncryptionStream(string path, FileMode mode, FileAccess access, string bundleName)
		: base(path, mode, access)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(bundleName);
		m_Key = 124;
		for (int i = 0; i < bytes.Length; i++)
		{
			m_Key ^= bytes[i];
		}
		int num = 0;
		byte[] array = bytes;
		foreach (byte b in array)
		{
			num += b;
		}
		m_ReservedPos = s_Hash[num % s_Hash.Length];
	}

	private unsafe void Cipher(byte[] buffer, int offset, int count, long streamPos)
	{
		if (streamPos < m_ReservedPos)
		{
			int num = (int)(m_ReservedPos - streamPos);
			offset += num;
			count -= num;
			streamPos = m_ReservedPos;
		}
		int num2 = offset + count;
		long num3 = (streamPos >> 3) + 1;
		int num4 = 8 - (int)(streamPos & 7);
		int i = offset;
		byte b = (byte)(m_Key ^ num3);
		for (; i < offset + num4 && i < num2; i++)
		{
			buffer[i] ^= b;
		}
		fixed (byte* ptr = buffer)
		{
			for (; i <= num2 - 8; i += 8)
			{
				num3++;
				b = (byte)(m_Key ^ num3);
				ulong num5 = 72340172838076673uL;
				num5 *= b;
				ulong* ptr2 = (ulong*)(ptr + i);
				*ptr2 ^= num5;
			}
		}
		if (i != num2)
		{
			num3++;
			b = (byte)(m_Key ^ num3);
			for (; i < num2; i++)
			{
				buffer[i] ^= b;
			}
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		long position = Position;
		int num = base.Read(buffer, offset, count);
		Cipher(buffer, offset, num, position);
		return num;
	}
}
