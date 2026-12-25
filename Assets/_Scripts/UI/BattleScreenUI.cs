using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleScreenUI : MonoBehaviour
{
    private ChapterData chapterData;

    [SerializeField] private TextMeshProUGUI chapterName;
    [SerializeField] private Image chapterImg;
    [SerializeField] private Button chapterButton;
    [SerializeField] private Button moreButton;
    [SerializeField] private GameObject moreScreen;

    private void OnEnable()
    {
        chapterData = ChooseChapterController.Instance.SetUp();
        chapterName.text = chapterData.chapterName;
        chapterImg.sprite = chapterData.chapterSprite;

        chapterButton.onClick.AddListener(() =>
        {
            ChooseChapterManager.Instance.chooseChapterData = chapterData;
            FlowManager.Instance.ChangeScene("GameScene");
        });

        moreButton.onClick.AddListener(() => 
        {
            UIController.Instance.AddScreen(moreScreen);
        });
    }
}
