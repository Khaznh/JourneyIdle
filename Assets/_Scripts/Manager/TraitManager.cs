using UnityEngine;

public class TraitManager : Singleton<TraitManager>
{
    public TraitSO trait;

    public int attackPlus = 0;
    public int healthPlus = 0;
    public int defencePlus = 0;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
}
