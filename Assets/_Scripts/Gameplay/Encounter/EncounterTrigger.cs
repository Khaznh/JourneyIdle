using UnityEngine;

public class EncounterTrigger : MonoBehaviour
{
    [SerializeField] private EncounterType encounterType;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponentInParent<Entity>() == null)
        {
            return;
        }

        EventManager.Instance.OnEncounterTriggerEvent(encounterType);
    }
}
