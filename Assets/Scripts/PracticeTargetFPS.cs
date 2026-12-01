using UnityEngine;
using System.Collections;

public class PracticeTargetFPS : MonoBehaviour
{
    public void RegisterHit()
    {
        Debug.Log("Muere por favor");
        gameObject.SetActive(false);
    }
}
