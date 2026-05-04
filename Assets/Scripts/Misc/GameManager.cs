using StarterAssets;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_Text enemiesLeftText;
    [SerializeField] GameObject youWinContainer;

    const string ENEMIES_LEFT_STRING = "Enemies Left: ";

    int enemiesLeft = 0;

    private void Start()
    {

        if (SceneManager.GetActiveScene().buildIndex == 0) return;
        StartCoroutine(FindAllEnemies());
    }
    public void AdjustEnemiesLeft(int amount)
    {
        enemiesLeft += amount;
        enemiesLeftText.text = ENEMIES_LEFT_STRING + enemiesLeft.ToString();

        if (enemiesLeft <= 0)
        {
            StarterAssetsInputs inputs = FindFirstObjectByType<StarterAssetsInputs>();
            inputs.SetCursorState(false);
            youWinContainer.SetActive(true);
        }
    }

    public void RestartLevelButton()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void NextLevelButton()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogWarning("No more levels available.");
        }
    }

    public void MainMenuButton()
    {
        Debug.LogWarning("Main Menu Button Pressed");
        SceneManager.LoadScene(0);
    }

    public void QuitButton()
    {
        Debug.LogWarning("Quit Button Pressed");
        Application.Quit();
    }

    IEnumerator FindAllEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(5);

            // ZnajdŸ wszystkie obiekty z komponentem EnemyHealth, w tym nieaktywne
            EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
            enemiesLeft = enemies.Length;
            enemiesLeft = 0;
            enemiesLeftText.text = ENEMIES_LEFT_STRING + enemiesLeft.ToString();
            foreach (EnemyHealth enemy in enemies)
            {
                AdjustEnemiesLeft(1);
            }
        }
    }
}
