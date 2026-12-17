using System;

public static class SdPlayerPrefs
{
	public static bool CanLoad
	{
		[PublicizedFrom(EAccessModifier.Internal)]
		get
		{
			return SaveDataUtils.SaveDataPrefs.CanLoad;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	static SdPlayerPrefs()
	{
	}

	public static float GetFloat(string key)
	{
		try
		{
			return SaveDataUtils.SaveDataPrefs.GetFloat(key);
		}
		catch (Exception innerException)
		{
			throw new Exception("GetFloat(\"" + key + "\")", innerException);
		}
	}

	public static float GetFloat(string key, float defaultValue)
	{
		try
		{
			return SaveDataUtils.SaveDataPrefs.GetFloat(key, defaultValue);
		}
		catch (Exception innerException)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "GetFloat", key, defaultValue), innerException);
		}
	}

	public static void SetFloat(string key, float value)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.SetFloat(key, value);
		}
		catch (Exception innerException)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "SetFloat", key, value), innerException);
		}
	}

	public static int GetInt(string key)
	{
		try
		{
			return SaveDataUtils.SaveDataPrefs.GetInt(key);
		}
		catch (Exception innerException)
		{
			throw new Exception("GetInt(\"" + key + "\")", innerException);
		}
	}

	public static int GetInt(string key, int defaultValue)
	{
		try
		{
			return SaveDataUtils.SaveDataPrefs.GetInt(key, defaultValue);
		}
		catch (Exception innerException)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "GetInt", key, defaultValue), innerException);
		}
	}

	public static void SetInt(string key, int value)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.SetInt(key, value);
		}
		catch (Exception innerException)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "SetInt", key, value), innerException);
		}
	}

	public static string GetString(string key)
	{
		try
		{
			return SaveDataUtils.SaveDataPrefs.GetString(key);
		}
		catch (Exception innerException)
		{
			throw new Exception("GetString(\"" + key + "\")", innerException);
		}
	}

	public static string GetString(string key, string defaultValue)
	{
		try
		{
			return SaveDataUtils.SaveDataPrefs.GetString(key, defaultValue);
		}
		catch (Exception innerException)
		{
			throw new Exception("GetString(\"" + key + "\", \"" + defaultValue + "\")", innerException);
		}
	}

	public static void SetString(string key, string value)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.SetString(key, value);
		}
		catch (Exception innerException)
		{
			throw new Exception("SetString(\"" + key + "\", \"" + value + "\")", innerException);
		}
	}

	public static bool HasKey(string key)
	{
		try
		{
			return SaveDataUtils.SaveDataPrefs.HasKey(key);
		}
		catch (Exception innerException)
		{
			throw new Exception("HasKey(\"" + key + "\")", innerException);
		}
	}

	public static void DeleteKey(string key)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.DeleteKey(key);
		}
		catch (Exception innerException)
		{
			throw new Exception("DeleteKey(\"" + key + "\")", innerException);
		}
	}

	public static void DeleteAll()
	{
		SaveDataUtils.SaveDataPrefs.DeleteAll();
	}

	public static void Save()
	{
		SaveDataUtils.SaveDataPrefs.Save();
		RoamingPrefs.Store?.Save();
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public static void Load()
	{
		SaveDataUtils.SaveDataPrefs.Load();
	}
}
