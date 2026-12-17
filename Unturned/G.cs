using System;
using System.Collections.Generic;
using System.Reflection;
using SDG.Unturned;
using Tarkov;
using UnityEngine;

namespace Unturned
{
	public static class G
	{
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0005190D File Offset: 0x0004FB0D
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00051930 File Offset: 0x0004FB30
		public static bool BeingSpied
		{
			get
			{
				return G.hideAllVisuals || (G.isBeingSpied && G.Settings.Misc.CounterSpyScreenshots);
			}
			set
			{
				G.isBeingSpied = value;
			}
		}

		// (get) Token: 0x0600005A RID: 90 RVA: 0x00051938 File Offset: 0x0004FB38
		public static bool ShouldUpdate
		{
			get
			{
				bool flag = Time.time >= G.LastUpdateTime;
				if (flag)
				{
					G.LastUpdateTime = Time.time + 5f;
				}
				return flag;
			}
		}

		// (get) Token: 0x0600005B RID: 91 RVA: 0x0005195C File Offset: 0x0004FB5C
		public static bool InGame
		{
			get
			{
				return Provider.isConnected && !Provider.isLoading && G.MainCamera != null && Player.player != null;
			}
		}

		public static bool WorldToScreen(Vector3 worldPosition, out Vector3 screenPosition, bool compensateY = true)
		{
			if (G.MainCamera == null)
			{
				screenPosition = new Vector3(0f, 0f, 0f);
				return false;
			}
			screenPosition = G.MainCamera.WorldToScreenPoint(worldPosition);
			if (compensateY)
			{
				screenPosition.y = (float)Screen.height - screenPosition.y;
			}
			return screenPosition.z >= 0.001f;
		}

		public static bool SearchChildrenInTransform(string childName, Transform transform, out Transform child)
		{
			Transform[] componentsInChildren = transform.GetComponentsInChildren<Transform>();
			child = null;
			if (componentsInChildren == null)
			{
				return false;
			}
			foreach (Transform transform2 in componentsInChildren)
			{
				if (!(transform2.name.Trim() != childName))
				{
					child = transform2;
					return true;
				}
			}
			return false;
		}

		public static Type FindType(string typeName)
		{
			List<Type> list = new List<Type>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				foreach (Type type in assemblies[i].GetTypes())
				{
					if (typeName == type.Name || typeName == type.FullName)
					{
						list.Add(type);
					}
				}
			}
			if (list.Count > 1)
			{
				throw new Exception("multiple results found for type: " + typeName);
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list[0];
		}

		private static float LastUpdateTime = Time.time;

		public static int LastPlayerCount = -1;

		public static List<ObjectWrapper> Players = new List<ObjectWrapper>();

		public static List<ObjectWrapper> Zombies = new List<ObjectWrapper>();

		public static List<ObjectWrapper> Items = new List<ObjectWrapper>();

		public static List<ObjectWrapper> Vehicles = new List<ObjectWrapper>();

		public static Settings Settings = new Settings();

		public static GUISkin UISkin = null;

		public static AudioClip[] Hitsounds = new AudioClip[5];

		public static Texture2D[] CategoryIcons = new Texture2D[13];

		public static Texture2D LogoTexture = null;

		public static Camera MainCamera = null;

		public static bool isBeingSpied = false;

		public static bool hideAllVisuals = false;

		public static Vector2 ScreenSize = new Vector2((float)Screen.width, (float)Screen.height);

		public static class Hooks
		{
			public static DumbHook updateGroupLabels_hook;

			public static DumbHook isMemberOfSameGroupAs_hook;

			public static DumbHook ReceiveTakeScreenshot_hook;

			public static DumbHook updateRemotePlayerAvatars_hook;

			public static DumbHook GetHwids_hook;

			public static DumbHook raycast_hook;

			public static DumbHook fire_hook;

			public static DumbHook CaptureAttackInputs_hook;
		}
	}
}
