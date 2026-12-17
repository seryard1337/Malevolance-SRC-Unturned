using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Tarkov
{
	public class DumbHook
	{
		// (get) Token: 0x06000001 RID: 1 RVA: 0x000516B0 File Offset: 0x0004F8B0
		// (set) Token: 0x06000002 RID: 2 RVA: 0x000516B8 File Offset: 0x0004F8B8
		public MethodInfo OriginalMethod { get; private set; }

		// (get) Token: 0x06000003 RID: 3 RVA: 0x000516C1 File Offset: 0x0004F8C1
		// (set) Token: 0x06000004 RID: 4 RVA: 0x000516C9 File Offset: 0x0004F8C9
		public MethodInfo HookMethod { get; private set; }

		public MethodInfo GetMethodByName(Type typeOrig, string nameOrig)
		{
			return typeOrig.GetMethod(nameOrig);
		}

		public DumbHook()
		{
			this.original = null;
			this.OriginalMethod = (this.HookMethod = null);
		}

		public DumbHook(MethodInfo orig, MethodInfo hook)
		{
			this.original = null;
			this.Init(orig, hook);
		}

		public DumbHook(Type typeOrig, string nameOrig, Type typeHook, string nameHook)
		{
			this.original = null;
			this.Init(this.GetMethodByName(typeOrig, nameOrig), this.GetMethodByName(typeHook, nameHook));
		}

		public void Init(MethodInfo orig, MethodInfo hook)
		{
			if (orig == null)
			{
				throw new Exception("original method is not valid");
			}
			if (hook == null)
			{
				throw new Exception("");
			}
			RuntimeHelpers.PrepareMethod(orig.MethodHandle);
			RuntimeHelpers.PrepareMethod(hook.MethodHandle);
			this.OriginalMethod = orig;
			this.HookMethod = hook;
			this.Emplace();
		}

		public object InvokeOriginal(object instance, object[] parameters)
		{
			this.Remove();
			object obj = this.OriginalMethod.Invoke(instance, parameters);
			this.Emplace();
			return obj;
		}

		public object InvokeOriginal(object instance = null)
		{
			this.Remove();
			object obj = this.OriginalMethod.Invoke(instance, new object[0]);
			this.Emplace();
			return obj;
		}

		public unsafe void Emplace()
		{
			if (this.OriginalMethod == null || this.HookMethod == null)
			{
				throw new Exception("invalid methods");
			}
			if (this.original != null)
			{
				return;
			}
			IntPtr functionPointer = this.OriginalMethod.MethodHandle.GetFunctionPointer();
			IntPtr functionPointer2 = this.HookMethod.MethodHandle.GetFunctionPointer();
			if (IntPtr.Size == 8)
			{
				this.original = new byte[12];
				uint num;
				DumbHook.Import.VirtualProtect(functionPointer, 12U, 64U, out num);
				byte* ptr = (byte*)(void*)functionPointer;
				int num2 = 0;
				while ((long)num2 < 12L)
				{
					this.original[num2] = ptr[num2];
					num2++;
				}
				*ptr = 72;
				ptr[1] = 184;
				*(IntPtr*)(ptr + 2) = functionPointer2;
				ptr[10] = byte.MaxValue;
				ptr[11] = 224;
				DumbHook.Import.VirtualProtect(functionPointer, 12U, num, out num);
			}
		}

		public unsafe void Remove()
		{
			if (this.original == null)
			{
				return;
			}
			uint num = (uint)this.original.Length;
			IntPtr functionPointer = this.OriginalMethod.MethodHandle.GetFunctionPointer();
			uint num2;
			DumbHook.Import.VirtualProtect(functionPointer, num, 64U, out num2);
			byte* ptr = (byte*)(void*)functionPointer;
			int num3 = 0;
			while ((long)num3 < (long)((ulong)num))
			{
				ptr[num3] = this.original[num3];
				num3++;
			}
			DumbHook.Import.VirtualProtect(functionPointer, num, 64U, out num2);
			this.original = null;
		}

		private const uint HOOK_SIZE_X64 = 12U;

		private const uint HOOK_SIZE_X86 = 7U;

		private byte[] original;

		internal class Import
		{
			[DllImport("kernel32.dll", SetLastError = true)]
			internal static extern bool VirtualProtect(IntPtr address, uint size, uint newProtect, out uint oldProtect);
		}
	}
}
