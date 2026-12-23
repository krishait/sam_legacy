namespace UEEngine
{
	public enum UEZLibError
	{
		GZ_OK = 0,
		GZ_STREAM_END = 1,
		GZ_NEED_DICT = 2,
		GZ_ERRNO = -1,
		GZ_STREAM_ERROR = -2,
		GZ_DATA_ERROR = -3,
		GZ_MEM_ERROR = -4,
		GZ_BUF_ERROR = -5,
		GZ_VERSION_ERROR = -6
	}
}
