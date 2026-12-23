using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEGameObjectUtil
	{
		public static List<Renderer> GetGameObjectRenderer(GameObject obj)
		{
			List<Renderer> list = new List<Renderer>();
			if (null == obj)
			{
				return list;
			}
			Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject.layer != 9 && componentsInChildren[i].gameObject.layer != 8)
				{
					list.Add(componentsInChildren[i]);
				}
			}
			return list;
		}

		public static GameObject GetGameObjectByName(GameObject obj, string name)
		{
			if (null == obj || string.IsNullOrEmpty(name))
			{
				return null;
			}
			Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject.name == name)
				{
					return componentsInChildren[i].gameObject;
				}
			}
			return null;
		}

		public static void SetEntityLayer(UEEntity entity, int layer)
		{
			if (layer >= 0 && layer <= 31 && entity != null && !(entity.GameObject == null))
			{
				impGameObjectlayer(entity.GameObject, layer, false);
			}
		}

		public static void SetLayer(GameObject go, int layer, bool enforceSet = false)
		{
			if (layer >= 0 && layer <= 31)
			{
				impGameObjectlayer(go, layer, enforceSet);
				int childCount = go.transform.childCount;
				for (int i = 0; i < childCount; i++)
				{
					Transform child = go.transform.GetChild(i);
					SetLayer(child.gameObject, layer, enforceSet);
				}
			}
		}

		public static void impGameObjectlayer(GameObject obj, int layer, bool force)
		{
			if (!force)
			{
				int layer2 = obj.layer;
				if (layer2 == 9 || layer2 == 8 || layer2 == 17 || layer2 == 16)
				{
					return;
				}
			}
			obj.layer = layer;
		}

		public static Transform GetBindPoint(GameObject obj, string name)
		{
			if (null == obj)
			{
				return null;
			}
			if (name == "default")
			{
				return obj.transform;
			}
			Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>(true);
			if (componentsInChildren == null)
			{
				return obj.transform;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].name.Equals(name))
				{
					return componentsInChildren[i];
				}
			}
			return obj.transform;
		}

		public static void GetGameObjectAABB(GameObject obj, ref AABB aabb)
		{
			if (null == obj)
			{
				return;
			}
			aabb.Clear();
			Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>(true);
			if (componentsInChildren != null)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					MergeAABB(componentsInChildren[i], ref aabb);
				}
			}
		}

		private static void MergeAABB(Renderer render, ref AABB aabb)
		{
			if (!(null == render) && render.gameObject.layer != 9 && render.gameObject.layer != 8)
			{
				MeshRenderer meshRenderer = render as MeshRenderer;
				if (null != meshRenderer)
				{
					Vector3 mins = meshRenderer.transform.InverseTransformPoint(meshRenderer.bounds.min);
					Vector3 maxs = meshRenderer.transform.InverseTransformPoint(meshRenderer.bounds.max);
					aabb.Merge(mins, maxs);
				}
				SkinnedMeshRenderer skinnedMeshRenderer = render as SkinnedMeshRenderer;
				if (null != skinnedMeshRenderer)
				{
					aabb.Merge(skinnedMeshRenderer.localBounds.min, skinnedMeshRenderer.localBounds.max);
				}
			}
		}

		public static Bounds GetGameObjectBounds(GameObject obj)
		{
			Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
			if (null == obj)
			{
				return bounds;
			}
			Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (renderer == null)
				{
					continue;
				}
				Bounds bounds2 = default(Bounds);
				if (renderer is SkinnedMeshRenderer)
				{
					bounds2 = (renderer as SkinnedMeshRenderer).localBounds;
				}
				else
				{
					if (!(renderer is MeshRenderer))
					{
						continue;
					}
					bounds2 = renderer.bounds;
				}
				if (UEMathUtil.IsBoundsInvalide(bounds))
				{
					bounds = bounds2;
				}
				else
				{
					bounds.Encapsulate(bounds2);
				}
			}
			bounds.center -= obj.transform.position;
			return bounds;
		}

		public static Transform GetGameObjectTransform(GameObject obj, string name)
		{
			if (obj == null)
			{
				return null;
			}
			Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>(true);
			if (componentsInChildren == null)
			{
				return null;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].name == name)
				{
					return componentsInChildren[i];
				}
			}
			return null;
		}

		public static Material[] CloneMaterials(GameObject obj)
		{
			if (null == obj)
			{
				return null;
			}
			List<Material> list = new List<Material>();
			Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (null == renderer)
				{
					continue;
				}
				Material[] sharedMaterials = renderer.sharedMaterials;
				if (sharedMaterials != null && sharedMaterials.Length != 0)
				{
					for (int j = 0; j < sharedMaterials.Length; j++)
					{
						Material clone = UnityEngine.Object.Instantiate(sharedMaterials[j]);
						FixObjectShaders(clone);
						list.Add(clone);
					}
				}
			}
			return list.ToArray();
		}

		public static UnityEngine.Object Instantiate(UnityEngine.Object original)
		{
			if (null == original)
			{
				return null;
			}
			UnityEngine.Object obj = UnityEngine.Object.Instantiate(original);
			FixObjectShaders(obj);
			return obj;
		}

		private static Dictionary<string, Shader> s_ProjectShaders;

		// Claude: editor-only lookup of the shaders under Assets/Resources/shader by their ShaderLab name.
		private static Shader FindProjectShader(string shaderName)
		{
			if (string.IsNullOrEmpty(shaderName)) return null;
			if (s_ProjectShaders == null)
			{
				s_ProjectShaders = new Dictionary<string, Shader>(StringComparer.Ordinal);
				Shader[] all = Resources.LoadAll<Shader>("shader");
				for (int i = 0; i < all.Length; i++)
				{
					if (all[i] != null && !s_ProjectShaders.ContainsKey(all[i].name))
					{
						s_ProjectShaders[all[i].name] = all[i];
					}
				}
			}
			Shader s;
			return s_ProjectShaders.TryGetValue(shaderName, out s) ? s : null;
		}

		private static Shader ResolveShader(string shaderName)
		{
			if (string.IsNullOrEmpty(shaderName)) return null;
			Shader s = UEMacroConf.GetShader(shaderName);
			if (s != null && s.isSupported) return s;
			s = Shader.Find(shaderName);
			if (s != null && s.isSupported) return s;
			return null;
		}

		public static bool FixMaterialShader(Material mat, Renderer rend = null)
		{
			if (mat == null) return false;
			Shader s = mat.shader;

			if (Application.isEditor && s != null)
			{
				string sName = s.name;
				if (sName != "Hidden/InternalErrorShader")
				{
					string lab = UEShaderMap.GetShaderLabName(sName);
					// Claude: prefer the project's own shader assets (Assets/Resources/shader). Shader.Find can return
					// the same-named copy embedded in an Android asset bundle, which has no DX11 variants and renders magenta.
					Shader local = !string.IsNullOrEmpty(lab) ? FindProjectShader(lab) : null;
					if (local == null) local = FindProjectShader(sName);
					if (local == null && !string.IsNullOrEmpty(lab)) local = Shader.Find(lab);
					if (local == null) local = Shader.Find(sName);
					if (local != null && local.isSupported)
					{
						if (mat.shader == local) { FixSkyProperties(mat); return false; }
						mat.shader = local;
						FixSkyProperties(mat);
						return true;
					}
				}
			}

			if (s != null && s.isSupported && s.name != "Hidden/InternalErrorShader")
			{
				FixSkyProperties(mat);
				return false;
			}

			Shader recovered = null;

			if (s != null && !string.IsNullOrEmpty(s.name) && s.name != "Hidden/InternalErrorShader")
			{
				recovered = ResolveShader(s.name);
			}

			if (recovered == null || !recovered.isSupported)
			{
				string mName = (mat.name ?? string.Empty).ToLowerInvariant();
				string rendName = rend != null ? (rend.name ?? string.Empty).ToLowerInvariant() : string.Empty;
				bool isParticle = (rend is ParticleSystemRenderer) || (rend is TrailRenderer) || (rend is LineRenderer)
					|| rendName.Contains("particle") || mName.Contains("particle")
					|| rendName.Contains("effect") || mName.Contains("effect")
					|| rendName.Contains("eff") || mName.Contains("eff")
					|| rendName.Contains("tx_") || mName.Contains("tx_")
					|| rendName.Contains("texiao") || mName.Contains("texiao")
					|| rendName.Contains("lizi") || mName.Contains("lizi")
					|| rendName.Contains("glow") || mName.Contains("glow")
					|| rendName.Contains("guang") || mName.Contains("guang")
					|| rendName.Contains("fazhen") || mName.Contains("fazhen")
					|| rendName.Contains("skill") || mName.Contains("skill")
					|| rendName.Contains("jineng") || mName.Contains("jineng")
					|| rendName.Contains("shengji") || mName.Contains("shengji")
					|| rendName.Contains("pian") || mName.Contains("pian")
					|| rendName.Contains("diguang") || mName.Contains("diguang")
					|| rendName.Contains("quyu") || mName.Contains("quyu")
					|| rendName.Contains("jianqi") || mName.Contains("jianqi")
					|| mName.Contains("add") || mName.Contains("blend") || mName.Contains("shangsheng");

				if (!isParticle && mat != null)
				{
					if (mat.HasProperty("_TintColor") || mat.HasProperty("_tintColor") || mat.HasProperty("_HeatTime") || mat.HasProperty("_ScrollX") || mat.HasProperty("_dissoveTex"))
					{
						isParticle = true;
					}
				}

				bool isSkinned = (rend is SkinnedMeshRenderer);
				bool isLightmapped = (rend != null && rend.lightmapIndex >= 0);

				if (isParticle)
				{
					if (mat.HasProperty("_dissoveTex"))
					{
						if (mName.Contains("blend") || rendName.Contains("blend") || mName.Contains("alpha"))
							recovered = ResolveShader("UE/Effect/Effect_2Texture_dissove_blend");
						else
							recovered = ResolveShader("UE/Effect/Effect_2Texture_dissove_add");
					}
					else if (mat.HasProperty("_NoiseTex") && (mat.HasProperty("_HeatTime") || mat.HasProperty("_ForceX")))
					{
						if (mName.Contains("blend") || rendName.Contains("blend") || mName.Contains("alpha"))
							recovered = ResolveShader("UE/Effect/Effect_displacement_blend");
						else
							recovered = ResolveShader("UE/Effect/Effect_displacement_add");
					}
					else if (mat.HasProperty("_ScrollX") || mat.HasProperty("_ScrollY") || mName.Contains("uvani") || mName.Contains("uv_ani"))
					{
						recovered = ResolveShader("UE/Effect/Effect_blend_uvAni") ?? ResolveShader("UE/Effect/Effect_blend");
					}
					else if (mName.Contains("lv1"))
					{
						recovered = ResolveShader("UE/Effect/Effect_additive_LV1");
					}
					else if (mName.Contains("lv2"))
					{
						recovered = ResolveShader("UE/Effect/Effect_additive_LV2");
					}
					else if (mName.Contains("lv3"))
					{
						recovered = ResolveShader("UE/Effect/Effect_additive_LV3");
					}
					else if (mName.Contains("blend") || rendName.Contains("blend") || mName.Contains("alpha"))
					{
						recovered = ResolveShader("UE/Effect/Effect_blend") ?? ResolveShader("Mobile/Particles/Alpha Blended");
					}
					else
					{
						recovered = ResolveShader("UE/Effect/Effect_additive") ?? ResolveShader("Mobile/Particles/Additive");
					}

					// Fallback to Unity built-in particle shaders if bundle shader still null
					if (recovered == null || !recovered.isSupported)
					{
						recovered = (mName.Contains("blend") || rendName.Contains("blend") || mName.Contains("alpha"))
							? (Shader.Find("Mobile/Particles/Alpha Blended") ?? Shader.Find("Particles/Alpha Blended Premultiply"))
							: (Shader.Find("Mobile/Particles/Additive") ?? Shader.Find("Particles/Additive"));
					}
				}
				else if (mName.Contains("terrain") || rendName.Contains("terrain"))
				{
					recovered = ResolveShader("UEShaders/Terrain/Diffuse/4Textures") 
					         ?? ResolveShader("UE/Terrain/After LightMap/4Textures");
				}
				else if (mName.Contains("sky") || mName.Contains("cap") || rendName.Contains("sky"))
				{
					if (mName.Contains("cap") || rendName.Contains("cap"))
						recovered = ResolveShader("UE/Scene/Sky_Cap");
					else if (mName.Contains("surround") || rendName.Contains("surround"))
						recovered = ResolveShader("UE/Scene/Sky_Surround");
					else
						recovered = ResolveShader("RealSky/RealSky") ?? ResolveShader("UE/Scene/Sky_Surround");
				}
				else if (mName.Contains("water") || rendName.Contains("water"))
				{
					recovered = ResolveShader("UE/Scene/Water/FX/Water") ?? ResolveShader("UE/Scene/Scene_simple_water");
				}
				else if (mName.Contains("grass") || rendName.Contains("grass") || mName.Contains("cao"))
				{
					if (isLightmapped)
					{
						recovered = ResolveShader("UE/Scene/After lightMap/Scene_after_lightmap_leaf")
						         ?? ResolveShader("UE/Scene/After lightMap/grass_opaque_power")
						         ?? ResolveShader("UE/Scene/atsGrass-Unlit-Wind");
					}
					else
					{
						recovered = ResolveShader("UE/Scene/atsGrass-Unlit-Wind") 
						         ?? ResolveShader("UE/Scene/Grass Unlit-Lightmap-Wind Alpha Blended")
						         ?? ResolveShader("UE/Scene/After lightMap/Scene_after_lightmap_leaf");
					}
				}
				else if (isSkinned || mName.Contains("player") || mName.Contains("role") || rendName.Contains("player")
				         || mName.Contains("monster") || mName.Contains("npc") || mName.Contains("boss") || rendName.Contains("monster") || rendName.Contains("npc")
				         || mName.Contains("zuoqi") || rendName.Contains("zuoqi"))
				{
					// Animated characters, mounts, and NPCs MUST NEVER receive scene lightmaps!
					if (mName.Contains("wing") || rendName.Contains("wing"))
						recovered = ResolveShader("UE/Wing/Wing") ?? ResolveShader("UE/Wing/Wing_normal");
					else if (mName.Contains("mount") || rendName.Contains("mount") || mName.Contains("zuoqi") || rendName.Contains("zuoqi"))
						recovered = ResolveShader("UE/Mount/Mount") ?? ResolveShader("UE/Character/Player");
					else if (mName.Contains("weapon") || mName.Contains("wuqi") || mName.Contains("jian") || rendName.Contains("weapon") || rendName.Contains("wuqi"))
						recovered = ResolveShader("UE/Weapon/Weapon") ?? ResolveShader("UE/Weapon/Weapon_cull_off");
					else if (mName.Contains("monster") || mName.Contains("boss") || mName.Contains("npc") || rendName.Contains("monster") || rendName.Contains("boss") || rendName.Contains("npc"))
						recovered = ResolveShader("UE/Character/Monster") ?? ResolveShader("UE/Character/Player");
					else if (mat != null && mat.HasProperty("_NormalMap") && mat.GetTexture("_NormalMap") != null)
						recovered = ResolveShader("UE/Character/Player_Normal") ?? ResolveShader("UE/Character/Player");
					else
						recovered = ResolveShader("UE/Character/Player") ?? ResolveShader("UE/Character/Player_Normal");
				}
				else if (mName.Contains("wing") || rendName.Contains("wing"))
				{
					recovered = ResolveShader("UE/Wing/Wing") ?? ResolveShader("UE/Wing/Wing_normal");
				}
				else if (mName.Contains("mount") || rendName.Contains("mount") || mName.Contains("zuoqi") || rendName.Contains("zuoqi"))
				{
					recovered = ResolveShader("UE/Mount/Mount") ?? ResolveShader("UE/Character/Player");
				}
				else if (mName.Contains("weapon") || mName.Contains("wuqi") || mName.Contains("jian") || rendName.Contains("weapon") || rendName.Contains("wuqi"))
				{
					recovered = ResolveShader("UE/Weapon/Weapon") ?? ResolveShader("UE/Weapon/Weapon_cull_off");
				}
				else
				{
					// For general scene / prop geometry:
					// If STATIC and has lightmap, use After LightMap!
					// If DYNAMIC (no lightmap), use No LightMap to PREVENT sticking baked shadows onto moving objects!
					if (isLightmapped)
					{
						recovered = ResolveShader("UE/Scene/After lightMap/normal scn obj")
						         ?? ResolveShader("Mobile/Diffuse")
						         ?? ResolveShader("Unlit/Texture");
					}
					else
					{
						recovered = ResolveShader("UE/Scene/No lightMap/normal scn obj")
						         ?? ResolveShader("Mobile/Diffuse")
						         ?? ResolveShader("Unlit/Texture");
					}
				}
			}

			if (recovered == null || !recovered.isSupported)
			{
				bool isLightmapped = (rend != null && rend.lightmapIndex >= 0);
				if (isLightmapped)
				{
					recovered = ResolveShader("UE/Scene/After lightMap/normal scn obj")
					         ?? Shader.Find("Mobile/Diffuse")
					         ?? Shader.Find("Unlit/Texture");
				}
				else
				{
					recovered = ResolveShader("UE/Scene/No lightMap/normal scn obj")
					         ?? Shader.Find("Mobile/Diffuse")
					         ?? Shader.Find("Unlit/Texture");
				}
			}

			if (recovered != null && recovered.isSupported)
			{
				mat.shader = recovered;
				FixSkyProperties(mat);
				return true;
			}

			return false;
		}

		private static void FixSkyProperties(Material mat)
		{
			if (mat == null || mat.shader == null) return;
			if (mat.shader.name.IndexOf("Sky", System.StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (mat.HasProperty("_MainTex"))
				{
					Vector2 sc = mat.GetTextureScale("_MainTex");
					if (sc.x == 0f || sc.y == 0f) mat.SetTextureScale("_MainTex", Vector2.one);
					Vector2 off = mat.GetTextureOffset("_MainTex");
					if (off.x == 1f || off.y == 1f) mat.SetTextureOffset("_MainTex", Vector2.zero);
				}
			}
		}

		public static void FixObjectShaders(UnityEngine.Object obj)
		{
			if (obj == null) return;
			GameObject go = obj as GameObject;
			if (go == null)
			{
				Component c = obj as Component;
				if (c != null)
				{
					go = c.gameObject;
				}
			}
			if (go != null)
			{
				if (go.name == "ShadowMesh") return;
				Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
				for (int i = 0; i < renderers.Length; i++)
				{
					if (renderers[i] == null || renderers[i].gameObject.name == "ShadowMesh") continue;
					Material[] mats = renderers[i].sharedMaterials;
					if (mats == null || mats.Length == 0) continue;

					bool hasAnyValidMat = false;
					for (int mIdx = 0; mIdx < mats.Length; mIdx++)
					{
						if (mats[mIdx] != null) { hasAnyValidMat = true; break; }
					}
					if (!hasAnyValidMat)
					{
						renderers[i].enabled = false;
						continue;
					}

					bool changed = false;

					// Check ParticleSystemRenderer for empty/null trail slots that cause magenta error rendering
					if (renderers[i] is ParticleSystemRenderer psr)
					{
						ParticleSystem ps = psr.GetComponent<ParticleSystem>();
						bool trailsOn = ps != null && ps.trails.enabled;
						if (!trailsOn)
						{
							if (mats.Length > 1 && mats[0] != null)
							{
								mats = new Material[] { mats[0] };
								changed = true;
							}
						}
						else
						{
							if (mats.Length > 1 && mats[1] == null && mats[0] != null)
							{
								mats[1] = mats[0];
								changed = true;
							}
							else if (mats.Length == 1 && mats[0] != null)
							{
								mats = new Material[] { mats[0], mats[0] };
								changed = true;
							}
						}
					}
					else
					{
						int subMeshCount = 0;
						if (renderers[i] is SkinnedMeshRenderer smr && smr.sharedMesh != null)
						{
							subMeshCount = smr.sharedMesh.subMeshCount;
						}
						else
						{
							MeshFilter mf = renderers[i].GetComponent<MeshFilter>();
							if (mf != null && mf.sharedMesh != null)
							{
								subMeshCount = mf.sharedMesh.subMeshCount;
							}
						}

						if (subMeshCount > 0 && mats.Length > subMeshCount)
						{
							Material[] trimmed = new Material[subMeshCount];
							for (int s = 0; s < subMeshCount; s++) trimmed[s] = mats[s];
							mats = trimmed;
							changed = true;
						}

						// If any null slot remains in mats, fill with the first valid material
						Material firstValid = null;
						for (int m = 0; m < mats.Length; m++)
						{
							if (mats[m] != null) { firstValid = mats[m]; break; }
						}
						if (firstValid != null)
						{
							for (int m = 0; m < mats.Length; m++)
							{
								if (mats[m] == null)
								{
									mats[m] = firstValid;
									changed = true;
								}
							}
						}
					}

					for (int j = 0; j < mats.Length; j++)
					{
						if (mats[j] != null)
						{
							if (FixMaterialShader(mats[j], renderers[i]))
							{
								changed = true;
							}
						}
					}
					if (changed)
					{
						renderers[i].sharedMaterials = mats;
					}
				}
			}
			else
			{
				Material mat = obj as Material;
				if (mat != null)
				{
					FixMaterialShader(mat);
				}
			}
		}

		public static GameObject NewGameObject()
		{
			return new GameObject();
		}

		public static GameObject NewGameObject(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return NewGameObject();
			}
			return new GameObject(name);
		}

		public static GameObject NewGameObject(string name, params Type[] components)
		{
			return new GameObject(name, components);
		}

		public static void Destroy(UnityEngine.Object obj, bool immediate = false)
		{
			if (!(obj != null))
			{
				return;
			}
			if (Application.isPlaying)
			{
				if (immediate)
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
				else
				{
					UnityEngine.Object.Destroy(obj);
				}
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}
	}
}
