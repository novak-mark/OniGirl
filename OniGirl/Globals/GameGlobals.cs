namespace OniGirl;
using System;
using System.Reflection.Metadata;

public class GameGlobals
{
    public static bool Paused = false;

    public const int PLAYERHP = 6;

    public static int currentPlayerHP;

    public static bool isFullScreen = false;

    public IScene currentScene;

    public static bool IsPlayerDead = false;
    public static int ScreenWidth;

    public static int ScreenHeight;

}
