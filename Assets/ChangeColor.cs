using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    public GameObject model;
    private Renderer _renderer;

    void Start()
    {
        _renderer = model.GetComponent<Renderer>();
    }

    public void ChangeColorRandomly()
    {
        Material[] mats = _renderer.materials;
        Color newColor = new Color(Random.value, Random.value, Random.value);

        mats[3].color = newColor; // Color1
        mats[1].color = newColor;
        mats[2].color = newColor;

        _renderer.materials = mats;
    }
}