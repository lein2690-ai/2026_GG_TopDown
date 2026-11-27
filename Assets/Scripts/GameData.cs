using UnityEngine;
public static class GameData
{
    public static int maxHp = 10;
    public static int hp = 10;
    public static int attack = 5;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init() { Reset(); }
    public static void Reset()
    {
        maxHp = 10;
        hp = 10;
        attack = 5;
    }
}
