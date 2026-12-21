using System.Collections.Generic;
using UnityEngine;

public class ChooseChapterController : Singleton<ChooseChapterController>
{
    public List<ChapterData> chapterDatas = new();

    public ChapterData SetUp()
    {
        for (int i = 0; i < chapterDatas.Count; i++)
        {
            if (chapterDatas[i] != null & !chapterDatas[i].isComplete)
            {
                return chapterDatas[i];
            }
        }

        return null;
    }
}
