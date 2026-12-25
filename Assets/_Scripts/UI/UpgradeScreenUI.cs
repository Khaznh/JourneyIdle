using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Audio.GeneratorInstance;

public class UpgradeScreenUI : MonoBehaviour
{
    private TraitSO currentTrait;

    [SerializeField] private Transform content;
    [SerializeField] private GameObject traitItemPrefab;
    [SerializeField] private GameObject traitLinePrefab;
    [SerializeField] private float nor = -280f;
    [SerializeField] private float spe = 280f;
    [SerializeField] private float startY = 30f;
    [SerializeField] private float yDistance = 30f;
    [SerializeField] private float topShell = 60f;

    [SerializeField] private GameObject temp;

    [Header("Spawn Details")]
    [SerializeField] private GameObject bubbleNorScreen;
    [SerializeField] private GameObject bubbleCanNotBuyScreen;
    [SerializeField] private GameObject bubbleCanBuyScreen;

    [Header("Sprite icon")]
    [SerializeField] private Sprite coinSprite;
    [SerializeField] private Sprite gemSprite;

    private List<TraitItemUI> norTrait = new();
    private List<TraitItemUI> speTrait = new();

    private TraitSliderUI norSlider;
    private TraitSliderUI speSlider;

    private void OnEnable()
    {
        SpawnTraitUI();

        EventManager.Instance.OnTraitDetail += ShowTraitDetail;
        EventManager.Instance.OnTraitBuy += BuyTrait;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnTraitDetail -= ShowTraitDetail;
        EventManager.Instance.OnTraitBuy -= BuyTrait;
    }

    private void SpawnTraitUI()
    {
        currentTrait = TraitManager.Instance.trait;

        float flagNor = startY;
        float flagSpe = startY;

        foreach (var trait in currentTrait.norTraits)
        {
            GameObject traitItem = Instantiate(traitItemPrefab, content);
            RectTransform rt = traitItem.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(nor, flagNor);

            norTrait.Add(traitItem.GetComponent<TraitItemUI>());
            SetUpTraitItem(traitItem.GetComponent<TraitItemUI>(), trait);
            flagNor += yDistance;
        }

        foreach (var trait in currentTrait.speTraits)
        {
            GameObject traitItem = Instantiate(traitItemPrefab, content);
            RectTransform rt = traitItem.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(spe, flagSpe);

            speTrait.Add(traitItem.GetComponent<TraitItemUI>());
            SetUpTraitItem(traitItem.GetComponent<TraitItemUI>(), trait);
            flagSpe += yDistance * 6;
        }

        GameObject norSlide = Instantiate(traitLinePrefab, content);
        norSlide.GetComponent<RectTransform>().anchoredPosition = new Vector2(nor, startY);
        SetHeightForSlide(norTrait, norSlide);
        norSlide.transform.SetAsFirstSibling();
        norSlider = norSlide.GetComponent<TraitSliderUI>();
        SetUpTraitSlider(norSlider, currentTrait.norTraits);

        GameObject speSlide = Instantiate(traitLinePrefab, content);
        speSlide.GetComponent<RectTransform>().anchoredPosition = new Vector2(spe, startY);
        SetHeightForSlide(speTrait, speSlide);
        speSlide.transform.SetAsFirstSibling();
        speSlider = speSlide.GetComponent<TraitSliderUI>();
        SetUpTraitSlider(speSlider, currentTrait.speTraits);

        SetHeightForContent();
    }

    private void ShowTraitDetail(Trait trait)
    {
        GameObject temp = null;

        foreach (var traitItem in norTrait)
        {
            if (traitItem.trait.traitID == trait.traitID)
            {
                temp = traitItem.gameObject;
            }
        }

        foreach (var traitItem in speTrait)
        {
            if (traitItem.trait.traitID == trait.traitID)
            {
                temp = traitItem.gameObject;
            }
        }

        GameObject ins;

        if (trait.isUnlocked)
        {
            ins = UIController.Instance.AddScreen(bubbleNorScreen, content);
            ins.GetComponent<BubbleNorScreenUI>().moveTrans.GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.GetComponent<RectTransform>().anchoredPosition.x, temp.GetComponent<RectTransform>().anchoredPosition.y + 100);
            ins.GetComponent<BubbleNorScreenUI>().title.text = trait.title;
            ins.GetComponent<BubbleNorScreenUI>().desc.text = trait.description;
            return;
        }

