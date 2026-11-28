using UnityEngine;

public class Organizer : MonoBehaviour
{
    public Transform P1MainTower;
    public Transform P1LeftTower;
    public Transform P1RightTower;

    public Transform P2MainTower;
    public Transform P2LeftTower;
    public Transform P2RightTower;

    public float MainTowerOffset = 4f;
    public float SideTowerOffsetX = 1f;
    public float SideTowerOffsetY = 0.2f;

    void Start()
    {
        P1MainTower.position = new Vector2(0, -MainTowerOffset);
        P1LeftTower.position = new Vector2(-SideTowerOffsetX, MainTowerOffset - SideTowerOffsetY);
        P1RightTower.position = new Vector2(SideTowerOffsetX, MainTowerOffset - SideTowerOffsetY);

        P2MainTower.position = new Vector2(0, MainTowerOffset);
        P2LeftTower.position = new Vector2(SideTowerOffsetX, -MainTowerOffset + SideTowerOffsetY);
        P2RightTower.position = new Vector2(-SideTowerOffsetX, -MainTowerOffset + SideTowerOffsetY);
    }
}
