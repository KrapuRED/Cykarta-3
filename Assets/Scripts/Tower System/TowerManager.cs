using System;
using System.Collections.Generic;
using UnityEngine;

public class TowerManager : MonoBehaviour
{
    public static TowerManager Instance {  get; private set; }

    [SerializeField] private int limitTowers;
    [SerializeField] private int totalTowers;
    [SerializeField] private List<Tower> activeTowers = new List<Tower>();
    
    private Dictionary<string, int> activeTowerDict = new Dictionary<string, int>();
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        GameEvents.OnUpdateLimitTower.Invoke(totalTowers, limitTowers);
    }

    private void RemoveNullTower()
    {
        int total_tower = 0; 
        if (activeTowers.Count <= 0)
            return;

        foreach (Tower tower in activeTowers)
        {
            if (tower != null)
            {
                total_tower ++;
            }
        }
        
        totalTowers =  total_tower;
        GameEvents.OnUpdateLimitTower.Invoke(totalTowers, limitTowers);
        
        Debug.Log($"[{name}] Total Active towers: {total_tower}");
    }

    public bool IsReachTowerLimit()
    {
        if (totalTowers >= limitTowers)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public string GetTowerID(string towerName)
    {
        string towerID = string.Empty;

        int indexTower = 0;
        if (activeTowerDict.TryGetValue(towerName, out indexTower))
        {
            indexTower ++;
            towerID = $"{towerName}_{indexTower}";
        }
        else
        {
            towerID = $"{towerName}_{indexTower}";
        }
        activeTowerDict[towerName] = indexTower;
        
        return towerID;
    }
    
    public void RegisterTower(Tower tower)
    {
        activeTowers.Add(tower);
        RemoveNullTower();
    }

    public void UnregisterTower(Tower tower)
    {
        Tower removeTower = null;

        foreach (var activeTower in activeTowers)
        {
            if (tower.TowerID == activeTower.TowerID)
            {
                Debug.Log("Found active tower with ID : " + activeTower.TowerID);
                removeTower = activeTower;
                totalTowers--;
                
                GameEvents.OnUpdateLimitTower.Invoke(totalTowers, limitTowers);
            }
        }
        
        activeTowers.Remove(removeTower);
    }
}
