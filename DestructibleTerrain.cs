using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DestructibleTerrain : MonoBehaviour
{
    private SpriteRenderer sr;
    private PolygonCollider2D pc;
    private Texture2D texture; 
    private Vector2 originalPivot; 
    
    // [설정] 테두리 여백 (가장자리 인식 오류 방지용)
    private int padding = 1;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        
        // PolygonCollider2D가 없으면 추가, 있으면 가져오기
        pc = GetComponent<PolygonCollider2D>();
        if (pc == null) pc = gameObject.AddComponent<PolygonCollider2D>();

        // 1. 원본 데이터 가져오기
        Sprite sourceSprite = sr.sprite;
        Texture2D sourceTexture = sourceSprite.texture;
        Rect sourceRect = sourceSprite.rect;
        Vector2 sourcePivot = sourceSprite.pivot;

        // 2. 원본보다 가로세로 여백(padding)만큼 더 큰 텍스처 생성
        int newWidth = (int)sourceRect.width + (padding * 2);
        int newHeight = (int)sourceRect.height + (padding * 2);
        
        texture = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);
        
        // 3. 전체를 투명하게 초기화
        Color[] clearPixels = new Color[newWidth * newHeight];
        texture.SetPixels(clearPixels);

        // 4. 원본 이미지를 중앙에 배치 (여백 확보)
        Color[] sourcePixels = sourceTexture.GetPixels(
            (int)sourceRect.x, (int)sourceRect.y, 
            (int)sourceRect.width, (int)sourceRect.height
        );
        texture.SetPixels(padding, padding, (int)sourceRect.width, (int)sourceRect.height, sourcePixels);
        texture.Apply();

        // 5. Pivot 위치 보정 (이미지가 커졌으므로 비율 재계산)
        float newPivotX = (sourcePivot.x + padding) / newWidth;
        float newPivotY = (sourcePivot.y + padding) / newHeight;
        originalPivot = new Vector2(newPivotX, newPivotY);

        // 6. 스프라이트 교체
        Sprite newSprite = Sprite.Create(texture, 
            new Rect(0, 0, texture.width, texture.height), 
            originalPivot, 
            sourceSprite.pixelsPerUnit);
        
        sr.sprite = newSprite;
        
        // 7. 콜라이더 최초 갱신
        UpdateCollider();
    }

    public void DestroyGround(Vector2 worldPoint, float radius)
    {
        Vector2 pixelPos = WorldToPixel(worldPoint);
        int pixelX = Mathf.RoundToInt(pixelPos.x);
        int pixelY = Mathf.RoundToInt(pixelPos.y);
        int r = Mathf.RoundToInt(radius * sr.sprite.pixelsPerUnit);

        bool modified = false;
        int rSquared = r * r;

        for (int y = -r; y <= r; y++)
        {
            for (int x = -r; x <= r; x++)
            {
                if (x * x + y * y <= rSquared)
                {
                    int px = pixelX + x;
                    int py = pixelY + y;

                    // 텍스처 범위 체크
                    if (px < 0 || px >= texture.width || py < 0 || py >= texture.height)
                        continue;

                    // 픽셀이 있다면 지우기
                    if (texture.GetPixel(px, py).a != 0f)
                    {
                        texture.SetPixel(px, py, Color.clear);
                        modified = true;
                    }
                }
            }
        }

        if (modified)
        {
            texture.Apply();
            UpdateCollider();
        }
    }

    void UpdateCollider()
    {
        // 기존 콜라이더 즉시 삭제
        if (pc != null) DestroyImmediate(pc);

        // 새 콜라이더 생성 (Composite 관련 코드 제거됨)
        // 유니티가 자동으로 현재 Sprite의 알파값을 인식해 모양을 잡습니다.
        pc = gameObject.AddComponent<PolygonCollider2D>();
    }

    private Vector2 WorldToPixel(Vector2 worldPoint)
    {
        Vector2 localPoint = transform.InverseTransformPoint(worldPoint);
        float ppu = sr.sprite.pixelsPerUnit;
        
        float pivotPixelX = texture.width * originalPivot.x;
        float pivotPixelY = texture.height * originalPivot.y;

        float pixelX = (localPoint.x * ppu) + pivotPixelX;
        float pixelY = (localPoint.y * ppu) + pivotPixelY;

        return new Vector2(pixelX, pixelY);
    }
}