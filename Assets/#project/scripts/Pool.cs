using System;
using System.Collections.Generic;
using UnityEngine;



public class Pool<T>  // "je veux implementer une classe Pool qui aura une variable T
where T : IPoolClient //et je sais pas encore quel type elle aura mais aura l'interface"
{
    private GameObject anchor;
    private GameObject prefab;
    private Queue<T> queue = new Queue<T>();

    private int batch;
    public Pool(GameObject anchor, GameObject prefab, int batch)
    {
        this.anchor = anchor;
        this.prefab = prefab;
        this.batch = batch;


    }

    void createBatch()
    {
        for (int _ = 0; _ < batch; _++)
        {

            GameObject go = UnityEngine.Object.Instantiate(prefab);
            if (go.TryGetComponent(out T client))
            {
                Add(client);
            }
            else
            {
                throw new ArgumentException("Refab doesn't have a IPoolClient compenent");
            }
        }
    }

    public void Add(T client)
    {
        queue.Enqueue(client);
        client.Fall();
    }

    public T Get()
    {
        if (queue.Count == 0) createBatch();
        T client = queue.Dequeue();
        client.Arise(anchor.transform.position, anchor.transform.rotation);
        return client;
    }

}


