using System;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

namespace Unturned
{
	public class DrawingManager : MonoBehaviour
	{
		public static Color ColorRGB(float r, float g, float b)
		{
			return new Color(r / 255f, g / 255f, b / 255f);
		}

		public static Color ColorRGB(float r, float g, float b, float a)
		{
			return new Color(r / 255f, g / 255f, b / 255f, a);
		}

		public static void Initialize()
		{
			DrawingManager.DrawMaterial = new Material(Shader.Find("Hidden/Internal-Colored"))
			{
				hideFlags = HideFlags.HideAndDontSave
			};
			DrawingManager.DrawMaterial.SetInt("_SrcBlend", 5);
			DrawingManager.DrawMaterial.SetInt("_DstBlend", 10);
			DrawingManager.DrawMaterial.SetInt("_Cul", 0);
			DrawingManager.DrawMaterial.SetInt("_ZWrite", 0);
			DrawingManager.DrawTexture = new Texture2D(1, 1);
			DrawingManager.DrawTexture.SetPixel(0, 0, Color.white);
			DrawingManager.DrawTexture.wrapMode = TextureWrapMode.Repeat;
			DrawingManager.DrawTexture.Apply();
			float num = 6.2831855f / (float)DrawingManager.circleSegments.Length;
			for (int i = 0; i < DrawingManager.circleSegments.Length; i++)
			{
				float num2 = (float)i * num;
				float num3 = (float)(i + 1) * num;
				DrawingManager.circleSegments[i].x = (float)Math.Cos((double)num2);
				DrawingManager.circleSegments[i].y = (float)Math.Sin((double)num2);
				DrawingManager.circleSegments[i].z = (float)Math.Cos((double)num3);
				DrawingManager.circleSegments[i].w = (float)Math.Sin((double)num3);
			}
		}

		private void Start()
		{
			DrawingManager.Initialize();
		}

		public static void DrawCircle(Vector2 position, float radius, Color color)
		{
			DrawingManager.BeginGL(1);
			GL.Color(color);
			foreach (Vector4 vector in DrawingManager.circleSegments)
			{
				float num = vector.x * radius;
				float num2 = vector.y * radius;
				float num3 = vector.z * radius;
				float num4 = vector.w * radius;
				GL.Vertex3(num + position.x, num2 + position.y, 0f);
				GL.Vertex3(num3 + position.x, num4 + position.y, 0f);
			}
			DrawingManager.EndGL();
		}

		public static void DrawCircleWorld(Vector3 worldPosition, float radius, Color color)
		{
			Vector3 vector;
			if (G.WorldToScreen(worldPosition, out vector, false))
			{
				DrawingManager.DrawCircle(vector, radius, color);
			}
		}

		public static void DrawX(Vector2 position, float radius, Color color)
		{
			DrawingManager.DrawLine(position + new Vector2(-radius, -radius), position + new Vector2(radius, radius), color);
			DrawingManager.DrawLine(position + new Vector2(-radius, radius), position + new Vector2(radius, -radius), color);
		}

		public static void DrawXWorld(Vector3 worldPosition, float radius, Color color)
		{
			Vector3 vector;
			if (G.WorldToScreen(worldPosition, out vector, false))
			{
				DrawingManager.DrawX(vector, radius, color);
			}
		}

		public static void DrawCrosshair(Vector2 position, float radius, Color color)
		{
			DrawingManager.DrawLine(position + new Vector2(-(radius + 1f), 0f), position + new Vector2(radius, 0f), color);
			DrawingManager.DrawLine(position + new Vector2(0f, -radius), position + new Vector2(0f, radius + 1f), color);
		}

		public static void DrawCrosshair(float radius, Color color)
		{
			DrawingManager.DrawCrosshair(G.ScreenSize / 2f, radius, color);
		}

		public static void DrawCrosshairWorld(Vector3 worldPosition, float radius, Color color)
		{
			Vector3 vector;
			if (G.WorldToScreen(worldPosition, out vector, true))
			{
				DrawingManager.DrawCrosshair(vector, radius, color);
			}
		}

