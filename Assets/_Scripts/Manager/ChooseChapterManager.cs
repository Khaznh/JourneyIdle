using UnityEngine;

public class ChooseChapterManager : Singleton<ChooseChapterManager>
{
    public ChapterData chooseChapterData;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }
}
