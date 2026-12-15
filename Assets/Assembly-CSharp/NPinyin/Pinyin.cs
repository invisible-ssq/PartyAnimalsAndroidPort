using System.Text;

namespace NPinyin;

public static class Pinyin
{
	public static string GetInitials(string text)
	{
		text = text.Trim();
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			string pinyin = GetPinyin(text[i]);
			if (pinyin != "")
			{
				stringBuilder.Append(pinyin[0]);
			}
		}
		return stringBuilder.ToString().ToUpper();
	}

	public static string GetInitials(string text, Encoding encoding)
	{
		string text2 = ConvertEncoding(text, encoding, Encoding.UTF8);
		return ConvertEncoding(GetInitials(text2), Encoding.UTF8, encoding);
	}

	public static string GetPinyin(string text)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			string pinyin = GetPinyin(text[i]);
			if (pinyin != "")
			{
				stringBuilder.Append(pinyin);
			}
		}
		return stringBuilder.ToString().Trim();
	}

	public static string GetPinyin(string text, Encoding encoding)
	{
		string text2 = ConvertEncoding(text.Trim(), encoding, Encoding.UTF8);
		return ConvertEncoding(GetPinyin(text2), Encoding.UTF8, encoding);
	}

	public static string GetChineseText(string pinyin)
	{
		string text = pinyin.Trim().ToLower();
		string[] codes = PyCode.codes;
		foreach (string text2 in codes)
		{
			if (text2.StartsWith(text + " ") || text2.StartsWith(text + ":"))
			{
				return text2.Substring(7);
			}
		}
		return "";
	}

	public static string GetChineseText(string pinyin, Encoding encoding)
	{
		string pinyin2 = ConvertEncoding(pinyin, encoding, Encoding.UTF8);
		return ConvertEncoding(GetChineseText(pinyin2), Encoding.UTF8, encoding);
	}

	public static string GetPinyin(char ch)
	{
		short hashIndex = GetHashIndex(ch);
		for (int i = 0; i < PyHash.hashes[hashIndex].Length; i++)
		{
			short num = PyHash.hashes[hashIndex][i];
			int num2 = PyCode.codes[num].IndexOf(ch, 7);
			if (num2 != -1)
			{
				return PyCode.codes[num].Substring(0, 6).Trim();
			}
		}
		return ch.ToString();
	}

	public static string GetPinyin(char ch, Encoding encoding)
	{
		ch = ConvertEncoding(ch.ToString(), encoding, Encoding.UTF8)[0];
		return ConvertEncoding(GetPinyin(ch), Encoding.UTF8, encoding);
	}

	public static string ConvertEncoding(string text, Encoding srcEncoding, Encoding dstEncoding)
	{
		byte[] bytes = srcEncoding.GetBytes(text);
		byte[] bytes2 = Encoding.Convert(srcEncoding, dstEncoding, bytes);
		return dstEncoding.GetString(bytes2);
	}

	private static short GetHashIndex(char ch)
	{
		return (short)((long)ch % (long)PyCode.codes.Length);
	}
}
