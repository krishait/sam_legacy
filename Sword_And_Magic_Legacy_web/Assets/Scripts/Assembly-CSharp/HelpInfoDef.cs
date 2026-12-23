public class HelpInfoDef
{
	public class Rect
	{
		public const int LEFT = 0;

		public const int TOP = 1;

		public const int RIGHT = 2;

		public const int BOTTOM = 3;
	}

	public class FrameType
	{
		public const int ALL = 0;

		public const int LEFTUP_RIGHTDOWN = 1;

		public const int LEFTDOWN_RIGHTUP = 2;

		public const int NO = 3;

		public const int BUTTON_SURROUD_EEFECT = 4;
	}

	public class HintType
	{
		public const int ARROW = 0;

		public const int PORTRAIT = 1;

		public const int MOVING = 2;

		public const int ATTACKING = 3;

		public const int NOHINT = 9;

		public const int OPENDLG = 10;
	}

	public class CloseType
	{
		public const int HINT_CLOSE_UIGESTURE = 1;

		public const int HINT_CLOSE_TIMEOUT = 2;
	}
}
