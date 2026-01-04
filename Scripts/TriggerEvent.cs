using UnityEngine;
using UnityEngine.Events;

public class ConditionalTrigger : MonoBehaviour
{
    public enum ConditionType
    {
        None,
        MossKnightDefeated,
        // Add more as your game grows
    }

    [Header("Condition Settings")]
    public ConditionType condition;
    public bool invertCondition = false;   // <- NEW

    [Header("Events")]
    public UnityEvent onConditionMet;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;


        bool result = CheckCondition();

        // apply inversion
        if (invertCondition)
            result = !result;

        if (result)
            onConditionMet?.Invoke();
    }

    private bool CheckCondition()
    {
        if (GameManager.Instance == null)
            return false;

        switch (condition)
        {
            case ConditionType.None:
                return true;

            case ConditionType.MossKnightDefeated:
                return GameManager.Instance.mossKnightDefeated;

            default:
                return false;
        }
    }
}
