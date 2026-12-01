using UnityEngine;
using UnityEngine.UI;

public class TheDisplayingOfStars : MonoBehaviour
{
    #region Serialized Fields

    [Header("UI References")]
    [Tooltip("Ссылки на звезды")]
    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;

    [Header("Colors")]
    [Tooltip("Цвет звёзд при успешном прохождении")]
    public Color colorPass = Color.yellow;
    
    [Tooltip("Цвет звёзд при проигрыше (используется, если isMorning = true)")]
    public Color colorFailMorning = Color.black;
    
    [Tooltip("Цвет звёзд при проигрыше (используется, если isMorning = false)")]
    public Color colorFailEvening = Color.white;

    #endregion

    #region Public Methods

    public void SetLevelResult(int count, bool isMorning)
    {
        ApplyStarState(star1, count >= 1, isMorning);
        ApplyStarState(star2, count >= 2, isMorning);
        ApplyStarState(star3, count >= 3, isMorning);
        Debug.Log(count);
    }

    #endregion

    #region Private Methods

    private void ApplyStarState(Image starImage, bool isVisible, bool isMorning)
    {
        if (isVisible)
        {
            starImage.color = colorPass;
        }
        else
        {
            if (isMorning)
                starImage.color = colorFailMorning;
            else
                starImage.color = colorFailEvening;
        }
    }

    #endregion
}