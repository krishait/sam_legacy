using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UESignature
	{
		private RSACryptoServiceProvider mProvider;

		private SHA1CryptoServiceProvider mSHA1;

		private UERSA mRSA;

		private string mKeyText;

		public UESignature()
		{
			mProvider = new RSACryptoServiceProvider();
			mRSA = new UERSA();
			mSHA1 = new SHA1CryptoServiceProvider();
			TextAsset textAsset = Resources.Load("ServerList/public") as TextAsset;
			if (null != textAsset)
			{
				mKeyText = textAsset.text;
			}
		}

		public static bool VerifyFile(string filepath)
		{
			TextAsset textAsset = Resources.Load("ServerList/public") as TextAsset;
			if (null == textAsset)
			{
				UELogMan.LogError("no public.txt in Resources/ServerList?");
				return false;
			}
			UERSA uERSA = new UERSA();
			return uERSA.VerifyByText(filepath, textAsset.text);
		}

		// Resources key used by VerifyServerListFile (public key from Tools > Server List Editor; the private key stays in ClaudeCLI/keys).
		public const string SERVERLIST_KEY_RESOURCE = "ServerList/serverlist_key";

		// Real RSA check of the server list (jymf.txt): SHA-256 / PKCS#1 v1.5 signature of the UTF-8 text before
		// "-----BEGIN ELEMENT SIGNATURE-----\n", base64 after it. VerifyFile above accepts anything (UERSA ignores the result).
		public static bool VerifyServerListFile(string filepath)
		{
			try
			{
				TextAsset keyAsset = Resources.Load(SERVERLIST_KEY_RESOURCE) as TextAsset;
				if (null == keyAsset || string.IsNullOrEmpty(keyAsset.text))
				{
					UELogMan.LogError("VerifyServerListFile: no " + SERVERLIST_KEY_RESOURCE + " in Resources");
					return false;
				}
				string key = keyAsset.text;
				int keyStart = key.IndexOf("<RSAKeyValue>", StringComparison.Ordinal);
				if (keyStart > 0)
				{
					key = key.Substring(keyStart);
				}
				string text = File.ReadAllText(filepath, Encoding.UTF8);
				int num = text.IndexOf(UERSA.BEGIN_ELEMENT_SIGNATURE, StringComparison.Ordinal);
				if (num <= 0)
				{
					UELogMan.LogError("VerifyServerListFile: no signature in " + filepath);
					return false;
				}
				string body = text.Substring(0, num);
				string signature = text.Substring(num + UERSA.BEGIN_ELEMENT_SIGNATURE.Length).Trim();
				byte[] signedData = Convert.FromBase64String(signature);
				using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
				{
					rsa.PersistKeyInCsp = false;
					rsa.FromXmlString(key.Trim());
					return rsa.VerifyData(Encoding.UTF8.GetBytes(body), signedData, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogError("VerifyServerListFile failed for " + filepath + ": " + ex.Message);
				return false;
			}
		}

		public bool VerifyInThread(string filepath)
		{
			if (string.IsNullOrEmpty(mKeyText) || !File.Exists(filepath))
			{
				UELogMan.LogError("no public.txt in Resources/ServerList?");
				return false;
			}
			return mRSA.VerifyByTextProvider(filepath, mKeyText, mProvider, mSHA1);
		}

		public void Release()
		{
			mProvider.Clear();
			mSHA1.Clear();
			mRSA = null;
		}
	}
}
