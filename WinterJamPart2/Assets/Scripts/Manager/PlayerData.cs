public static class PlayerData
{
    public static int HaveMoney = -200;

    public static string Display()
    {
        return "所持金:" + HaveMoney.ToString() + "G";
    }

    public static void AddMoney(int value)
    {
        HaveMoney += value;
    }

    public static void Compensation(int value)
    {
        HaveMoney -= value;
    }
}
