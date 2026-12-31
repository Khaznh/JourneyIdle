using UnityEngine;

public class ProgessionManager : Singleton<ProgessionManager>
{
    [Header("Resource")]
    public int gem = 0;
    public int gold = 0;
    public int rareKey = 0;
    public int epicKey = 0;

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
        gem = PlayerPrefs.GetInt("Collected_Gem", 0);
        gold =  PlayerPrefs.GetInt("Collected_Gold", 0);
        rareKey =  PlayerPrefs.GetInt("Rare_Key", 0);
        epicKey = PlayerPrefs.GetInt("Epic_Key", 0);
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
            case ResourceType.RareKey:
                PlayerPrefs.SetInt("Rare_Key", rareKey);
                break;
            case ResourceType.EpicKey:
                PlayerPrefs.SetInt("Epic_Key", epicKey);
                break;
        }
    }
}

public enum ResourceType
{
    None,
    Gem,
    Coin,
    RareKey,
    EpicKey
}