using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class BallRoadPainter : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private BallMovement ballMovement;
    [SerializeField] private MeshRenderer ballMeshRenderer;

    private int paintedRoadTiles;

    private void Start()
    {
        ballMovement.onMoveStart += OnBallMoveStartHandler;
    }

    public void InitializeLevel()
    {
        paintedRoadTiles = 0;

        ballMeshRenderer.material.color = levelManager.paintColor;

        foreach (RoadTile tile in levelManager.roadTileList)
        {
            tile.ResetTile();
        }

        if (levelManager.defaultBallRoadTile != null)
        {
            Paint(levelManager.defaultBallRoadTile, 0f, 0f);
        }
    }

    private void OnBallMoveStartHandler(List<RoadTile> roadTiles, float totalDuration)
    {
        if (roadTiles == null || roadTiles.Count == 0)
            return;

        float stepDuration = totalDuration / roadTiles.Count;

        for (int i = 0; i < roadTiles.Count; i++)
        {
            RoadTile tile = roadTiles[i];

            if (!tile.isPainted)
            {
                Paint(tile, stepDuration, i * stepDuration);
            }
        }
    }

    private void Paint(RoadTile tile, float duration, float delay)
    {
        tile.isPainted = true;
        paintedRoadTiles++;

        tile.meshRenderer.material
            .DOColor(levelManager.paintColor, duration)
            .SetDelay(delay);

        if (paintedRoadTiles >= levelManager.roadTileList.Count)
        {
            paintedRoadTiles = -999999;

            DOVirtual.DelayedCall(0.3f, () =>
            {
                levelManager.LoadNextLevel();
            });
        }
    }
}