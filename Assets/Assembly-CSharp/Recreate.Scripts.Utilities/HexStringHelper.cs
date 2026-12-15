using System;

namespace Recreate.Scripts.Utilities;

public class HexStringHelper
{
	public static string ByteArrayToHexStr(byte[] ba)
	{
		char[] array = new char[ba.Length * 2];
		for (int i = 0; i < ba.Length; i++)
		{
			byte b = (byte)(ba[i] >> 4);
			array[i * 2] = (char)((b >= 10) ? (b - 10 + 97) : (b + 48));
			b = (byte)(ba[i] & 0xFu);
			array[i * 2 + 1] = (char)((b >= 10) ? (b - 10 + 97) : (b + 48));
		}
		return new string(array);
	}

	public static byte[] HexStrToByteArray(string s)
	{
		int length = s.Length;
		byte[] array = new byte[length / 2];
		for (int i = 0; i < length; i += 2)
		{
			array[i / 2] = Convert.ToByte(s.Substring(i, 2), 16);
		}
		return array;
	}
}
