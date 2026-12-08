using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int SceneCounter = 1;
    public static string PreviousSceneName { get; private set; }
    public static GameManager instance;

    private void Awake(){
        if (instance == null){
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("Current Scene: "+SceneCounter);
        } else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeLevelTo(string LevelName){
        PreviousSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(LevelName);
        SceneCounter++;
        Debug.Log("Current Scene: "+SceneCounter);
    }
}
