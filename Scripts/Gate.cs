using UnityEngine;

public class Gate : MonoBehaviour
{
    private BoxCollider2D box;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        box.enabled = false;
    }

    // Update is called once per frame
    public void Activate()
    {
        box.enabled = true;
    }

    public void Deactivate()
    {
        box.enabled = false;
    }
}
