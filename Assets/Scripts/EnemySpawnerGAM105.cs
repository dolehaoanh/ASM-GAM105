using System.Collections.Generic;   //De dung duoc List vi du List<EnemyInfomationGAM105>
using UnityEngine;
// Add this to reference OrcEnemy

public class EnemySpawnerGAM105 : MonoBehaviour
{
    float timer = 0f; // Timer bat dau o zero de spawn ngay

    public List<EnemyInfomationGAM105> slimeDataList; // 0: Lv1, 1: Lv2, 2: Lv3
    public List<EnemyInfomationGAM105> basicEnemyDataList; // 0: Lv1, 1: Lv2, 2: Lv3
    public List<EnemyInfomationGAM105> orcDataList; // 0: Lv1, 1: Lv2, 2: Lv3

    public GameObject slimePrefab;
    public GameObject basicEnemyPrefab;
    public GameObject orcPrefab;
    public Transform player;
    Vector3 pos;

    private float spawnInterval = 1f; // Bat dau cham
    private float minInterval = 0.01f; // rate spawn cao nhat
    private float rampUpDuration = 180f; // Moc thoi gian dat spawn rate cao nhat

    public AudioSource popAudio; // Assign trong Inspector !!

    void Update()
    {
        // Giam dan spawnInterval over time
        float t = Mathf.Clamp01(Time.timeSinceLevelLoad / rampUpDuration);
        spawnInterval = Mathf.Lerp(3f, minInterval, t); // o dau game spawn rate = 3sec

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            if (player == null)
                return; // Tranh loi neu player bi destroy

            int rd = Random.Range(1, 5);
            switch (rd)
            {
                case 1:
                    pos = new Vector3(Random.Range(player.position.x - 10f, player.position.x + 10f), player.position.y + 3f + Random.Range(1f, 3f), 0);
                    break;
                case 2:
                    pos = new Vector3(player.position.x + 10f + Random.Range(1f, 3f), Random.Range(player.position.y - 3f, player.position.y + 3f), 0);
                    break;
                case 3:
                    pos = new Vector3(Random.Range(player.position.x - 10f, player.position.x + 10f), player.position.y - 3f - Random.Range(1f, 3f), 0);
                    break;
                case 4:
                    pos = new Vector3(player.position.x - 10f - Random.Range(1f, 3f), Random.Range(player.position.y - 3f, player.position.y + 3f), 0);
                    break;
            }

            float time = Time.timeSinceLevelLoad;
            GameObject spawned = null;
            int levelIdx = 0;
            if (time < 30f) levelIdx = 0;
            else if (time < 60f) levelIdx = 1;
            else levelIdx = 2;

            float rand = Random.value;
            // 55% chance tao ra Slime
            if (rand < 0.55f)
            {
                spawned = Instantiate(slimePrefab, pos, Quaternion.identity);
                var slime = spawned.GetComponent<EnemyGAM105>();
                if (slime != null && slimeDataList.Count > levelIdx)
                {
                    slime.SetInfo(slimeDataList[levelIdx]);
                    Debug.Log($"Vua spawn mot SlimeLv{levelIdx + 1}");
                }
            }
            // 33% chance tao ra BasicEnemy
            else if (rand < 0.88f)
            {
                spawned = Instantiate(basicEnemyPrefab, pos, Quaternion.identity);
                var basic = spawned.GetComponent<BasicEnemy>();
                if (basic != null && basicEnemyDataList.Count > levelIdx)
                {
                    basic.levelStats = new EnemyInfomationGAM105[] { basicEnemyDataList[levelIdx] };
                    Debug.Log($"Vua spawn mot BasicEnemyLv{levelIdx + 1}");
                }
            }
            // 11% chance tao ra Orc
            else if (rand < 0.99f)
            {
                spawned = Instantiate(orcPrefab, pos, Quaternion.identity);
                var orc = spawned.GetComponent<global::OrcEnemy>();
                if (orc != null && orcDataList.Count > levelIdx)
                {
                    orc.SetInfo(orcDataList[levelIdx]);
                    Debug.Log($"Vua spawn mot OrcLv{levelIdx + 1}");
                }
            }
            // 1% reserved de spawn Boss (CHUA LAM)
            else
            {
                // CODE DU TRU:

                // spawned = Instantiate(bossPrefab, pos, Quaternion.identity);
                // var boss = spawned.GetComponent<BossEnemy>();
                // CO LE SE KO DUNG CODE DUOI DAY VI BOSS SE CO 1 LV THOI:
                // if (boss != null && bossDataList.Count > levelIdx)
                //     boss.SetInfo(bossDataList[levelIdx]); 
            }

            if (spawned != null && popAudio != null)
                popAudio.Play();

            timer = spawnInterval;
        }
    }
}
