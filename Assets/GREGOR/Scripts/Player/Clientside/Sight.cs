using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sight : MonoBehaviour
{
    [SerializeField] private float windupTime;
    [SerializeField] private float maxRange;
    private GameObject sightRangeIndicator;
    [SerializeField] private AnimationCurve sightGrowthCurve;
    public bool isSighting = false;
    private float sightStartTime = 0f;
    public float radius = 0f;
    private Meld meld;

    void Start()
    {
        sightRangeIndicator = ReferenceManager.GetInstance().sightRangeIndicator;
        meld = GetComponent<Meld>();
    }

    public void SightInputHandler(bool active)
    {
        if (active) StartSight();
        else StopSight();
    }

    void StartSight()
    {
        isSighting = true;
        sightStartTime = Time.time;
        sightRangeIndicator.SetActive(true);
    }

    void StopSight()
    {
        isSighting = false;
        sightRangeIndicator.SetActive(false);
        radius = 0f;
        meld.ReleaseMeldHighlightIfExists();
    }

    void Update()
    {
        if (!isSighting) return;
        radius = sightGrowthCurve.Evaluate((Time.time - sightStartTime) / windupTime) * maxRange;
        sightRangeIndicator.transform.localScale = Vector3.one * radius * 2f;
    }
}
