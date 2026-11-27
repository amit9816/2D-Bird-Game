using UnityEngine;


public class ScoreTrigger : MonoBehaviour
{
    private bool Scored = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(Scored)
        return;
        if (other.CompareTag("Player"))
        {
            Scored = true;
            GameManager.instance.AddScore();
        }
    }
}
