using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

namespace Unturned
{
	public class AimManager : MonoBehaviour
	{
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00051F18 File Offset: 0x00050118
		private static bool CanMagicHit
		{
			get
			{
				return G.Settings.Aim.Silent && G.Settings.Aim.MagicHits && AimManager.targetObject.IsValid() && (AimManager.targetObject.Base.Is(EObjectType.SteamPlayer) || AimManager.targetObject.Base.Is(EObjectType.Zombie));
			}
		}

		public void CaptureAttackInputs_hook(out EAttackInputFlags primaryAttack, out EAttackInputFlags secondaryAttack)
		{
			EAttackInputFlags eattackInputFlags = EAttackInputFlags.None;
			EAttackInputFlags eattackInputFlags2 = EAttackInputFlags.None;
			object[] array = new object[] { eattackInputFlags, eattackInputFlags2 };
			G.Hooks.CaptureAttackInputs_hook.InvokeOriginal(this, array);
			primaryAttack = (EAttackInputFlags)array[0];
			secondaryAttack = (EAttackInputFlags)array[1];
			if (G.Settings.Aim.AutoFire && AimManager.CurrentlyAiming && AimManager.targetObject.IsVisible)
			{
				EFiremode efiremode = EFiremode.AUTO;
				Player player = Player.player;
				object obj;
				if (player == null)
				{
					obj = null;
				}
				else
				{
					PlayerEquipment equipment = player.equipment;
					obj = ((equipment != null) ? equipment.useable : null);
				}
				if (obj is UseableGun)
				{
					efiremode = (EFiremode)typeof(UseableGun).GetField("firemode", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Player.player.equipment.useable);
				}
				if ((efiremode == EFiremode.SEMI || efiremode == EFiremode.BURST) && AimManager.CycleForFiremode)
				{
					primaryAttack = EAttackInputFlags.None;
					primaryAttack |= EAttackInputFlags.Stop;
					AimManager.CycleForFiremode = false;
				}
				else
				{
					primaryAttack = EAttackInputFlags.None;
					primaryAttack |= EAttackInputFlags.Start;
					AimManager.CycleForFiremode = true;
				}
				AimManager.SetInput = true;
				return;
			}
			if (AimManager.SetInput)
			{
				primaryAttack = EAttackInputFlags.None;
				primaryAttack |= EAttackInputFlags.Stop;
				AimManager.SetInput = false;
				AimManager.CycleForFiremode = false;
			}
		}

		private static Bounds CalculateCharacterControllerBounds(Vector3 position, Quaternion rotation, Vector3 center, float radius, float height)
		{
			float num = Mathf.Max(0f, height * 0.5f - radius);
			Vector3 vector = position + rotation * (center + new Vector3(0f, -num, 0f));
			Vector3 vector2 = position + rotation * (center + new Vector3(0f, num, 0f));
			float num2 = (0.75f + radius) * 2f;
			Vector3 vector3 = (vector + vector2) * 0.5f;
			Vector3 vector4 = (vector2 - vector).GetAbs() + new Vector3(num2, num2, num2);
			return new Bounds(vector3, vector4);
		}

		public static Vector3 ClosestInteriorPoint(Bounds b, Vector3 p, float epsilon = 0.0001f)
		{
			if (b.Contains(p))
			{
				return p;
			}
			Vector3 vector = b.ClosestPoint(p);
			float num = Mathf.Clamp(vector.x, b.min.x + epsilon, b.max.x - epsilon);
			float num2 = Mathf.Clamp(vector.y, b.min.y + epsilon, b.max.y - epsilon);
			float num3 = Mathf.Clamp(vector.z, b.min.z + epsilon, b.max.z - epsilon);
			return new Vector3(num, num2, num3);
		}

