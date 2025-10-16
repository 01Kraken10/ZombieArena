using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    public PoolData[] AllPools;
    public static ObjectPool Instance;

    [SerializeField]public Dictionary<string, Queue<GameObject>> PoolDic;
    [SerializeField]public Dictionary<string, GameObject> PrefabDic;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        PoolDic = new();
        PrefabDic = new();

        foreach (var item in AllPools)
        {
            Queue<GameObject> PoolObjects = new();

            for (int i = 0; i < item.PoolScale; i++)
            {
                var Obj = Instantiate(item.PoolObject);
                Obj.SetActive(false);
                PoolObjects.Enqueue(Obj);
            }

            PoolDic[item.PoolID] = PoolObjects;
            PrefabDic[item.PoolID] = item.PoolObject;
        }
    }

    public GameObject GetObject(string id)
    {
        if (!PoolDic.ContainsKey(id))
        {
            Debug.LogWarning($"There is no pool with id - '{id}'");
        }
        if (PoolDic[id].Count > 0)
        {
            var Obj = PoolDic[id].Dequeue();
            Obj.SetActive(true);
            return Obj;
        }
        else
        {
            var newObj = Instantiate(PrefabDic[id]);
            return newObj;
        }
    }
    public void Return(string id, GameObject obj)
    {
        if (!PoolDic.ContainsKey(id))
        {
            PoolDic[id] = new Queue<GameObject>();
        }
        obj.SetActive(false);
        PoolDic[id].Enqueue(obj);
    }
}
