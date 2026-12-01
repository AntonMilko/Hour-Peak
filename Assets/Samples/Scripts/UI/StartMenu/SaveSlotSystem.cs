using System;
using System.Collections.Generic;
using TMPro;
using UI.StartMenu;
using UnityEngine;

/// <summary>
/// Создаёт и управляет 20 слотами сохранений на GameObject FoldersSaveMenu.
/// Полностью самодостаточный — не использует GameObject.Find().
/// Гарантирует отображение всех 20 слотов.
/// </summary>
public class SaveSlotSystem : MonoBehaviour
{
    #region Configuration

    [Header("Компоненты для файлов сохранения")]
    [SerializeField] private List<SaveSlot> _slots = new List<SaveSlot>();
    [SerializeField] private List<TextMeshProUGUI> _dateTimeTexts = new List<TextMeshProUGUI>();

    [Header("Ссылка на следующее меню")]
    [SerializeField] private LevelMenuManager levelMenuManager;

    #endregion

    #region Private Methods

    private DateTime[] dateTimes;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        dateTimes = SaveManager.LoadSlots().GetDateTimes();
        UpdateDateTimeText();
    }

    #endregion

    #region SaveSlots

    public void OnSlotClicked(int slotIndex)
    {        
        gameObject.SetActive(false);

        SaveManager.LoadGame(slotIndex);
        levelMenuManager.UpdateAllPartsState();

        levelMenuManager.gameObject.SetActive(true);
    }

    public void UpdateDateTimeText()
    {
        for(int i = 0; i < _dateTimeTexts.Count; i++) 
        {
            if(dateTimes[i] != DateTime.MinValue)
            {
                string dateTime = dateTimes[i].ToString();
                _dateTimeTexts[i].text = dateTime;
            }
        }
    }

    #endregion
}