		private static bool FindBestPoint(ObjectWrapper obj, Vector3 targetPosition, out Vector3 point)
		{
			point = Vector3.zero;
			if (!AimManager.targetObject.IsValid())
			{
				return false;
			}
			float num = 6f;
			if (Player.player.equipment.asset is ItemGunAsset)
			{
				num = ((ItemGunAsset)Player.player.equipment.asset).range + 4f;
			}
			if (obj.Type != EObjectType.SteamPlayer)
			{
				if (obj.Type == EObjectType.Zombie)
				{
					Vector3 position = Player.player.look.aim.position;
					Vector3 forward = Player.player.look.aim.forward;
					float num2 = Mathf.Min(num, Vector3.Distance(position, targetPosition));
					RaycastHit raycastHit;
					if (Physics.Raycast(new Ray(position, forward), out raycastHit, num2, RayMasks.DAMAGE_SERVER))
					{
						point = raycastHit.point - forward * 0.1f;
					}
					else
					{
						point = position + forward * num2;
					}
					if ((point - targetPosition).sqrMagnitude < 256f)
					{
						return true;
					}
					point = new Vector3(targetPosition.x, targetPosition.y + (Mathf.Sqrt(256f) - 5f), targetPosition.z);
					if (Vector3.Distance(position, point) < num && !Physics.Linecast(position, point, RayMasks.DAMAGE_SERVER))
					{
						return true;
					}
				}
				return false;
			}
			float num3 = 1.2f;
			float num4 = 0.4f;
			Vector3 vector = new Vector3(0f, 0.6f, 0f);
			EPlayerStance stance = obj.player.player.stance.stance;
			if (stance != EPlayerStance.STAND)
			{
				if (stance == EPlayerStance.PRONE)
				{
					num3 = 0.8f;
					vector.y = 0.4f;
				}
			}
			else
			{
				num3 = 2f;
				vector.y = 1f;
			}
			Player player = obj.player.player;
			Bounds bounds = AimManager.CalculateCharacterControllerBounds(player.transform.position, player.transform.rotation, vector, num4, num3);
			point = AimManager.ClosestInteriorPoint(bounds, Player.player.look.aim.position, 0.0001f);
			if ((point - Player.player.look.aim.position).magnitude > num)
			{
				return false;
			}
			if (!bounds.Contains(point))
			{
				return false;
			}
			Vector3 vector2 = point - Player.player.look.aim.position;
			float magnitude = vector2.magnitude;
			Vector3 vector3 = vector2 / magnitude;
			if (magnitude > 0.025f)
			{
				RaycastHit raycastHit2;
				Physics.Raycast(new Ray(Player.player.look.aim.position, vector3), out raycastHit2, magnitude - 0.025f, RayMasks.DAMAGE_SERVER);
				return raycastHit2.transform == null || raycastHit2.transform.IsChildOf(obj.Transform);
			}
			return true;
		}

		private static bool FindBestPoint(ObjectWrapper obj, Vector3 targetPosition)
		{
			Vector3 vector;
			return AimManager.FindBestPoint(obj, targetPosition, out vector);
		}

		private static bool FindBestPointForTarget(out Vector3 point)
		{
			return AimManager.FindBestPoint(AimManager.targetObject.Base, AimManager.targetObject.TargetPosition, out point);
		}

