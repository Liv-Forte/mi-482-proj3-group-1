using UnityEngine;

public static class BadPlantCounter
{
    public static int Count { 
        get; 
        private set; 
    }

    public static void Add() 
    { 
        Count++; 
    }

    public static void Remove() 
    { 
        Count = Mathf.Max(0, Count - 1); 
    }

}