		public static void DrawText(Vector2 position, string text, Color color, bool centered, float offset = 0f, bool outline = true)
		{
			if (position.x >= G.ScreenSize.x || position.x <= 0f || position.y >= G.ScreenSize.y || position.y <= 0f)
			{
				return;
			}
			GUIContent guicontent = new GUIContent(text);
			Vector2 vector = GUI.skin.label.CalcSize(guicontent);
			GUIStyle guistyle = new GUIStyle(G.UISkin.label);
			guistyle.fontSize = 11;
			if (outline)
			{
				guistyle.normal.textColor = Color.black;
				GUI.Label(new Rect(position.x - (centered ? (vector.x / 2f) : 0f) + 1f, position.y + offset + 1f, 300f, 100f), guicontent, guistyle);
				GUI.Label(new Rect(position.x - (centered ? (vector.x / 2f) : 0f) - 1f, position.y + offset - 1f, 300f, 100f), guicontent, guistyle);
				GUI.Label(new Rect(position.x - (centered ? (vector.x / 2f) : 0f) + 1f, position.y + offset - 1f, 300f, 100f), guicontent, guistyle);
				GUI.Label(new Rect(position.x - (centered ? (vector.x / 2f) : 0f) - 1f, position.y + offset + 1f, 300f, 100f), guicontent, guistyle);
			}
			guistyle.normal.textColor = color;
			GUI.Label(new Rect(position.x - (centered ? (vector.x / 2f) : 0f), position.y + offset, 300f, 100f), guicontent, guistyle);
		}

		public static void DrawTextureWord(Vector3 position, Texture2D texture, Vector2 size, bool centered, float offset = 0f)
		{
			Vector3 vector;
			if (G.WorldToScreen(position, out vector, true))
			{
				GUI.DrawTexture(new Rect(vector.x - (centered ? (size.x / 2f) : 0f), vector.y - (centered ? (size.y / 2f) : 0f) + offset, size.x, size.y), texture);
			}
		}

		public static void DrawTextWorld(Vector3 position, string text, Color color, bool centered, float offset = 0f)
		{
			Vector3 vector;
			if (G.WorldToScreen(position, out vector, true))
			{
				DrawingManager.DrawText(vector, text, color, centered, offset, true);
			}
		}

		public static void BeginGL(int mode)
		{
			DrawingManager.DrawMaterial.SetPass(0);
			GL.PushMatrix();
			if (mode != 1)
			{
				if (mode == 7)
				{
					GL.LoadPixelMatrix(0f, (float)Screen.width, (float)Screen.height, 0f);
				}
			}
			else
			{
				GL.LoadPixelMatrix();
			}
			GL.Begin(mode);
		}

		public static void EndGL()
		{
			GL.End();
			GL.PopMatrix();
		}

		public static void DrawLine(Vector3 a, Vector3 b, Color color)
		{
			DrawingManager.BeginGL(1);
			GL.Color(color);
			GL.Vertex3(a.x, a.y, 0f);
			GL.Vertex3(b.x, b.y, 0f);
			DrawingManager.EndGL();
		}

		public static void DrawLine(Vector2 start, Vector2 end, Color color, float thickness)
		{
			DrawingManager.BeginGL(7);
			GL.Color(color);
			Vector2 vector = (end - start).normalized * (thickness / 2f);
			Vector2 vector2 = new Vector2(-vector.y, vector.x);
			GL.Vertex3(start.x + vector2.x, start.y + vector2.y, 0f);
			GL.Vertex3(start.x - vector2.x, start.y - vector2.y, 0f);
			GL.Vertex3(end.x - vector2.x, end.y - vector2.y, 0f);
			GL.Vertex3(end.x + vector2.x, end.y + vector2.y, 0f);
			DrawingManager.EndGL();
		}

		public static void DrawLineWorld(Vector3 a, Vector3 b, Color color)
		{
			Vector3 vector;
			Vector3 vector2;
			if (G.WorldToScreen(a, out vector, false) && G.WorldToScreen(b, out vector2, false))
			{
				DrawingManager.DrawLine(vector, vector2, color);
			}
		}

