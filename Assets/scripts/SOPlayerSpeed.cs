using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "Data", menuName = "Inventory/List", order = 1)]
public class SOPlayerSpeed : ScriptableObject
{
    public string objectName = "PlayerSpeed";
    public int xSpeed = 2;
    public int ySpeed = 2;


}
