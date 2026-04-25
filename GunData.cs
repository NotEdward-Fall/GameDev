using UnityEngine;

/// <summary>
/// ScriptableObject ONLY for storing gun data including rate and damage.
/// </summary>
[CreateAssetMenu(fileName = "GunData", menuName = "Scriptable Objects/GunData")]
public class GunData : ScriptableObject
{
    [Header("Gun Info")]
    public string gunName;
    public GunType gunType;

    [Header("Ammo")]
    public int magSize;
    public int maxReserve;

    [Header("Stats")]
    public float fireRate;
    public int damage;
    public float shootRange;
}
