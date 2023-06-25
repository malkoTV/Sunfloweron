using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class Load : MonoBehaviour
{
    private static Load instance;

    private Task currentTask;

    public Transform roundSlider;
    public float rotateSpeed;

    private void Awake()
    {
        instance = this;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        roundSlider.transform.Rotate(Vector3.back, Time.deltaTime * rotateSpeed);
    }

    private void Show(Task task)
    {
        // loading dialog needs to be fitted to the area
        //transform.parent = parent;
        gameObject.SetActive(true);
        
        currentTask = task;
        currentTask.GetAwaiter().OnCompleted(Hide);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
        currentTask = null;
    }

    public static void Show_Static(Task task)
    {
        instance.Show(task);
    }

    public static void Hide_Static()
    {
        instance.Hide();
    }
}
