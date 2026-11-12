using System.Collections.Generic;
using UnityEngine;

public class ArenaDecorSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] decorPrefabArray;
    [SerializeField] private int decorCount = 16;
    [SerializeField] private Vector2 spawnAreaHalfSize = new Vector2(8.6f, 4.3f);
    [SerializeField] private float minDistanceBetweenDecor = 2.4f;
    [SerializeField] private float minDistanceFromCenter = 2f;
    [SerializeField] private float maxTiltAngle = 25f;
    [SerializeField] private int maxTriesPerDecor = 12;

    private List<Vector2> usedPositionList;

    private void Start()
    {
        //the casino props are placed fresh every run, so the floor never looks the same twice
        usedPositionList = new List<Vector2>();

        for (int i = 0; i < decorCount; i++)
        {
            SpawnDecor();
        }
    }

    private void SpawnDecor()
    {
        //a random spot can land on top of another prop, so try a few times and give up if the floor is full
        for (int tryCount = 0; tryCount < maxTriesPerDecor; tryCount++)
        {
            Vector2 position = new Vector2(
                Random.Range(-spawnAreaHalfSize.x, spawnAreaHalfSize.x),
                Random.Range(-spawnAreaHalfSize.y, spawnAreaHalfSize.y));

            if (!IsPositionFree(position)) continue;

            usedPositionList.Add(position);

            Transform decorPrefab = decorPrefabArray[Random.Range(0, decorPrefabArray.Length)];
            Quaternion rotation = Quaternion.Euler(0f, 0f, Random.Range(-maxTiltAngle, maxTiltAngle));

            //parented to this object so the props stay together in the Hierarchy
            Instantiate(decorPrefab, transform.position + (Vector3)position, rotation, transform);
            return;
        }
    }

    private bool IsPositionFree(Vector2 position)
    {
        //keep the middle clear, the player starts there
        if (position.magnitude < minDistanceFromCenter)
        {
            return false;
        }

        foreach (Vector2 usedPosition in usedPositionList)
        {
            if (Vector2.Distance(position, usedPosition) < minDistanceBetweenDecor)
            {
                return false;
            }
        }
        return true;
    }
}
