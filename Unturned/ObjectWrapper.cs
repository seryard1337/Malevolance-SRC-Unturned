using System;
using HighlightingSystem;
using SDG.Unturned;
using UnityEngine;

namespace Unturned
{
	public class ObjectWrapper
	{
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00056DF4 File Offset: 0x00054FF4
		public string Name
		{
			get
			{
				switch (this.Type)
				{
				case EObjectType.SteamPlayer:
				{
					SteamPlayer steamPlayer = this.player;
					if (steamPlayer == null)
					{
						return null;
					}
					SteamPlayerID playerID = steamPlayer.playerID;
					if (playerID == null)
					{
						return null;
					}
					return playerID.playerName;
				}
				case EObjectType.Zombie:
				{
					Zombie zombie = this.zombie;
					if (zombie != null && zombie.speciality == EZombieSpeciality.NORMAL)
					{
						return "walker";
					}
					Zombie zombie2 = this.zombie;
					if (zombie2 == null || zombie2.speciality != EZombieSpeciality.FLANKER_FRIENDLY)
					{
						Zombie zombie3 = this.zombie;
						if (zombie3 == null || zombie3.speciality != EZombieSpeciality.FLANKER_STALK)
						{
							Zombie zombie4 = this.zombie;
							if (zombie4 == null)
							{
								return null;
							}
							return zombie4.speciality.ToString().ToLower();
						}
					}
					return "flanker";
				}
				case EObjectType.Item:
				{
					InteractableItem interactableItem = this.item;
					if (interactableItem == null)
					{
						return null;
					}
					ItemAsset asset = interactableItem.asset;
					if (asset == null)
					{
						return null;
					}
					return asset.FriendlyName.ToLower();
				}
				case EObjectType.Vehicle:
				{
					InteractableVehicle interactableVehicle = this.vehicle;
					if (interactableVehicle == null)
					{
						return null;
					}
					VehicleAsset asset2 = interactableVehicle.asset;
					if (asset2 == null)
					{
						return null;
					}
					return asset2.FriendlyName.ToLower();
				}
				default:
					return null;
				}
			}
		}

		// (get) Token: 0x06000085 RID: 133 RVA: 0x00051AE8 File Offset: 0x0004FCE8
		public string CharacterName
		{
			get
			{
				if (!this.Is(EObjectType.SteamPlayer))
				{
					return "invalid object for character name";
				}
				SteamPlayer steamPlayer = this.player;
				if (steamPlayer == null)
				{
					return null;
				}
				SteamPlayerID playerID = steamPlayer.playerID;
				if (playerID == null)
				{
					return null;
				}
				return playerID.characterName;
			}
		}

		// (get) Token: 0x06000086 RID: 134 RVA: 0x00056EFC File Offset: 0x000550FC
		public string TypeName
		{
			get
			{
				switch (this.Type)
				{
				case EObjectType.SteamPlayer:
					return this.CharacterName;
				case EObjectType.Zombie:
					return "zombie";
				case EObjectType.Item:
				{
					InteractableItem interactableItem = this.item;
					string text;
					if (interactableItem == null)
					{
						text = null;
					}
					else
					{
						ItemAsset asset = interactableItem.asset;
						text = ((asset != null) ? asset.type.ToString().ToLower() : null);
					}
					return text + " (" + UserInterface.Translate(this.ItemCategory.ToString().ToLower()) + ")";
				}
				case EObjectType.Vehicle:
					return "vehicle";
				default:
					return null;
				}
			}
		}

		// (get) Token: 0x06000087 RID: 135 RVA: 0x00056F9C File Offset: 0x0005519C
		public EItemCategory ItemCategory
		{
			get
			{
				if (this.Type == EObjectType.Item)
				{
					switch (this.item.asset.type)
					{
					case EItemType.HAT:
					case EItemType.PANTS:
					case EItemType.SHIRT:
					case EItemType.MASK:
					case EItemType.GLASSES:
						return EItemCategory.Clothes;
					case EItemType.BACKPACK:
					case EItemType.VEST:
						return EItemCategory.Equipment;
					case EItemType.GUN:
						return EItemCategory.Weapons;
					case EItemType.SIGHT:
					case EItemType.GRIP:
					case EItemType.BARREL:
						return EItemCategory.Attachments;
					case EItemType.MAGAZINE:
						return EItemCategory.Ammo;
					case EItemType.FOOD:
					case EItemType.WATER:
						return EItemCategory.Provision;
					case EItemType.MEDICAL:
						return EItemCategory.Medical;
					case EItemType.MELEE:
						return EItemCategory.Melee;
					case EItemType.TOOL:
					case EItemType.OPTIC:
					case EItemType.FISHER:
					case EItemType.MAP:
					case EItemType.GENERATOR:
					case EItemType.DETONATOR:
					case EItemType.VEHICLE_REPAIR_TOOL:
					case EItemType.COMPASS:
						return EItemCategory.Tools;
					case EItemType.BARRICADE:
					case EItemType.STORAGE:
					case EItemType.TRAP:
					case EItemType.STRUCTURE:
						return EItemCategory.Base;
					case EItemType.SUPPLY:
						if (this.Name.Contains("ammunition"))
						{
							return EItemCategory.Ammo;
						}
						return EItemCategory.Crafting;
					case EItemType.THROWABLE:
						return EItemCategory.Throwable;
					}
					return EItemCategory.NonCategorized;
				}
				return EItemCategory.NonCategorized;
			}
		}

