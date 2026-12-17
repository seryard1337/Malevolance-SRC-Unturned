using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using SDG.Unturned;
using UnityEngine;

namespace Unturned
{
	public class UserInterface : MonoBehaviour
	{
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetProcAddress(long hModule, string procName);

		private void Start()
		{
			UserInterface.ConfigDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Configurations", "Unturned");
			UserInterface.CursorTexture = (Texture2D)Resources.Load("UI/Glazier_IMGUI/Cursor");
			if (UserInterface.CursorTexture == null)
			{
				Console.WriteLine("failed to load cursor texture");
			}
		}

		public static string Translate(string text)
		{
			return text;
		}

		private void OnGUI()
		{
			if (!G.BeingSpied && UserInterface.IsMenuOpen)
			{
				GUI.skin = G.UISkin;
				UserInterface.WindowRect = GUI.Window(0, UserInterface.WindowRect, new GUI.WindowFunction(UserInterface.MenuHandler), "malevolance unturned hack");
				string tip = UserInterface.currentTooltip.Tip;
				Vector2 position = UserInterface.currentTooltip.Position;
				if (!string.IsNullOrEmpty(tip))
				{
					new GUIStyle(GUI.skin.label);
					Vector2 vector = GUI.skin.label.CalcSize(new GUIContent(tip));
					Rect rect = new Rect(UserInterface.WindowRect.x + position.x + 15f, UserInterface.WindowRect.y + position.y + 15f, vector.x + 10f, vector.y + 10f);
					GUIStyle guistyle = new GUIStyle(GUI.skin.box);
					guistyle.alignment = TextAnchor.MiddleLeft;
					guistyle.padding = new RectOffset(5, 5, 5, 5);
					guistyle.fontSize = 12;
					GUI.Window(1, rect, delegate(int id)
					{
					}, tip, guistyle);
				}
				GUI.depth = -2;
				Rect rect2 = new Rect(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y, 20f, 20f);
				if (rect2.position.x >= UserInterface.WindowRect.position.x && rect2.position.x <= UserInterface.WindowRect.position.x + UserInterface.WindowRect.width && rect2.position.y >= UserInterface.WindowRect.position.y && rect2.position.y <= UserInterface.WindowRect.position.y + UserInterface.WindowRect.height)
				{
					GUI.color = SleekCustomization.cursorColor;
					GUI.DrawTexture(rect2, UserInterface.CursorTexture);
				}
			}
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.F1))
			{
				UserInterface.IsMenuOpen = !UserInterface.IsMenuOpen;
			}
			if (Input.GetKeyDown(G.Settings.ItemVisuals.ToggleItemVisualsKey))
			{
				G.Settings.ItemVisuals.Enabled = !G.Settings.ItemVisuals.Enabled;
			}
		}

		private static void Hotkey(ref KeyCode key, string label)
		{
			if (!UserInterface.toggles.ContainsKey(label))
			{
				UserInterface.toggles.Add(label, false);
			}
			if (UserInterface.toggles[label])
			{
				GUILayout.Label(UserInterface.Translate("press a key..."), Array.Empty<GUILayoutOption>());
				foreach (object obj in Enum.GetValues(typeof(KeyCode)))
				{
					KeyCode keyCode = (KeyCode)obj;
					if (Input.GetKeyDown(keyCode))
					{
						UserInterface.toggles[label] = false;
						key = keyCode;
					}
				}
				return;
			}
			if (GUILayout.Button(label + key.ToString().ToLower(), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			}) && !UserInterface.toggles.ContainsValue(true))
			{
				UserInterface.toggles[label] = true;
			}
		}

		private static void Checkbox(string label, ref bool value)
		{
			value = GUILayout.Toggle(value, label, new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
		}

		private static void Checkbox(string label, string tooltip, ref bool value)
		{
			Rect rect = GUILayoutUtility.GetRect(new GUIContent(label), GUI.skin.toggle, new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			value = GUI.Toggle(rect, value, new GUIContent(label, tooltip));
			if (Event.current.type == EventType.Repaint && rect.Contains(Event.current.mousePosition))
			{
				UserInterface.currentTooltip.Tip = tooltip;
				UserInterface.currentTooltip.Position = Event.current.mousePosition;
				UserInterface.currentTooltip.MouseOverAnything = true;
			}
		}

		private static void Slider(string label, ref float value, float min, float max)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			value = GUILayout.HorizontalSlider(value, min, max, new GUILayoutOption[] { GUILayout.Width(200f) });
			GUILayout.Space(8f);
			GUILayout.Label(label, new GUILayoutOption[] { GUILayout.Width(200f) });
			GUILayout.EndHorizontal();
		}

		private static void Slider(string label, ref int value, int min, int max)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			value = (int)GUILayout.HorizontalSlider((float)value, (float)min, (float)max, new GUILayoutOption[] { GUILayout.Width(200f) });
			GUILayout.Space(8f);
			GUILayout.Label(label, new GUILayoutOption[] { GUILayout.Width(200f) });
			GUILayout.EndHorizontal();
		}

		public static void IterateEnum<T>(ref T value, int max = -1) where T : Enum
		{
			if (max == -1)
			{
				max = Enum.GetValues(typeof(T)).Length;
			}
			int num = (int)((object)value);
			num++;
			value = (T)((object)num);
			if ((int)((object)value) >= max)
			{
				value = (T)((object)0);
			}
		}

		private static void EnumIterator<T>(string label, ref T value, int max = -1) where T : Enum
		{
			if (GUILayout.Button(label, new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			}))
			{
				UserInterface.IterateEnum<T>(ref value, max);
			}
		}

		private static void DisplayAimPage()
		{
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("general"), new GUILayoutOption[] { GUILayout.Width(100f) });
			UserInterface.Checkbox(UserInterface.Translate("aimbot"), ref G.Settings.Aim.Aimbot);
			if (G.Settings.Aim.Aimbot)
			{
				UserInterface.Checkbox(UserInterface.Translate("silent"), UserInterface.Translate("automatically redirects bullets to targets."), ref G.Settings.Aim.Silent);
				if (!G.Settings.Aim.Silent)
				{
					UserInterface.Slider(UserInterface.Translate("aim smoothing") + " " + ((int)G.Settings.Aim.Smoothing).ToString(), ref G.Settings.Aim.Smoothing, 1f, 100f);
				}
				else
				{
					UserInterface.Checkbox(UserInterface.Translate("magic hits"), UserInterface.Translate("automatically teleports hits to target, if possible."), ref G.Settings.Aim.MagicHits);
				}
				UserInterface.Hotkey(ref G.Settings.Aim.AimKey, UserInterface.Translate("aim hotkey") + ": ");
				UserInterface.EnumIterator<Settings.ETargetBone>(UserInterface.Translate("target bone") + ": " + UserInterface.Translate(G.Settings.Aim.TargetBone.ToString().ToLower()), ref G.Settings.Aim.TargetBone, -1);
				if (G.Settings.Aim.VisibilityCheck && G.Settings.Aim.BestBone)
				{
					UserInterface.Checkbox(UserInterface.Translate("prioritize head"), UserInterface.Translate("the settings you have selected will target the bone that is visible first.\nthis option will focus the head first if it is visible."), ref G.Settings.Aim.PrioritizeHead);
				}
				UserInterface.Checkbox(UserInterface.Translate("prediction"), UserInterface.Translate("aimbot will automatically predict where to aim based off of target speed and gravity."), ref G.Settings.Aim.Prediction);
				UserInterface.Checkbox(UserInterface.Translate("auto fire"), UserInterface.Translate("automatically fire at locked targets when they are able to be hit using the currently configured settings."), ref G.Settings.Aim.AutoFire);
				GUILayout.Space(5f);
				GUILayout.EndVertical();
				GUILayout.Space(10f);
				GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
				GUILayout.Label(UserInterface.Translate("filtering"), new GUILayoutOption[] { GUILayout.Width(100f) });
				UserInterface.Checkbox(UserInterface.Translate("keep target"), UserInterface.Translate("when enabled, the target will not change once selected."), ref G.Settings.Aim.KeepTarget);
				UserInterface.Checkbox(UserInterface.Translate("use aim radius"), UserInterface.Translate("use a circle to select targets manually (targets outside of the circle's radius are ignored)."), ref G.Settings.Aim.UseAimFov);
				if (G.Settings.Aim.UseAimFov)
				{
					UserInterface.Slider(UserInterface.Translate("aim radius") + " " + G.Settings.Aim.AimFov.ToString(), ref G.Settings.Aim.AimFov, 10, 500);
				}
				UserInterface.Checkbox(UserInterface.Translate("target zombies"), UserInterface.Translate("allow targetting of zombies."), ref G.Settings.Aim.TargetZombies);
				UserInterface.Checkbox(UserInterface.Translate("swap after kill"), UserInterface.Translate("when enabled, aimbot will automatically swap to the next best target if they die."), ref G.Settings.Aim.AutoTargetSwap);
				UserInterface.EnumIterator<Settings.EAimbotFilterMode>(UserInterface.Translate("closest to ") + UserInterface.Translate(G.Settings.Aim.FilterMode.ToString().ToLower()), ref G.Settings.Aim.FilterMode, -1);
				UserInterface.Checkbox(UserInterface.Translate("visibility check"), UserInterface.Translate("when enabled, aimbot will check if the target is visible before targetting."), ref G.Settings.Aim.VisibilityCheck);
				GUILayout.Button(UserInterface.Translate("remove all friends"), new GUILayoutOption[]
				{
					GUILayout.MinWidth(150f),
					GUILayout.ExpandWidth(false)
				});
			}
			GUILayout.Space(5f);
			GUILayout.EndVertical();
		}

		private static void DisplayPlayerVisualSettings()
		{
			G.Settings.PlayerVisuals.Enabled = GUILayout.Toggle(G.Settings.PlayerVisuals.Enabled, UserInterface.Translate("enabled"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			UserInterface.Slider(UserInterface.Translate("max distance") + " " + G.Settings.PlayerVisuals.DistanceLimit.ToString(), ref G.Settings.PlayerVisuals.DistanceLimit, 5, 5000);
			G.Settings.PlayerVisuals.Box = GUILayout.Toggle(G.Settings.PlayerVisuals.Box, UserInterface.Translate("box"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.Glow = GUILayout.Toggle(G.Settings.PlayerVisuals.Glow, UserInterface.Translate("glow"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.HeadCircle = GUILayout.Toggle(G.Settings.PlayerVisuals.HeadCircle, UserInterface.Translate("head circle"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.HeadAngle = GUILayout.Toggle(G.Settings.PlayerVisuals.HeadAngle, UserInterface.Translate("look angle"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.Name = GUILayout.Toggle(G.Settings.PlayerVisuals.Name, UserInterface.Translate("steam name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.TypeName = GUILayout.Toggle(G.Settings.PlayerVisuals.TypeName, UserInterface.Translate("character name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.ItemInHands = GUILayout.Toggle(G.Settings.PlayerVisuals.ItemInHands, UserInterface.Translate("item in hands"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.Snapline = GUILayout.Toggle(G.Settings.PlayerVisuals.Snapline, UserInterface.Translate("snapline"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.Distance = GUILayout.Toggle(G.Settings.PlayerVisuals.Distance, UserInterface.Translate("distance"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.ShowDead = GUILayout.Toggle(G.Settings.PlayerVisuals.ShowDead, UserInterface.Translate("show dead"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.PlayerVisuals.ShowFriends = GUILayout.Toggle(G.Settings.PlayerVisuals.ShowFriends, UserInterface.Translate("show friends"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
		}

		private static void DisplayZombieVisualsettings()
		{
			G.Settings.ZombieVisuals.Enabled = GUILayout.Toggle(G.Settings.ZombieVisuals.Enabled, UserInterface.Translate("enabled"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			UserInterface.Slider(UserInterface.Translate("max distance") + " " + G.Settings.ZombieVisuals.DistanceLimit.ToString(), ref G.Settings.ZombieVisuals.DistanceLimit, 5, 500);
			G.Settings.ZombieVisuals.Box = GUILayout.Toggle(G.Settings.ZombieVisuals.Box, UserInterface.Translate("box"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.Glow = GUILayout.Toggle(G.Settings.ZombieVisuals.Glow, UserInterface.Translate("glow"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.HeadCircle = GUILayout.Toggle(G.Settings.ZombieVisuals.HeadCircle, UserInterface.Translate("head circle"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.HeadAngle = GUILayout.Toggle(G.Settings.ZombieVisuals.HeadAngle, UserInterface.Translate("look angle"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.Name = GUILayout.Toggle(G.Settings.ZombieVisuals.Name, UserInterface.Translate("name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.TypeName = GUILayout.Toggle(G.Settings.ZombieVisuals.TypeName, UserInterface.Translate("type name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.Snapline = GUILayout.Toggle(G.Settings.ZombieVisuals.Snapline, UserInterface.Translate("snapline"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.Distance = GUILayout.Toggle(G.Settings.ZombieVisuals.Distance, UserInterface.Translate("distance"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ZombieVisuals.ShowDead = GUILayout.Toggle(G.Settings.ZombieVisuals.ShowDead, UserInterface.Translate("show dead"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
		}

		private static void DisplayVehicleVisualsettings()
		{
			G.Settings.VehicleVisuals.Enabled = GUILayout.Toggle(G.Settings.VehicleVisuals.Enabled, UserInterface.Translate("enabled"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			UserInterface.Slider(UserInterface.Translate("max distance") + " " + G.Settings.VehicleVisuals.DistanceLimit.ToString(), ref G.Settings.VehicleVisuals.DistanceLimit, 5, 5000);
			G.Settings.VehicleVisuals.Glow = GUILayout.Toggle(G.Settings.VehicleVisuals.Glow, UserInterface.Translate("glow"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.VehicleVisuals.Name = GUILayout.Toggle(G.Settings.VehicleVisuals.Name, UserInterface.Translate("name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.VehicleVisuals.TypeName = GUILayout.Toggle(G.Settings.VehicleVisuals.TypeName, UserInterface.Translate("type name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.VehicleVisuals.Snapline = GUILayout.Toggle(G.Settings.VehicleVisuals.Snapline, UserInterface.Translate("snapline"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.VehicleVisuals.Distance = GUILayout.Toggle(G.Settings.VehicleVisuals.Distance, UserInterface.Translate("distance"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.VehicleVisuals.ShowDead = GUILayout.Toggle(G.Settings.VehicleVisuals.ShowDead, UserInterface.Translate("show dead"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.VehicleVisuals.ShowLocked = GUILayout.Toggle(G.Settings.VehicleVisuals.ShowLocked, UserInterface.Translate("show locked"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
		}

		private static void DisplayItemVisualSettings()
		{
			G.Settings.ItemVisuals.Enabled = GUILayout.Toggle(G.Settings.ItemVisuals.Enabled, UserInterface.Translate("enabled"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			UserInterface.Hotkey(ref G.Settings.ItemVisuals.ToggleItemVisualsKey, UserInterface.Translate("toggle hotkey") + ":");
			UserInterface.Slider(UserInterface.Translate("max distance") + " " + G.Settings.ItemVisuals.DistanceLimit.ToString(), ref G.Settings.ItemVisuals.DistanceLimit, 5, 500);
			G.Settings.ItemVisuals.Glow = GUILayout.Toggle(G.Settings.ItemVisuals.Glow, UserInterface.Translate("glow"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ItemVisuals.Name = GUILayout.Toggle(G.Settings.ItemVisuals.Name, UserInterface.Translate("name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ItemVisuals.HoverIcons = GUILayout.Toggle(G.Settings.ItemVisuals.HoverIcons, UserInterface.Translate("hover icons"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ItemVisuals.TypeName = GUILayout.Toggle(G.Settings.ItemVisuals.TypeName, UserInterface.Translate("type name"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ItemVisuals.Distance = GUILayout.Toggle(G.Settings.ItemVisuals.Distance, UserInterface.Translate("distance"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.ItemVisuals.OnlyShowWhitelisted = GUILayout.Toggle(G.Settings.ItemVisuals.OnlyShowWhitelisted, UserInterface.Translate("only show whitelisted"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			if (!G.Settings.ItemVisuals.OnlyShowWhitelisted)
			{
				GUILayout.Label(UserInterface.Translate("categories") + ":", Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.BeginVertical(new GUILayoutOption[] { GUILayout.Width(200f) });
				UserInterface.ScrollPositionSub4 = GUILayout.BeginScrollView(UserInterface.ScrollPositionSub4, new GUILayoutOption[] { GUILayout.Height(200f) });
				foreach (object obj in Enum.GetValues(typeof(EItemCategory)))
				{
					EItemCategory eitemCategory = (EItemCategory)obj;
					GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
					if (GUILayout.Toggle(G.Settings.ItemVisuals.ItemCategories.IsEnabled(eitemCategory), UserInterface.Translate(eitemCategory.ToString().ToLower()), Array.Empty<GUILayoutOption>()))
					{
						G.Settings.ItemVisuals.ItemCategories.EnableCategory(eitemCategory);
					}
					else
					{
						G.Settings.ItemVisuals.ItemCategories.DisableCategory(eitemCategory);
					}
					GUILayout.EndHorizontal();
				}
				GUILayout.EndScrollView();
				GUILayout.EndVertical();
				GUILayout.EndHorizontal();
			}
			GUILayout.Label(UserInterface.Translate("text") + ":", Array.Empty<GUILayoutOption>());
			UserInterface.CurrentWhiteBlackListInput = GUILayout.TextField(UserInterface.CurrentWhiteBlackListInput, 15, new GUILayoutOption[] { GUILayout.Width(200f) });
			if (GUILayout.Button(UserInterface.Translate("add to whitelist"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			}) && UserInterface.CurrentWhiteBlackListInput != "")
			{
				G.Settings.ItemVisuals.ItemWhiteList.Add(UserInterface.CurrentWhiteBlackListInput);
				UserInterface.CurrentWhiteBlackListInput = "";
			}
			if (GUILayout.Button(UserInterface.Translate("add to blacklist"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			}) && UserInterface.CurrentWhiteBlackListInput != "")
			{
				G.Settings.ItemVisuals.ItemBlackList.Add(UserInterface.CurrentWhiteBlackListInput);
				UserInterface.CurrentWhiteBlackListInput = "";
			}
			string text = "";
			GUILayout.Label(UserInterface.Translate("whitelist") + ":", Array.Empty<GUILayoutOption>());
			GUILayout.BeginVertical(new GUILayoutOption[] { GUILayout.Width(200f) });
			UserInterface.ScrollPositionSub1 = GUILayout.BeginScrollView(UserInterface.ScrollPositionSub1, new GUILayoutOption[] { GUILayout.Height(Mathf.Min((float)G.Settings.ItemVisuals.ItemWhiteList.Count * 20f, 200f)) });
			foreach (string text2 in G.Settings.ItemVisuals.ItemWhiteList)
			{
				if (GUILayout.Button("\"" + text2 + "\"", Array.Empty<GUILayoutOption>()))
				{
					text = text2;
				}
			}
			if (text != "")
			{
				G.Settings.ItemVisuals.ItemWhiteList.Remove(text);
			}
			GUILayout.EndScrollView();
			GUILayout.EndVertical();
			GUILayout.Label(UserInterface.Translate("blacklist") + ":", Array.Empty<GUILayoutOption>());
			GUILayout.BeginVertical(new GUILayoutOption[] { GUILayout.Width(200f) });
			UserInterface.ScrollPositionSub2 = GUILayout.BeginScrollView(UserInterface.ScrollPositionSub2, new GUILayoutOption[] { GUILayout.Height(Mathf.Min((float)G.Settings.ItemVisuals.ItemBlackList.Count * 20f, 200f)) });
			foreach (string text3 in G.Settings.ItemVisuals.ItemBlackList)
			{
				if (GUILayout.Button("\"" + text3 + "\"", Array.Empty<GUILayoutOption>()))
				{
					text = text3;
				}
			}
			if (text != "")
			{
				G.Settings.ItemVisuals.ItemBlackList.Remove(text);
			}
			GUILayout.EndScrollView();
			GUILayout.EndVertical();
		}

		private static void DisplayVisualsPage()
		{
			UserInterface.ScrollPosition = GUILayout.BeginScrollView(UserInterface.ScrollPosition, Array.Empty<GUILayoutOption>());
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("players"), new GUILayoutOption[] { GUILayout.Width(100f) });
			UserInterface.DisplayPlayerVisualSettings();
			GUILayout.EndVertical();
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("zombies"), new GUILayoutOption[] { GUILayout.Width(100f) });
			UserInterface.DisplayZombieVisualsettings();
			GUILayout.EndVertical();
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("vehicles"), new GUILayoutOption[] { GUILayout.Width(100f) });
			UserInterface.DisplayVehicleVisualsettings();
			GUILayout.EndVertical();
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("items"), new GUILayoutOption[] { GUILayout.Width(100f) });
			UserInterface.DisplayItemVisualSettings();
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		}

		private static void DisplayMiscPage()
		{
			UserInterface.ScrollPositionSub3 = GUILayout.BeginScrollView(UserInterface.ScrollPositionSub3, Array.Empty<GUILayoutOption>());
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("draw"), Array.Empty<GUILayoutOption>());
			G.Settings.Misc.Crosshair = GUILayout.Toggle(G.Settings.Misc.Crosshair, UserInterface.Translate("crosshair"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			GUILayout.EndVertical();
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("weapon"), Array.Empty<GUILayoutOption>());
			G.Settings.Misc.StaticWeapon = GUILayout.Toggle(G.Settings.Misc.StaticWeapon, UserInterface.Translate("static weapon"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			GUILayout.EndVertical();
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("server"), Array.Empty<GUILayoutOption>());
			G.Settings.Misc.ForceThirdPerson = GUILayout.Toggle(G.Settings.Misc.ForceThirdPerson, UserInterface.Translate("force third person"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.Misc.ForceHitmarkers = GUILayout.Toggle(G.Settings.Misc.ForceHitmarkers, UserInterface.Translate("force hitmarkers"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.Misc.ForceMap = GUILayout.Toggle(G.Settings.Misc.ForceMap, UserInterface.Translate("force map"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			GUILayout.EndVertical();
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("misc"), Array.Empty<GUILayoutOption>());
			G.Settings.Misc.LootThroughWalls = GUILayout.Toggle(G.Settings.Misc.LootThroughWalls, UserInterface.Translate("loot through walls"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			G.Settings.Misc.ShowPlayersOnMap = GUILayout.Toggle(G.Settings.Misc.ShowPlayersOnMap, UserInterface.Translate("show players on map"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			});
			if (G.Settings.Misc.VehicleFly)
			{
				UserInterface.EnumIterator<Settings.EVehicleFlyMode>(G.Settings.Misc.VehicleFlyMode.ToString().ToLower() + " pitch/roll", ref G.Settings.Misc.VehicleFlyMode, -1);
			}
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		}

		private static void MenuHandler(int WindowId)
		{
			if (Event.current.type == EventType.Repaint)
			{
				UserInterface.currentTooltip.MouseOverAnything = false;
			}
			float num = 50f;
			float num2 = GUI.skin.button.CalcHeight(new GUIContent(UserInterface.Translate("aim")), 100f);
			float num3 = (num - num2) / 2f;
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.FlexibleSpace();
			float num4 = (UserInterface.WindowRect.width - 100f) / 4f;
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			GUILayout.Space(num3);
			if (GUILayout.Button(UserInterface.Translate("aim"), new GUILayoutOption[] { GUILayout.Width(num4) }))
			{
				UserInterface.Page = UserInterface.WindowPage.AIM;
			}
			GUILayout.EndVertical();
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			GUILayout.Space(num3);
			if (GUILayout.Button(UserInterface.Translate("visuals"), new GUILayoutOption[] { GUILayout.Width(num4) }))
			{
				UserInterface.Page = UserInterface.WindowPage.VISUALS;
			}
			GUILayout.EndVertical();
			GUILayout.Label(G.LogoTexture, new GUILayoutOption[]
			{
				GUILayout.Width(num),
				GUILayout.Height(num)
			});
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			GUILayout.Space(num3);
			if (GUILayout.Button(UserInterface.Translate("misc"), new GUILayoutOption[] { GUILayout.Width(num4) }))
			{
				UserInterface.Page = UserInterface.WindowPage.MISC;
			}
			GUILayout.EndVertical();
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			GUILayout.Space(num3);
			if (GUILayout.Button(UserInterface.Translate("config"), new GUILayoutOption[] { GUILayout.Width(num4) }))
			{
				UserInterface.Page = UserInterface.WindowPage.CONFIG;
			}
			GUILayout.EndVertical();
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			GUILayout.Space(5f);
			switch (UserInterface.Page)
			{
			case UserInterface.WindowPage.AIM:
				UserInterface.DisplayAimPage();
				break;
			case UserInterface.WindowPage.VISUALS:
				UserInterface.DisplayVisualsPage();
				break;
			case UserInterface.WindowPage.MISC:
				UserInterface.DisplayMiscPage();
				break;
			case UserInterface.WindowPage.CONFIG:
				UserInterface.DisplayConfigPage();
				break;
			}
			GUI.DragWindow(new Rect(0f, 0f, UserInterface.WindowRect.width, 20f));
			if (Event.current.type == EventType.Repaint && !UserInterface.currentTooltip.MouseOverAnything)
			{
				UserInterface.currentTooltip.Clear();
			}
		}

		private static void DisplayConfigPage()
		{
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("general"), new GUILayoutOption[] { GUILayout.Width(100f) });
			GUILayout.Label(UserInterface.Translate("config name") + ":", Array.Empty<GUILayoutOption>());
			UserInterface.CurrentConfigNameInput = GUILayout.TextField(UserInterface.CurrentConfigNameInput, 15, new GUILayoutOption[] { GUILayout.Width(200f) });
			if (GUILayout.Button(UserInterface.Translate("save"), new GUILayoutOption[]
			{
				GUILayout.MinWidth(150f),
				GUILayout.ExpandWidth(false)
			}))
			{
				if (!Directory.Exists(UserInterface.ConfigDirectory))
				{
					Directory.CreateDirectory(UserInterface.ConfigDirectory);
				}
				string text = Path.Combine(UserInterface.ConfigDirectory, UserInterface.CurrentConfigNameInput + ".cfg");
				string text2 = JsonConvert.SerializeObject(G.Settings, Formatting.Indented);
				File.WriteAllText(text, text2);
			}
			GUILayout.Space(5f);
			GUILayout.EndVertical();
			GUILayout.Space(10f);
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label(UserInterface.Translate("saved configs"), Array.Empty<GUILayoutOption>());
			if (Directory.Exists(UserInterface.ConfigDirectory))
			{
				foreach (string text3 in Directory.EnumerateFiles(UserInterface.ConfigDirectory, "*", SearchOption.AllDirectories))
				{
					GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
					if (GUILayout.Button("\"" + Path.GetFileNameWithoutExtension(text3) + "\"", new GUILayoutOption[] { GUILayout.Width(250f) }))
					{
						G.Settings = JsonConvert.DeserializeObject<Settings>(File.ReadAllText(text3));
					}
					if (GUILayout.Button(UserInterface.Translate("delete"), new GUILayoutOption[] { GUILayout.Width(60f) }))
					{
						File.Delete(text3);
					}
					GUILayout.EndHorizontal();
				}
			}
			GUILayout.Space(5f);
			GUILayout.EndVertical();
		}

		private static bool IsMenuOpen = true;

		private static Rect WindowRect = new Rect(20f, 20f, 500f, 520f);

		private static UserInterface.WindowPage Page = UserInterface.WindowPage.VISUALS;

		private static Vector2 ScrollPosition = Vector2.zero;

		private static Vector2 ScrollPositionSub1;

		private static Vector2 ScrollPositionSub2;

		private static Vector2 ScrollPositionSub3;

		private static Vector2 ScrollPositionSub4;

		private static Texture2D CursorTexture = null;

		private static string ConfigDirectory = "";

		private static UserInterface.TimeLeft_prototype TimeLeft = null;

		private static UserInterface.FindTranslation_prototype FindTranslation = null;

		private const int timeLeftBufferSize = 128;

		private static byte[] timeLeftBuffer = new byte[128];

		private static Dictionary<string, bool> toggles = new Dictionary<string, bool>();

		private static UserInterface.Tooltip currentTooltip = new UserInterface.Tooltip();

		private static string CurrentWhiteBlackListInput = "";

		private static string CurrentConfigNameInput = "";

		private enum WindowPage
		{
			AIM,
			VISUALS,
			MISC,
			CONFIG
		}

		// (Invoke) Token: 0x060000BE RID: 190
		private delegate bool TimeLeft_prototype(IntPtr buffer, int size);

		// (Invoke) Token: 0x060000C2 RID: 194
		private delegate IntPtr FindTranslation_prototype(IntPtr text);

		private class Tooltip
		{
			public void Clear()
			{
				this.Tip = "";
				this.Position = new Vector2(0f, 0f);
			}

			public bool MouseOverAnything;

			public string Tip = "";

			public Vector2 Position = new Vector2(0f, 0f);
		}
	}
}
