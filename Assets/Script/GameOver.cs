using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void Replay() {
        SceneManager.LoadSceneAsync(2);
    }

    public void ToMainMenu() {
        SceneManager.LoadSceneAsync(0);
    }
}
