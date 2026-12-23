namespace UEEngine
{
	public class UECameraComponent : UEBaseComponent
	{
		internal UECamera UECamera
		{
			get
			{
				return base.Owner as UECamera;
			}
		}

		internal virtual void EnterScene()
		{
		}

		internal virtual void LeaveScene()
		{
		}
	}
}
