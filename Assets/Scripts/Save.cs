using System;
using UnityEngine;

[Serializable] public class Profile {
    public string name = "Öğrenci", lastDay = "", today = "";
    public int xp, coins, sessions, minutes, streak, todayCount;
    public int skin, shirt, hair; public bool longHair, sound = true;
    public int work = 25, shortBreak = 5, longBreak = 15;
    public long endTicks; public bool onBreak; public int phaseMinutes; public string place = "";
    public int Level => 1 + xp / 500;
}
public static class Save {
    public static Profile P = JsonUtility.FromJson<Profile>(PlayerPrefs.GetString("p", "{}")) ?? new Profile();
    public static void Write() { PlayerPrefs.SetString("p", JsonUtility.ToJson(P)); PlayerPrefs.Save(); }
}
