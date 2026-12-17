using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using HighlightingSystem;
using SDG.Unturned;
using Tarkov;
using UnityEngine;

namespace Unturned
{
	public class Main : MonoBehaviour
	{
		[DllImport("kernel32.dll")]
		private static extern bool AllocConsole();

		private void UpdateLoop()
		{
			for (;;)
			{
				try
				{
					if (G.InGame)
					{
						if (Provider.clients != null && Provider.clients.Count != G.LastPlayerCount)
						{
							G.LastPlayerCount = Provider.clients.Count;
							List<ObjectWrapper> list = new List<ObjectWrapper>();
							foreach (SteamPlayer steamPlayer in Provider.clients)
							{
								if (((steamPlayer != null) ? steamPlayer.player : null) != null && !steamPlayer.player.channel.IsLocalPlayer)
								{
									list.Add(new ObjectWrapper(steamPlayer));
								}
							}
							G.Players = list;
						}
						if (G.ShouldUpdate)
						{
							if (ZombieManager.regions != null)
							{
								List<ObjectWrapper> list2 = new List<ObjectWrapper>();
								foreach (ZombieRegion zombieRegion in ZombieManager.regions)
								{
									if (zombieRegion != null && zombieRegion.zombies != null)
									{
										foreach (Zombie zombie in zombieRegion.zombies)
										{
											if (!(zombie == null))
											{
												list2.Add(new ObjectWrapper(zombie));
											}
										}
									}
								}
								G.Zombies = list2;
							}
							if (ItemManager.regions != null)
							{
								List<ObjectWrapper> list3 = new List<ObjectWrapper>();
								ItemRegion[,] regions2 = ItemManager.regions;
								int i = regions2.GetUpperBound(0);
								int upperBound = regions2.GetUpperBound(1);
								for (int j = regions2.GetLowerBound(0); j <= i; j++)
								{
									for (int k = regions2.GetLowerBound(1); k <= upperBound; k++)
									{
										ItemRegion itemRegion = regions2[j, k];
										if (itemRegion != null && itemRegion.items != null)
										{
											foreach (ItemDrop itemDrop in itemRegion.drops)
											{
												if (itemDrop != null && !(itemDrop.interactableItem == null))
												{
													list3.Add(new ObjectWrapper(itemDrop.interactableItem));
												}
											}
										}
									}
								}
								G.Items = list3;
							}
							if (VehicleManager.vehicles != null)
							{
								List<ObjectWrapper> list4 = new List<ObjectWrapper>();
								foreach (InteractableVehicle interactableVehicle in VehicleManager.vehicles)
								{
									if (!(interactableVehicle == null))
									{
										list4.Add(new ObjectWrapper(interactableVehicle));
									}
								}
								G.Vehicles = list4;
							}
						}
					}
					else
					{
						G.LastPlayerCount = -1;
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.ToString());
				}
				Thread.Sleep(10);
			}
		}

		private void Start()
		{
			AssetBundle assetBundle = AssetBundle.LoadFromMemory(AssetBundleRaw.rawData);
			G.UISkin = assetBundle.LoadAsset<GUISkin>("GUISkin.guiskin");
			G.Hitsounds[0] = assetBundle.LoadAsset<AudioClip>("hitsound_csgo.mp3");
			G.Hitsounds[1] = assetBundle.LoadAsset<AudioClip>("hitsound_cod.mp3");
			G.Hitsounds[2] = assetBundle.LoadAsset<AudioClip>("hitsound_minecraft.mp3");
			G.Hitsounds[3] = assetBundle.LoadAsset<AudioClip>("hitsound_rust.mp3");
			G.Hitsounds[4] = assetBundle.LoadAsset<AudioClip>("hitsound_unturned.mp3");
			G.CategoryIcons[0] = assetBundle.LoadAsset<Texture2D>("base_icon.png");
			G.CategoryIcons[1] = assetBundle.LoadAsset<Texture2D>("tools_icon.png");
			G.CategoryIcons[2] = assetBundle.LoadAsset<Texture2D>("crafting_icon.png");
			G.CategoryIcons[3] = assetBundle.LoadAsset<Texture2D>("melee_icon.png");
			G.CategoryIcons[4] = assetBundle.LoadAsset<Texture2D>("throwable_icon.png");
			G.CategoryIcons[5] = assetBundle.LoadAsset<Texture2D>("weapons_icon.png");
			G.CategoryIcons[6] = assetBundle.LoadAsset<Texture2D>("clothes_icon.png");
			G.CategoryIcons[7] = assetBundle.LoadAsset<Texture2D>("equipment_icon.png");
			G.CategoryIcons[8] = assetBundle.LoadAsset<Texture2D>("ammo_icon.png");
			G.CategoryIcons[9] = assetBundle.LoadAsset<Texture2D>("attachments_icon.png");
			G.CategoryIcons[10] = assetBundle.LoadAsset<Texture2D>("medical_icon.png");
			G.CategoryIcons[11] = assetBundle.LoadAsset<Texture2D>("provision_icon.png");
			G.CategoryIcons[12] = assetBundle.LoadAsset<Texture2D>("noncategorized_icon.png");
			G.LogoTexture = assetBundle.LoadAsset<Texture2D>("Logo.png");
			try
			{
				G.Hooks.updateRemotePlayerAvatars_hook = new DumbHook(typeof(PlayerDashboardInformationUI).GetMethod("updateRemotePlayerAvatars", BindingFlags.Static | BindingFlags.NonPublic), typeof(MiscManager).GetMethod("updateRemotePlayerAvatars_hook", BindingFlags.Static | BindingFlags.Public));
				G.Hooks.ReceiveTakeScreenshot_hook = new DumbHook(typeof(Player).GetMethod("ReceiveTakeScreenshot", BindingFlags.Instance | BindingFlags.Public), typeof(MiscManager).GetMethod("ReceiveTakeScreenshot_hook", BindingFlags.Instance | BindingFlags.Public));
				G.Hooks.GetHwids_hook = new DumbHook(typeof(LocalHwid).GetMethod("GetHwids", BindingFlags.Static | BindingFlags.Public), typeof(MiscManager).GetMethod("GetHwids_hook", BindingFlags.Static | BindingFlags.Public));
				G.Hooks.raycast_hook = new DumbHook(typeof(DamageTool).GetMethod("raycast", BindingFlags.Static | BindingFlags.Public, null, new Type[]
				{
					typeof(Ray),
					typeof(float),
					typeof(int),
					typeof(Player)
				}, null), typeof(AimManager).GetMethod("raycast_hook", BindingFlags.Static | BindingFlags.Public));
				G.Hooks.fire_hook = new DumbHook(typeof(UseableGun).GetMethod("fire", BindingFlags.Instance | BindingFlags.NonPublic), typeof(AimManager).GetMethod("fire_hook", BindingFlags.Instance | BindingFlags.Public));
				G.Hooks.CaptureAttackInputs_hook = new DumbHook(typeof(PlayerEquipment).GetMethod("CaptureAttackInputs", BindingFlags.Instance | BindingFlags.NonPublic), typeof(AimManager).GetMethod("CaptureAttackInputs_hook", BindingFlags.Instance | BindingFlags.Public));
			}
			catch (Exception ex)
			{
				Console.WriteLine("exception while doing hooks:\n" + ex.ToString());
			}
			Main.UpdateThread = new Thread(new ThreadStart(this.UpdateLoop));
			Main.UpdateThread.Priority = global::System.Threading.ThreadPriority.BelowNormal;
			Main.UpdateThread.Start();
		}

