using UnityEngine;

public class ProgessionManager : Singleton<ProgessionManager>
{
    [Header("Resource")]
    public int gem = 0;
    public int gold = 0;

    [Header("Progess var")]
    public int levelArchive = 0;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);

        EventManager.Instance.OnResourceTypeChange += SaveRes;
        LoadSave();
    }

    private void OnDisable()
    {
        EventManager.Instance.OnResourceTypeChange -= SaveRes;
    }

    private void LoadSave()
    {
        PlayerPrefs.GetInt("Collected_Gem", 0);
        PlayerPrefs.GetInt("Collected_Gold", 0);
    }

    private void SaveRes(ResourceType resourceType)
    {
        switch (resourceType)
        {
            case ResourceType.Gem:
                PlayerPrefs.SetInt("Collected_Gem", gem);
                break;
            case ResourceType.Coin:
                PlayerPrefs.SetInt("Collected_Gold", gold);
                break;
        }
    }
}

public enum ResourceType
{
    None,
    Gem,
    Coin
}