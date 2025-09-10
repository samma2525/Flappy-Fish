using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public bool gameStarted;

    public GameObject startScreen;
    public GameObject endScreen;
    public GameObject fish;
    public GameObject pipeSpawner;

    private void Start()
    {
        startScreen.SetActive(true);
        endScreen.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            gameStarted = true;
            startScreen.SetActive(false);
            pipeSpawner.SetActive(true);
            fish.SetActive(true);
        }

        if (endScreen.activeSelf && Input.GetMouseButtonDown(0))
        {
            LoadScene();
        }
    }

    private void LoadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }

}
