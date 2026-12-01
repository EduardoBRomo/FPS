using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System;

public class WeaponFPS : MonoBehaviour
{
    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }
    [SerializeField] InputActionReference shoot, reload, switchWeapon1, switchWeapon2;
    [SerializeField] LayerMask impactLayer;
    [SerializeField] private float weaponRange;
    [SerializeField, Range(1, 30)] private int magazineSize;
    [SerializeField] private float reloadTime;
    [SerializeField] int ammoInInventory;
    private int currentAmmo;
    private bool reloading;

    private void Awake()
    {
        currentAmmo = magazineSize;
        ShowWeaponFiringMode();
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"{WeaponFiringMode} | Magazine {currentAmmo} / {magazineSize}" + $"| in inventory {ammoInInventory}");
    }

    private void OnEnable()
    {
        shoot.action.Enable();
        reload.action.Enable();
        switchWeapon1.action.Enable();
        switchWeapon2.action.Enable();
    }

    private void Disable()
    {
        shoot.action.Disable();
        reload.action.Disable();
        switchWeapon1.action.Disable();
        switchWeapon2.action.Disable();
    }
}