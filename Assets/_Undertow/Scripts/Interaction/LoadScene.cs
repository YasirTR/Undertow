using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadScene : MonoBehaviour
{
   public void loadScene(int sceneNumber)
    {
        StartCoroutine(wait(sceneNumber));
    }

    IEnumerator wait(int sceneNumber)
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(sceneNumber);
    }
}
