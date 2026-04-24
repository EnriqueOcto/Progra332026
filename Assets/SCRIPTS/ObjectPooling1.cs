using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Rendering;
//using System;

public class ObjectPooling1 : MonoBehaviour
{
    [SerializeField] private PoolStruct[] objects;
    [SerializeField] private List<Transform> spawns;
    [SerializeField] private List<Transform> spawnsUsed;

    [SerializeField] private int maxObjInScene;
    [SerializeField] private int enabledObjects;

    [SerializeField] private float spawnRate;

    Queue<GameObject>[] pool;
    private Coroutine spawnObjects;

    [SerializeField] Transform spawnOrigin;

    int minChance = 0;
    int maxChance = 110;

    private void Awake()
    {
        pool = new Queue<GameObject>[objects.Length];

        Transform[] spawnsArray = spawnOrigin.GetComponentsInChildren<Transform>();

        foreach (Transform t in spawnsArray)
        {
            spawns.Add(t);
        }

        for (int i = 0; i < pool.Length; i++)
        {
            pool[i] = new Queue<GameObject>();
        }

        for (int objectsIndex = 0; objectsIndex < objects.Length; objectsIndex++)
        {
            for (int availableObjects = 0; availableObjects < objects[objectsIndex].cantidad; availableObjects++)
            {
                GameObject instace = Instantiate(objects[objectsIndex].prefab, transform.position, Quaternion.identity);
                instace.name = objects[objectsIndex].name;
                instace.transform.SetParent(transform);
                instace.SetActive(false);
                pool[objectsIndex].Enqueue(instace);
            }
        }
        spawnObjects = StartCoroutine(SpawnObjects());
    }

    private IEnumerator SpawnObjects()
    {
        while (enabledObjects < maxObjInScene)
        {
            yield return new WaitForSeconds(spawnRate);

            int randomObject =  Random.Range(minChance, maxChance);

            int selected = GetRandomByChance(randomObject);

            GameObject obj = GetObjectFromPool(selected);
            
            enabledObjects++;
        }
    }

    private GameObject GetObjectFromPool(int index)
    {
        GameObject poolObject = pool[index].Dequeue();
        poolObject.SetActive(true);
        poolObject.transform.position = RandomPosition().position;

        return poolObject;
    }

    private int GetRandomByChance(int randomValue)
    {
        for (int index = 0; index < objects.Length; index++)
        {
            if (randomValue >= objects[index].chanceMin && randomValue <= objects[index].chanceMax)
            {
                return index;
            }
        }
        return 0;
    }

    private Transform RandomPosition()
    {
        int randomSpawnPoint = Random.Range(0, spawns.Count);

        Transform randomPos = spawns[randomSpawnPoint];

        spawnsUsed.Add(randomPos);
        spawns.Remove(randomPos);

        return randomPos;

    }

    public void ReturnToList(Transform spawn, GameObject obj)
    {
        obj.SetActive(false);

        for (int i = 0; i < objects.Length; i++) 
        { 
            if (objects[i].name == obj.name)
            {
                pool[i].Enqueue(obj);
            }
        }

        spawns.Add(spawn);
        spawnsUsed.Remove(spawn);
        enabledObjects--;

        StopCoroutine(spawnObjects);
        spawnObjects = StartCoroutine(SpawnObjects());
    }
}
