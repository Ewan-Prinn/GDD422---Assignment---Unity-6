using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Level1Load()
    {
        // Loads Scene 1 in the Scene Index
        SceneManager.LoadSceneAsync(1);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Loads the next scene in the scene index (Next Level)
        Debug.Log("NextLevelTriggerEntered!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
