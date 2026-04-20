using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiftManager : MonoBehaviour
{
    public GameObject lift;

    private int currentFloor = 0;
    private bool isMoving = false;

    [Header("Lift Speed")]
    public float moveSpeed = 3f;

    [Header("Floor Heights")]
    public float floor0 = 0f;
    public float floor1 = 5f;
    public float floor2 = 10f;
    public float floor3 = 15f;
    public float floor4 = 20f;
    public float floor5 = 25f;

    private List<int> floorList = new List<int>();

    public void PressUp(int floorNumber)
    {
        AddFloorRequest(floorNumber);
    }

    public void PressDown(int floorNumber)
    {
        AddFloorRequest(floorNumber);
    }

    public void SelectFloor(int floorNumber)
    {
        AddFloorRequest(floorNumber);
    }

    void AddFloorRequest(int floorNumber)
    {
        if (floorNumber == currentFloor)
            return;

        floorList.Add(floorNumber);

        if (!isMoving)
        {
            MoveNext();
        }
    }

    void MoveNext()
    {
        if (floorList.Count > 0)
        {
            int nextFloor = floorList[0];   
            floorList.RemoveAt(0);         

            StartCoroutine(MoveLift(nextFloor));
        }
    }

    IEnumerator MoveLift(int targetFloor)
    {
        isMoving = true;

        Vector3 targetPos = lift.transform.position;

        switch (targetFloor)
        {
            case 0: 
                targetPos.y = floor0; 
                break;

            case 1: 
                targetPos.y = floor1;
                break;

            case 2: 
                targetPos.y = floor2; 
                break;

            case 3: 
                targetPos.y = floor3; 
                break;

            case 4: 
                targetPos.y = floor4; 
                break;

            case 5: 
                targetPos.y = floor5; 
                break;

        }

        while (Vector3.Distance(lift.transform.position, targetPos) > 0.01f)
        {
            lift.transform.position = Vector3.MoveTowards(
                lift.transform.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        lift.transform.position = targetPos;
        currentFloor = targetFloor;

        Debug.Log("Lift reached floor " + currentFloor);

        isMoving = false;

        MoveNext();
    }
}