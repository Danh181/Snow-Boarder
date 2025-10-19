using UnityEngine; 

public class FinishLine : MonoBehaviour
{
    [SerializeField] ParticleSystem finishEffect;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            finishEffect.Play();
            Debug.Log("You finished");
            GameManager.Instance.ShowGameOverUI();

            //Time.timeScale = 0f;
        }
        
    }
}
