using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainScanner : MonoBehaviour
{
    [SerializeField] private ParticleSystem scannerParticle;
    [SerializeField] private float cooldownTime = 3f;
    [SerializeField] private AudioSource soundSource;
    private bool canScan = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && canScan)
        {
            ScanTerrain();
        }
    }

    private void ScanTerrain()
    {
        soundSource.Play();
        scannerParticle.Play();
        canScan = false;
        StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        yield return new WaitForSeconds(cooldownTime);
        canScan = true;
    }
}
