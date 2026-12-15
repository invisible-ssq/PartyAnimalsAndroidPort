using System;

namespace Recreate.Scripts.Network.Utilities;

public class ICMP
{
	public byte Type;

	public byte Code;

	public ushort Checksum;

	public int MessageSize;

	public byte[] Message = new byte[1024];

	public ICMP()
	{
	}

	public ICMP(byte[] data, int size)
	{
		Type = data[20];
		Code = data[21];
		Checksum = BitConverter.ToUInt16(data, 22);
		MessageSize = size - 24;
		Buffer.BlockCopy(data, 24, Message, 0, MessageSize);
	}

	public byte[] getBytes()
	{
		byte[] array = new byte[MessageSize + 9];
		Buffer.BlockCopy(BitConverter.GetBytes(Type), 0, array, 0, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(Code), 0, array, 1, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(Checksum), 0, array, 2, 2);
		Buffer.BlockCopy(Message, 0, array, 4, MessageSize);
		return array;
	}

	public ushort getChecksum()
	{
		uint num = 0u;
		byte[] bytes = getBytes();
		int num2 = MessageSize + 8;
		for (int i = 0; i < num2; i += 2)
		{
			num += Convert.ToUInt32(BitConverter.ToUInt16(bytes, i));
		}
		num = (num >> 16) + (num & 0xFFFF);
		num += num >> 16;
		return (ushort)(~num);
	}
}
