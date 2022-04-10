
using UnityEngine;
using UnityEditor;

/// <summary>
/// タイムスケールをショートカットキーで変更するコマンド
/// </summary>
public class ChangeTimeScale {

	[MenuItem ("Window/TimeScale/ × 2 %#RIGHT")]
	public static void  TimeScale2X () {
		if (!Application.isPlaying) return;
		Time.timeScale *= 2;
		Debug.Log("Time.timeScale = " + Time.timeScale);
	}

	[MenuItem ("Window/TimeScale/ ÷ 2 %#LEFT")]
	public static void  TimeScaleHalf () {
		if (!Application.isPlaying) return;
		Time.timeScale *= 0.5f;
		Debug.Log("Time.timeScale = " + Time.timeScale);
	}

	[MenuItem ("Window/TimeScale/ + 0.1 %#UP")]
	public static void  TimeScalePlusLittle () {
		if (!Application.isPlaying) return;
		Time.timeScale += 0.1f;
		Debug.Log("Time.timeScale = " + Time.timeScale);
	}

	[MenuItem ("Window/TimeScale/ - 0.1 %#DOWN")]
	public static void  TimeScaleMinusLittle () {
		if (!Application.isPlaying) return;
		Time.timeScale -= 0.1f;
		Debug.Log("Time.timeScale = " + Time.timeScale);
	}

	[MenuItem ("Window/TimeScale/ Reset 1 %#0")]
	public static void  TimeScaleReset () {
		if (!Application.isPlaying) return;
		Time.timeScale = 1;
		Debug.Log("Time.timeScale = " + Time.timeScale);
	}
}