		// (get) Token: 0x06000088 RID: 136 RVA: 0x000570C0 File Offset: 0x000552C0
		private Highlighter Highlighter
		{
			get
			{
				GameObject gameObject = this.GameObject;
				if (gameObject == null)
				{
					return null;
				}
				Highlighter highlighter = gameObject.GetComponent<Highlighter>();
				if (highlighter == null)
				{
					highlighter = gameObject.AddComponent<Highlighter>();
				}
				return highlighter;
			}
		}

		public void EnableGlow(Color color)
		{
			Highlighter highlighter = this.Highlighter;
			if (highlighter != null)
			{
				highlighter.occluder = true;
				highlighter.overlay = true;
				highlighter.ConstantOnImmediate(color);
			}
		}

		public void DisableGlow()
		{
			Highlighter highlighter = this.Highlighter;
			if (highlighter != null)
			{
				highlighter.ConstantOffImmediate();
			}
		}

		public bool Is(EObjectType type)
		{
			return this.Type == type;
		}

		public bool IsSame(ObjectWrapper comparee)
		{
			if (!comparee.Is(this.Type))
			{
				return false;
			}
			switch (this.Type)
			{
			case EObjectType.SteamPlayer:
				return this.player == comparee.player;
			case EObjectType.Zombie:
				return this.zombie == comparee.zombie;
			case EObjectType.Item:
				return this.item == comparee.item;
			case EObjectType.Vehicle:
				return this.vehicle == comparee.vehicle;
			default:
				return false;
			}
		}

		// (get) Token: 0x0600008D RID: 141 RVA: 0x000571D4 File Offset: 0x000553D4
		public string ItemInHands
		{
			get
			{
				if (this.Type != EObjectType.SteamPlayer)
				{
					return null;
				}
				bool flag = this.player?.player?.equipment?.asset?.itemName != null;
				if (flag)
				{
					return this.player.player.equipment.asset.FriendlyName;
				}
				return "Empty Handed";
			}
		}

		// (get) Token: 0x0600008E RID: 142 RVA: 0x00051B20 File Offset: 0x0004FD20
		public bool IsNetworked
		{
			get
			{
				return this.Type == EObjectType.SteamPlayer;
			}
		}

		// (get) Token: 0x0600008F RID: 143 RVA: 0x00057244 File Offset: 0x00055444
		public GameObject GameObject
		{
			get
			{
				GameObject gameObject2;
				try
				{
					switch (this.Type)
					{
					case EObjectType.SteamPlayer:
					{
						SteamPlayer steamPlayer = this.player;
						GameObject gameObject;
						if (steamPlayer == null)
						{
							gameObject = null;
						}
						else
						{
							Player player = steamPlayer.player;
							gameObject = ((player != null) ? player.gameObject : null);
						}
						gameObject2 = gameObject;
						break;
					}
					case EObjectType.Zombie:
					{
						Zombie zombie = this.zombie;
						gameObject2 = ((zombie != null) ? zombie.gameObject : null);
						break;
					}
					case EObjectType.Item:
					{
						InteractableItem interactableItem = this.item;
						gameObject2 = ((interactableItem != null) ? interactableItem.gameObject : null);
						break;
					}
					case EObjectType.Vehicle:
					{
						InteractableVehicle interactableVehicle = this.vehicle;
						gameObject2 = ((interactableVehicle != null) ? interactableVehicle.gameObject : null);
						break;
					}
					default:
						gameObject2 = null;
						break;
					}
				}
				catch (NullReferenceException)
				{
					gameObject2 = null;
				}
				return gameObject2;
			}
		}

		// (get) Token: 0x06000090 RID: 144 RVA: 0x000572EC File Offset: 0x000554EC
		public Transform Transform
		{
			get
			{
				Transform transform2;
				try
				{
					switch (this.Type)
					{
					case EObjectType.SteamPlayer:
					{
						SteamPlayer steamPlayer = this.player;
						Transform transform;
						if (steamPlayer == null)
						{
							transform = null;
						}
						else
						{
							Player player = steamPlayer.player;
							transform = ((player != null) ? player.transform : null);
						}
						transform2 = transform;
						break;
					}
					case EObjectType.Zombie:
					{
						Zombie zombie = this.zombie;
						transform2 = ((zombie != null) ? zombie.transform : null);
						break;
					}
					case EObjectType.Item:
					{
						InteractableItem interactableItem = this.item;
						transform2 = ((interactableItem != null) ? interactableItem.transform : null);
						break;
					}
					case EObjectType.Vehicle:
					{
						InteractableVehicle interactableVehicle = this.vehicle;
						transform2 = ((interactableVehicle != null) ? interactableVehicle.transform : null);
						break;
					}
					default:
						transform2 = null;
						break;
					}
				}
				catch (NullReferenceException)
				{
					transform2 = null;
				}
				return transform2;
			}
		}

