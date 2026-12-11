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
    [SerializeField, Range(1, 30)] private int magazineSize = 30;
    [SerializeField] private float reloadTime;
    [SerializeField, Range(0, 10)] int chargersLeft;
    [SerializeField] private int currentAmmo;
    private bool reloading;
    public int targetsDestroyed;

    private void Awake()
    {
        currentAmmo = magazineSize;
        ShowWeaponFiringMode();
    }

    private void Update()
    {
        if (shoot.action.WasPressedThisFrame())
        {
            Shoot();
        }
        if (reload.action.WasPressedThisFrame())
        {
            if (chargersLeft > 0)
            {
                Debug.Log("Recarga");
                currentAmmo = magazineSize;
                chargersLeft--;
            }
            else
            {
                Debug.Log("I need more bullets");
            }
            
        }

        if (switchWeapon1.action.WasPressedThisFrame())
        {
            weaponFiringMode = WeaponFiringMode.RaycastWeapon;
        }

        if (switchWeapon2.action.WasPressedThisFrame())
        {
            weaponFiringMode = WeaponFiringMode.ProjectileWeapon;
        }
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"{weaponFiringMode} | Magazine {currentAmmo} / {magazineSize}" + $"| in inventory {chargersLeft}");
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

        Debug.Log($"{weaponFiringMode} | Magazine {currentAmmo} / {magazineSize}" + $"| in inventory {chargersLeft}");
    }

    private void ShootRayCast()
    {
        bool hasImpacted = Physics.Raycast(cameraOrientation.position, cameraOrientation.forward, 
            out RaycastHit impact, weaponRange, impactLayer, QueryTriggerInteraction.Ignore);

        if (!hasImpacted)
        {
            Debug.Log("No hay ningun impacto registrado");
            Debug.DrawRay(cameraOrientation.position, cameraOrientation.forward * weaponRange, Color.red, 10f);
            return;
        }

        Collider surface = impact.collider;
        Debug.DrawRay(cameraOrientation.position, cameraOrientation.forward * weaponRange, Color.green, 10f);
        Debug.Log($"Raycast impacta con {surface.name}", surface);

        if (impact.collider.TryGetComponent(out PracticeTargetFPS target))
        {
            target.RegisterHit();
            AddPoints();
        }
    }

    public void AddPoints()
    {
        targetsDestroyed++;
        Debug.Log("Has destruido " + targetsDestroyed + " dianas");
    }
}