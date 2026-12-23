namespace UEEngine
{
	public enum UEActionDataType
	{
		None = 0,
		SceneEffect = 1,
		ActorEffect = 2,
		ActionSound = 4,
		AnimationQueue = 8,
		StartOpration = 16,
		CameraShake = 32,
		CameraCurve = 64,
		Material = 128,
		AttachVisible = 256,
		AttachSurround = 512,
		AttachHoming = 1024,
		[UEDisplayName("Att文件")]
		AttackAction = 1048576,
		Max = 1048577
	}
}
