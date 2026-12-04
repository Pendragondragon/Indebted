using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystem : MonoBehaviour
{
    private static SaveSystem instance;
    private static SaveData saveData = new SaveData();

    [System.Serializable]
    public struct SaveData
    {
        public PlayerSaveData PlayerData;
        public SkillsSaveData SkillsData;
        public AttributesSaveData AttributesData;
        public int AvailablePoints;
        public bool HasSavedPoints;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(ApplySaveAfterFrame());
    }

    private IEnumerator ApplySaveAfterFrame()
    {
        yield return null;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.BindSceneReferences();
        }

        Load();

        if (GameManager.Instance != null && SceneManager.GetActiveScene().buildIndex > 0)
        {
            GameManager.Instance.GrantPoints(5);
        }
    }

    public static string SaveFileName()
    {
        return Application.persistentDataPath + "/save.save";
    }

    public static void Save()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.BindSceneReferences();
        }

        HandleSaveData();

        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(SaveFileName(), json);
        Debug.Log("[SaveSystem] Saved:\n" + json);
    }

    private static void HandleSaveData()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("[SaveSystem] GameManager.Instance is null.");
            return;
        }

        if (GameManager.Instance.Player != null)
        {
            GameManager.Instance.Player.Save(ref saveData.PlayerData);
        }

        if (GameManager.Instance.Skills != null)
        {
            GameManager.Instance.Skills.Save(ref saveData.SkillsData);
        }

        Attributes sourceAttributes = GameManager.Instance.ProgressionMenu != null && GameManager.Instance.ProgressionMenu.base_attributes != null
            ? GameManager.Instance.ProgressionMenu.base_attributes
            : GameManager.Instance.PersistentAttributes;

        if (sourceAttributes != null)
        {
            sourceAttributes.Save(ref saveData.AttributesData);
            GameManager.Instance.PersistentAttributes = sourceAttributes.Clone();
        }

        if (GameManager.Instance.ProgressionMenu != null)
        {
            saveData.AvailablePoints = GameManager.Instance.ProgressionMenu.available_points;
            saveData.HasSavedPoints = true;
            GameManager.Instance.PersistentAvailablePoints = GameManager.Instance.ProgressionMenu.available_points;
            GameManager.Instance.HasPersistentPoints = true;
        }
        else if (GameManager.Instance.HasPersistentPoints)
        {
            saveData.AvailablePoints = GameManager.Instance.PersistentAvailablePoints;
            saveData.HasSavedPoints = true;
        }
    }

    private static void HandleLoadData()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("[SaveSystem] GameManager.Instance is null.");
            return;
        }

        if (GameManager.Instance.Player != null)
        {
            GameManager.Instance.Player.Load(saveData.PlayerData);
        }

        if (GameManager.Instance.Skills != null)
        {
            GameManager.Instance.Skills.Load(saveData.SkillsData);
        }

        if (saveData.HasSavedPoints && !GameManager.Instance.HasPersistentPoints)
        {
            GameManager.Instance.PersistentAvailablePoints = saveData.AvailablePoints;
            GameManager.Instance.HasPersistentPoints = true;
        }

        Attributes loadedAttrs = new Attributes();
        loadedAttrs.Load(saveData.AttributesData);
        GameManager.Instance.PersistentAttributes = loadedAttrs.Clone();

        if (saveData.HasSavedPoints)
        {
            GameManager.Instance.PersistentAvailablePoints = saveData.AvailablePoints;
            GameManager.Instance.HasPersistentPoints = true;
        }

        if (GameManager.Instance.ProgressionMenu != null)
        {
            GameManager.Instance.ProgressionMenu.base_attributes = loadedAttrs.Clone();
            if (saveData.HasSavedPoints)
            {
                GameManager.Instance.ProgressionMenu.available_points = saveData.AvailablePoints;
            }
            GameManager.Instance.ProgressionMenu.SyncPreviewFromBase();
        }

        if (GameManager.Instance.SkillsTree != null)
        {
            GameManager.Instance.SkillsTree.RefreshUI();
        }
    }

    public static void Load()
    {
        if (!File.Exists(SaveFileName()))
        {
            return;
        }

        string saveContent = File.ReadAllText(SaveFileName());
        saveData = JsonUtility.FromJson<SaveData>(saveContent);
        HandleLoadData();
    }
}