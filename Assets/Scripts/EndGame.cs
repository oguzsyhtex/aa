using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class EndGame : MonoBehaviour
{
    public GameObject BigCircle;
    public GameObject SpawnLocation;
    public GameObject gameOverPanel;

   public void FinishGame()
    {
        Camera.main.GetComponent<CameraZoom>().StartZoom();

        StartCoroutine(ShowGameOverPanel());


        BigCircle.GetComponent<BigCircleManager>().enabled = false;
        SpawnLocation.GetComponent<SmallStickSpawner>().enabled = false;
    }

    private System.Collections.IEnumerator ShowGameOverPanel()
    {
        yield return new WaitForSeconds(1.5f);
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }



}

