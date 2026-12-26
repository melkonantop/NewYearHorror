using UnityEngine;

public static class SaveGame
{
    private const string StageKey = "NYH_STAGE";
    private const string MandarinKey = "NYH_MANDARINS";
    private const string HasSaveKey = "NYH_HAS_SAVE";

    public static void SaveStage(int stage)
    {
        PlayerPrefs.SetInt(StageKey, stage);
        PlayerPrefs.SetInt(HasSaveKey, 1);
        PlayerPrefs.Save();
    }

    public static int LoadStage()
    {
        return PlayerPrefs.GetInt(StageKey, 0);
    }

    public static bool HasSave()
    {
        return PlayerPrefs.GetInt(HasSaveKey, 0) == 1;
    }

    public static void SaveCollectibles(int count)
    {
        PlayerPrefs.SetInt(MandarinKey, count);
        PlayerPrefs.Save();
    }

    public static int LoadCollectibles()
    {
        return PlayerPrefs.GetInt(MandarinKey, 0);
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(StageKey);
        PlayerPrefs.DeleteKey(MandarinKey);
        PlayerPrefs.DeleteKey(HasSaveKey);
        PlayerPrefs.Save();
    }
}
