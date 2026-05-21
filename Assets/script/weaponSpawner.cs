using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class weaponSpawner : MonoBehaviour
{
    [Header("References")]
    [Tooltip("List of weapon prefabs to spawn")]
    public List<GameObject> weapons;

    [Header("Spawn Area Bounds")]
    [Tooltip("Minimum bounds for weapon spawn area")]
    public Vector3 minBounds;
    [Tooltip("Maximum bounds for weapon spawn area")]
    public Vector3 maxBounds;

    [Header("Spawn Settings")]
    [Tooltip("Time interval (in seconds) for weapon spawn")]
    public float spawnInterval = 10f;

    private GameObject currentWeapon;

    private void Start()
    {
        if (weapons == null || weapons.Count == 0)
        {
            //Debug.LogError("No weapons assigned to the spawner!");
            return;
        }

        // Spawn the first weapon immediately
        SpawnWeapon();

        // Start the repeated spawning
        StartCoroutine(SpawnWeaponPeriodically());
    }

    private void SpawnWeapon()
    {
        // Destroy the previous weapon if it exists
        if (currentWeapon != null)
        {
            Destroy(currentWeapon);
        }

        // Choose a random weapon from the list
        GameObject weaponToSpawn = weapons[Random.Range(0, weapons.Count)];

        // Generate a random position within the bounds
        Vector3 randomPosition = new Vector3(
            Random.Range(minBounds.x, maxBounds.x),
            Random.Range(minBounds.y, maxBounds.y),
            Random.Range(minBounds.z, maxBounds.z)
        );

        // Spawn the weapon and store the reference
        currentWeapon = Instantiate(weaponToSpawn, randomPosition, Quaternion.identity);
    }

    private IEnumerator SpawnWeaponPeriodically()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnWeapon();
        }
    }
}
