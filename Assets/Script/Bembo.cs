using UnityEngine;

public class Bembo : MonoBehaviour
{
    public float Speed =3f;
   
    void Update()
    {
         transform.position +=Vector3.left*Speed*Time.deltaTime;
        if(transform.position.x <-33f)
        {
            Destroy(gameObject);
        }
    }
}