        if (ProgessionManager.Instance.levelArchive < trait.levelCodition)
        {
            ins = UIController.Instance.AddScreen(bubbleCanNotBuyScreen, content);
            ins.GetComponent<BubbleCanNotBuyScreenUI>().moveTrans.GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.GetComponent<RectTransform>().anchoredPosition.x, temp.GetComponent<RectTransform>().anchoredPosition.y + 100);
            ins.GetComponent<BubbleCanNotBuyScreenUI>().warning.text = $"UNLOCK AFTER CHAPTER {trait.levelCodition}";
            ins.GetComponent<BubbleCanNotBuyScreenUI>().title.text = trait.title;
            ins.GetComponent<BubbleCanNotBuyScreenUI>().desc.text = trait.description;
            return;
        }

        if (!IsPreviousTraitItemUnlocked(trait))
        {
            ins = UIController.Instance.AddScreen(bubbleCanNotBuyScreen, content);
            ins.GetComponent<BubbleCanNotBuyScreenUI>().moveTrans.GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.GetComponent<RectTransform>().anchoredPosition.x, temp.GetComponent<RectTransform>().anchoredPosition.y + 100);
            ins.GetComponent<BubbleCanNotBuyScreenUI>().warning.text = $"UNLOCK PREVIOUS NODES";
            ins.GetComponent<BubbleCanNotBuyScreenUI>().title.text = trait.title;
            ins.GetComponent<BubbleCanNotBuyScreenUI>().desc.text = trait.description;
            return;
        }

        ins = UIController.Instance.AddScreen(bubbleCanBuyScreen, content);
        ins.GetComponent<BubbleCanBuyScreenUI>().moveTrans.GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.GetComponent<RectTransform>().anchoredPosition.x, temp.GetComponent<RectTransform>().anchoredPosition.y + 100);
        ins.GetComponent<BubbleCanBuyScreenUI>().title.text = trait.title;
        ins.GetComponent<BubbleCanBuyScreenUI>().desc.text = trait.description;
        ins.GetComponent<BubbleCanBuyScreenUI>().trait = trait;

        switch (trait.resoureTypePay)
        {
            case ResourceType.Gem:
                ins.GetComponent<BubbleCanBuyScreenUI>().icon.sprite = gemSprite;
                if (ProgessionManager.Instance.gem >= trait.price)
                {
                    ins.GetComponent<BubbleCanBuyScreenUI>().iconText.text = $"<color=#4ADE80>{ProgessionManager.Instance.gem}</color>/{trait.price}";
                }
                else
                {
                    ins.GetComponent<BubbleCanBuyScreenUI>().iconText.text = $"<color=#FF4D4D>{ProgessionManager.Instance.gem}</color>/{trait.price}";
                }
                break;
            case ResourceType.Coin:
                if (ProgessionManager.Instance.gold >= trait.price)
                {
                    ins.GetComponent<BubbleCanBuyScreenUI>().iconText.text = $"<color=#4ADE80>{ProgessionManager.Instance.gold}</color>/{trait.price}";
                }
                else
                {
                    ins.GetComponent<BubbleCanBuyScreenUI>().iconText.text = $"<color=#FF4D4D>{ProgessionManager.Instance.gold}</color>/{trait.price}";
                }
                ins.GetComponent<BubbleCanBuyScreenUI>().icon.sprite = coinSprite;
                break;
        }
    }

    private void BuyTrait(Trait trait)
    {
        switch (trait.resoureTypePay)
        {
            case ResourceType.Gem:
                if (ProgessionManager.Instance.gem >= trait.price)
                {
                    ProgessionManager.Instance.gem -= trait.price;
                    EventManager.Instance.OnResourceTypeChangeEvent(trait.resoureTypePay);
                    trait.isUnlocked = true;

                    foreach (var item in norTrait)
                    {
                        if (item.trait.traitID == trait.traitID)
                        {
                            item.Unlock();
                        }
                    }

                    foreach (var item in speTrait)
                    {
                        if (item.trait.traitID == trait.traitID)
                        {
                            item.Unlock();
                        }
                    }


                    SetUpTraitSlider(norSlider, currentTrait.norTraits);
                    SetUpTraitSlider(speSlider, currentTrait.speTraits);
                }
                break;
            case ResourceType.Coin:
                if (ProgessionManager.Instance.gold >= trait.price)
                {
                    ProgessionManager.Instance.gold -= trait.price;
                    EventManager.Instance.OnResourceTypeChangeEvent(trait.resoureTypePay);
                    trait.isUnlocked = true;

                    foreach (var item in norTrait)
                    {
                        if (item.trait.traitID == trait.traitID)
                        {
                            item.Unlock();
                        }
                    }

                    foreach (var item in speTrait)
                    {
                        if (item.trait.traitID == trait.traitID)
                        {
                            item.Unlock();
                        }
                    }


                    SetUpTraitSlider(norSlider, currentTrait.norTraits);
                    SetUpTraitSlider(speSlider, currentTrait.speTraits);
                }   
                break;
        }

        UIController.Instance.RemoveScreen();
    }

    private void SetUpTraitSlider(TraitSliderUI traitSliderUI, List<Trait> listTrait)
    {
        float index = -1;

        for (int i = 0; i < listTrait.Count; i++)
        {
            if (listTrait[i].isUnlocked == true)
            {
                index++;
            }
        }

        if (index < 0)
        {
            index = 0;
        }

        traitSliderUI.fillImage.fillAmount = index / listTrait.Count;
    }

    private void SetUpTraitItem(TraitItemUI ins, Trait target)
    {
        ins.trait = target;
        ins.icon.sprite = target.traitIcon;
        ins.Spawn(target.isUnlocked);
    }

    private bool IsPreviousTraitItemUnlocked(Trait trait)
    {
        if (trait == null) return false;

        for (int i = 0; i < norTrait.Count; i++)
        {
            if (norTrait[i].trait.traitID == trait.traitID)
            {
                return i == 0 || norTrait[i - 1].trait.isUnlocked;
            }
        }

        for (int i = 0; i < speTrait.Count; i++)
        {
            if (speTrait[i].trait.traitID == trait.traitID)
            {
                return i == 0 || speTrait[i - 1].trait.isUnlocked;
            }
        }

        return false;
    }

    private void SetHeightForSlide(List<TraitItemUI> traitItemUIs, GameObject slide)
    {
        float length = traitItemUIs[traitItemUIs.Count - 1].GetComponent<RectTransform>().anchoredPosition.y - traitItemUIs[0].GetComponent<RectTransform>().anchoredPosition.y;

        RectTransform rt = slide.GetComponent<RectTransform>();
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, length);
        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, rt.anchoredPosition.y + (length / 2));
    }

    private void SetHeightForContent()
    {
        float height = norTrait[norTrait.Count - 1].GetComponent<RectTransform>().anchoredPosition.y;
        height += 100; // trait item / 2
        height += topShell;

        content.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

        temp.transform.SetAsFirstSibling();
    }
}
