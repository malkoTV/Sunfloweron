using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    private static LoadingScreen instance;

    private Progress<int> operationProgress;
    private AsyncOperation operation;
    
    public Slider progressBar;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            Hide();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator LoadAsync()
    {
        while (!operation.isDone)
        {
            progressBar.value = Mathf.Clamp01(operation.progress / 0.9f);
            yield return null;
        }

        StartCoroutine(HideAnimation());
    }

    private void Show(AsyncOperation op)
    {
        gameObject.SetActive(true);
        
        operation = op;

        StartCoroutine(LoadAsync());
    }

    private void Show(Progress<int> progress)
    {
        gameObject.SetActive(true);
        
        operationProgress = progress;
        
        operationProgress.ProgressChanged += ( s, e ) =>
        {
            progressBar.value = Mathf.Clamp01(e / 100f);
            if (e >= 100)
            {
                StartCoroutine(HideAnimation());
            }
        };
    }

    private IEnumerator HideAnimation()
    {
        yield return new WaitForSeconds(0.3f);
        gameObject.SetActive(false);
        progressBar.value = 0;
    }
    
    private void Hide()
    {
        gameObject.SetActive(false);
        progressBar.value = 0;
    }

    public static void Show_Static(Progress<int> progress)
    {
        instance.Show(progress);
    }

    public static void Show_Static(AsyncOperation op)
    {
        instance.Show(op);
    }
}
