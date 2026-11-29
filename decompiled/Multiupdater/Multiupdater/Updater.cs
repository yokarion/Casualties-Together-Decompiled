using System.Threading.Tasks;

namespace Multiupdater;

internal static class Updater
{
	public static async Task<bool> InitiateUpdate(string ArchiveURL)
	{
		AutoupdaterGUI.ShowUpdateButton = false;
		FileOperations.InitTempDirectory();
		AutoUpdater.LogMessage(UpdaterText.Get("au_downloading"));
		string zippedPath;
		try
		{
			zippedPath = await FileOperations.DownloadArchive(ArchiveURL);
		}
		catch
		{
			AutoUpdater.LogError(UpdaterText.Get("au_github_unreachable_long"));
			goto IL_00eb;
		}
		AutoUpdater.LogMessage(UpdaterText.Get("au_unpacking"));
		try
		{
			FileOperations.UnzipFiles(zippedPath);
		}
		catch
		{
			AutoUpdater.LogError(UpdaterText.Get("au_unzip_failed"));
			goto IL_00eb;
		}
		AutoUpdater.LogMessage(UpdaterText.Get("au_staged"));
		return true;
		IL_00eb:
		FileOperations.ClearTempDirectory();
		AutoupdaterGUI.ShowUpdateButton = true;
		return false;
	}
}
