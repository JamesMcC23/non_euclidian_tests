using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;

public class menubuttons : MonoBehaviour
{
    [SerializeField] private SceneAsset main_scene;

    public void game_start()
    {
        SceneManager.LoadScene(main_scene.name);
    }
    
}
