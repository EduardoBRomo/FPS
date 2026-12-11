using UnityEngine;
using System.Collections;

public class PracticeTargetFPS : MonoBehaviour
{
    private int hits = 0, hitsRecquired = 2;
    [SerializeField] private Material hitMaterial;
    private WeaponFPS weapon;

    private void Start()
    {
        weapon = FindFirstObjectByType<WeaponFPS>();
    }

    public void RegisterHit()
    {
        hits++;
        
        GetComponent<Renderer>().material = hitMaterial;

        if (hits == hitsRecquired)
        {
            gameObject.SetActive(false);

            if (weapon != null)
            {
                weapon.AddPoints();
            }
        }
    }
}