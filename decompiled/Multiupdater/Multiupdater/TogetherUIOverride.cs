using System;
using CasualtiesTogetherUtils;
using TMPro;
using Together;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Multiupdater;

internal static class TogetherUIOverride
{
	private static bool _CHECKFORUPDATEBUTTON_IS_RESTART;

	private static bool _CHECKFORUPDATEBUTTON_OnStageSuccess_isBound;

	public static GameObject RealUpdateButton;

	public static TextMeshProUGUI RealUpdateStatusText;

	internal static void BuildUpdateButton()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		RectTransform content = SettingsMenu_Start_MultiplayerPatch.content;
		string text = UpdaterText.Get("mmst_button_checkupdate");
		GameObject g = default(GameObject);
		Button button = default(Button);
		TextMeshProUGUI val = default(TextMeshProUGUI);
		SettingsMenu_Start_MultiplayerPatch.CreateSettingButton(ref text, ref SettingsMenu_Start_MultiplayerPatch.contentHeight, ref g, ref button, ref val);
		SettingsMenu_Start_MultiplayerPatch.UpdateButton = g;
		RealUpdateButton = g;
		string text2;
		if (_CHECKFORUPDATEBUTTON_IS_RESTART)
		{
			GameObject obj = g;
			text = UpdaterText.Get("mmst_button_restart");
			text2 = UpdaterText.Get("mmst_button_restart_desc");
			SettingsMenu_Start_MultiplayerPatch.SetSettingNameAndTooltip(obj, ref text, ref text2);
		}
		else
		{
			GameObject obj2 = g;
			text = UpdaterText.Get("mmst_button_checkupdate");
			text2 = UpdaterText.Get("mmst_button_checkupdate_desc");
			SettingsMenu_Start_MultiplayerPatch.SetSettingNameAndTooltip(obj2, ref text, ref text2);
		}
		((UnityEvent)button.onClick).AddListener((UnityAction)delegate
		{
			((Selectable)button).interactable = false;
			if (_CHECKFORUPDATEBUTTON_IS_RESTART)
			{
				Util.DelayCallLambda(0.01f, (Delegate)(Action)delegate
				{
					Plugin.RestartGame();
				});
			}
			else
			{
				if (!_CHECKFORUPDATEBUTTON_OnStageSuccess_isBound)
				{
					_CHECKFORUPDATEBUTTON_OnStageSuccess_isBound = true;
					AutoUpdater.OnStageSuccess = (Action)Delegate.Combine(AutoUpdater.OnStageSuccess, (Action)delegate
					{
						AutoUpdater.LogMessage(UpdaterText.Get("au_stage_success"));
						if (Plugin.IsExeSameAsInSteam())
						{
							_CHECKFORUPDATEBUTTON_IS_RESTART = true;
							((Selectable)button).interactable = true;
							GameObject obj5 = g;
							string text5 = UpdaterText.Get("mmst_button_restart");
							string text6 = UpdaterText.Get("mmst_button_restart_desc");
							SettingsMenu_Start_MultiplayerPatch.SetSettingNameAndTooltip(obj5, ref text5, ref text6);
						}
					});
				}
				AutoUpdater.StartChecking();
				Util.PlayUISound((UISoundType)1, 1f, 1f);
				GameObject obj4 = g;
				string text3 = UpdaterText.Get("mmst_button_checkupdate");
				string text4 = UpdaterText.Get("mmst_button_checkupdate_desc");
				SettingsMenu_Start_MultiplayerPatch.SetSettingNameAndTooltip(obj4, ref text3, ref text4);
			}
		});
		RectTransform component = g.GetComponent<RectTransform>();
		component.anchorMax -= Vector2.right * 0.5f;
		component.offsetMin += Vector2.one * 10f;
		component.offsetMax -= Vector2.one * 10f;
		GameObject obj3 = Utils.Create("Special/GameSettingDropdown", (Transform)(object)content);
		TMP_Dropdown component2 = ((Component)obj3.transform.GetChild(1)).GetComponent<TMP_Dropdown>();
		if ((Object)(object)component2 != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)component2).gameObject);
		}
		RectTransform component3 = obj3.GetComponent<RectTransform>();
		component3.sizeDelta += component3.sizeDelta * Vector2.up * 1f;
		RealUpdateStatusText = obj3.GetComponentInChildren<TextMeshProUGUI>();
		((TMP_Text)RealUpdateStatusText).verticalAlignment = (VerticalAlignmentOptions)256;
		((TMP_Text)RealUpdateStatusText).alignment = (TextAlignmentOptions)257;
		TextMeshProUGUI realUpdateStatusText = RealUpdateStatusText;
		((Graphic)realUpdateStatusText).color = ((Graphic)realUpdateStatusText).color * 0.8f;
		SettingsMenu_Start_MultiplayerPatch.UpdateStatusText = RealUpdateStatusText;
		text = AutoUpdater.Status;
		text2 = null;
		SettingsMenu_Start_MultiplayerPatch.SetupSetting(obj3, ref text, ref text2, ref SettingsMenu_Start_MultiplayerPatch.contentHeight);
	}

	internal static void DrawUpdateButton()
	{
		string status = AutoUpdater.Status;
		GUI.skin.label.alignment = (TextAnchor)0;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (_CHECKFORUPDATEBUTTON_IS_RESTART)
		{
			if (GUILayout.Button(UpdaterText.Get("mmst_button_restart"), Array.Empty<GUILayoutOption>()))
			{
				Util.DelayCallLambda(0.01f, (Delegate)(Action)delegate
				{
					Plugin.RestartGame();
				});
			}
			string text = UpdaterText.Get("mmst_button_restart_desc");
			UIMainMenu.DoTooltipOnLastGUIRectNoLang(ref text);
		}
		else
		{
			if (GUILayout.Button(UpdaterText.Get("mmst_button_checkupdate"), Array.Empty<GUILayoutOption>()))
			{
				if (!_CHECKFORUPDATEBUTTON_OnStageSuccess_isBound)
				{
					_CHECKFORUPDATEBUTTON_OnStageSuccess_isBound = true;
					AutoUpdater.OnStageSuccess = (Action)Delegate.Combine(AutoUpdater.OnStageSuccess, (Action)delegate
					{
						AutoUpdater.LogMessage(UpdaterText.Get("au_stage_success"));
						if (Plugin.IsExeSameAsInSteam())
						{
							_CHECKFORUPDATEBUTTON_IS_RESTART = true;
						}
					});
				}
				AutoUpdater.StartChecking();
				Util.PlayUISound((UISoundType)1, 1f, 1f);
			}
			string text = UpdaterText.Get("mmst_button_checkupdate_desc");
			UIMainMenu.DoTooltipOnLastGUIRectNoLang(ref text);
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		bool wordWrap = GUI.skin.label.wordWrap;
		GUI.skin.label.wordWrap = true;
		GUILayout.Label(status, Array.Empty<GUILayoutOption>());
		GUI.skin.label.wordWrap = wordWrap;
		GUILayout.EndHorizontal();
	}
}
