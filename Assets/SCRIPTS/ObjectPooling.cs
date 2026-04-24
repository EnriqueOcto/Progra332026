using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ObjectPooling : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int poolSize;
    [SerializeField] private int maxObjInScene;
    [SerializeField] private int enabledObjects;

    Queue<GameObject> pool;

    [SerializeField] private float spawnRate;
    [SerializeField] private float enqueueTime;

    [SerializeField] private List<GameObject> activeGameObjects;

    private Coroutine spawnObjects;

    private void Awake()
    {
        pool = new Queue<GameObject>();
    }

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject instace = Instantiate(prefab);
            instace.transform.SetParent(transform);
            instace.SetActive(false);
            pool.Enqueue(instace);
        }
        //StartCoroutine(ObjPooling());
    }

    #region Test ObjPooling
    private IEnumerator ObjPooling()
    {
        for (int i = 0; enabledObjects < maxObjInScene; i++)
        {
            yield return new WaitForSeconds(poolSize);
            GameObject obj = ObjDeLaFila();
            obj.SetActive(true);
            enabledObjects++;

            StartCoroutine(MeterALaFila(obj));
        }
    }

    private GameObject ObjDeLaFila()
    {
        return pool.Dequeue();
    }

    private IEnumerator MeterALaFila(GameObject obj)
    {
        yield return new WaitForSeconds(poolSize);
        obj.SetActive(false);
        pool.Enqueue(obj);
        enabledObjects--;
    }
    #endregion
    private IEnumerator SpawnCollectibles()
    {
        for (int i = 0; enabledObjects < maxObjInScene; i++)
        {
            yield return new WaitForSeconds(poolSize);
            GameObject obj = ObjDeLaFila();
            obj.SetActive(true);
            activeGameObjects.Add(obj);
            enabledObjects++;
        }
    }

    [ContextMenu("Coleccionar Objeto")]
    public void ObjetoColeccionado()
    {
        int randomObj = Random.Range(0, activeGameObjects.Count);
        activeGameObjects[randomObj].SetActive(false);
        pool.Enqueue(activeGameObjects[randomObj]);
        activeGameObjects.Remove(activeGameObjects[randomObj]);
    }

    private Vector3 RandomPosition()
    {
        float x = Random.Range(-5, 5);
        float y = Random.Range(-5, 5);
        float z = Random.Range(-5, 5);

        return new Vector3(x, y, z);
    }
}
