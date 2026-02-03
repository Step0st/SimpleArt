using UnityEngine;

public static class DeviceTypeDetector
{
    private const float TABLET_RATIO_TRESHOLD = 1.75f; //Поанализировал рынок и вроде уже нету планшетов 16:9, поэтому 1.75 должен в 99% случаев поделить планшет и телефон
    
    public static DeviceType GetDeviceType()
    {
        return CheckByAspectRatio() ? DeviceType.Tablet : DeviceType.Phone;
    }
    
    private static bool CheckByAspectRatio()
    {
        float aspectRatio = Mathf.Max(Screen.width, Screen.height) / 
                            (float)Mathf.Min(Screen.width, Screen.height);
        return aspectRatio < TABLET_RATIO_TRESHOLD;
    }
}

public enum DeviceType
{
    Phone,
    Tablet
}