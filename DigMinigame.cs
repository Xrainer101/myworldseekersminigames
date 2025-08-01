using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DigMinigame : MonoBehaviour
{
    public Texture2D imageTexture;
    private Texture2D modifiedTexture;
    private Image imageComponent;

    void Start()
    {
        imageComponent = GetComponent<Image>();
        // Duplicate the original texture to modify
        modifiedTexture = new Texture2D(imageTexture.width, imageTexture.height, imageTexture.format, false);
        Graphics.CopyTexture(imageTexture, modifiedTexture);
        imageComponent.sprite = Sprite.Create(modifiedTexture, new Rect(0, 0, modifiedTexture.width, modifiedTexture.height), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 localMousePosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(imageComponent.rectTransform, Input.mousePosition, null, out localMousePosition);

            // Convert to texture coordinates
            float pivotOffsetX = imageComponent.rectTransform.pivot.x * imageComponent.rectTransform.rect.width;
            float pivotOffsetY = imageComponent.rectTransform.pivot.y * imageComponent.rectTransform.rect.height;

            // Adjust localMousePosition based on the pivot
            int x = (int)(localMousePosition.x + pivotOffsetX);
            int y = (int)(localMousePosition.y + pivotOffsetY);

            // Scale to the texture size
            x = (int)(x * (modifiedTexture.width / imageComponent.rectTransform.rect.width));
            y = (int)(y * (modifiedTexture.height / imageComponent.rectTransform.rect.height));

            // Get the aspect ratio of the RectTransform
            float aspectRatioX = imageComponent.rectTransform.rect.width / imageComponent.rectTransform.rect.height;
            float aspectRatioY = imageComponent.rectTransform.rect.height / imageComponent.rectTransform.rect.width;

            PunchHoleAt(x, y, 50, aspectRatioX, aspectRatioY); // Adjust the radius as needed
        }
    }

    void PunchHoleAt(int x, int y, int radius, float aspectRatioX, float aspectRatioY)
    {
        for (int i = -radius; i <= radius; i++)
        {
            for (int j = -radius; j <= radius; j++)
            {
                // Adjust for the aspect ratio
                int adjustedX = Mathf.Clamp(x + (int)(i * aspectRatioX), 0, modifiedTexture.width - 1);
                int adjustedY = Mathf.Clamp(y + (int)(j * aspectRatioY * 0.75), 0, modifiedTexture.height - 1);

                if (i * i + j * j <= radius * radius)
                {
                    modifiedTexture.SetPixel(adjustedX, adjustedY, Color.clear);
                }
            }
        }
        modifiedTexture.Apply();
    }
}