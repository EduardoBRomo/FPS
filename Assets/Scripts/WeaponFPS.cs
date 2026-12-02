using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System;

public class WeaponFPS : MonoBehaviour
{
    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }
    [SerializeField] WeaponFiringMode weaponFiringMode;
    [SerializeField] ProjectileFPS prefabProjectile;
    [SerializeField] Transform cameraOrientation;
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

    private void Update()
    {
        Shoot();
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"{weaponFiringMode} | Magazine {currentAmmo} / {magazineSize}" + $"| in inventory {ammoInInventory}");
    }

    private void OnEnable()
    {
        shoot.action.Enable();
        reload.action.Enable();
        switchWeapon1.action.Enable();
        switchWeapon2.action.Enable();
    }

    private void OnDisable()
    {
        shoot.action.Disable();
        reload.action.Disable();
        switchWeapon1.action.Disable();
        switchWeapon2.action.Disable();
    }

    private void Shoot()
    {
        if (currentAmmo == 0)
        {
            Debug.Log("Cargador vacío");
            return;
        }

        currentAmmo--;
        if (weaponFiringMode == WeaponFiringMode.RaycastWeapon)
        {
            ShootRayCast();
        }
        else
        {
            Instantiate(prefabProjectile, cameraOrientation.position, cameraOrientation.rotation);
        }
    }

    private void ShootRayCast()
    {

    }
}