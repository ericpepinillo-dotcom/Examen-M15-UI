using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class InventoryManager : MonoBehaviour
{
    public RectTransform rect;

    private NewInpuySystem input;
    private void Start()
    {
        input = new NewInpuySystem();
        input.Enable();
    }
    private void Update()
    {
        if (input.Player.Inventario.WasPressedThisFrame())
        {
            if (rect.gameObject.activeSelf)
            {
                rect.gameObject.SetActive(false);
            }
            else
            {
                rect.gameObject.SetActive(true);
            }
            
        }
    }

    public void CloseInventory()
    {
        rect.gameObject.SetActive(false);
    }

    public void ChangeWidth(float slider)
    {
        rect.sizeDelta = new Vector2 (slider, rect.sizeDelta.y);
    }
    public void ChangeHeight(float slider)
    {
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, slider);
    }
}
