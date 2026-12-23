namespace OpensslLibrary.SSL
{
	internal enum HandshakeState
	{
		None = 0,
		Renegotiate = 1,
		InProcess = 2,
		RenegotiateInProcess = 3,
		Complete = 4
	}
}
