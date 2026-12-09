using UnityEngine;

public class ChapterSetUpController : Singleton<ChapterSetUpController>
{
    [SerializeField] private ChapterData chapterData;
    
    private float currentX = 0f;

    private void OnEnable()
    {
        chapterData = ChooseChapterManager.Instance.chooseChapterData;
        SetUp();
    }

    private void SetUp()
    {
        foreach (var node in chapterData.chapterData)
        {
            currentX += node.distanceFromPreviousNode;
            
            foreach (var enemy in node.enemiesInNode)
            {   
                Instantiate(enemy, new Vector3(currentX, 1.5f, 0), Quaternion.identity);
                currentX++;
            }
        }
    }
}
