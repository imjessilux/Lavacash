using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestionScenes : MonoBehaviour
{
  public void ChangeLaScene(string sceneName)
  {
       SceneManager.LoadScene(sceneName);
  }

}
