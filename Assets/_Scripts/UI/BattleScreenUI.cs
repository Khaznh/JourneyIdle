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
    [SerializeField] private GameObject rewardScreen;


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

    public void Reward()
    {
        GameObject ins = UIController.Instance.AddScreen(rewardScreen);
        int index = Mathf.Max(0, ins.transform.parent.childCount - 2);
        ins.transform.SetSiblingIndex(index);
    }
}
