using UnityEngine;
using Vuforia;

public class ChangeAccessory : MonoBehaviour
{
    public GameObject[] accessories;
    private int currentIndex = -1;

    void Start()
    {
        foreach (var acc in accessories)
            SetVisible(acc, false);

        // Prueba con DefaultObserverEventHandler
        var handler = GetComponent<DefaultObserverEventHandler>();
        if (handler != null)
            handler.OnTargetFound.AddListener(OnTargetFound);
    }

    void OnTargetFound()
    {
        foreach (var acc in accessories)
            SetVisible(acc, false);

        if (currentIndex >= 0)
            SetVisible(accessories[currentIndex], true);
    }

    public void ChangeAccessoryRandomly()
    {
        if (accessories.Length == 0) return;

        int newIndex;
        do
        {
            newIndex = Random.Range(0, accessories.Length);
        } while (newIndex == currentIndex && accessories.Length > 1);

        if (currentIndex >= 0)
            SetVisible(accessories[currentIndex], false);

        SetVisible(accessories[newIndex], true);
        currentIndex = newIndex;
    }

    void SetVisible(GameObject obj, bool visible)
    {
        foreach (Renderer r in obj.GetComponentsInChildren<Renderer>())
            r.enabled = visible;
    }
}