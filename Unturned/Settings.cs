using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

namespace Unturned
{
	public class Settings
	{
		public Settings.AimOptions Aim = new Settings.AimOptions();

		public Settings.MiscOptions Misc = new Settings.MiscOptions();

		public Settings.VisualOptions PlayerVisuals = new Settings.VisualOptions();

		public Settings.VisualOptions ZombieVisuals = new Settings.VisualOptions();

		public Settings.VisualOptions VehicleVisuals = new Settings.VisualOptions();

		public Settings.VisualOptions ItemVisuals = new Settings.VisualOptions();

		public class CategorySettings<T>
		{
			public void SetEnabled(bool enabled, T category)
			{
				if (enabled)
				{
					this.EnableCategory(category);
					return;
				}
				this.DisableCategory(category);
			}

			public void EnableCategory(T category)
			{
				if (!this.IsEnabled(category))
				{
					this.Categories.Add(category);
				}
			}

			public void DisableCategory(T category)
			{
				if (this.IsEnabled(category))
				{
					this.Categories.Remove(category);
				}
			}

			public bool IsEnabled(T category)
			{
				return this.Categories.Contains(category);
			}

			private HashSet<T> Categories = new HashSet<T>();
		}

		public enum EAimbotFilterMode
		{
			Crosshair,
			Player
		}

		public enum ETargetBone
		{
			Body,
			Head,
			Best
		}

		public enum EVehicleFlyMode
		{
			Mouse,
			Keyboard
		}

		public class AimOptions
		{
			// (get) Token: 0x060000A0 RID: 160 RVA: 0x00051C3F File Offset: 0x0004FE3F
			public bool BestBone
			{
				get
				{
					return this.TargetBone == Settings.ETargetBone.Best;
				}
			}

			public bool Aimbot;

			public bool Silent;

			public bool MagicHits;

			public KeyCode AimKey = ControlsSettings.secondary;

			public bool UseAimFov = true;

			public bool Prediction = true;

			public bool KeepTarget = true;

			public bool AutoFire;

			public int AimFov = 60;

			public float Smoothing = 20f;

			public bool VisibilityCheck = true;

			public bool TargetZombies = true;

			public bool AutoTargetSwap = true;

			public Settings.EAimbotFilterMode FilterMode;

			public Settings.ETargetBone TargetBone = Settings.ETargetBone.Best;

			public bool PrioritizeHead;
		}

		public class VisualOptions
		{
			public bool IsWhitelisted(string name)
			{
				if (this.ItemWhiteList.Count > 0)
				{
					foreach (string text in this.ItemWhiteList)
					{
						if (name.ToLower().Contains(text.ToLower()))
						{
							return true;
						}
					}
					return false;
				}
				return false;
			}

			public bool IsBlacklisted(string name)
			{
				if (this.ItemBlackList.Count > 0)
				{
					foreach (string text in this.ItemBlackList)
					{
						if (name.ToLower().Contains(text.ToLower()))
						{
							return true;
						}
					}
					return false;
				}
				return false;
			}

			public bool Enabled = true;

			public int DistanceLimit = 500;

			public bool Glow;

			public bool HeadAngle;

			public bool HeadCircle;

			public bool Box = true;

			public bool ItemInHands = true;

			public bool Snapline;

			public bool ShowFriends;

			public bool Name = true;

			public bool TypeName;

			public bool Distance = true;

			public bool ShowDead;

			public bool ShowLocked;

			public bool OnlyShowWhitelisted;

			public bool HoverIcons = true;

			public Settings.CategorySettings<EItemCategory> ItemCategories = new Settings.CategorySettings<EItemCategory>();

			public List<string> ItemWhiteList = new List<string>();

			public List<string> ItemBlackList = new List<string>();

			public KeyCode ToggleItemVisualsKey = KeyCode.Delete;
		}

		public class MiscOptions
		{
			public bool CustomHitsound;

			public EHitSound CustomHitsoundType = EHitSound.CallOfDuty;

			public bool VehicleFly;

			public Settings.EVehicleFlyMode VehicleFlyMode;

			public bool Crosshair;

			public bool ForceHitmarkers;

			public bool ForceThirdPerson;

			public bool StaticWeapon;

			public bool LootThroughWalls;

			public bool ForceMap;

			public bool ShowPlayersOnMap;

			public bool CounterSpyScreenshots = true;
		}
	}
}
