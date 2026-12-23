using UnityEngine;
using UnityEngine.UI;

public class CurlingStone : MonoBehaviour
{
    // 石の状態
    enum StoneState
    {
        Idle,       // 投球待ち
        Sliding,    // 滑走中
        Finished    // 投球終了
    }

    StoneState state = StoneState.Idle;

    // 石の速度
    Vector3 velocity = Vector3.zero;
    // パワー関連
    [SerializeField] float chargeSpeed = 2.0f;
    [SerializeField] float maxPower = 8.0f;
    [SerializeField] float minPower = 0.5f;
    // 摩擦関連
    [SerializeField] float friction = 4.0f;
    [SerializeField] float stopSpeed = 1.5f;
    // カーブ関連
    [SerializeField] float curlPower = 0.5f;
    // 回転関連
    [SerializeField] float rotateSpeed = 180.0f;
    float rotateDirection = 1.0f;
    // スイープ関連
    [SerializeField] float sweepFriction = 0.5f;
    // パワーゲージ
    [SerializeField] Slider powerGauge;
    // Rigidbody
    Rigidbody rb;
    StoneSpawner spawner;
    float power = 0.0f;
    // ストーンの大きさ
    [SerializeField] int stoneLevel = 1;
    // 合体処理中かどうか
    bool isMerging = false;
    // ストーンの見た目
    Renderer stoneRenderer;

    //ストーンの大きさを取得
    public int GetStoneLevel()
    {
        return stoneLevel;
    }
    //合体処理
    void OnCollisionEnter(Collision collision)
    {
        CurlingStone otherStone =
        collision.gameObject.GetComponent<CurlingStone>();
        // 相手がストーンでなければ何もしない
        if (otherStone == null)
            return;
        // すでに合体処理中なら何もしない
        if (isMerging || otherStone.isMerging)
            return;
        // 大きさが違えば合体しない
        if (stoneLevel != otherStone.stoneLevel)
            return;
        // 両方のストーンに生成管理者が必要
        if (spawner == null || otherStone.spawner == null)
            return;
        // 二重合体を防止
        isMerging = true;
        otherStone.isMerging = true;
        bool needsNextStone =
            state == StoneState.Sliding || otherStone.state == StoneState.Sliding;
        // 2つのストーンの中間地点
        Vector3 mergePosition =
            (transform.position + otherStone.transform.position) / 2.0f;
        // 1段階大きくする
        int nextLevel = stoneLevel + 1;
        spawner.SpawnMergedStone(mergePosition, nextLevel);
        Destroy(otherStone.gameObject);
        Destroy(gameObject);
        // 次に投げるストーンを生成
        if (needsNextStone) spawner.SpawnNextStone();
    }
    public void Setup(StoneSpawner owner, Slider gauge, int level)
    {
        spawner = owner;
        powerGauge = gauge;
        // ストーンのレベルを設定
        stoneLevel = level;
        float scale = Mathf.Pow(1.35f, level - 1);
        transform.localScale *= scale;
    }
    // 合体後のストーンの初期設定
    public void SetupMerged(
        StoneSpawner owner,
        Slider gauge,
        int level)
    {
        spawner = owner;
        powerGauge = gauge;
        stoneLevel = level;
        state = StoneState.Finished;
        float scale = Mathf.Pow(1.35f, level - 1);
        transform.localScale *= scale;
        rb = GetComponent<Rigidbody>();
        // 物理演算を有効にする
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearDamping = 3.0f;
            rb.angularDamping = 5.0f;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        UpdateStoneAppearance();
    }

    // ストーンの色と大きさを設定
    void UpdateStoneAppearance()
    {
        if (stoneRenderer == null)
            return;
        switch (stoneLevel)
        {
            case 1:
                stoneRenderer.material.color = Color.red;
                break;
            case 2:
                stoneRenderer.material.color = Color.yellow;
                break;
            case 3:
                stoneRenderer.material.color = Color.green;
                break;
        }
    }

    void Start()
    {
        stoneRenderer = GetComponent<Renderer>();
        UpdateStoneAppearance();
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbodyが取得できません！");
        }
        else
        {
            Debug.Log("Rigidbodyを取得しました！");
        }
    }
    void Update()
    {
        if (state == StoneState.Idle)
        {
            ChargePower();
        }
    }
    void FixedUpdate()
    {
        if (state == StoneState.Sliding)
        {
            Debug.Log("石が滑走中です");
            MoveStone();
        }
    }

    // パワーを溜める
    void ChargePower()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            Debug.Log("Spaceを押しています");
            power += chargeSpeed * Time.deltaTime;
            power = Mathf.Min(power, maxPower);
        }

        // ゲージの更新
        if (powerGauge != null)
        {
            powerGauge.value = power / maxPower;
        }

        // スペースキーを離したときに投げる
        if (Input.GetKeyUp(KeyCode.Space))
        {
            Debug.Log("Spaceを離しました");
            if (power >= minPower)
            {
                ThrowStone();
            }

            power = 0.0f;

            if (powerGauge != null)
            {
                powerGauge.value = 0.0f;
            }
        }

    }

    // 石を投げる
    void ThrowStone()
    {
        velocity = new Vector3(-power, 0.0f, 0.0f);

        Debug.Log("投球しました！ Power：" + power);
        Debug.Log("Velocity：" + velocity);

        state = StoneState.Sliding;
    }

    // 石を移動させる
    void MoveStone()
    {
        Debug.Log("移動前の位置：" + rb.position);
        Debug.Log("Rigidbodyの位置：" + rb.position);
        // カーブ操作
        float curlDirection = 0.0f;
        if (Input.GetKey(KeyCode.W))
        {
            curlDirection = 1.0f;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            curlDirection = -1.0f;
        }
        // カーブによる横方向の速度変化
        velocity.z += curlDirection * curlPower * Time.fixedDeltaTime;
        // Rigidbodyを使って石を移動させる
        Vector3 nextPosition = rb.position + velocity * Time.fixedDeltaTime;
        rb.MovePosition(nextPosition);
        Debug.Log("移動後の予定位置：" + nextPosition);
        // 石を回転させる
        Quaternion rotation = Quaternion.Euler(
            0.0f,
            rotateDirection * rotateSpeed * Time.fixedDeltaTime,
            0.0f
        );

        rb.MoveRotation(rb.rotation * rotation);
        // スイープ判定
        bool isSweeping = Input.GetKey(KeyCode.LeftShift);
        // 摩擦を切り替える
        float currentFriction = friction;
        if (isSweeping)
        {
            currentFriction = sweepFriction;
        }
        // 摩擦によって速度を落とす
        velocity.x = Mathf.MoveTowards(
            velocity.x, 0.0f, currentFriction * Time.fixedDeltaTime);

        velocity.z = Mathf.MoveTowards(
            velocity.z, 0.0f, currentFriction * Time.fixedDeltaTime);
        // 十分に遅くなったら停止
        if (velocity.magnitude < stopSpeed)
        {
            velocity = Vector3.zero;
            state = StoneState.Finished;

            // Rigidbodyを物理演算に戻す
            rb.isKinematic = false;

            // 余計な速度と回転をリセット
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // 物理演算上も停止させる
            rb.Sleep();

            // 次のストーンを生成
            if (spawner != null)
            {
                spawner.SpawnNextStone();
            }
        }
    }
}