		// (get) Token: 0x06000091 RID: 145 RVA: 0x00057394 File Offset: 0x00055594
		public bool IsDead
		{
			get
			{
				switch (this.Type)
				{
				case EObjectType.SteamPlayer:
				{
					SteamPlayer steamPlayer = this.player;
					bool? flag;
					if (steamPlayer == null)
					{
						flag = null;
					}
					else
					{
						Player player = steamPlayer.player;
						if (player == null)
						{
							flag = null;
						}
						else
						{
							PlayerLife life = player.life;
							flag = ((life != null) ? new bool?(life.isDead) : null);
						}
					}
					bool? flag2 = flag;
					return flag2.Value;
				}
				case EObjectType.Zombie:
				{
					Zombie zombie = this.zombie;
					return ((zombie != null) ? new bool?(zombie.isDead) : null).Value;
				}
				case EObjectType.Vehicle:
				{
					InteractableVehicle interactableVehicle = this.vehicle;
					return ((interactableVehicle != null) ? new bool?(interactableVehicle.isDead) : null).Value;
				}
				}
				return false;
			}
		}

		public bool IsValid()
		{
			return (this.player != null || this.zombie != null || this.item != null || this.vehicle != null) && this.Type > EObjectType.None;
		}

		public bool GetBoneTransform(EBoneIndex bone, out Transform transform)
		{
			Transform transform2 = this.cachedBones[(int)bone];
			if (transform2 == null)
			{
				transform = null;
				return false;
			}
			transform = transform2;
			return true;
		}

		public bool GetBonePosition(Settings.ETargetBone bone, out Vector3 position)
		{
			EBoneIndex eboneIndex;
			if (bone != Settings.ETargetBone.Body)
			{
				if (bone != Settings.ETargetBone.Head)
				{
					position = Vector3.zero;
					return false;
				}
				eboneIndex = EBoneIndex.Skull;
			}
			else
			{
				eboneIndex = EBoneIndex.Spine;
			}
			Transform transform;
			if (!this.GetBoneTransform(eboneIndex, out transform))
			{
				position = Vector3.zero;
				return false;
			}
			position = transform.position + new Vector3(0f, 0.4f, 0f);
			return true;
		}

		public bool GetBonePosition(EBoneIndex bone, out Vector3 position)
		{
			if (bone == EBoneIndex.Spine)
			{
				return this.GetBonePosition(Settings.ETargetBone.Body, out position);
			}
			if (bone == EBoneIndex.Skull)
			{
				return this.GetBonePosition(Settings.ETargetBone.Head, out position);
			}
			Transform transform;
			if (!this.GetBoneTransform(bone, out transform))
			{
				position = Vector3.zero;
				return false;
			}
			position = transform.position;
			return true;
		}

		public ObjectWrapper(SteamPlayer obj)
		{
			this.player = obj;
			this.zombie = null;
			this.item = null;
			this.vehicle = null;
			this.Type = EObjectType.SteamPlayer;
			foreach (object obj2 in Enum.GetValues(typeof(EBoneIndex)))
			{
				EBoneIndex eboneIndex = (EBoneIndex)obj2;
				Transform transform;
				if (G.SearchChildrenInTransform(eboneIndex.ToString(), this.Transform, out transform))
				{
					this.cachedBones[(int)eboneIndex] = transform;
				}
			}
		}

		public ObjectWrapper(Zombie obj)
		{
			this.player = null;
			this.zombie = obj;
			this.item = null;
			this.vehicle = null;
			this.Type = EObjectType.Zombie;
			foreach (object obj2 in Enum.GetValues(typeof(EBoneIndex)))
			{
				EBoneIndex eboneIndex = (EBoneIndex)obj2;
				Transform transform;
				if (G.SearchChildrenInTransform(eboneIndex.ToString(), this.Transform, out transform))
				{
					this.cachedBones[(int)eboneIndex] = transform;
				}
			}
		}

		public ObjectWrapper(InteractableItem obj)
		{
			this.player = null;
			this.zombie = null;
			this.item = obj;
			this.vehicle = null;
			this.Type = EObjectType.Item;
		}

		public ObjectWrapper(InteractableVehicle obj)
		{
			this.player = null;
			this.zombie = null;
			this.item = null;
			this.vehicle = obj;
			this.Type = EObjectType.Vehicle;
		}

		public SteamPlayer player;

		public Zombie zombie;

		public InteractableItem item;

		public InteractableVehicle vehicle;

		public EObjectType Type;

		public Transform[] cachedBones = new Transform[10];
	}
}
