using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace UEEngine
{
	public class UERSA
	{
		public const string BEGIN_ELEMENT_SIGNATURE = "-----BEGIN ELEMENT SIGNATURE-----\n";

		private const string BEGIN_KEY_FILE_STR = "<BitStrength>";

		private const string END_KEY_FILE_STR = "</BitStrength>";

		public static bool Sign(string filename, string keypath)
		{
			string empty = string.Empty;
			if (File.Exists(keypath))
			{
				StreamReader streamReader = new StreamReader(keypath, true);
				empty = streamReader.ReadToEnd();
				streamReader.Close();
				string oldValue = empty.Substring(0, empty.IndexOf("</BitStrength>") + 14);
				empty = empty.Replace(oldValue, string.Empty);
				string text = File.ReadAllText(filename, Encoding.UTF8);
				int num = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----\n");
				if (num != -1)
				{
					text = text.Substring(0, num);
				}
				byte[] bytes = Encoding.UTF8.GetBytes(text);
				byte[] inArray = HashAndSignBytes(bytes, empty);
				string text2 = Convert.ToBase64String(inArray);
				text += "-----BEGIN ELEMENT SIGNATURE-----\n";
				text += text2;
				File.WriteAllText(filename, text, Encoding.UTF8);
				return true;
			}
			return false;
		}

		public bool Verify(string filename, string keypath)
		{
			string text = File.ReadAllText(filename, Encoding.UTF8);
			int num = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----\n");
			if (num == -1)
			{
				return false;
			}
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(num + 33);
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
			{
				return false;
			}
			string text4 = string.Empty;
			if (File.Exists(keypath))
			{
				StreamReader streamReader = new StreamReader(keypath, true);
				text4 = streamReader.ReadToEnd();
				streamReader.Close();
			}
			string oldValue = text4.Substring(0, text4.IndexOf("</BitStrength>") + 14);
			text4 = text4.Replace(oldValue, string.Empty);
			byte[] bytes = Encoding.UTF8.GetBytes(text2);
			byte[] signedData = Convert.FromBase64String(text3);
			return VerifySignedHash(bytes, signedData, text4);
		}

		public bool VerifyByText(string filename, string keytext)
		{
			string text = File.ReadAllText(filename, Encoding.UTF8);
			int num = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----\n");
			if (num == -1)
			{
				return false;
			}
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(num + 33);
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(keytext))
			{
				return false;
			}
			string oldValue = keytext.Substring(0, keytext.IndexOf("</BitStrength>") + 14);
			keytext = keytext.Replace(oldValue, string.Empty);
			byte[] bytes = Encoding.UTF8.GetBytes(text2);
			byte[] signedData = Convert.FromBase64String(text3);
			return VerifySignedHash(bytes, signedData, keytext);
		}

		public bool VerifyByTextProvider(string filename, string keytext, RSACryptoServiceProvider provider, SHA1CryptoServiceProvider sha1)
		{
			try
			{
				string text = File.ReadAllText(filename, Encoding.UTF8);
				int num = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----\n");
				if (num == -1)
				{
					return false;
				}
				string text2 = text.Substring(0, num);
				string text3 = text.Substring(num + 33);
				if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(keytext))
				{
					return false;
				}
				string oldValue = keytext.Substring(0, keytext.IndexOf("</BitStrength>") + 14);
				keytext = keytext.Replace(oldValue, string.Empty);
				byte[] bytes = Encoding.UTF8.GetBytes(text2);
				byte[] signedData = Convert.FromBase64String(text3);
				return VerifyHashByProvider(bytes, signedData, keytext, provider, sha1);
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
				return false;
			}
		}

		public bool CreateAndSaveKeyToFile(int p_currentBitStrength)
		{
			RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(p_currentBitStrength);
			string p_outputString = "<BitStrength>" + p_currentBitStrength + "</BitStrength>" + rSACryptoServiceProvider.ToXmlString(true);
			string p_outputString2 = "<BitStrength>" + p_currentBitStrength + "</BitStrength>" + rSACryptoServiceProvider.ToXmlString(false);
			if (saveFile("primary.txt", p_outputString))
			{
				return saveFile("public.txt", p_outputString2);
			}
			return false;
		}

		private bool saveFile(string path, string p_outputString)
		{
			try
			{
				StreamWriter streamWriter = new StreamWriter(path, false);
				if (p_outputString != null)
				{
					streamWriter.Write(p_outputString);
				}
				streamWriter.Close();
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
		}

		private static byte[] HashAndSignBytes(byte[] DataToSign, string Key)
		{
			try
			{
				RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
				rSACryptoServiceProvider.FromXmlString(Key);
				return rSACryptoServiceProvider.SignData(DataToSign, new SHA1CryptoServiceProvider());
			}
			catch (CryptographicException)
			{
				return null;
			}
		}

		internal bool VerifyHashByProvider(byte[] DataToVerify, byte[] SignedData, string Key, RSACryptoServiceProvider provider, SHA1CryptoServiceProvider sha1)
		{
			try
			{
				provider.FromXmlString(Key);
				provider.VerifyData(DataToVerify, sha1, SignedData);
			}
			catch (CryptographicException)
			{
			}
			return true;
		}

		private static bool VerifySignedHash(byte[] DataToVerify, byte[] SignedData, string Key)
		{
			try
			{
				RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
				rSACryptoServiceProvider.FromXmlString(Key);
				rSACryptoServiceProvider.VerifyData(DataToVerify, new SHA1CryptoServiceProvider(), SignedData);
			}
			catch (CryptographicException)
			{
			}
			return true;
		}

		public string Encrypt(string p_inputString, string p_strKeyPath)
		{
			string text = null;
			string result = null;
			if (File.Exists(p_strKeyPath))
			{
				StreamReader streamReader = new StreamReader(p_strKeyPath, true);
				text = streamReader.ReadToEnd();
				streamReader.Close();
				if (text != null)
				{
					string text2 = text.Substring(0, text.IndexOf("</BitStrength>") + 14);
					text = text.Replace(text2, string.Empty);
					int p_dwKeySize = Convert.ToInt32(text2.Replace("<BitStrength>", string.Empty).Replace("</BitStrength>", string.Empty));
					try
					{
						result = EncryptString(p_inputString, p_dwKeySize, text);
					}
					catch (Exception)
					{
					}
				}
				return result;
			}
			return null;
		}

		public string Decrypt(string p_inputString, string p_strKeyPath)
		{
			string text = null;
			string result = null;
			if (File.Exists(p_strKeyPath))
			{
				StreamReader streamReader = new StreamReader(p_strKeyPath, true);
				text = streamReader.ReadToEnd();
				streamReader.Close();
				if (text != null)
				{
					string text2 = text.Substring(0, text.IndexOf("</BitStrength>") + 14);
					text = text.Replace(text2, string.Empty);
					int dwKeySize = Convert.ToInt32(text2.Replace("<BitStrength>", string.Empty).Replace("</BitStrength>", string.Empty));
					try
					{
						result = DecryptString(p_inputString, dwKeySize, text);
					}
					catch (Exception)
					{
					}
				}
				return result;
			}
			return null;
		}

		private string EncryptString(string p_inputString, int p_dwKeySize, string p_xmlString)
		{
			RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(p_dwKeySize);
			rSACryptoServiceProvider.FromXmlString(p_xmlString);
			int num = p_dwKeySize / 8;
			byte[] bytes = Encoding.UTF32.GetBytes(p_inputString);
			int num2 = num - 42;
			int num3 = bytes.Length;
			int num4 = num3 / num2;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i <= num4; i++)
			{
				byte[] array = new byte[(num3 - num2 * i <= num2) ? (num3 - num2 * i) : num2];
				Buffer.BlockCopy(bytes, num2 * i, array, 0, array.Length);
				byte[] array2 = rSACryptoServiceProvider.Encrypt(array, true);
				Array.Reverse(array2);
				stringBuilder.Append(Convert.ToBase64String(array2));
			}
			return stringBuilder.ToString();
		}

		private string DecryptString(string inputString, int dwKeySize, string xmlString)
		{
			RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(dwKeySize);
			rSACryptoServiceProvider.FromXmlString(xmlString);
			int num = ((dwKeySize / 8 % 3 == 0) ? (dwKeySize / 8 / 3 * 4) : (dwKeySize / 8 / 3 * 4 + 4));
			int num2 = inputString.Length / num;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < num2; i++)
			{
				byte[] array = Convert.FromBase64String(inputString.Substring(num * i, num));
				Array.Reverse(array);
				arrayList.AddRange(rSACryptoServiceProvider.Decrypt(array, true));
			}
			return Encoding.UTF32.GetString(arrayList.ToArray(Type.GetType("System.Byte")) as byte[]);
		}
	}
}
