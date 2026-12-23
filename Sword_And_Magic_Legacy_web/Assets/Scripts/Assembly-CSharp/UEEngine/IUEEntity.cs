using System;
using UnityEngine;

namespace UEEngine
{
	public interface IUEEntity
	{
		MeshCollider MeshCollider { get; }

		GameObject GameObject { get; }

		string Name { get; set; }

		long ID { get; }

		int Layer { get; set; }

		Vector3 Orientation { get; set; }

		Transform Parent { get; set; }

		Vector3 Position { get; set; }

		Quaternion Rotation { get; set; }

		Vector3 Scale { get; set; }

		bool Visible { get; set; }

		bool RendererVisible { get; }

		bool GlobalVisible { get; }

		bool EnablePhysics { get; set; }

		float Weight { get; set; }

		CastShadows CastShadows { get; set; }

		ResStatus ResStatus { get; set; }

		Action OnLoadResource { get; set; }

		void AddMeshCollider();

		long AddEffect(string name, string bd = "default", bool followbind = true);

		long AddEffect(string name, Transform tm);

		bool RemoveEffect(long id);

		void DebugShowAABBBox(bool showLine);

		bool Load();

		void ShakeEntity();
	}
}
