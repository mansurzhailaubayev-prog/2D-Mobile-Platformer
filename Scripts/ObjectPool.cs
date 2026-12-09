using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance { get; private set; }
    public GameObject bulletPrefab;
    public int initialSize = 20;

    private readonly Queue<GameObject> bulletPool = new Queue<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < initialSize; i++)
        {
            CreateNewBullet();
        }
    }

    private GameObject CreateNewBullet()
    {
        GameObject obj = Instantiate(bulletPrefab, transform);
        obj.SetActive(false);
        bulletPool.Enqueue(obj);
        return obj;
    }

    public GameObject GetBullet(Vector3 pos, Quaternion rot)
    {
        if (bulletPrefab == null) return null;
        GameObject obj = bulletPool.Count > 0 ? bulletPool.Dequeue() : CreateNewBullet();
        obj.transform.SetPositionAndRotation(pos, rot);
        obj.SetActive(true);
        return obj;
    }

    public void ReturnBullet(GameObject obj)
    {
        if (obj == null) return;
        obj.SetActive(false);
        bulletPool.Enqueue(obj);
    }
}