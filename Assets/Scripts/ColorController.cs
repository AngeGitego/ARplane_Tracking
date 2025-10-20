using UnityEngine;

public class ColorController : MonoBehaviour
{
    // The only change is here: The variable type is now SingleObjectSpawner
    public SingleObjectSpawner objectSpawner;
    private Renderer objectRenderer;

    private void ChangeColor(Color newColor)
    {
        if (objectRenderer == null)
        {
            // We use the new variable name to find the object
            GameObject spawnedObject = objectSpawner.GetSpawnedObject();
            if (spawnedObject != null)
            {
                objectRenderer = spawnedObject.GetComponent<Renderer>();
            }
        }

        if (objectRenderer != null)
        {
            objectRenderer.material.color = newColor;
        }
    }

    // These functions remain exactly the same
    public void SetColorRed() { ChangeColor(Color.red); }
    public void SetColorGreen() { ChangeColor(Color.green); }
    public void SetColorBlue() { ChangeColor(Color.blue); }
}