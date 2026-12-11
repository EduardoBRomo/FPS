using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System;
using TMPro;
using UnityEngine.SceneManagement;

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
    [SerializeField] private TMP_Text reloadText, noAmmoText, ammoText, targetsText, winnerText, loserText;
    private bool reloading;
    public int targetsDestroyed;

    private void Awake()
    {
        currentAmmo = magazineSize;
        ShowWeaponFiringMode();
    }

    private void Start()
    {
        reloadText.gameObject.SetActive(false);
        noAmmoText.gameObject.SetActive(false);
        winnerText.gameObject.SetActive(false);
        loserText.gameObject.SetActive(false);
        targetsText.text = "Dianas destruidas: " + targetsDestroyed + " de 12";
    }

    private void Update()
    {
        ammoText.text = "Balas: " + currentAmmo + "\nTamaño del cargador: " + magazineSize + "\nCargadores: " + chargersLeft;
        targetsText.text = "Dianas destruidas: " + targetsDestroyed + " de 12";

        if (shoot.action.WasPressedThisFrame())
        {
            Shoot();
        }

        if (reload.action.WasPressedThisFrame())
        {
            if (!reloading && chargersLeft > 0 && currentAmmo < magazineSize)
            {
                StartCoroutine(ReloadWeapon());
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

        if (targetsDestroyed == 12)
        {
            winnerText.gameObject.SetActive(true);
            StartCoroutine(EndGame());
        }
        
        if (targetsDestroyed != 12 && currentAmmo == 0 && chargersLeft == 0)
        {
            loserText.gameObject.SetActive(true);
            loserText.text = "Has perdido pero has destruido " + targetsDestroyed + " dianas.";
            StartCoroutine(EndGame());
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
        if (reloading)
        {
            Debug.Log("No puedes disparar mientras recargas");
            return;
        }

        if (currentAmmo == 0)
        {
            Debug.Log("Cargador vacío");
            noAmmoText.gameObject.SetActive(true);
            return;
        }
        else
        {
            noAmmoText.gameObject.SetActive(false);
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
        }
    }

    public void AddPoints()
    {
        targetsDestroyed++;
        Debug.Log("Has destruido " + targetsDestroyed + " dianas");
    }

    private IEnumerator ReloadWeapon()
    {
        reloading = true;

        reloadText.gameObject.SetActive(true);

        Debug.Log("Recargando");

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = magazineSize;
        chargersLeft--;

        reloading = false;

        Debug.Log("Recarga completa");
        reloadText.gameObject.SetActive(false);
        noAmmoText.gameObject.SetActive(false);

        ShowWeaponFiringMode();
    }

    private IEnumerator EndGame()
    {
        yield return new WaitForSeconds(reloadTime * 2);
        SceneManager.LoadScene("SampleScene");
    }
}