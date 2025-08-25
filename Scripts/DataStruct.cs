using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Gamestate
{
    Starting,
    Playing,
    WaveComplete,
    Gameover
}

public enum PrefKey
{
    EnemySO, // Enemy Sorting Oder
    BestScore
}