using System.Collections.Generic;
using UnityEngine;

public class DetailSpawner : MonoBehaviour
{
    public GameObject detailPrefab;
    public Transform spawnPoint;
    public int maxDetails = 15;

    List<GameObject> spawned = new List<GameObject>();
    int number;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Spawn();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Clear();
        }
    }

    public GameObject Spawn()
    {
        if (spawned.Count >= maxDetails)
        {
            Destroy(spawned[0]);
            spawned.RemoveAt(0);
        }

        number++;
        GameObject detail = Instantiate(detailPrefab, spawnPoint.position, Random.rotation);
        detail.name = "Detail_" + number;
        spawned.Add(detail);

        if (Hud.instance != null)
        {
            Hud.instance.ShowMessage("Створено " + detail.name);
        }
        return detail;
    }

    public void Clear()
    {
        foreach (GameObject detail in spawned)
        {
            if (detail != null)
            {
                Destroy(detail);
            }
        }
        spawned.Clear();
    }
}
