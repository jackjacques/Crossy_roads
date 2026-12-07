using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LaneGenerator : MonoBehaviour
{
    [Header("Références")]
    public Transform player;
    public GameObject grassLanePrefab;
    public GameObject roadLanePrefab;
    public GameObject[] treePrefab;

    [Header("Paramètres de génération")]
    public int lanesAhead = 20;
    public int lanesBehind = 8;
    public int playWidth = 6; // Jouable de -6 à +6

    private int nextZ = -5;
    private List<GameObject> activeLanes = new List<GameObject>();

    void Start()
    {
        if (treePrefab == null || treePrefab.Length == 0) return;
        // Génère le départ (les premières lignes jusqu'à Z = 2 sont de l'herbe sûre)
        while (nextZ < lanesAhead)
        {
            SpawnNextLane();
        }
    }

    void Update()
    {
        if (player == null) return;

        // Génère de nouvelles lignes devant le joueur
        while (nextZ < player.position.z + lanesAhead)
        {
            SpawnNextLane();
        }

        // Détruit les lignes trop loin derrière
        while (activeLanes.Count > 0 && activeLanes[0].transform.position.z < player.position.z - lanesBehind)
        {
            Destroy(activeLanes[0]);
            activeLanes.RemoveAt(0);
        }
    }

    void SpawnNextLane()
    {
        GameObject lane;

        // Zone de départ sécurisée en herbe autour du joueur (Z <= 2)
        if (nextZ <= 2)
        {
            lane = Instantiate(grassLanePrefab, new Vector3(0, 0, nextZ), Quaternion.identity, transform);
            SpawnTreesOnGrass(lane.transform, isSafeZone: true);
        }
        else
        {
            // 60% de routes, 40% d'herbe
            bool spawnRoad = Random.value < 0.6f;
            GameObject prefabToUse = spawnRoad ? roadLanePrefab : grassLanePrefab;
            lane = Instantiate(prefabToUse, new Vector3(0, 0, nextZ), Quaternion.identity, transform);

            if (!spawnRoad)
            {
                SpawnTreesOnGrass(lane.transform, isSafeZone: false);
            }
        }

        activeLanes.Add(lane);
        nextZ++;
    }

    void SpawnTreesOnGrass(Transform laneTransform, bool isSafeZone)
    {
        for (int x = -10; x <= 10; x++)
        {
            GameObject prefab = treePrefab[Random.Range(0, treePrefab.Length)];
            // Bordures extérieures toujours bloquées par des arbres (décor + mur naturel)
            if (Mathf.Abs(x) > playWidth)
            {
                Instantiate(prefab, new Vector3(x, 0, laneTransform.position.z), Quaternion.identity, laneTransform);
            }
            // Dans la zone jouable : arbres aléatoires (sauf sur la case de départ (0,0))
            else if (!isSafeZone && Random.value < 0.2f)
            {
                Instantiate(prefab, new Vector3(x, 0, laneTransform.position.z), Quaternion.identity, laneTransform);
            }
        }
    }
}