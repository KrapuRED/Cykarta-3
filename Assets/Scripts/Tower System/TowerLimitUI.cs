using System;
using TMPro;
using UnityEngine;

public class TowerLimitUI : MonoBehaviour
{
    [SerializeField] private TMP_Text towerlimitUI;

    private void OnEnable()
    {
        GameEvents.OnUpdateLimitTower.AddListener(UpdateUI);
    }

    private void OnDisable()
    {
        GameEvents.OnUpdateLimitTower.RemoveListener(UpdateUI);
    }

    private void UpdateUI(int current_tower, int limit_towers)
    {
        towerlimitUI.text = $"Tower Placed {current_tower} / {limit_towers}";
    }
    
}
