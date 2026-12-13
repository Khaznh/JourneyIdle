using UnityEngine;

public class ProgessionManager : Singleton<ProgessionManager>
{
    public bool isCompleteChapter1 = false;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }
}
