using GNET.IO;

namespace GNET
{
	public class StateDef
	{
		private static int[] _protocols_LoginClient = new int[9] { 95, 1, 3, 4, 152, 12, 34, 116, 2002 };

		private static int[] _protocols_SelectRoleClient = new int[12]
		{
			95, 7, 26, 28, 9, 30, 116, 152, 100, 755,
			2002, 3052
		};

		private static int[] _protocols_DataExchgClient = new int[167]
		{
			95, 100, 116, 12, 23, 130, 132, 134, 137, 87,
			89, 113, 112, 111, 117, 119, 605, 606, 607, 609,
			612, 602, 604, 620, 614, 610, 622, 623, 608, 624,
			626, 660, 629, 630, 401, 403, 405, 407, 409, 411,
			430, 413, 425, 702, 706, 708, 709, 711, 712, 141,
			34, 802, 808, 806, 815, 818, 813, 821, 824, 826,
			829, 831, 809, 434, 436, 438, 439, 441, 853, 859,
			861, 862, 665, 755, 148, 2001, 152, 155, 901, 909,
			911, 913, 915, 917, 919, 921, 923, 925, 927, 929,
			936, 938, 940, 934, 944, 947, 949, 951, 952, 954,
			955, 956, 958, 932, 959, 961, 966, 969, 971, 973,
			975, 977, 979, 981, 983, 985, 987, 990, 1152, 1001,
			1019, 1003, 1007, 1005, 1022, 1014, 1026, 1035, 1038, 1039,
			1046, 2002, 1053, 225, 2007, 873, 872, 878, 882, 884,
			887, 889, 1101, 1104, 1108, 1116, 1130, 834, 1705, 1707,
			509, 1532, 1534, 1536, 1540, 1538, 1544, 1556, 1560, 1569,
			3008, 3010, 3011, 3056, 3068, 512, 513
		};

		public static State State_LoginClient = new State(60, _protocols_LoginClient);

		public static State State_SelectRoleClient = new State(86400, _protocols_SelectRoleClient);

		public static State State_DataExchgClient = new State(120, _protocols_DataExchgClient);
	}
}