		public static void DrawFilledRect(Vector2 position, Vector2 size, Color color)
		{
			DrawingManager.BeginGL(7);
			GL.Color(color);
			GL.Vertex3(position.x, position.y, 0f);
			GL.Vertex3(position.x, position.y + size.y, 0f);
			GL.Vertex3(position.x + size.x, position.y + size.y, 0f);
			GL.Vertex3(position.x + size.x, position.y, 0f);
			DrawingManager.EndGL();
		}

		public static void DrawSnapline(Vector2 screenPosition, Vector3 worldPosition, Color color)
		{
			Vector3 vector;
			if (G.WorldToScreen(worldPosition, out vector, false))
			{
				screenPosition.y += (float)Screen.height;
				DrawingManager.DrawLine(screenPosition, vector, color);
			}
		}

		public static void DrawLineWorldArray(Vector3[][] points, Color color)
		{
			DrawingManager.BeginGL(1);
			GL.Color(color);
			foreach (Vector3[] array in points)
			{
				Vector3 vector;
				Vector3 vector2;
				if (G.WorldToScreen(array[0], out vector, false) && G.WorldToScreen(array[1], out vector2, false))
				{
					GL.Vertex3(vector.x, vector.y, 0f);
					GL.Vertex3(vector2.x, vector2.y, 0f);
				}
			}
			DrawingManager.EndGL();
		}

		public static void DrawLineWorldArray(Vector3[][] points, Color color, float thickness)
		{
			DrawingManager.BeginGL(7);
			GL.Color(color);
			foreach (Vector3[] array in points)
			{
				Vector3 vector;
				Vector3 vector2;
				if (G.WorldToScreen(array[0], out vector, true) && G.WorldToScreen(array[1], out vector2, true))
				{
					Vector2 vector3 = (vector2 - vector).normalized * (thickness / 2f);
					Vector2 vector4 = new Vector2(-vector3.y, vector3.x);
					GL.Vertex3(vector.x + vector4.x, vector.y + vector4.y, 0f);
					GL.Vertex3(vector.x - vector4.x, vector.y - vector4.y, 0f);
					GL.Vertex3(vector2.x - vector4.x, vector2.y - vector4.y, 0f);
					GL.Vertex3(vector2.x + vector4.x, vector2.y + vector4.y, 0f);
				}
			}
			DrawingManager.EndGL();
		}

		public static void DrawHealthBar(Vector3 top, Vector3 bottom, float healthPercentage)
		{
			Vector3 vector;
			Vector3 vector2;
			if (G.WorldToScreen(top, out vector, true) && G.WorldToScreen(bottom, out vector2, true))
			{
				float num = Mathf.Abs(vector2.y - vector.y);
				float num2 = num / 3f;
				Vector3 vector3 = new Vector3(num2 * 2f, num);
				Vector3 vector4 = new Vector3(vector.x - vector3.x / 2f, vector.y);
				Vector3 vector5 = new Vector3(vector2.x - vector3.x / 2f, vector2.y);
				Vector3 vector6 = vector4 - vector5;
				float magnitude = vector6.magnitude;
				Vector3 vector7 = vector6 / magnitude;
				Vector3 vector8 = vector5 + vector7 * magnitude * healthPercentage;
				bool flag = healthPercentage > 0.5f;
				float num3 = (flag ? (healthPercentage - 0.5f) : healthPercentage);
				num3 /= 0.5f;
				float num4 = (flag ? (255f * Mathf.Abs(num3 - 1f)) : 255f);
				float num5 = (flag ? 255f : (255f * num3));
				Vector3 vector9 = new Vector3(-10f, 0f);
				DrawingManager.DrawLine(vector5 + vector9, vector4 + vector9, Color.black, 2f);
				DrawingManager.DrawLine(vector5 + vector9, vector8 + vector9, DrawingManager.ColorRGB(num4, num5, 0f), 2f);
			}
		}

