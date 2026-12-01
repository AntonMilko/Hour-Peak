using UnityEngine;
using TMPro;
using System;

namespace UI.StartMenu
{
    public class SaveSlot : MonoBehaviour
    {
        #region Configuration

        [Header("UI Settings")]
        [SerializeField] private TextMeshProUGUI realTimeText;

        [Header("Format Settings")]
        [SerializeField] private string timeFormat = "dd.MM.yyyy HH:mm:ss";

        #endregion

        #region Public Methods

        public void UpdateTime(DateTime time)
        {
            realTimeText.text = time.ToString(timeFormat);
        }

        #endregion
    }
}