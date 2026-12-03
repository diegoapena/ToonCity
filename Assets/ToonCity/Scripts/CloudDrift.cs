using UnityEngine;

[DisallowMultipleComponent]
public sealed class CloudDrift : MonoBehaviour
{
    [SerializeField] private GameObject cloudPrefab;
    [SerializeField, Min(0f)] private float windSpeed = 3f;
    [SerializeField, Min(0.1f)] private float spawnInterval = 7f;
    [SerializeField, Min(1)] private int maxClouds = 18;
    [SerializeField] private Vector2 travelX = new Vector2(-210f, 460f);
    [SerializeField] private Vector2 altitude = new Vector2(98f, 118f);
    [SerializeField] private Vector2 spreadZ = new Vector2(-150f, 145f);
    [SerializeField] private Vector2 cloudSize = new Vector2(28f, 54f);

    private float nextSpawn;

    private void Start()
    {
        nextSpawn = Time.time + spawnInterval;
    }

    private void Update()
    {
        float step = windSpeed * Time.deltaTime;
        foreach (Transform cloud in transform)
        {
            Vector3 position = cloud.localPosition;
            position.x += step;
            cloud.localPosition = position;

            if (position.x > travelX.y)
                PlaceAtEntrance(cloud);
        }

        if (cloudPrefab == null || transform.childCount >= maxClouds || Time.time < nextSpawn)
            return;

        Transform newCloud = Instantiate(cloudPrefab, transform).transform;
        float width = Random.Range(cloudSize.x, cloudSize.y);
        newCloud.localScale = new Vector3(width, width * 0.45f, width * 0.78f);
        PlaceAtEntrance(newCloud);
        nextSpawn = Time.time + spawnInterval;
    }

    private void PlaceAtEntrance(Transform cloud)
    {
        cloud.localPosition = new Vector3(
            travelX.x,
            Random.Range(altitude.x, altitude.y),
            Random.Range(spreadZ.x, spreadZ.y));
    }
}
