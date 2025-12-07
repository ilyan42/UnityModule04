using UnityEngine;

public class Foliage : MonoBehaviour
{
    [Header("Spawning Parameters")]
    public GameObject foliagePrefab; // Préfab de feuille à instancier
    public Vector2 spawnAreaSize = new Vector2(10f, 10f); // Largeur et hauteur de la zone de spawn
    public int foliageCount = 20; // Nombre de feuilles à générer au démarrage
    public bool randomRotation = true; // Rotation aléatoire des feuilles
    public bool randomScale = true; // Échelle aléatoire des feuilles
    public Vector2 scaleRange = new Vector2(0.5f, 1.5f); // Min/Max d'échelle

    [Header("Continuous Spawning")]
    public bool continuousSpawn = true; // Active le spawn continu
    public float spawnInterval = 2f; // Intervalle entre chaque spawn (en secondes)
    public int foliagePerInterval = 1; // Nombre de feuilles à spawn à chaque intervalle
    public int maxFoliageCount = 100; // Nombre maximum de feuilles en même temps

    [Header("Spacing & Offset")]
    public float minDistanceBetween = 0.5f; // Distance minimale entre les feuilles
    public Vector3 spawnOffset = Vector3.zero; // Décalage par rapport au centre du GameObject

    private float spawnTimer = 0f; // Chronomètre pour l'intervalle de spawn

    private void Start()
    {
        if (foliagePrefab != null)
        {
            SpawnFoliage();
        }
        else
        {
            Debug.LogWarning("Foliage prefab not assigned!", this);
        }
    }

    private void Update()
    {
        if (continuousSpawn && foliagePrefab != null)
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                // Compte le nombre de feuilles actuelles
                int currentFoliageCount = this.transform.childCount;

                // Spawn seulement si on n'a pas atteint le maximum
                if (currentFoliageCount < maxFoliageCount)
                {
                    int toSpawn = Mathf.Min(foliagePerInterval, maxFoliageCount - currentFoliageCount);
                    SpawnFoliageMultiple(toSpawn);
                }

                spawnTimer = 0f;
            }
        }
    }

    private void SpawnFoliage()
    {
        int spawned = 0;
        int attempts = 0;
        int maxAttempts = foliageCount * 10; // Évite une boucle infinie

        while (spawned < foliageCount && attempts < maxAttempts)
        {
            // Position aléatoire dans la zone définie
            Vector3 randomPos = GetRandomPositionInArea();

            // Vérifier qu'il n'y a pas déjà une feuille trop proche
            if (!IsPositionTooClose(randomPos))
            {
                SpawnSingleFoliage(randomPos);
                spawned++;
            }

            attempts++;
        }

        Debug.Log($"Spawned {spawned}/{foliageCount} foliages in {attempts} attempts.");
    }

    private void SpawnFoliageMultiple(int count)
    {
        int spawned = 0;
        int attempts = 0;
        int maxAttempts = count * 10;

        while (spawned < count && attempts < maxAttempts)
        {
            Vector3 randomPos = GetRandomPositionInArea();

            if (!IsPositionTooClose(randomPos))
            {
                SpawnSingleFoliage(randomPos);
                spawned++;
            }

            attempts++;
        }
    }

    private void SpawnSingleFoliage(Vector3 position)
    {
        GameObject leaf = Instantiate(foliagePrefab, position, Quaternion.identity, this.transform);

        // Rotation aléatoire (surtout utile pour un sprite en 2D)
        if (randomRotation)
        {
            leaf.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }

        // Échelle aléatoire
        if (randomScale)
        {
            float randomScaleValue = Random.Range(scaleRange.x, scaleRange.y);
            leaf.transform.localScale = Vector3.one * randomScaleValue;
        }
    }

    private Vector3 GetRandomPositionInArea()
    {
        float randomX = Random.Range(-spawnAreaSize.x * 0.5f, spawnAreaSize.x * 0.5f);
        float randomY = Random.Range(-spawnAreaSize.y * 0.5f, spawnAreaSize.y * 0.5f);
        return this.transform.position + spawnOffset + new Vector3(randomX, randomY, 0f);
    }

    private bool IsPositionTooClose(Vector3 newPosition)
    {
        // Cherche parmi les enfants du GameObject s'il y en a déjà un trop proche
        foreach (Transform child in this.transform)
        {
            if (Vector3.Distance(newPosition, child.position) < minDistanceBetween)
            {
                return true;
            }
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        // Dessine la zone de spawn dans l'éditeur
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawCube(this.transform.position + spawnOffset, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0.1f));

        // Dessine les arêtes plus clairement
        Gizmos.color = Color.green;
        Vector3 center = this.transform.position + spawnOffset;
        float halfWidth = spawnAreaSize.x * 0.5f;
        float halfHeight = spawnAreaSize.y * 0.5f;

        Vector3 topLeft = center + new Vector3(-halfWidth, halfHeight, 0f);
        Vector3 topRight = center + new Vector3(halfWidth, halfHeight, 0f);
        Vector3 bottomLeft = center + new Vector3(-halfWidth, -halfHeight, 0f);
        Vector3 bottomRight = center + new Vector3(halfWidth, -halfHeight, 0f);

        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(topRight, bottomRight);
        Gizmos.DrawLine(bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, topLeft);
    }
}
