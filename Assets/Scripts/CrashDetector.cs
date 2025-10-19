using UnityEngine;

public class CrashDetector : MonoBehaviour
{
    public ParticleSystem crashEffect;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null && pc.IsImmortal())
            {
                Debug.Log("Immortal mode active → bỏ qua crash");
                return;
            }

            crashEffect.Play();
            Debug.Log("Ouch, something hit my head");
            GameManager.Instance.ShowGameOverUI();
            Time.timeScale = 0f;
        }
    }
}