		public static void DrawBoxWorld(Vector3 top, Vector3 bottom, Color color, bool outline)
		{
			Vector3 vector;
			Vector3 vector2;
			if (G.WorldToScreen(top, out vector, false) && G.WorldToScreen(bottom, out vector2, false))
			{
				float num = Math.Abs(vector2.y - vector.y);
				float num2 = num / 3f;
				Vector2 vector3 = new Vector2(num2 * 2f, num);
				Vector2 vector4;
				vector4.x = vector.x - vector3.x / 2f;
				vector4.y = vector.y;
				Vector2 vector5;
				vector5.x = vector.x + vector3.x / 2f;
				vector5.y = vector.y;
				Vector2 vector6;
				vector6.x = vector2.x - vector3.x / 2f;
				vector6.y = vector2.y;
				Vector2 vector7;
				vector7.x = vector2.x + vector3.x / 2f;
				vector7.y = vector2.y;
				DrawingManager.BeginGL(1);
				if (outline)
				{
					GL.Color(Color.black);
					GL.Vertex3(vector4.x, vector4.y - 1f, 0f);
					GL.Vertex3(vector5.x, vector5.y - 1f, 0f);
					GL.Vertex3(vector4.x, vector4.y + 1f, 0f);
					GL.Vertex3(vector5.x, vector5.y + 1f, 0f);
					GL.Vertex3(vector5.x, vector5.y + 1f, 0f);
					GL.Vertex3(vector7.x, vector7.y + 1f, 0f);
					GL.Vertex3(vector5.x, vector5.y - 1f, 0f);
					GL.Vertex3(vector7.x, vector7.y - 1f, 0f);
					GL.Vertex3(vector7.x, vector7.y + 1f, 0f);
					GL.Vertex3(vector6.x, vector6.y + 1f, 0f);
					GL.Vertex3(vector7.x, vector7.y - 1f, 0f);
					GL.Vertex3(vector6.x, vector6.y - 1f, 0f);
					GL.Vertex3(vector6.x, vector6.y + 1f, 0f);
					GL.Vertex3(vector4.x, vector4.y + 1f, 0f);
					GL.Vertex3(vector6.x, vector6.y - 1f, 0f);
					GL.Vertex3(vector4.x, vector4.y - 1f, 0f);
				}
				GL.Color(color);
				GL.Vertex3(vector4.x, vector4.y, 0f);
				GL.Vertex3(vector5.x, vector5.y, 0f);
				GL.Vertex3(vector5.x, vector5.y, 0f);
				GL.Vertex3(vector7.x, vector7.y, 0f);
				GL.Vertex3(vector7.x, vector7.y, 0f);
				GL.Vertex3(vector6.x, vector6.y, 0f);
				GL.Vertex3(vector6.x, vector6.y, 0f);
				GL.Vertex3(vector4.x, vector4.y, 0f);
				DrawingManager.EndGL();
			}
		}