		public void fire_hook()
		{
			G.Hooks.fire_hook.InvokeOriginal(this);
			if (G.Settings.Aim.Aimbot && G.Settings.Aim.Silent && !AimManager.WaitingKeyRelease && !AimManager.CanMagicHit && AimManager.targetObject.IsValid())
			{
				BulletInfo bulletInfo = ((List<BulletInfo>)typeof(UseableGun).GetField("bullets", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(this)).Last<BulletInfo>();
				Vector3 vector = (AimManager.currentAimPoint - bulletInfo.origin).normalized;
				ItemGunAsset itemGunAsset = (ItemGunAsset)typeof(UseableGun).GetProperty("equippedGunAsset").GetValue(this);
				vector *= itemGunAsset.muzzleVelocity;
				bulletInfo.GetType().GetProperty("velocity", BindingFlags.Instance | BindingFlags.Public).SetValue(bulletInfo, vector);
			}
		}

		public static RaycastInfo raycast_hook(Ray ray, float range, int mask, Player ignorePlayer = null)
		{
			Vector3 vector;
			if (G.Settings.Aim.Aimbot && !AimManager.WaitingKeyRelease && AimManager.CanMagicHit && AimManager.FindBestPointForTarget(out vector))
			{
				RaycastInfo raycastInfo = new RaycastInfo(AimManager.targetObject.Base.Transform);
				if (AimManager.targetObject.Base.Is(EObjectType.SteamPlayer))
				{
					raycastInfo.player = AimManager.targetObject.Base.player.player;
				}
				else
				{
					raycastInfo.zombie = AimManager.targetObject.Base.zombie;
				}
				raycastInfo.point = vector;
				raycastInfo.direction = (vector - Player.player.look.aim.position).normalized;
				raycastInfo.normal = -raycastInfo.direction;
				raycastInfo.limb = AimManager.targetObject.TargetLimb;
				return raycastInfo;
			}
			return (RaycastInfo)G.Hooks.raycast_hook.InvokeOriginal(null, new object[] { ray, range, mask, ignorePlayer });
		}

		private static bool IsInAimFov(Vector3 worldPosition)
		{
			Vector3 vector;
			return G.WorldToScreen(worldPosition, out vector, true) && Vector2.Distance(G.ScreenSize / 2f, new Vector2(vector.x, vector.y)) <= (float)G.Settings.Aim.AimFov;
		}

		private static bool GetBestBone(ObjectWrapper obj, out EBoneIndex bestBone, out Vector3 bonePosition)
		{
			bestBone = EBoneIndex.Skull;
			if (G.Settings.Aim.VisibilityCheck && G.Settings.Aim.PrioritizeHead && obj.GetBonePosition(bestBone, out bonePosition) && (AimManager.CanMagicHit ? AimManager.FindBestPoint(obj, bonePosition) : AimManager.IsTargetVisible(obj, bonePosition, true)))
			{
				return true;
			}
			bonePosition = Vector3.zero;
			bool flag = false;
			float num = 9999f;
			foreach (object obj2 in Enum.GetValues(typeof(EBoneIndex)))
			{
				EBoneIndex eboneIndex = (EBoneIndex)obj2;
				Vector3 vector;
				if (obj.GetBonePosition(eboneIndex, out bonePosition) && (!G.Settings.Aim.UseAimFov || AimManager.IsInAimFov(bonePosition)) && (!G.Settings.Aim.VisibilityCheck || (AimManager.CanMagicHit ? AimManager.FindBestPoint(obj, bonePosition) : AimManager.IsTargetVisible(obj, bonePosition, true))) && G.WorldToScreen(bonePosition, out vector, true))
				{
					float num2 = Vector2.Distance(G.ScreenSize / 2f, vector);
					if (num2 < num)
					{
						num = num2;
						bestBone = eboneIndex;
						flag = true;
					}
				}
			}
			return flag;
		}

		private static void SetBestTarget()
		{
			Player player = Player.player;
			if (((player != null) ? player.transform : null) == null)
			{
				return;
			}
			float num = 9999f;
			List<ObjectWrapper> list = new List<ObjectWrapper>(G.Players);
			if (G.Settings.Aim.TargetZombies)
			{
				list.AddRange(G.Zombies);
			}
			EBoneIndex eboneIndex = EBoneIndex.Skull;
			ObjectWrapper objectWrapper = null;
			foreach (ObjectWrapper objectWrapper2 in list)
			{
				if (objectWrapper2 != null && objectWrapper2.IsValid() && !objectWrapper2.IsDead && (!objectWrapper2.IsNetworked || !AimManager.Friends.Contains(objectWrapper2.player.playerID.steamID)))
				{
					Vector3 vector = Vector3.zero;
					if (G.Settings.Aim.BestBone)
					{
						Vector3 vector2;
						if (G.Settings.Aim.VisibilityCheck && G.Settings.Aim.PrioritizeHead && objectWrapper2.GetBonePosition(eboneIndex, out vector2) && (AimManager.CanMagicHit ? AimManager.FindBestPoint(objectWrapper2, vector2) : AimManager.IsTargetVisible(objectWrapper2, vector2, true)))
						{
							vector = vector2;
						}
						else if (!AimManager.GetBestBone(objectWrapper2, out eboneIndex, out vector))
						{
							continue;
						}
						if (vector == Vector3.zero)
						{
							continue;
						}
					}
					else if (!objectWrapper2.GetBonePosition(G.Settings.Aim.TargetBone, out vector) || (G.Settings.Aim.UseAimFov && !AimManager.IsInAimFov(vector)) || (G.Settings.Aim.VisibilityCheck && !(AimManager.CanMagicHit ? AimManager.FindBestPoint(objectWrapper2, vector) : AimManager.IsTargetVisible(objectWrapper2, vector, true))))
					{
						continue;
					}
					float num2 = Vector3.Distance(vector, Player.player.transform.position);
					float num3;
					if (objectWrapper2.Is(EObjectType.SteamPlayer))
					{
						num3 = (float)G.Settings.PlayerVisuals.DistanceLimit;
					}
					else
					{
						num3 = (float)G.Settings.ZombieVisuals.DistanceLimit;
					}
					if (num2 <= num3)
					{
						float num4 = -1f;
						Vector3 vector3;
						if (G.Settings.Aim.FilterMode == Settings.EAimbotFilterMode.Player)
						{
							num4 = num2;
						}
						else if (G.WorldToScreen(vector, out vector3, true))
						{
							num4 = Vector2.Distance(G.ScreenSize / 2f, vector3);
						}
						if (num4 != -1f && num4 < num)
						{
							num = num4;
							objectWrapper = objectWrapper2;
						}
					}
				}
			}
			AimManager.targetObject.Base = objectWrapper;
		}

		public static bool IsTargetVisible(ObjectWrapper target, Vector3 targetPosition, bool rangeCheck)
		{
			if (target == null || !target.IsValid())
			{
				return false;
			}
			Vector3 position = Player.player.look.aim.position;
			if (rangeCheck)
			{
				ItemAsset asset = Player.player.equipment.asset;
				float num;
				if (asset is ItemGunAsset)
				{
					num = ((ItemGunAsset)asset).range;
				}
				else
				{
					num = 6f;
				}
				if (Vector3.Distance(position, targetPosition) > num)
				{
					return false;
				}
			}
			Vector3 normalized = (targetPosition - position).normalized;
			RaycastHit raycastHit;
			Physics.Raycast(position, normalized, out raycastHit, float.PositiveInfinity, RayMasks.DAMAGE_CLIENT);
			if (!(raycastHit.transform != null))
			{
				return false;
			}
			if (target.Type == EObjectType.Zombie)
			{
				return DamageTool.getZombie(raycastHit.transform) != null;
			}
			return target.Type == EObjectType.SteamPlayer && DamageTool.getPlayer(raycastHit.transform) != null;
		}

		private static Vector2 ConvertForwardToAngle(Vector3 forward)
		{
			float num = Mathf.Atan2(forward.x, forward.z) * 57.29578f;
			return new Vector2(Mathf.Asin(-forward.y) * 57.29578f, num);
		}

		public static Vector3 CalculatePrediction(Vector3 origin, Vector3 target, float gravity, float muzzleVelocity, Vector3 targetVelocity)
		{
			float num = Vector3.Distance(origin, target) / muzzleVelocity;
			Vector3 vector = targetVelocity * num;
			float num2 = 0.5f * gravity * (num * num);
			return new Vector3(vector.x, vector.y + num2, vector.z);
		}

		public static Vector3 CalculatePrediction(Vector3 target, Vector3 velocity)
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
			ItemGunAsset itemGunAsset = obj as ItemGunAsset;
			if (itemGunAsset != null)
			{
				float num = Math.Abs(Physics.gravity.y * itemGunAsset.bulletGravityMultiplier);
				target += AimManager.CalculatePrediction(G.MainCamera.transform.position, target, num, itemGunAsset.muzzleVelocity, velocity);
			}
			return target;
		}

