using System;
using System.Collections.Generic;
using System.Reflection;

namespace Multiupdater;

internal static class UpdaterText
{
	private static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		["au_checking"] = "Checking for updates",
		["au_update_found"] = "Update found! {0} -> {1}",
		["au_versions"] = "Local version: {0}  Remote version: {1}",
		["au_github_unreachable"] = "GitHub unreachable",
		["au_latest"] = "You're running the latest version.",
		["au_outdated"] = "The multiplayer mod is out of date.",
		["au_prerelease"] = "You're running the pre-release build.",
		["au_github_unreachable_version"] = "GitHub unreachable when retrieving the version.",
		["au_stage_success"] = "Update ready.",
		["au_downloading"] = "Downloading",
		["au_github_unreachable_long"] = "GitHub seems to be unreachable. Check your internet connection and GitHub's status.",
		["au_unpacking"] = "Unpacking",
		["au_unzip_failed"] = "Failed to unpack the update. The download may be corrupted. Please try again.",
		["au_staged"] = "Update ready! Restart the game to apply it.",
		["mmst_button_checkupdate"] = "Check for Updates",
		["mmst_button_checkupdate_desc"] = "Automatically install a new version of MP mod, if available.",
		["mmst_button_restart"] = "Restart the Game",
		["mmst_button_restart_desc"] = "Restart to apply update."
	};

	private const int FailureBackoffMs = 5000;

	private static MethodInfo _langGet;

	private static int _nextResolveAttempt = Environment.TickCount;

	private static bool _failureLogged;

	internal static string Get(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		if (TryGetFromMainMod(key, out var text))
		{
			return text;
		}
		if (English.TryGetValue(key, out var value))
		{
			return value;
		}
		return key;
	}

	internal static string Format(string key, params object[] arguments)
	{
		string text = Get(key);
		if (arguments == null || arguments.Length == 0)
		{
			return text;
		}
		try
		{
			return string.Format(text, arguments);
		}
		catch (FormatException)
		{
			return text;
		}
	}

	private static bool TryGetFromMainMod(string key, out string text)
	{
		text = null;
		try
		{
			if (_langGet == null)
			{
				if (IsInFailureBackoff())
				{
					return false;
				}
				_langGet = FindLangGet();
				if (_langGet == null)
				{
					_nextResolveAttempt = Environment.TickCount + 5000;
					return false;
				}
			}
			string text2 = _langGet.Invoke(null, new object[2] { key, true }) as string;
			if (string.IsNullOrEmpty(text2))
			{
				return false;
			}
			if (text2.StartsWith("ERROR_NO_LOCALE_", StringComparison.Ordinal))
			{
				return false;
			}
			text = text2;
			return true;
		}
		catch (Exception ex)
		{
			_langGet = null;
			_nextResolveAttempt = Environment.TickCount + 5000;
			if (!_failureLogged)
			{
				_failureLogged = true;
				Exception ex2 = ((ex is TargetInvocationException { InnerException: not null } ex3) ? ex3.InnerException : ex);
				try
				{
					AutoUpdater.LogError("UpdaterText: falling back to English (" + ex2.GetType().Name + ": " + ex2.Message + ")");
				}
				catch
				{
				}
			}
			return false;
		}
	}

	private static bool IsInFailureBackoff()
	{
		return Environment.TickCount - _nextResolveAttempt < 0;
	}

	private static MethodInfo FindLangGet()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			Type type;
			try
			{
				type = assembly.GetType("Together.Lang", throwOnError: false);
			}
			catch
			{
				continue;
			}
			if (type == null)
			{
				continue;
			}
			MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (IsLangGet(methodInfo))
				{
					return methodInfo;
				}
			}
		}
		return null;
	}

	private static bool IsLangGet(MethodInfo method)
	{
		if (method.Name != "Get" || method.ReturnType != typeof(string))
		{
			return false;
		}
		ParameterInfo[] parameters = method.GetParameters();
		if (parameters.Length == 2 && IsStringParameter(parameters[0].ParameterType))
		{
			return IsBoolParameter(parameters[1].ParameterType);
		}
		return false;
	}

	private static bool IsStringParameter(Type type)
	{
		if (!(type == typeof(string)))
		{
			return type == typeof(string).MakeByRefType();
		}
		return true;
	}

	private static bool IsBoolParameter(Type type)
	{
		if (!(type == typeof(bool)))
		{
			return type == typeof(bool).MakeByRefType();
		}
		return true;
	}
}
