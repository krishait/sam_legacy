namespace UEEngine
{
	public class UEScnSkillAffectedObjEventSender
	{
		public static ScnSkillAffectedEvent eventSender;

		public static void OnEvent(UEScnSkillAffectedObjParam eventParam)
		{
			if (eventSender != null)
			{
				eventSender(eventParam);
			}
		}
	}
}
