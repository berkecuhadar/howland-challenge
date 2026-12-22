using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private static bool isFirstPlay = true;
    [SerializeField] private GameObject btnPanel;
    [SerializeField] private GameObject anyKey;


    public void Play()
    {
        SceneManager.LoadScene("Tetrax");
    }
    void Start()
    {
        anyKey.SetActive(isFirstPlay);
        btnPanel.SetActive(!isFirstPlay);
    }
    void Update()
    {
        if (Keyboard.current.anyKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (isFirstPlay)
            {
                btnPanel.SetActive(true);
                anyKey.SetActive(false);
                isFirstPlay = false;
            }
        }
    }


}