		public static void AimAt(Vector3 worldPosition)
		{
			Camera mainCamera = G.MainCamera;
			if (!(((mainCamera != null) ? mainCamera.transform : null) == null))
			{
				Player player = Player.player;
				if (!(((player != null) ? player.look : null) == null))
				{
					Player player2 = Player.player;
					if (!(((player2 != null) ? player2.animator : null) == null))
					{
						Quaternion quaternion = Quaternion.LookRotation(worldPosition - G.MainCamera.transform.position);
						Quaternion quaternion2 = Quaternion.RotateTowards(G.MainCamera.transform.rotation, quaternion, 360f);
						Vector2 vector = new Vector2(quaternion2.eulerAngles.x, quaternion2.eulerAngles.y);
						if (vector.x <= 90f)
						{
							vector.x += 90f;
						}
						else if (vector.x > 180f)
						{
							vector.x -= 270f;
						}
						if (vector.y < 0f)
						{
							vector.y += 360f;
						}
						Vector2 vector2 = new Vector2((float)AimManager.PlayerLook_pitch.GetValue(Player.player.look), (float)AimManager.PlayerLook_yaw.GetValue(Player.player.look));
						if (vector2.y < 0f)
						{
							vector2.y += 360f;
						}
						if (Player.player.look.perspective == EPlayerPerspective.THIRD)
						{
							Vector2 vector3 = AimManager.ConvertForwardToAngle(G.MainCamera.transform.forward);
							if (vector3.x < 0f)
							{
								vector3.x += 360f;
							}
							if (vector3.y < 0f)
							{
								vector3.y += 360f;
							}
							vector.y += (vector2 - vector3).y;
						}
						Vector2 vector4 = vector - vector2;
						if (vector4.y > 180f)
						{
							vector4.y -= 360f;
						}
						if (vector4.y < -180f)
						{
							vector4.y += 360f;
						}
						vector4 /= G.Settings.Aim.Smoothing;
						vector = vector2 + vector4;
						Player.player.animator.scopeSway = Vector3.zero;
						AimManager.PlayerLook_pitch.SetValue(Player.player.look, vector.x);
						AimManager.PlayerLook_yaw.SetValue(Player.player.look, vector.y);
						return;
					}
				}
			}
		}

