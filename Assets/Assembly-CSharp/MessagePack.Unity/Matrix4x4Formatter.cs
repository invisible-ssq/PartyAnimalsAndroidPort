using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity;

public sealed class Matrix4x4Formatter : IMessagePackFormatter<Matrix4x4>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, Matrix4x4 value, IFormatterResolver formatterResolver)
	{
		int num = offset;
		offset += MessagePackBinary.WriteArrayHeader(ref bytes, offset, 16);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m00);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m10);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m20);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m30);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m01);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m11);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m21);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m31);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m02);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m12);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m22);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m32);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m03);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m13);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m23);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.m33);
		return offset - num;
	}

	public Matrix4x4 Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			throw new InvalidOperationException("typecode is null, struct not supported");
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		float m = 0f;
		float m2 = 0f;
		float m3 = 0f;
		float m4 = 0f;
		float m5 = 0f;
		float m6 = 0f;
		float m7 = 0f;
		float m8 = 0f;
		float m9 = 0f;
		float m10 = 0f;
		float m11 = 0f;
		float m12 = 0f;
		float m13 = 0f;
		float m14 = 0f;
		float m15 = 0f;
		float m16 = 0f;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				m = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 1:
				m2 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 2:
				m3 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 3:
				m4 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 4:
				m5 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 5:
				m6 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 6:
				m7 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 7:
				m8 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 8:
				m9 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 9:
				m10 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 10:
				m11 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 11:
				m12 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 12:
				m13 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 13:
				m14 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 14:
				m15 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 15:
				m16 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		Matrix4x4 result = default(Matrix4x4);
		result.m00 = m;
		result.m10 = m2;
		result.m20 = m3;
		result.m30 = m4;
		result.m01 = m5;
		result.m11 = m6;
		result.m21 = m7;
		result.m31 = m8;
		result.m02 = m9;
		result.m12 = m10;
		result.m22 = m11;
		result.m32 = m12;
		result.m03 = m13;
		result.m13 = m14;
		result.m23 = m15;
		result.m33 = m16;
		return result;
	}
}
