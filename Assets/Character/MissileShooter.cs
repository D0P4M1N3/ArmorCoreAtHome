using UnityEngine;

public class MissileShooter : MonoBehaviour
{
    public GameObject missilePrefab;
    public Transform shootOrigin;
    public int missileCount = 3;
    public float missileSpeed = 20f;
    public float detectionRadius = 50f;
    public LayerMask enemyLayer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ShootMissiles();
        }
    }

    void ShootMissiles()
    {
        Collider[] targets = Physics.OverlapSphere(transform.position, detectionRadius, enemyLayer);

        // Sort targets by distance
        System.Array.Sort(targets, (a, b) =>
            Vector3.Distance(transform.position, a.transform.position)
            .CompareTo(Vector3.Distance(transform.position, b.transform.position)));

        int missilesToShoot = Mathf.Min(missileCount, targets.Length);

        for (int i = 0; i < missilesToShoot; i++)
        {
            GameObject missile = Instantiate(missilePrefab, shootOrigin.position, Quaternion.identity);
            Missile missileScript = missile.GetComponent<Missile>();
            if (missileScript != null)
            {
                missileScript.SetTarget(targets[i].transform, missileSpeed);
            }
        }
    }
}
