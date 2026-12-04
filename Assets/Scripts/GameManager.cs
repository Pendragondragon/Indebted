using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController Player;
    public Skills Skills;
    public ProgressionMenu ProgressionMenu;
    public SkillsTree SkillsTree;

    [Header("Persistent Progression")]
    public Attributes PersistentAttributes = new Attributes();
    public int PersistentAvailablePoints = 0;
    public bool HasPersistentPoints = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (PersistentAttributes == null)
        {
            PersistentAttributes = new Attributes();
        }

        Skills = Skills.Instance;
        BindSceneReferences();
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
        BindSceneReferences();
        ApplyPersistentStateToScene();
    }

    public void BindSceneReferences()
    {
        PlayerController scenePlayer = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
        if (scenePlayer != null)
        {
            Player = scenePlayer;
        }

        ProgressionMenu sceneMenu = FindFirstObjectByType<ProgressionMenu>(FindObjectsInactive.Include);
        if (sceneMenu != null)
        {
            ProgressionMenu = sceneMenu;
        }

        SkillsTree sceneSkillsTree = FindFirstObjectByType<SkillsTree>(FindObjectsInactive.Include);
        if (sceneSkillsTree != null)
        {
            SkillsTree = sceneSkillsTree;
        }

        Skills = Skills.Instance;
    }

    public void ApplyPersistentStateToScene()
    {
        if (PersistentAttributes == null)
        {
            PersistentAttributes = new Attributes();
        }

        if (ProgressionMenu != null)
        {
            ProgressionMenu.base_attributes = PersistentAttributes.Clone();
            ProgressionMenu.preview_attributes = PersistentAttributes.Clone();

            if (HasPersistentPoints)
            {
                ProgressionMenu.SetPointsFromPersistent(PersistentAvailablePoints);
            }
            else
            {
                ProgressionMenu.SyncPreviewFromBase();
            }
        }

        if (SkillsTree != null)
        {
            SkillsTree.RefreshUI();
        }
    }

    public void CommitFromMenu(Attributes confirmedAttributes, int remainingPoints)
    {
        PersistentAttributes = confirmedAttributes != null ? confirmedAttributes.Clone() : new Attributes();
        PersistentAvailablePoints = remainingPoints;
        HasPersistentPoints = true;
    }

    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.numpad8Key.wasPressedThisFrame)
        {
            SaveSystem.Save();
        }

        if (Keyboard.current.numpad9Key.wasPressedThisFrame)
        {
            SaveSystem.Load();
        }
    }

    public void GrantPoints(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        PersistentAvailablePoints += amount;
        HasPersistentPoints = true;

        if (ProgressionMenu != null)
        {
            ProgressionMenu.SetPointsFromPersistent(PersistentAvailablePoints);
        }
    }

    public void AddAvailablePoints(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        PersistentAvailablePoints += amount;
        HasPersistentPoints = true;

        if (ProgressionMenu != null)
        {
            ProgressionMenu.available_points = PersistentAvailablePoints;
            ProgressionMenu.RefreshUI();
        }
    }

    public void AwardScenePoints(int points)
    {
        if (points <= 0)
        {
            return;
        }

        int current = HasPersistentPoints
            ? PersistentAvailablePoints
            : (ProgressionMenu != null ? ProgressionMenu.available_points : 0);

        PersistentAvailablePoints = current + points;
        HasPersistentPoints = true;

        if (ProgressionMenu != null)
        {
            ProgressionMenu.SetPointsFromPersistent(PersistentAvailablePoints);
        }
    }
}