		private void DrawVisualsGrouped(List<ObjectWrapper> list, Settings.VisualOptions options)
		{
			foreach (ObjectWrapper objectWrapper in list)
			{
				if (!DrawingManager.DrawVisuals(objectWrapper, options))
				{
					objectWrapper.DisableGlow();
				}
			}
		}

		private void DisableGlowOnGroup(List<ObjectWrapper> list)
		{
			foreach (ObjectWrapper objectWrapper in list)
			{
				if (objectWrapper != null && objectWrapper.IsValid())
				{
					Highlighter component = objectWrapper.GameObject.GetComponent<Highlighter>();
					if (component != null)
					{
						component.ConstantOffImmediate();
					}
				}
			}
		}

		private void CheckDisableGlow()
		{
			if (Main.DisablePlayerGlow)
			{
				this.DisableGlowOnGroup(G.Players);
				Main.DisablePlayerGlow = false;
			}
			if (Main.DisableZombieGlow)
			{
				this.DisableGlowOnGroup(G.Zombies);
				Main.DisableZombieGlow = false;
			}
			if (Main.DisableItemGlow)
			{
				this.DisableGlowOnGroup(G.Items);
				Main.DisableItemGlow = false;
			}
			if (Main.DisableVehicleGlow)
			{
				this.DisableGlowOnGroup(G.Vehicles);
				Main.DisableVehicleGlow = false;
			}
		}

		private void OnGUI()
		{
			if (G.MainCamera == null)
			{
				G.MainCamera = Camera.main;
			}
			if (G.InGame)
			{
				if (!G.BeingSpied)
				{
					if (G.Settings.PlayerVisuals.Enabled)
					{
						this.DrawVisualsGrouped(G.Players, G.Settings.PlayerVisuals);
						if (G.Settings.PlayerVisuals.Glow)
						{
							Main.DisablePlayerGlow = true;
						}
					}
					else if (Main.DisablePlayerGlow)
					{
						this.DisableGlowOnGroup(G.Players);
						Main.DisablePlayerGlow = false;
					}
					if (G.Settings.ZombieVisuals.Enabled)
					{
						this.DrawVisualsGrouped(G.Zombies, G.Settings.ZombieVisuals);
						if (G.Settings.ZombieVisuals.Glow)
						{
							Main.DisableZombieGlow = true;
						}
					}
					else if (Main.DisableZombieGlow)
					{
						this.DisableGlowOnGroup(G.Zombies);
						Main.DisableZombieGlow = false;
					}
					if (G.Settings.ItemVisuals.Enabled)
					{
						this.DrawVisualsGrouped(G.Items, G.Settings.ItemVisuals);
						if (G.Settings.ItemVisuals.Glow)
						{
							Main.DisableItemGlow = true;
						}
					}
					else if (Main.DisableItemGlow)
					{
						this.DisableGlowOnGroup(G.Items);
						Main.DisableItemGlow = false;
					}
					if (G.Settings.VehicleVisuals.Enabled)
					{
						this.DrawVisualsGrouped(G.Vehicles, G.Settings.VehicleVisuals);
						if (G.Settings.VehicleVisuals.Glow)
						{
							Main.DisableVehicleGlow = true;
							return;
						}
					}
					else if (Main.DisableVehicleGlow)
					{
						this.DisableGlowOnGroup(G.Vehicles);
						Main.DisableVehicleGlow = false;
						return;
					}
				}
				else
				{
					this.CheckDisableGlow();
				}
			}
		}

		private void Update()
		{
		}

		private static Thread UpdateThread;

		public static bool DisablePlayerGlow;

		public static bool DisableZombieGlow;

		public static bool DisableItemGlow;

		public static bool DisableVehicleGlow;
	}
}
