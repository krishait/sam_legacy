using UEEngine;

public class UENPCUtil
{
	public static float GetMoveActPlaySpeed(MONSTER_CONFIG conf, float speed, bool fighting)
	{
		float result = 1f;
		if (conf == null)
		{
			return result;
		}
		result = ((!fighting) ? (speed / conf.walk_speed) : (speed / conf.run_speed));
		UEMathUtil.ClampFloor(ref result, 0.5f);
		return result;
	}
}
