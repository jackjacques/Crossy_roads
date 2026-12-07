using System.Collections;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    public GameObject[] vehiclePrefabs;
    public float minSpeed = 3f;
    public float maxSpeed = 7f;
    public float minSpawnInterval = 1.5f;
    public float maxSpawnInterval = 3.2f;

    private int direction;
    private float speed;
    private float spawnX = 10f;

    void Start()
    {
        if (vehiclePrefabs == null || vehiclePrefabs.Length == 0) return;

        direction = Random.value > 0.5f ? 1 : -1;
        speed = Random.Range(minSpeed, maxSpeed);

        // Pré-remplit la route avec 2 voitures déjà en circulation au lancement
        SpawnVehicleAt(Random.Range(-6f, -1f));
        SpawnVehicleAt(Random.Range(2f, 7f));

        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnInterval, maxSpawnInterval));
            SpawnVehicleAt(-direction * spawnX);
        }
    }

    void SpawnVehicleAt(float xPos)
    {
        GameObject prefab = vehiclePrefabs[Random.Range(0, vehiclePrefabs.Length)];
        Vector3 spawnPos = new Vector3(xPos, 0f, transform.position.z);
        Quaternion rotation = Quaternion.Euler(0f, direction == 1 ? 90f : -90f, 0f);

        GameObject car = Instantiate(prefab, spawnPos, rotation, transform);
        VehicleMover mover = car.GetComponent<VehicleMover>();
        if (mover != null) mover.speed = speed;
    }
}