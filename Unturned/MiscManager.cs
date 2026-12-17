using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SDG.NetPak;
using SDG.NetTransport;
using SDG.Unturned;
using UnityEngine;

namespace Unturned
{
	public class MiscManager : MonoBehaviour
	{
		private static byte[] CreateRandomHwid()
		{
			byte[] array = new byte[20];
			for (int i = 0; i < 20; i++)
			{
				array[i] = (byte)global::UnityEngine.Random.Range(0, 256);
			}
			return array;
		}

		public static byte[][] GetHwids_hook()
		{
			ulong steamID = Provider.client.m_SteamID;
			string text = steamID.ToString();
			string text2 = (steamID ^ 29359474126643UL).ToString();
			string text3 = (steamID ^ 97173491157965UL).ToString();
			return new List<byte[]>
			{
				Hash.SHA1(text),
				Hash.SHA1(text2),
				Hash.SHA1(text3)
			}.ToArray();
		}

		public void ReceiveTakeScreenshot_hook()
		{
			base.StartCoroutine(this.takeScreenshot());
		}

		private IEnumerator takeScreenshot()
		{
			if ((double)(Time.realtimeSinceStartup - MiscManager.LastSpy) < 0.5 || G.BeingSpied)
			{
				yield break;
			}
			G.BeingSpied = true;
			MiscManager.LastSpy = Time.realtimeSinceStartup;
			yield return new WaitForFixedUpdate();
			yield return new WaitForEndOfFrame();
			Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false)
			{
				name = "Screenshot_Raw",
				hideFlags = HideFlags.HideAndDontSave
			};
			texture2D.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0, false);
			Texture2D texture2D2 = new Texture2D(640, 480, TextureFormat.RGB24, false)
			{
				name = "Screenshot_Final",
				hideFlags = HideFlags.HideAndDontSave
			};
			Color[] pixels = texture2D.GetPixels();
			Color[] array = new Color[texture2D2.width * texture2D2.height];
			float num = (float)texture2D.width / (float)texture2D2.width;
			float num2 = (float)texture2D.height / (float)texture2D2.height;
			for (int i = 0; i < texture2D2.height; i++)
			{
				int num3 = (int)((float)i * num2) * texture2D.width;
				int num4 = i * texture2D2.width;
				for (int j = 0; j < texture2D2.width; j++)
				{
					int num5 = (int)((float)j * num);
					array[num4 + j] = pixels[num3 + num5];
				}
			}
			texture2D2.SetPixels(array);
			byte[] data = texture2D2.EncodeToJPG(33);
			if (data.Length < 30000)
			{
				MiscManager.SendScreenshotRelay.Invoke(((Player)(object)this).GetNetId(), ENetReliability.Reliable, delegate(NetPakWriter writer)
				{
					ushort num6 = (ushort)data.Length;
					writer.WriteUInt16(num6);
					writer.WriteBytes(data, (int)num6);
				});
			}
			yield return new WaitForFixedUpdate();
			yield return new WaitForEndOfFrame();
			G.BeingSpied = false;
			yield break;
		}

		public static void updateRemotePlayerAvatars_hook()
		{
			try
			{
				List<ISleekImage> list = typeof(PlayerDashboardInformationUI).GetField("remotePlayerImages", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) as List<ISleekImage>;
				int num = 0;
				bool areSpecStatsVisible = Player.player.look.areSpecStatsVisible;
				foreach (SteamPlayer steamPlayer in Provider.clients)
				{
					if (!(steamPlayer.model == null) && !(steamPlayer.playerID.steamID == Provider.client))
					{
						bool flag = steamPlayer.player.quests.isMemberOfSameGroupAs(Player.player);
						if (areSpecStatsVisible || flag || G.Settings.Misc.ShowPlayersOnMap)
						{
							ISleekImage sleekImage;
							if (num < list.Count)
							{
								sleekImage = list[num];
								sleekImage.IsVisible = true;
							}
							else
							{
								sleekImage = Glazier.Get().CreateImage();
								sleekImage.PositionOffset_X = -10f;
								sleekImage.PositionOffset_Y = -10f;
								sleekImage.SizeOffset_X = 20f;
								sleekImage.SizeOffset_Y = 20f;
								sleekImage.AddLabel(string.Empty, ESleekSide.RIGHT);
								(typeof(PlayerDashboardInformationUI).GetField("mapRemotePlayersContainer", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) as ISleekElement).AddChild(sleekImage);
								list.Add(sleekImage);
							}
							num++;
							Vector2 vector = (Vector2)typeof(PlayerDashboardInformationUI).GetMethod("ProjectWorldPositionToMap", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { steamPlayer.player.transform.position });
							sleekImage.PositionScale_X = vector.x;
							sleekImage.PositionScale_Y = vector.y;
							ISleekToggle sleekToggle = typeof(PlayerDashboardInformationUI).GetField("showPlayerAvatarsToggle", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) as ISleekToggle;
							ISleekToggle sleekToggle2 = typeof(PlayerDashboardInformationUI).GetField("showPlayerNamesToggle", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) as ISleekToggle;
							if (OptionsSettings.streamer || !sleekToggle.Value)
							{
								sleekImage.Texture = PlayerDashboardInformationUI.icons.load<Texture2D>("RemotePlayer");
								sleekImage.TintColor = steamPlayer.markerColor;
								sleekImage.SizeOffset_X = 4f;
								sleekImage.SizeOffset_Y = 4f;
							}
							else
							{
								sleekImage.Texture = Provider.provider.communityService.getIcon(steamPlayer.playerID.steamID, true);
								sleekImage.TintColor = Color.white;
								sleekImage.SizeOffset_X = 20f;
								sleekImage.SizeOffset_Y = 20f;
							}
							sleekImage.PositionOffset_X = sleekImage.SizeOffset_X / -2f;
							sleekImage.PositionOffset_Y = sleekImage.SizeOffset_Y / -2f;
							if (sleekToggle2.Value)
							{
								string text;
								if (flag && !string.IsNullOrEmpty(steamPlayer.playerID.nickName))
								{
									text = steamPlayer.playerID.nickName;
								}
								else
								{
									text = steamPlayer.playerID.characterName;
								}
								if (flag)
								{
									text = text + " " + UserInterface.Translate("(in group)");
								}
								sleekImage.UpdateLabel(text);
							}
							else
							{
								sleekImage.UpdateLabel(string.Empty);
							}
						}
					}
				}
				for (int i = list.Count - 1; i >= num; i--)
				{
					list[i].IsVisible = false;
				}
			}
			catch
			{
				G.Hooks.updateRemotePlayerAvatars_hook.InvokeOriginal(null);
			}
		}

		private void Start()
		{
			this.PlayerInteract_focus = typeof(PlayerInteract).GetField("focus", BindingFlags.Static | BindingFlags.NonPublic);
		}

		private void OnGUI()
		{
			if (!G.BeingSpied)
			{
				DrawingManager.DrawText(new Vector2(10f, 25f), "[END] " + UserInterface.Translate("to hide cheat"), Color.white, false, 0f, true);
				DrawingManager.DrawText(new Vector2(10f, 50f), "[F1] " + UserInterface.Translate("to hide menu"), Color.white, false, 0f, true);
				if (G.InGame && MiscManager.TargetItem != null)
				{
					DrawingManager.DrawText(G.ScreenSize / 2f + new Vector2(0f, 15f), ControlsSettings.interact.ToString() + " to grab", Color.white, true, 0f, true);
				}
			}
		}

		private void FixedUpdate()
		{
			ModeConfigData modeConfigData = Provider.modeConfigData;
			if (((modeConfigData != null) ? modeConfigData.Gameplay : null) != null)
			{
				Provider.modeConfigData.Gameplay.Timer_Exit = 0U;
			}
		}

		private void Update()
		{
			if (G.InGame)
			{
				Player player = Player.player;
				object obj;
				if (player == null)
				{
					obj = null;
				}
				else
				{
					PlayerEquipment equipment = player.equipment;
					obj = ((equipment != null) ? equipment.asset : null);
				}
				if (obj is ItemGunAsset)
				{
					ItemGunAsset itemGunAsset = Player.player.equipment.asset as ItemGunAsset;
					if (itemGunAsset != null)
					{
						if (G.Settings.Misc.StaticWeapon && !G.BeingSpied)
						{
							if (!this.SavedModifications.ContainsKey(itemGunAsset.id))
							{
								this.SavedModifications[itemGunAsset.id] = new MiscManager.SavedGunModifications(itemGunAsset);
							}
							this.SavedModifications[itemGunAsset.id].needsRestored = true;
							itemGunAsset.spreadHip = 0f;
							itemGunAsset.GetType().GetProperty("baseSpreadAngleRadians", BindingFlags.Instance | BindingFlags.Public).SetValue(itemGunAsset, 0f);
							itemGunAsset.spreadAim = 0f;
							Player.player.animator.scopeSway = Vector3.zero;
							itemGunAsset.recoilMax_x = 0f;
							itemGunAsset.recoilMax_y = 0f;
							itemGunAsset.recoilMin_x = 0f;
							itemGunAsset.recoilMin_y = 0f;
							itemGunAsset.shakeMax_x = 0f;
							itemGunAsset.shakeMax_y = 0f;
							itemGunAsset.shakeMax_z = 0f;
							itemGunAsset.shakeMin_x = 0f;
							itemGunAsset.shakeMin_y = 0f;
							itemGunAsset.shakeMin_z = 0f;
							itemGunAsset.recover_x = 0f;
							itemGunAsset.recover_y = 0f;
						}
						else if (this.SavedModifications.ContainsKey(itemGunAsset.id))
						{
							MiscManager.SavedGunModifications savedGunModifications = this.SavedModifications[itemGunAsset.id];
							if (savedGunModifications.needsRestored)
							{
								itemGunAsset.spreadHip = savedGunModifications.spreadHip;
								itemGunAsset.GetType().GetProperty("baseSpreadAngleRadians", BindingFlags.Instance | BindingFlags.Public).SetValue(itemGunAsset, savedGunModifications.baseSpreadAngleRadians);
								itemGunAsset.spreadAim = savedGunModifications.spreadAim;
								itemGunAsset.recoilMax_x = savedGunModifications.recoilMax_x;
								itemGunAsset.recoilMax_y = savedGunModifications.recoilMax_y;
								itemGunAsset.recoilMin_x = savedGunModifications.recoilMin_x;
								itemGunAsset.recoilMin_y = savedGunModifications.recoilMin_y;
								itemGunAsset.shakeMax_x = savedGunModifications.shakeMax_x;
								itemGunAsset.shakeMax_y = savedGunModifications.shakeMax_y;
								itemGunAsset.shakeMax_z = savedGunModifications.shakeMax_z;
								itemGunAsset.shakeMin_x = savedGunModifications.shakeMin_x;
								itemGunAsset.shakeMin_y = savedGunModifications.shakeMin_y;
								itemGunAsset.shakeMin_z = savedGunModifications.shakeMin_z;
								itemGunAsset.recover_x = savedGunModifications.recover_x;
								itemGunAsset.recover_y = savedGunModifications.recover_y;
								savedGunModifications.needsRestored = false;
							}
						}
					}
				}
				if (G.Settings.Misc.VehicleFly)
				{
					Player player2 = Player.player;
					InteractableVehicle interactableVehicle;
					if (player2 == null)
					{
						interactableVehicle = null;
					}
					else
					{
						PlayerMovement movement = player2.movement;
						interactableVehicle = ((movement != null) ? movement.getVehicle() : null);
					}
					InteractableVehicle interactableVehicle2 = interactableVehicle;
					if (interactableVehicle2 != null)
					{
						Rigidbody component = interactableVehicle2.GetComponent<Rigidbody>();
						if (component != null)
						{
							typeof(VehicleAsset).GetField("_hasLockMouse", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(interactableVehicle2.asset, true);
							component.constraints = RigidbodyConstraints.None;
							component.freezeRotation = false;
							component.useGravity = false;
							component.isKinematic = true;
							Transform transform = interactableVehicle2.transform;
							float num = 1f;
							if (Input.GetKey(ControlsSettings.sprint))
							{
								num = 3f;
							}
							if (Input.GetKey(ControlsSettings.up))
							{
								component.position += transform.forward * (interactableVehicle2.asset.speedMax * Time.fixedDeltaTime) * num;
							}
							if (Input.GetKey(ControlsSettings.down))
							{
								component.position -= transform.forward * (interactableVehicle2.asset.speedMax * Time.fixedDeltaTime) * num;
							}
							if (Input.GetKey(ControlsSettings.left))
							{
								transform.Rotate(0f, -2f, 0f);
							}
							if (Input.GetKey(ControlsSettings.right))
							{
								transform.Rotate(0f, 2f, 0f);
							}
							if (Input.GetKey(ControlsSettings.jump))
							{
								transform.position += new Vector3(0f, 0.2f, 0f);
							}
							if (Input.GetKey(ControlsSettings.crouch))
							{
								transform.position -= new Vector3(0f, 0.2f, 0f);
							}
							if (G.Settings.Misc.VehicleFlyMode == Settings.EVehicleFlyMode.Keyboard)
							{
								if (Input.GetKey(ControlsSettings.pitchUp))
								{
									transform.Rotate(-1.5f, 0f, 0f);
								}
								if (Input.GetKey(ControlsSettings.pitchDown))
								{
									transform.Rotate(1.5f, 0f, 0f);
								}
								if (Input.GetKey(ControlsSettings.rollLeft))
								{
									transform.Rotate(0f, 0f, 1.5f);
								}
								if (Input.GetKey(ControlsSettings.rollRight))
								{
									transform.Rotate(0f, 0f, -1.5f);
								}
							}
							else
							{
								float num2 = (float)typeof(PlayerLook).GetField("yawInputMultiplier", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Player.player.look);
								float num3 = (float)typeof(PlayerLook).GetField("pitchInputMultiplier", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Player.player.look);
								float num4 = ControlsSettings.mouseAimSensitivity * Input.GetAxis("mouse_x") * num2 * 2f;
								float num5 = ControlsSettings.mouseAimSensitivity * -Input.GetAxis("mouse_y") * num3 * 2f;
								transform.Rotate(0f, 0f, -num4);
								transform.Rotate(num5, 0f, 0f);
							}
						}
					}
				}
				if (G.Settings.Misc.ForceThirdPerson && !G.BeingSpied)
				{
					if (this.DefaultCameraMode == -1)
					{
						this.DefaultCameraMode = (int)Provider.cameraMode;
					}
					Provider.cameraMode = ECameraMode.BOTH;
				}
				else if (this.DefaultCameraMode != -1)
				{
					Provider.cameraMode = (ECameraMode)this.DefaultCameraMode;
				}
				if (G.Settings.Misc.ForceMap && !G.BeingSpied)
				{
					if (this.DefaultSatelliteValue == EDefaultValue.NotSet)
					{
						this.DefaultSatelliteValue = (Provider.modeConfigData.Gameplay.Satellite ? EDefaultValue.Enabled : EDefaultValue.Disabled);
					}
					if (this.DefaultChartValue == EDefaultValue.NotSet)
					{
						this.DefaultChartValue = (Provider.modeConfigData.Gameplay.Chart ? EDefaultValue.Enabled : EDefaultValue.Disabled);
					}
					Provider.modeConfigData.Gameplay.Satellite = true;
					Provider.modeConfigData.Gameplay.Chart = true;
				}
				else if (this.DefaultSatelliteValue != EDefaultValue.NotSet)
				{
					Provider.modeConfigData.Gameplay.Satellite = this.DefaultSatelliteValue == EDefaultValue.Enabled;
					Provider.modeConfigData.Gameplay.Chart = this.DefaultChartValue == EDefaultValue.Enabled;
				}
				if (G.Settings.Misc.ForceHitmarkers && !G.BeingSpied)
				{
					if (this.DefaultHitmarkersValue == EDefaultValue.NotSet)
					{
						this.DefaultHitmarkersValue = (Provider.modeConfigData.Gameplay.Hitmarkers ? EDefaultValue.Enabled : EDefaultValue.Disabled);
					}
					Provider.modeConfigData.Gameplay.Hitmarkers = true;
				}
				else if (this.DefaultHitmarkersValue != EDefaultValue.NotSet)
				{
					Provider.modeConfigData.Gameplay.Hitmarkers = this.DefaultHitmarkersValue == EDefaultValue.Enabled;
				}
				if (G.Settings.Misc.LootThroughWalls && Time.time > MiscManager.LastGrabTime)
				{
					ObjectWrapper objectWrapper = null;
					float num6 = 20f;
					foreach (ObjectWrapper objectWrapper2 in G.Items)
					{
						if (objectWrapper2 != null && objectWrapper2.IsValid() && objectWrapper2.Type == EObjectType.Item && G.Settings.ItemVisuals.ItemCategories.IsEnabled(objectWrapper2.ItemCategory))
						{
							float num7 = Vector3.Distance(Player.player.transform.position, objectWrapper2.Transform.position);
							Vector3 vector;
							if ((this.PlayerInteract_focus.GetValue(null) == null || !(PlayerInteract.interactable != null) || !PlayerInteract.interactable.checkUseable()) && num7 <= 20f && G.WorldToScreen(objectWrapper2.Transform.position, out vector, true))
							{
								float num8 = Vector2.Distance(G.ScreenSize / 2f, vector);
								if (num8 < num6)
								{
									num6 = num8;
									objectWrapper = objectWrapper2;
								}
							}
						}
					}
					if (objectWrapper != null && objectWrapper.IsValid() && objectWrapper.item != MiscManager.TargetItem)
					{
						MiscManager.TargetItem = objectWrapper.item;
					}
					else if (objectWrapper == null)
					{
						MiscManager.TargetItem = null;
					}
					if (MiscManager.TargetItem != null && Input.GetKey(ControlsSettings.interact))
					{
						MiscManager.TargetItem.use();
						MiscManager.LastGrabTime = Time.time + 0.2f;
					}
				}
			}
			else
			{
				this.DefaultSatelliteValue = EDefaultValue.NotSet;
				this.DefaultChartValue = EDefaultValue.NotSet;
				this.DefaultHitmarkersValue = EDefaultValue.NotSet;
				this.DefaultCameraMode = -1;
			}
			if (Input.GetKeyDown(KeyCode.End))
			{
				G.hideAllVisuals = !G.hideAllVisuals;
			}
		}

		public static InteractableItem TargetItem = null;

		private static float LastGrabTime = 0f;

		private FieldInfo PlayerInteract_focus;

		private static float LastSpy;

		private EDefaultValue DefaultSatelliteValue = EDefaultValue.NotSet;

		private EDefaultValue DefaultChartValue = EDefaultValue.NotSet;

		private EDefaultValue DefaultHitmarkersValue = EDefaultValue.NotSet;

		private int DefaultCameraMode = -1;

		private static readonly ServerInstanceMethod SendScreenshotRelay = ServerInstanceMethod.Get(typeof(Player), "ReceiveScreenshotRelay");

		private Dictionary<ushort, MiscManager.SavedGunModifications> SavedModifications = new Dictionary<ushort, MiscManager.SavedGunModifications>();

		private class SavedGunModifications
		{
			public SavedGunModifications(ItemGunAsset gun)
			{
				this.spreadHip = gun.spreadHip;
				this.spreadAim = gun.spreadAim;
				this.baseSpreadAngleRadians = gun.baseSpreadAngleRadians;
				this.recoilMax_x = gun.recoilMax_x;
				this.recoilMax_y = gun.recoilMax_y;
				this.recoilMin_x = gun.recoilMin_x;
				this.recoilMin_y = gun.recoilMin_y;
				this.shakeMax_x = gun.shakeMax_x;
				this.shakeMax_y = gun.shakeMax_y;
				this.shakeMax_z = gun.shakeMax_z;
				this.shakeMin_x = gun.shakeMin_x;
				this.shakeMin_y = gun.shakeMin_y;
				this.shakeMin_z = gun.shakeMin_z;
				this.recover_x = gun.recover_x;
				this.recover_y = gun.recover_y;
			}

			public bool needsRestored;

			public float spreadHip;

			public float spreadAim;

			public float baseSpreadAngleRadians;

			public float recoilMax_x;

			public float recoilMax_y;

			public float recoilMin_x;

			public float recoilMin_y;

			public float shakeMax_x;

			public float shakeMax_y;

			public float shakeMax_z;

			public float shakeMin_x;

			public float shakeMin_y;

			public float shakeMin_z;

			public float recover_x;

			public float recover_y;
		}
	}
}
