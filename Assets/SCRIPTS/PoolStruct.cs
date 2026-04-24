using UnityEngine;
using System;

[Serializable]
public struct PoolStruct
{
    public string name;
    public GameObject prefab;
    public int cantidad;
    public float chanceMin;
    public float chanceMax;
}
