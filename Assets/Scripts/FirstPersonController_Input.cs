using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

[RequireComponent(typeof(FirstPersonController))]
public class FirstPersonController_Input : MonoBehaviour
{
    FirstPersonController controller;
    private NewInpuySystem input;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<FirstPersonController>();
        input = new NewInpuySystem();
        input.Enable();
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void FixedUpdate()
    {
        controller.Move(input.Player.Movimiento.ReadValue<Vector2>(), Time.fixedDeltaTime);
    }
    private void LateUpdate()
    {
        controller.Look(input.Player.Vista.ReadValue<Vector2>(), Time.fixedDeltaTime);
    }
}
