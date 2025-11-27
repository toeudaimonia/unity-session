using UnityEngine;

public class PlayerDig : MonoBehaviour
{
    [Header("Settings")]
    public float digRadius = 2.0f;     // 깎아낼 범위 (반지름 2)
    public LayerMask groundLayer;      // 땅 레이어 (필수 설정)

    private Animator animator;

    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
    }

    void Update()
    {
        // 스페이스바를 누르면 플레이어 주변을 팜
        if (Input.GetKeyDown(KeyCode.Space))
        {
            DigSurrounding();
        }
        
        // 만약 이동하면서 계속 파고 싶다면 GetKey를 사용하고, 쿨타임을 주세요.
    }

    void DigSurrounding()
    {
        // 1. 플레이어 위치(transform.position)를 중심으로 반지름(digRadius) 내의 모든 콜라이더 감지
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, digRadius, groundLayer);

        bool dug = false;

        // 2. 감지된 모든 땅에 대해 파괴 명령 실행
        foreach (Collider2D col in colliders)
        {
            DestructibleTerrain terrain = col.GetComponent<DestructibleTerrain>();
            if (terrain != null)
            {
                // 플레이어의 위치를 중심으로 digRadius 만큼 깎아냄
                terrain.DestroyGround(transform.position, digRadius);
                dug = true;
            }
        }

        // 3. 하나라도 팠다면 애니메이션 실행
        if (dug)
        {
            animator.SetBool("isDig", true);
            Debug.Log($"주변 {digRadius} 범위의 땅을 팠습니다.");
            
            // 애니메이션 리셋 (지연 실행)
            CancelInvoke("ResetDigAnim");
            Invoke("ResetDigAnim", 0.5f);
        }
    }

    void ResetDigAnim()
    {
        animator.SetBool("isDig", false);
    }

    // 디버그용: 씬 뷰에서 파괴 범위를 원으로 표시
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        // 플레이어 주변에 깎일 범위를 원으로 그립니다.
        Gizmos.DrawWireSphere(transform.position, digRadius);
    }
}