using OpensslLibrary.Crypto;
using OpensslLibrary.X509;

namespace OpensslLibrary.SSL
{
	public delegate int ClientCertCallbackHandler(Ssl ssl, out X509Certificate cert, out CryptoKey key);
}
