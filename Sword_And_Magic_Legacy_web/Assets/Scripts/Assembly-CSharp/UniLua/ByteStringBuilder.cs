using System;
using System.Collections.Generic;

namespace UniLua
{
	internal class ByteStringBuilder
	{
		private LinkedList<byte[]> BufList;

		private int TotalLength;

		public ByteStringBuilder()
		{
			BufList = new LinkedList<byte[]>();
			TotalLength = 0;
		}

		public override string ToString()
		{
			if (TotalLength <= 0)
			{
				return string.Empty;
			}
			char[] array = new char[TotalLength];
			int num = 0;
			for (LinkedListNode<byte[]> linkedListNode = BufList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				byte[] value = linkedListNode.Value;
				for (int i = 0; i < value.Length; i++)
				{
					array[num++] = (char)value[i];
				}
			}
			return new string(array);
		}

		public ByteStringBuilder Append(byte[] bytes, int start, int length)
		{
			byte[] array = new byte[length];
			Array.Copy(bytes, start, array, 0, length);
			BufList.AddLast(array);
			TotalLength += length;
			return this;
		}
	}
}
