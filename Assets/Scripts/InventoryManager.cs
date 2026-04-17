using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class InventoryManager : MonoBehaviour
{
    public RectTransform openButton;
    public RectTransform rect;

    float startPosX;
    float startPosY;
    float startWidth;
    float startHeight;

    float dimensionX;
    float dimensionY;

    private void Start()
    {
        rect.gameObject.SetActive(false);
        startWidth = rect.sizeDelta.x;
        startHeight = rect.sizeDelta.y;
        startPosX = rect.position.x;
        startPosY = rect.position.y;
        openButton.gameObject.SetActive(true);
        dimensionX = 1.0f;
        dimensionY = 1.0f;
    }

    private void Update()
    {
        if (InputManager.inputSystem.Player.Inventario.WasPressedThisFrame())
            ToggleInventory();
    }

    public void ToggleInventory()
    {
        rect.gameObject.SetActive(!rect.gameObject.activeSelf);
        openButton.gameObject.SetActive(!openButton.gameObject.activeSelf);
    }

    public void HorizontalSlider(float value)
    {
        dimensionX = value;
        ApplyDimension();
    }
    public void VerticalSlider(float value)
    {
        dimensionY = value;
        ApplyDimension();
    }

    void ApplyDimension()
    {
        float newPosX = startPosX * -dimensionX;
        //float newPosY = startPosY * dimensionY;
        float newWidth = startWidth * dimensionX;
        //float newHeight = startHeight * dimensionY;
        rect.sizeDelta = new Vector2 (newWidth, rect.sizeDelta.y);
        rect.position = new Vector2 (-newPosX, rect.position.y);
    }
}
