using System;
using UnityEngine;

namespace Unturned
{
	public class Load
	{
		public static void Start()
		{
			Load.MainObject = new GameObject();
			global::UnityEngine.Object.DontDestroyOnLoad(Load.MainObject);
			Load.MainObject.AddComponent<Main>();
			Load.MainObject.AddComponent<DrawingManager>();
			Load.MainObject.AddComponent<AimManager>();
			Load.MainObject.AddComponent<MiscManager>();
			Load.MainObject.AddComponent<UserInterface>();
		}

		private static GameObject MainObject;
	}
}
