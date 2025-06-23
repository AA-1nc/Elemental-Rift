using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public static SceneSwitcher Instance { get; private set; }

    [SerializeField] private Animator animator;
    [SerializeField] private float transTime = 1.5f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;
    }

    public void NextScene()
    {
        string scenePath = SceneUtility.GetScenePathByBuildIndex(SceneManager.GetActiveScene().buildIndex + 1);
        string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);

        LoadScene(sceneName);
    }

    public void LoadScene(string scene)
    {
        StartCoroutine(SceneSwitchRoutine(scene));
    }

    private IEnumerator SceneSwitchRoutine(string scene)
    {
        animator.SetTrigger("Transition");
        yield return new WaitForSeconds(transTime);
        SceneManager.LoadScene(scene);
    }
}
