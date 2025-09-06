
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

public class LaserSensor : MonoBehaviour
{

    public event Action<LaserBeam> OnLaserAdded;
    public event Action<LaserBeam> OnLaserRemoved;

    public GameObject psLight;


    bool _isTriggerd;

    public bool IsTriggerd
    {
        get => _isTriggerd;
        protected set
        {
            
                if (value == _isTriggerd) return;
           

                _isTriggerd = value;
            
        }

        
    }

    List<LaserBeam> strikeLaser;

    void Awake()
    {
        strikeLaser = new List<LaserBeam>();
    }

    void Start()
    {
        IsTriggerd = false;

    }

    public static void HandleLaser(LaserBeam laser, LaserSensor prev,
        LaserSensor current) {

        if (prev != null)
            prev.RemoveLaser(laser);

        if (current != null)
            current.AddLaser(laser);

    }

    void AddLaser(LaserBeam strikingLAser) { 
    
        strikeLaser.Add(strikingLAser);
        OnLaserAdded?.Invoke(strikingLAser);
        if (strikeLaser.Count == 1)
            IsTriggerd = true;
    }
    void RemoveLaser(LaserBeam unstrucklaser) { 
    
        strikeLaser.Remove(unstrucklaser);
        OnLaserRemoved?.Invoke(unstrucklaser);
        if(strikeLaser.Count == 0)
            IsTriggerd = false;
    
    }
}
