using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    public void StartSpawning()
    {
        gc = FindObjectOfType<GameControllerScript>();
        StartCoroutine(Spawn());
    }

    IEnumerator Spawn()
    {
        int projectileIndex__ = UnityEngine.Random.Range(0, projectiles.Length);

        GameObject projectile__ = Instantiate(projectiles[projectileIndex__]);

        Transform __EntranceTransform = projectileStartingPoints[gc.null_EntranceID].transform;
        projectile__.transform.position = new Vector3(__EntranceTransform.position.x,2f,__EntranceTransform.position.z);
        while (true) {
            int projectileIndex = UnityEngine.Random.Range(0, projectiles.Length);

            GameObject projectile = Instantiate(projectiles[projectileIndex]);

            locationSelector.GetNewTargetHallway();
            projectile.transform.position = new Vector3(locationSelector.transform.position.x, 2f, locationSelector.transform.position.z);
            yield return new WaitForSeconds(5f);
        }
    }

    public AILocationSelectorScript locationSelector;

    public GameObject[] projectiles;

    public GameObject[] projectileStartingPoints;

    private GameControllerScript gc;
}
