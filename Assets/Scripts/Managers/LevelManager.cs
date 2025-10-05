using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject door;
    public GameObject collectablePrefab;
    public List<GameObject> collectables;
    public void RestartLevel()
    {
        DeactivateDoor();
        RandmoizeDoorPosition();
        DeleteCollectable();
        GenerateCollectables();
    }

    private void DeleteCollectable()
    {
        foreach (GameObject co in collectables)
        {
            Destroy(co);
        }
        collectables.Clear();
    }

    private void GenerateCollectables()
    {
        var newCollectable = Instantiate(collectablePrefab);
        newCollectable.transform.position = new Vector3(Random.Range(-3.4f, 3.4f), 0, 5f);
        collectables.Add(newCollectable); 
    }

    public void RandmoizeDoorPosition()
    {
        var pos = door.transform.position;
        pos.x = Random.Range(-3.0f, 3.0f);
        door.transform.position = pos;
    }

    public void DeactivateDoor()
    {
        door.SetActive(false);
    }

    public void AppleCollected()
    {
        door.SetActive(true);
    }
}
