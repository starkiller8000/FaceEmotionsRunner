using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public int hearts = 5;
    public GameManager gameManager;

    public void DecreaseHealth() {
        hearts--;
        Debug.Log("Heart lost! Remaining hearts: " + hearts);

        if (hearts <= 0) {
            gameManager.GameOver();
        }
    }

    public void ResetHealth() {
        hearts = 5;
    }
}