		private IEnumerator UpdateBestTarget()
		{
			for (;;)
			{
				try
				{
					if (G.InGame && G.Settings.Aim.Aimbot)
					{
						AimManager.SetBestTarget();
						if (AimManager.targetObject.IsValid())
						{
							if (Time.time - AimManager.targetObject.LastPositionUpdateTime >= 1f)
							{
								AimManager.targetObject.LastPosition = AimManager.targetObject.Base.Transform.position;
								AimManager.targetObject.LastPositionUpdateTime = Time.time;
							}
							if (G.Settings.Aim.BestBone)
							{
								Vector3 vector;
								AimManager.GetBestBone(AimManager.targetObject.Base, out AimManager.targetObject.BestBone, out vector);
							}
						}
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine("exception occured in UpdateBestTarget coroutine:");
					Console.WriteLine(ex.ToString());
				}
				yield return new WaitForEndOfFrame();
			}
		}

		private void Start()
		{
			AimManager.PlayerLook_pitch = typeof(PlayerLook).GetField("_pitch", BindingFlags.Instance | BindingFlags.NonPublic);
			AimManager.PlayerLook_yaw = typeof(PlayerLook).GetField("_yaw", BindingFlags.Instance | BindingFlags.NonPublic);
			base.StartCoroutine(this.UpdateBestTarget());
		}

		private void Update()
		{
			bool flag = false;
			if (G.InGame && G.Settings.Aim.Aimbot)
			{
				Vector3 zero = Vector3.zero;
				if (Input.GetKey(G.Settings.Aim.AimKey))
				{
					if (AimManager.targetObject.IsValid())
					{
						if (AimManager.targetObject.Base.IsDead || (AimManager.targetObject.Base.IsNetworked && AimManager.Friends.Contains(AimManager.targetObject.Base.player.playerID.steamID)))
						{
							if (!G.Settings.Aim.AutoTargetSwap && AimManager.targetObject.Base.IsDead)
							{
								AimManager.WaitingKeyRelease = true;
							}
							AimManager.targetObject.SetInvalid();
						}
						AimManager.targetObject.IsVisible = (AimManager.CanMagicHit ? AimManager.FindBestPointForTarget(out zero) : AimManager.IsTargetVisible(AimManager.targetObject.Base, AimManager.targetObject.TargetPosition, true));
						if (G.Settings.Aim.VisibilityCheck && !AimManager.targetObject.IsVisible)
						{
							AimManager.targetObject.SetInvalid();
						}
					}
					if (!G.Settings.Aim.KeepTarget || !AimManager.targetObject.IsValid())
					{
						AimManager.targetObject.Update();
					}
				}
				else
				{
					AimManager.WaitingKeyRelease = false;
					AimManager.targetObject.SetInvalid();
				}
				if (!AimManager.WaitingKeyRelease && AimManager.targetObject.IsValid())
				{
					if (!AimManager.CanMagicHit)
					{
						if (Provider.modeConfigData.Gameplay.Ballistics && G.Settings.Aim.Prediction)
						{
							AimManager.currentAimPoint = AimManager.CalculatePrediction(AimManager.targetObject.TargetPosition, AimManager.targetObject.Velocity);
						}
						else
						{
							AimManager.currentAimPoint = AimManager.targetObject.TargetPosition;
						}
					}
					else
					{
						AimManager.currentAimPoint = zero;
					}
					flag = true;
					if (!G.Settings.Aim.Silent)
					{
						AimManager.AimAt(AimManager.currentAimPoint);
					}
					if (AimManager.targetObject.Base.IsNetworked && Input.GetKeyDown(ControlsSettings.interact) && !AimManager.Friends.Contains(AimManager.targetObject.Base.player.playerID.steamID))
					{
						AimManager.Friends.Add(AimManager.targetObject.Base.player.playerID.steamID);
					}
				}
			}
			AimManager.CurrentlyAiming = flag;
		}

		private void OnGUI()
		{
			if (G.InGame && !G.BeingSpied)
			{
				Color color = (AimManager.targetObject.IsVisible ? DrawingManager.ColorRGB(255f, 0f, 0f) : DrawingManager.ColorRGB(255f, 255f, 255f));
				if (G.Settings.Aim.Aimbot)
				{
					if (AimManager.CurrentlyAiming && AimManager.targetObject.IsValid())
					{
						if (G.Settings.Aim.UseAimFov)
						{
							DrawingManager.DrawCircle(G.ScreenSize / 2f, (float)G.Settings.Aim.AimFov, new Color(1f, 1f, 1f, 0.25f));
						}
						if (G.Settings.Misc.Crosshair)
						{
							DrawingManager.DrawXWorld(AimManager.currentAimPoint, 4f, color);
						}
						if (AimManager.targetObject.Base.IsNetworked && !AimManager.Friends.Contains(AimManager.targetObject.Base.player.playerID.steamID))
						{
							DrawingManager.DrawText(new Vector2(G.ScreenSize.x / 2f + (float)G.Settings.Aim.AimFov + 5f, G.ScreenSize.y / 2f), "[" + ControlsSettings.interact.ToString() + "]" + UserInterface.Translate("to add friend"), Color.green, false, 0f, true);
						}
					}
					else if (G.Settings.Aim.UseAimFov)
					{
						DrawingManager.DrawCircle(G.ScreenSize / 2f, (float)G.Settings.Aim.AimFov, Color.white);
					}
				}
				if (!AimManager.CurrentlyAiming && G.Settings.Misc.Crosshair)
				{
					DrawingManager.DrawCrosshair(4f, color);
				}
			}
		}

		public static List<CSteamID> Friends = new List<CSteamID>();

		public static AimManager.TargetObject targetObject = new AimManager.TargetObject();

		private static bool WaitingKeyRelease = false;

		private static Vector3 currentAimPoint = Vector3.zero;

		public static bool CurrentlyAiming = false;

		private static FieldInfo PlayerLook_pitch = null;

		private static FieldInfo PlayerLook_yaw = null;

		private static bool SetInput = false;

		private static bool CycleForFiremode = false;

		public class TargetObject
		{
			// (get) Token: 0x06000027 RID: 39 RVA: 0x00051787 File Offset: 0x0004F987
			// (set) Token: 0x06000028 RID: 40 RVA: 0x0005178F File Offset: 0x0004F98F
			public ObjectWrapper Base
			{
				get
				{
					return this.basePlayer;
				}
				set
				{
					this.bestPlayer = value;
				}
			}

			// (get) Token: 0x06000029 RID: 41 RVA: 0x000534F4 File Offset: 0x000516F4
			public Vector3 Velocity
			{
				get
				{
					if (this.LastPosition == Vector3.zero || this.LastPositionUpdateTime == 0f)
					{
						return Vector3.zero;
					}
					float num = 1f / (Time.time - this.LastPositionUpdateTime);
					Vector3 vector = (this.Base.Transform.position - this.LastPosition) * num;
					if (float.IsNaN(vector.x) || float.IsNaN(vector.y) || float.IsNaN(vector.z))
					{
						return Vector3.zero;
					}
					return vector;
				}
			}

			// (get) Token: 0x0600002A RID: 42 RVA: 0x0005358C File Offset: 0x0005178C
			public Vector3 TargetPosition
			{
				get
				{
					if (this.Base != null)
					{
						Vector3 vector;
						if (G.Settings.Aim.BestBone && this.Base.GetBonePosition(this.BestBone, out vector))
						{
							return vector;
						}
						Vector3 vector2;
						if (!G.Settings.Aim.BestBone && this.Base.GetBonePosition(G.Settings.Aim.TargetBone, out vector2))
						{
							return vector2;
						}
					}
					return Vector3.zero;
				}
			}

			// (get) Token: 0x0600002B RID: 43 RVA: 0x00053600 File Offset: 0x00051800
			public ELimb TargetLimb
			{
				get
				{
					if (G.Settings.Aim.BestBone)
					{
						switch (this.BestBone)
						{
						case EBoneIndex.Left_Foot:
							return ELimb.LEFT_FOOT;
						case EBoneIndex.Left_Leg:
							return ELimb.LEFT_LEG;
						case EBoneIndex.Right_Foot:
							return ELimb.RIGHT_FOOT;
						case EBoneIndex.Right_Leg:
							return ELimb.RIGHT_LEG;
						case EBoneIndex.Left_Hand:
							return ELimb.LEFT_HAND;
						case EBoneIndex.Left_Arm:
							return ELimb.LEFT_ARM;
						case EBoneIndex.Right_Hand:
							return ELimb.RIGHT_HAND;
						case EBoneIndex.Right_Arm:
							return ELimb.RIGHT_ARM;
						case EBoneIndex.Spine:
							return ELimb.SPINE;
						case EBoneIndex.Skull:
							return ELimb.SKULL;
						default:
							return ELimb.SKULL;
						}
					}
					else
					{
						Settings.ETargetBone targetBone = G.Settings.Aim.TargetBone;
						if (targetBone != Settings.ETargetBone.Body)
						{
							return ELimb.SKULL;
						}
						return ELimb.SPINE;
					}
				}
			}

			// (get) Token: 0x0600002C RID: 44 RVA: 0x00051798 File Offset: 0x0004F998
			// (set) Token: 0x0600002D RID: 45 RVA: 0x000517AA File Offset: 0x0004F9AA
			public bool IsVisible
			{
				get
				{
					return this.lastVisibilityCheck && this.IsValid();
				}
				set
				{
					this.lastVisibilityCheck = value;
				}
			}

			public void Update()
			{
				if (this.bestPlayer != null && this.basePlayer != null && !this.basePlayer.IsSame(this.bestPlayer))
				{
					this.LastPosition = this.bestPlayer.Transform.position;
					this.LastPositionUpdateTime = Time.time;
				}
				this.basePlayer = this.bestPlayer;
				this.isValid = this.basePlayer != null;
			}

			public bool IsValid()
			{
				return this.isValid && this.Base != null && this.Base.IsValid();
			}

			public void SetInvalid()
			{
				this.isValid = false;
				this.LastPosition = Vector3.zero;
				this.LastPositionUpdateTime = 0f;
			}

			private ObjectWrapper bestPlayer;

			private ObjectWrapper basePlayer;

			private bool lastVisibilityCheck;

			private bool isValid;

			public EBoneIndex BestBone = EBoneIndex.Skull;

			public Vector3 LastPosition = Vector3.zero;

			public float LastPositionUpdateTime;
		}
	}
}
