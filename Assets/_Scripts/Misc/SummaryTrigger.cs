using UnityEngine;

public class SummaryTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.GetComponentInParent<Entity>() != null)
        {
            EventManager.Instance.OnSumaryEvent();
        }
    }
}
