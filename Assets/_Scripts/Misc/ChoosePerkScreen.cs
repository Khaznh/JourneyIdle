using UnityEngine;

public class ChoosePerkScreen : MonoBehaviour
{
    public GameObject perkHolder;

    private void OnEnable()
    {
        FlowManager.Instance.Pause();
    }

    private void OnDisable()
    {
        FlowManager.Instance.Resume();
    }
}
