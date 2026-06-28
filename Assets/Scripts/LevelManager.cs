using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Level Textures")]
    [SerializeField] private Texture2D[] levelTextures;

    [Header("Paint Color")]
    public Color paintColor = Color.green;

    [Header("References")]
    [SerializeField] private BallMovement ballMovement;
    [SerializeField] private BallRoadPainter ballRoadPainter;

    [Header("Tile Prefabs")]
    [SerializeField] private GameObject prefabWallTile;
    [SerializeField] private GameObject prefabRoadTile;

    [HideInInspector] public List<RoadTile> roadTileList = new List<RoadTile>();
    [HideInInspector] public RoadTile defaultBallRoadTile;

    private readonly Color wallColor = Color.white;
    private readonly Color roadColor = Color.black;

    private int currentLevel;
    private float unitPerPixel;

    public int CurrentLevel => currentLevel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        currentLevel = PlayerPrefs.GetInt("LEVEL", 0);
        LoadLevel(currentLevel);
    }

    public void LoadLevel(int index)
    {
        StopAllCoroutines();

        ClearLevel();

        currentLevel = index;
        if (currentLevel >= levelTextures.Length)
            currentLevel = 0;

        Texture2D texture = levelTextures[currentLevel];

        unitPerPixel = prefabWallTile.transform.lossyScale.x;

        float half = unitPerPixel / 2f;
        float width = texture.width;
        float height = texture.height;

        Vector3 offset =
            (new Vector3(width / 2f, 0, height / 2f) * unitPerPixel)
            - new Vector3(half, 0, half);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Color pixel = texture.GetPixel(x, y);

                Vector3 pos =
                    (new Vector3(x, 0, y) * unitPerPixel) - offset;

                if (pixel == wallColor)
                {
                    Spawn(prefabWallTile, pos);
                }
                else if (pixel == roadColor)
                {
                    Spawn(prefabRoadTile, pos);
                }
            }
        }

        defaultBallRoadTile = roadTileList.Count > 0 ? roadTileList[0] : null;

        StartCoroutine(FinishLoad());
    }

    private IEnumerator FinishLoad()
    {
        yield return null;

        ballMovement.ResetBallPosition();
        ballRoadPainter.InitializeLevel();
    }

    private void Spawn(GameObject prefab, Vector3 position)
    {
        position.y = prefab.transform.position.y;

        GameObject obj = Instantiate(prefab, position, Quaternion.identity, transform);

        if (prefab == prefabRoadTile)
        {
            RoadTile tile = obj.GetComponent<RoadTile>();
            tile.ResetTile();
            roadTileList.Add(tile);
        }
    }

    private void ClearLevel()
    {
        roadTileList.Clear();

        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);
    }

    public void LoadNextLevel()
    {
        currentLevel++;
        if (currentLevel >= levelTextures.Length)
            currentLevel = 0;

        PlayerPrefs.SetInt("LEVEL", currentLevel);
        PlayerPrefs.Save();

        LoadLevel(currentLevel);
    }

    public void RestartLevel()
    {
        LoadLevel(currentLevel);
    }
}