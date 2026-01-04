using UnityEngine;
using Pathfinding;

[RequireComponent(typeof(AIDestinationSetter))]
public class AutoSetPlayerTarget : MonoBehaviour
{
    void Awake()
    {
        AIDestinationSetter setter = GetComponent<AIDestinationSetter>();

        // Find player by tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            setter.target = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("AutoSetPlayerTarget: No GameObject with tag 'Player' found!");
        }
    }
}
