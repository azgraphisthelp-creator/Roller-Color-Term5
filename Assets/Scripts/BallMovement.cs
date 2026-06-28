using UnityEngine;
using GG.Infrastructure.Utils.Swipe;
using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class BallMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SwipeListener swipeListener;

    [Header("Movement")]
    [SerializeField] private float stepDuration = 0.1f;

    [SerializeField] private LayerMask wallsAndRoadsLayer;

    private const float MAX_RAY_DISTANCE = 50f;

    private Vector3 moveDirection;
    private bool canMove = true;

    public UnityAction<List<RoadTile>, float> onMoveStart;

    private void Start()
    {
        ResetBallPosition();
        swipeListener.OnSwipe.AddListener(OnSwipe);
    }

    private void OnSwipe(string direction)
    {
        if (!canMove) return;

        moveDirection = direction switch
        {
            "Right" => Vector3.right,
            "Left" => Vector3.left,
            "Up" => Vector3.forward,
            "Down" => Vector3.back,
            _ => Vector3.zero
        };

        if (moveDirection == Vector3.zero) return;

        MoveBall();
    }

    public void ResetBallPosition()
    {
        transform.DOKill();

        var tile = LevelManager.Instance.defaultBallRoadTile;

        if (tile != null)
            transform.position = tile.transform.position;

        canMove = true;
    }

    private void MoveBall()
    {
        canMove = false;

        RaycastHit[] hits = Physics.RaycastAll(
            transform.position,
            moveDirection,
            MAX_RAY_DISTANCE,
            wallsAndRoadsLayer
        );

        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        Vector3 targetPosition = transform.position;
        List<RoadTile> pathTiles = new List<RoadTile>();

        int steps = 0;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].collider.isTrigger)
            {
                var tile = hits[i].collider.GetComponent<RoadTile>();
                if (tile != null)
                    pathTiles.Add(tile);
            }
            else
            {
                if (i == 0)
                {
                    canMove = true;
                    return;
                }

                steps = i;
                targetPosition = hits[i - 1].transform.position;
                break;
            }
        }

        float moveDuration = stepDuration * Mathf.Max(1, steps);

        onMoveStart?.Invoke(pathTiles, moveDuration);

        transform.DOMove(targetPosition, moveDuration)
            .SetEase(Ease.OutExpo)
            .OnComplete(() => canMove = true);
    }
}