		public static Vector2 ProjectWorldPositionToMap(Vector3 worldPosition)
		{
			Vector2 vector = (Vector2)typeof(PlayerDashboardInformationUI).GetMethod("ProjectWorldPositionToMap", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { worldPosition });
			ISleekImage sleekImage = (ISleekImage)typeof(PlayerDashboardInformationUI).GetField("mapImage", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
			return vector * sleekImage.GetAbsoluteSize();
		}

		public static void DrawMapVisuals(ObjectWrapper obj)
		{
			if (obj != null && !(obj.Transform == null))
			{
				Player player = Player.player;
				if (!(((player != null) ? player.transform : null) == null) && obj.IsValid() && obj.Is(EObjectType.SteamPlayer))
				{
					if (obj.player.player.quests.isMemberOfSameGroupAs(Player.player))
					{
						return;
					}
					Vector2 vector = DrawingManager.ProjectWorldPositionToMap(obj.Transform.position);
					DrawingManager.DrawCircle(vector, 4f, Color.red);
					DrawingManager.DrawText(vector + new Vector2(10f, 0f), obj.Name + " (" + obj.CharacterName + ")", Color.white, false, 0f, true);
					return;
				}
			}
		}

		public static bool DrawVisuals(ObjectWrapper obj, Settings.VisualOptions visuals)
		{
			if (obj != null && !(obj.Transform == null))
			{
				Player player = Player.player;
				if (!(((player != null) ? player.transform : null) == null) && obj.IsValid())
				{
					Vector3 position = obj.Transform.position;
					string text = "";
					float num = Vector3.Distance(position, Player.player.transform.position);
					Vector3 vector;
					if (!G.WorldToScreen(position, out vector, true))
					{
						return false;
					}
					if (num > (float)visuals.DistanceLimit)
					{
						return false;
					}
					if (obj.IsDead && !visuals.ShowDead)
					{
						return false;
					}
					if (obj.Type == EObjectType.Vehicle && obj.vehicle.isLocked && obj.vehicle.lockedOwner != Provider.client && !visuals.ShowLocked)
					{
						return false;
					}
					bool flag = false;
					if (obj.Is(EObjectType.Item))
					{
						if (visuals.IsBlacklisted(obj.Name))
						{
							return false;
						}
						flag = visuals.IsWhitelisted(obj.Name);
						if (visuals.OnlyShowWhitelisted && !flag)
						{
							return false;
						}
						if (!visuals.OnlyShowWhitelisted && !flag && !visuals.ItemCategories.IsEnabled(obj.ItemCategory))
						{
							return false;
						}
					}
					Color color = Color.white;
					if (obj.IsDead)
					{
						text += UserInterface.Translate(" *dead*");
						color = new Color(0.9f, 0.38f, 0.34f);
					}
					else if (AimManager.targetObject.IsValid() && obj.IsSame(AimManager.targetObject.Base))
					{
						color = (AimManager.targetObject.IsVisible ? DrawingManager.ColorRGB(255f, 0f, 0f) : DrawingManager.ColorRGB(255f, 255f, 255f));
					}
					else if (obj.IsNetworked && AimManager.Friends.Contains(obj.player.playerID.steamID))
					{
						if (!visuals.ShowFriends)
						{
							return false;
						}
						color = Color.green;
					}
					else
					{
						bool flag2 = false;
						Vector3 vector2;
						if (obj.GetBonePosition(Settings.ETargetBone.Head, out vector2) && AimManager.IsTargetVisible(obj, vector2, false))
						{
							flag2 = true;
						}
						switch (obj.Type)
						{
						case EObjectType.SteamPlayer:
							if (flag2)
							{
								color = DrawingManager.ColorRGB(2f, 197f, 227f);
							}
							else
							{
								color = DrawingManager.ColorRGB(47f, 130f, 186f);
							}
							break;
						case EObjectType.Zombie:
							if (flag2)
							{
								color = DrawingManager.ColorRGB(255f, 255f, 0f);
							}
							else
							{
								color = DrawingManager.ColorRGB(222f, 168f, 53f);
							}
							break;
						case EObjectType.Item:
							if (obj.item == MiscManager.TargetItem)
							{
								color = Color.white;
							}
							else
							{
								switch (obj.ItemCategory)
								{
								case EItemCategory.Base:
									color = DrawingManager.ColorRGB(173f, 119f, 96f);
									break;
								case EItemCategory.Tools:
									color = DrawingManager.ColorRGB(126f, 118f, 186f);
									break;
								case EItemCategory.Crafting:
									color = DrawingManager.ColorRGB(168f, 162f, 162f);
									break;
								case EItemCategory.Melee:
									color = DrawingManager.ColorRGB(185f, 103f, 120f);
									break;
								case EItemCategory.Throwable:
									color = DrawingManager.ColorRGB(101f, 144f, 107f);
									break;
								case EItemCategory.Weapons:
									color = DrawingManager.ColorRGB(85f, 201f, 254f);
									break;
								case EItemCategory.Clothes:
									color = DrawingManager.ColorRGB(178f, 150f, 55f);
									break;
								case EItemCategory.Equipment:
									color = DrawingManager.ColorRGB(209f, 85f, 27f);
									break;
								case EItemCategory.Ammo:
									color = DrawingManager.ColorRGB(108f, 156f, 165f);
									break;
								case EItemCategory.Attachments:
									color = DrawingManager.ColorRGB(27f, 125f, 118f);
									break;
								case EItemCategory.Medical:
									color = DrawingManager.ColorRGB(245f, 64f, 64f);
									break;
								case EItemCategory.Provision:
									color = DrawingManager.ColorRGB(46f, 173f, 43f);
									break;
								case EItemCategory.NonCategorized:
									color = DrawingManager.ColorRGB(220f, 220f, 220f);
									break;
								default:
									color = DrawingManager.ColorRGB(220f, 220f, 220f);
									break;
								}
							}
							break;
						case EObjectType.Vehicle:
							if (obj.vehicle.lockedOwner == Provider.client)
							{
								text += UserInterface.Translate(" *locked by you*");
								color = new Color(0.24f, 0.61f, 0.25f);
							}
							else
							{
								color = Color.magenta;
								if (obj.vehicle.isLocked)
								{
									text += UserInterface.Translate(" *locked*");
								}
							}
							break;
						default:
							return false;
						}
					}
					bool flag3 = true;
					if (obj.Type == EObjectType.Item)
					{
						flag3 = !visuals.HoverIcons || Vector2.Distance(G.ScreenSize / 2f, new Vector2(vector.x, vector.y)) < 20f;
					}
					if (flag && !visuals.OnlyShowWhitelisted)
					{
						DrawingManager.DrawSnapline(new Vector2(G.ScreenSize.x / 2f, 0f), position, Color.white);
					}
					float num2 = 0f;
					if (flag3)
					{
						Vector3 vector3;
						if (visuals.Box && obj.GetBonePosition(Settings.ETargetBone.Head, out vector3))
						{
							DrawingManager.DrawBoxWorld(vector3 + new Vector3(0f, 0.3f), position, color, true);
							color = Color.white;
						}
						if (visuals.Glow)
						{
							obj.EnableGlow(color);
							if (!obj.Is(EObjectType.Item))
							{
								color = Color.white;
							}
						}
						else
						{
							obj.DisableGlow();
						}
						Vector3 vector4;
						Vector3 vector5;
						Vector3 vector6;
						if (visuals.HeadCircle && obj.GetBonePosition(Settings.ETargetBone.Head, out vector4) && G.WorldToScreen(vector4, out vector5, false) && G.WorldToScreen(new Vector3(vector4.x, vector4.y + 0.25f, vector4.z), out vector6, false))
						{
							float num3 = Mathf.Abs(Vector2.Distance(vector6, vector5));
							DrawingManager.DrawCircleWorld(vector4, num3, (color == Color.white) ? Color.red : color);
							color = Color.white;
						}
						if (visuals.Snapline)
						{
							Vector3 vector7;
							if (G.WorldToScreen(position, out vector7, true))
							{
								DrawingManager.DrawLine(new Vector2(G.ScreenSize.x / 2f, G.ScreenSize.y), vector7, new Color(color.r, color.g, color.b, 0.5f), 1.25f);
							}
							color = Color.white;
						}
						if (visuals.Name)
						{
							DrawingManager.DrawTextWorld(position, UserInterface.Translate(obj.Name) + text, color, true, num2);
							num2 += 12f;
							color = Color.white;
							text = "";
						}
						if (visuals.TypeName)
						{
							DrawingManager.DrawTextWorld(position, UserInterface.Translate(obj.TypeName) + text, color, true, num2);
							num2 += 12f;
							color = Color.white;
							text = "";
						}
						if (visuals.ItemInHands)
						{
							DrawingManager.DrawTextWorld(position, UserInterface.Translate(obj.ItemInHands) + text, color, true, num2);
							num2 += 12f;
							color = Color.white;
							text = "";
						}
						if (visuals.Distance)
						{
							DrawingManager.DrawTextWorld(position, ((int)num).ToString() + "m" + text, color, true, num2);
							num2 += 12f;
							color = Color.white;
						}
					}
					else if (visuals.HoverIcons)
					{
						DrawingManager.DrawTextureWord(position, G.CategoryIcons[(int)obj.ItemCategory], new Vector2(18f, 18f), true, 0f);
						num2 += 12f;
						color = Color.white;
					}
					Transform transform;
					if (visuals.HeadAngle && obj.GetBoneTransform(EBoneIndex.Skull, out transform))
					{
						DrawingManager.DrawLineWorld(transform.position + new Vector3(0f, 0.4f), transform.position + transform.forward * 3f, (color == Color.white) ? Color.red : color);
						color = Color.white;
					}
					return true;
				}
			}
			return false;
		}

		private static Texture2D DrawTexture = null;

		private static Material DrawMaterial = null;

		private static Vector4[] circleSegments = new Vector4[30];
	}
}
