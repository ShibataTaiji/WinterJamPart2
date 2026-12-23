public static class SavaRequestData
{
    public static RequestData HavingData;

    public static void SetHavingData(RequestData data)
    {
        HavingData = data;
    }

    public static RequestData GetRequestData()
    {
        return HavingData;
    }
}
