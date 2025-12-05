using UnityEngine;

public class Npc_Spawner : MonoBehaviour
{
    public Transform[] spawnPoints;    
    public GameObject[] karakterPrefabs;

    void Start()
    {
       InvokeRepeating("NpcSpawner",0f,2);
    }

    void NpcSpawner()
    {
       
        
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            GameObject secilenKarakter = karakterPrefabs[Random.Range(0, karakterPrefabs.Length)];
            
            float randomAngle = Random.Range(-30f, 30f);
            Quaternion rotate = transform.rotation * Quaternion.Euler(0f,randomAngle, 0f);
            
            Instantiate(secilenKarakter, spawnPoints[i].position, spawnPoints[i].rotation*rotate);
        }
    }
}
