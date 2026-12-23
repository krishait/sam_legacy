using System;
using System.IO;
using System.Text;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.Core
{
	public class BIO : Base
	{
		public enum CloseOption
		{
			NoClose = 0,
			Close = 1
		}

		private const int FD_STDIN = 0;

		private const int FD_STDOUT = 1;

		private const int FD_STDERR = 2;

		public uint NumberRead
		{
			get
			{
				return Native.BIO_number_read(Handle);
			}
		}

		public uint NumberWritten
		{
			get
			{
				return Native.BIO_number_written(Handle);
			}
		}

		public uint BytesPending
		{
			get
			{
				return Native.BIO_ctrl_pending(Handle);
			}
		}

		internal BIO(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public BIO(byte[] buf)
			: base(Native.ExpectNonNull(Native.BIO_new_mem_buf(buf, buf.Length)), true)
		{
		}

		public BIO(string str)
			: this(Encoding.ASCII.GetBytes(str))
		{
		}

		public static BIO MemoryBuffer(bool takeOwnership)
		{
			IntPtr intPtr = Native.ExpectNonNull(Native.BIO_new(Native.BIO_s_mem()));
			return new BIO(intPtr, takeOwnership);
		}

		public static BIO MemoryBuffer()
		{
			return MemoryBuffer(true);
		}

		public static BIO File(string filename, string mode)
		{
			IntPtr intPtr = Native.ExpectNonNull(Native.BIO_new_file(filename, mode));
			return new BIO(intPtr, true);
		}

		public static BIO MessageDigest(MessageDigest md)
		{
			IntPtr bp = Native.ExpectNonNull(Native.BIO_new(Native.BIO_f_md()));
			Native.BIO_set_md(bp, md.Handle);
			return new BIO(bp, true);
		}

		public void SetClose(CloseOption opt)
		{
			Native.BIO_set_close(ptr, (int)opt);
		}

		public void Push(BIO bio)
		{
			Native.ExpectNonNull(Native.BIO_push(ptr, bio.Handle));
		}

		public void Write(byte[] buf)
		{
			if (Native.BIO_write(ptr, buf, buf.Length) != buf.Length)
			{
				throw new OpenSslException();
			}
		}

		public void Write(byte[] buf, int len)
		{
			if (Native.BIO_write(ptr, buf, len) != len)
			{
				throw new OpenSslException();
			}
		}

		public void Write(byte value)
		{
			Write(new byte[1] { value });
		}

		public void Write(ushort value)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(value);
			byte[] buf = memoryStream.ToArray();
			Write(buf);
		}

		public void Write(uint value)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(value);
			byte[] buf = memoryStream.ToArray();
			Write(buf);
		}

		public void Write(string str)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(str);
			if (Native.BIO_puts(ptr, bytes) != bytes.Length)
			{
				throw new OpenSslException();
			}
		}

		public ArraySegment<byte> ReadBytes(int count)
		{
			byte[] array = new byte[count];
			int num = Native.BIO_read(ptr, array, array.Length);
			if (num < 0)
			{
				throw new OpenSslException();
			}
			return new ArraySegment<byte>(array, 0, num);
		}

		public string ReadString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array = new byte[64];
			int num = 0;
			while (true)
			{
				num = Native.BIO_gets(ptr, array, array.Length);
				if (num == 0)
				{
					break;
				}
				if (num < 0)
				{
					throw new OpenSslException();
				}
				string text = Encoding.ASCII.GetString(array, 0, num);
				text.Replace("\n", "\r\n");
				stringBuilder.Append(text.Replace("\n", "\r\n"));
			}
			return stringBuilder.ToString();
		}

		public MessageDigestContext GetMessageDigestContext()
		{
			return new MessageDigestContext(this);
		}

		protected override void OnDispose()
		{
			Native.BIO_free(ptr);
		}
	}
}
