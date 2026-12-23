using UEEngine;
using UnityEngine;

public class MonoLog : MonoBehaviour
{
	private void ShowDebug(string methodName)
	{
		UELogMan.LogError(base.gameObject.name + "-->" + methodName);
	}

	private void Awake()
	{
		ShowDebug("Awake");
	}

	private void Start()
	{
		ShowDebug("Start");
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void LateUpdate()
	{
	}

	private void OnAnimatorIK(int layerIndex)
	{
	}

	private void OnAnimatorMove()
	{
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void OnApplicationQuit()
	{
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
	}

	private void OnBecameInvisible()
	{
	}

	private void OnBecameVisible()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void OnCollisionExit(Collision collision)
	{
	}

	private void OnCollisionStay(Collision collisionInfo)
	{
	}

	private void OnConnectedToServer()
	{
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
	}

	private void OnDestroy()
	{
		ShowDebug("OnDestroy");
	}

	private void OnDisable()
	{
		ShowDebug("OnDisable");
	}


	private void OnDrawGizmos()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void OnEnable()
	{
		ShowDebug("OnEnable");
	}



	private void OnGUI()
	{
	}

	private void OnJointBreak(float breakForce)
	{
	}


	private void OnMouseDown()
	{
		ShowDebug("OnMouseDown");
	}

	private void OnMouseDrag()
	{
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}

	private void OnMouseOver()
	{
	}

	private void OnMouseUp()
	{
	}

	private void OnMouseUpAsButton()
	{
	}


	private void OnParticleCollision(GameObject other)
	{
	}



	private void OnPostRender()
	{
	}

	private void OnPreCull()
	{
	}

	private void OnPreRender()
	{
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
	}

	private void OnRenderObject()
	{
	}


	private void OnServerInitialized()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}

	private void OnTriggerStay(Collider other)
	{
	}

	private void OnWillRenderObject()
	{
	}

	private void Reset()
	{
	}
}
