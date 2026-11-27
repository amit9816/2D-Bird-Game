using UnityEngine;
public class BemboSpawner : MonoBehaviour
{
    public GameObject Bemboprefeb;
    public float spawnTime =2;
    public float mixY =-2;
    public float maxY =2;
    
    private float timer =0f;


    void Update()
    {
        timer+= Time.deltaTime;
        if(timer>= spawnTime)
        {
            SpawnTime();
            timer =0f;
        }
    }
    void SpawnTime()
    {
        float randomY =  Random.Range(mixY,maxY);
        Vector3 spawnPosition = new Vector3(transform.position.x,randomY,0f);
       
       Instantiate(Bemboprefeb,spawnPosition,Quaternion.identity);
    }
}
