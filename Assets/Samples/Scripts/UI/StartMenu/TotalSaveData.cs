using System;
using System.Linq;
using Unity.VisualScripting;

[Serializable]
public class TotalSaveData
{
    public long[] Binary;

    public DateTime[] GetDateTimes()
    {
        return Binary.Select(B => DateTime.FromBinary(B)).ToArray();
    }

    public void SetDateTimes(DateTime[] Dates)
    {
        Binary = Dates.Select(D => D.ToBinary()).ToArray();
    }

    public TotalSaveData()
    {
        DateTime[] Dates = new DateTime[20];
        for(int i = 0; i < 20; i++)
        {
            Dates[i] = DateTime.MinValue;
        }
        SetDateTimes(Dates);
    }
}