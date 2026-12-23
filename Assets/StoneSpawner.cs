
using UnityEngine;
using UnityEngine.UI;

public class StoneSpawner : MonoBehaviour
{
    [SerializeField] GameObject stonePrefab;
    [SerializeField] Slider powerGauge;

    [SerializeField] Vector3 spawnPosition = new Vector3(0, 0.3f, 0);

    void Start()
    {
        SpawnNextStone();
    }

    public void SpawnNextStone()
    {
        int randomLevel = Random.Range(1, 4);
        GameObject stone = Instantiate(
            stonePrefab,
            spawnPosition,
            Quaternion.identity
        );

        CurlingStone curlingStone = stone.GetComponent<CurlingStone>();

        if (curlingStone != null)
        {
            curlingStone.Setup(this, powerGauge, randomLevel);
        }
        Debug.Log("次のストーンのレベル：" + randomLevel);
    }
    // 合体後のストーンを生成
    public void SpawnMergedStone(Vector3 position, int level)
    {
        GameObject stone = Instantiate(
            stonePrefab,
            position,
            Quaternion.identity
        );
        CurlingStone curlingStone =
            stone.GetComponent<CurlingStone>();
        if (curlingStone != null)
        {
            curlingStone.SetupMerged(this, powerGauge, level);
        }
    }
}
