using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Unturned
{
	public class TestComponent : MonoBehaviour
	{
		[DllImport("kernel32.dll")]
		private static extern bool AllocConsole();

		private void Start()
		{
			TestComponent.AllocConsole();
			Console.SetOut(new StreamWriter(Console.OpenStandardOutput())
			{
				AutoFlush = true
			});
			Console.WriteLine("start in test component called!");
			DrawingManager.Initialize();
		}

		private void OnGUI()
		{
			if (this.startdrawing)
			{
				DrawingManager.DrawCrosshair(4f, Color.red);
			}
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Insert))
			{
				this.startdrawing = !this.startdrawing;
				Console.WriteLine(string.Format("setting startdrawing to: {0}", this.startdrawing));
			}
		}

		private bool startdrawing;
	}
}
