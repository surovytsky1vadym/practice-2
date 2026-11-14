using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class GameSetup : MonoBehaviour
{
    private Sprite squareSprite;
    private Sprite circleSprite;
    private Sprite ghostSprite;
    private Sprite pacmanSprite;

    void Awake()
    {
        squareSprite = MakeSquare();
        circleSprite = MakeCircle();
        ghostSprite = MakeGhostShape();
        pacmanSprite = MakePacmanShape();

        // Camera
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 9;
            cam.transform.position = new Vector3(7, -7, -10);
            cam.backgroundColor = Color.black;
            cam.clearFlags = CameraClearFlags.SolidColor;
        }

        // GameManager
        new GameObject("GameManager").AddComponent<GameManager>();

        // EventSystem with New Input System
        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
        esObj.AddComponent<InputSystemUIInputModule>();

        // Maze Walls
        GameObject maze = new GameObject("Maze");
        for (int r = 0; r < MazeData.Rows; r++)
            for (int c = 0; c < MazeData.Cols; c++)
                if (MazeData.Grid[r, c] == 1)
                    MakeWall(c, r, maze.transform);

        // Pellets
        GameObject pellets = new GameObject("Pellets");
        for (int r = 0; r < MazeData.Rows; r++)
            for (int c = 0; c < MazeData.Cols; c++)
            {
                if (MazeData.Grid[r, c] != 0) continue;
                if (r >= 6 && r <= 8 && c >= 6 && c <= 8) continue;
                if (r == 11 && c == 7) continue;
                bool pw = (r == 1 && c == 1) || (r == 1 && c == 13) ||
                          (r == 13 && c == 1) || (r == 13 && c == 13);
                MakePellet(c, r, pw, pellets.transform);
            }

        // Player
        MakePlayer();

        // 3 Ghosts with different shapes via ghostSprite
        MakeGhost("Blinky", Color.red, 7, 7, 3.5f);
        MakeGhost("Pinky", new Color(1f, 0.4f, 0.7f), 6, 7, 3.0f);
        MakeGhost("Inky", Color.cyan, 8, 7, 4.0f);

        // HUD
        MakeHUD();

        Destroy(this);
    }

    void MakeWall(int c, int r, Transform parent)
    {
        GameObject w = new GameObject("W");
        w.transform.parent = parent;
        w.transform.position = MazeData.CellToWorld(c, r);
        SpriteRenderer sr = w.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.color = new Color(0.1f, 0.1f, 0.8f);
    }

    void MakePellet(int c, int r, bool isPower, Transform parent)
    {
        GameObject p = new GameObject(isPower ? "PowerPellet" : "Pellet");
        p.transform.parent = parent;
        p.transform.position = MazeData.CellToWorld(c, r);
        p.transform.localScale = isPower ? Vector3.one * 0.45f : Vector3.one * 0.2f;
        SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
        sr.sprite = circleSprite;
        sr.color = isPower ? Color.yellow : Color.white;
        sr.sortingOrder = 1;
        CircleCollider2D cc = p.AddComponent<CircleCollider2D>();
        cc.isTrigger = true;
        cc.radius = 0.5f;
        Pellet pel = p.AddComponent<Pellet>();
        pel.isPowerPellet = isPower;
    }

    void MakePlayer()
    {
        GameObject p = new GameObject("Player");
        p.transform.position = MazeData.CellToWorld(7, 11);
        p.transform.localScale = Vector3.one * 0.75f;
        SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
        sr.sprite = pacmanSprite; // Distinct Pac-Man shape
        sr.color = Color.yellow;
        sr.sortingOrder = 5;
        CircleCollider2D cc = p.AddComponent<CircleCollider2D>();
        cc.radius = 0.45f;
        Rigidbody2D rb = p.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true;
        p.AddComponent<PlayerMovement>();
    }

    void MakeGhost(string n, Color col, int c, int r, float spd)
    {
        GameObject g = new GameObject(n);
        g.transform.position = MazeData.CellToWorld(c, r);
        g.transform.localScale = Vector3.one * 0.75f;
        SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = ghostSprite; // Ghost-shaped sprite, distinct from player circle
        sr.color = col;
        sr.sortingOrder = 4;
        CircleCollider2D cc = g.AddComponent<CircleCollider2D>();
        cc.isTrigger = true;
        cc.radius = 0.45f;
        Rigidbody2D rb = g.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        GhostAI ai = g.AddComponent<GhostAI>();
        ai.speed = spd;
    }

    void MakeHUD()
    {
        GameObject canvasObj = new GameObject("HUDCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = canvasObj.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        HUDManager hud = canvasObj.AddComponent<HUDManager>();

        Font boldFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (boldFont == null) boldFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        hud.scoreText = MakeText(canvasObj.transform, "ScoreText",
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -25),
            "SCORE: 0", 42, TextAnchor.UpperLeft, boldFont, Color.yellow);

        hud.livesText = MakeText(canvasObj.transform, "LivesText",
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -25),
            "LIVES: 3", 42, TextAnchor.UpperCenter, boldFont, Color.red);

        hud.pelletsText = MakeText(canvasObj.transform, "PelletsText",
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -25),
            "PELLETS: 0", 42, TextAnchor.UpperRight, boldFont, Color.white);

        // Start Panel
        GameObject sp = new GameObject("StartPanel");
        sp.transform.SetParent(canvasObj.transform, false);
        RectTransform sprt = sp.AddComponent<RectTransform>();
        sprt.anchorMin = Vector2.zero; sprt.anchorMax = Vector2.one;
        sprt.sizeDelta = Vector2.zero;
        Image spImg = sp.AddComponent<Image>();
        spImg.color = new Color(0, 0, 0, 0.7f);
        hud.startPanel = sp;
        hud.countdownText = MakeText(sp.transform, "Countdown",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
            "3", 160, TextAnchor.MiddleCenter, boldFont, Color.white);

        // Result Panel
        GameObject rp = new GameObject("ResultPanel");
        rp.transform.SetParent(canvasObj.transform, false);
        RectTransform rprt = rp.AddComponent<RectTransform>();
        rprt.anchorMin = Vector2.zero; rprt.anchorMax = Vector2.one;
        rprt.sizeDelta = Vector2.zero;
        Image rpImg = rp.AddComponent<Image>();
        rpImg.color = new Color(0, 0, 0, 0.85f);
        hud.resultPanel = rp;
        hud.resultTitleText = MakeText(rp.transform, "ResultTitle",
            new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.5f), Vector2.zero,
            "", 100, TextAnchor.MiddleCenter, boldFont, Color.white);
        hud.resultScoreText = MakeText(rp.transform, "ResultScore",
            new Vector2(0.5f, 0.4f), new Vector2(0.5f, 0.4f), new Vector2(0.5f, 0.5f), Vector2.zero,
            "", 50, TextAnchor.MiddleCenter, boldFont, Color.white);
    }

    Text MakeText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, string text, int size, TextAnchor align, Font font, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(600, 180);

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2, -2);

        Text t = go.AddComponent<Text>();
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.font = font;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    Sprite MakeSquare()
    {
        Texture2D t = new Texture2D(4, 4);
        Color[] px = new Color[16];
        for (int i = 0; i < 16; i++) px[i] = Color.white;
        t.SetPixels(px);
        t.filterMode = FilterMode.Point;
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
    }

    Sprite MakeCircle()
    {
        int s = 64;
        Texture2D t = new Texture2D(s, s);
        float c = (s - 1) / 2f;
        float r2 = c * c;
        Color[] px = new Color[s * s];
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float dx = x - c, dy = y - c;
                px[y * s + x] = (dx * dx + dy * dy <= r2) ? Color.white : Color.clear;
            }
        t.SetPixels(px);
        t.filterMode = FilterMode.Bilinear;
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
    }

    // Classic Pac-Man ghost shape: rounded top + wavy bottom
    Sprite MakeGhostShape()
    {
        int s = 64;
        Texture2D t = new Texture2D(s, s);
        Color[] px = new Color[s * s];
        float cx = (s - 1) / 2f;
        float topCy = s * 0.55f;   // center of the rounded top dome
        float topR = s * 0.45f;    // radius of dome

        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                bool inside = false;

                // Top half: semicircle dome
                if (y >= s / 2)
                {
                    float dx = x - cx, dy = y - topCy;
                    if (dx * dx + dy * dy <= topR * topR) inside = true;
                }

                // Bottom half: rectangular body with wavy bottom edge
                if (y < s / 2 && y >= 4)
                {
                    // Body width matches dome
                    float halfW = topR;
                    if (Mathf.Abs(x - cx) <= halfW)
                    {
                        inside = true;
                    }
                }

                // Wavy bottom (3 "legs")
                if (y < 10 && y >= 0)
                {
                    float halfW = topR;
                    if (Mathf.Abs(x - cx) <= halfW)
                    {
                        // Create 3 wave bumps
                        float waveX = (x - (cx - halfW)) / (halfW * 2) * 3f * Mathf.PI;
                        float waveThreshold = 4f + Mathf.Sin(waveX) * 5f;
                        if (y >= waveThreshold)
                            inside = true;
                        else
                            inside = false;
                    }
                }

                px[y * s + x] = inside ? Color.white : Color.clear;
            }
        }
        t.SetPixels(px);
        t.filterMode = FilterMode.Bilinear;
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
    }

    Sprite MakePacmanShape()
    {
        int s = 64;
        Texture2D t = new Texture2D(s, s);
        float c = (s - 1) / 2f;
        float r2 = c * c;
        Color[] px = new Color[s * s];
        
        // Eye position
        float eyeX = c + c * 0.1f;
        float eyeY = c + c * 0.45f;
        float eyeR2 = (c * 0.15f) * (c * 0.15f);

        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float dx = x - c, dy = y - c;
                if (dx * dx + dy * dy <= r2)
                {
                    // Check for eye
                    float ex = x - eyeX;
                    float ey = y - eyeY;
                    if (ex * ex + ey * ey <= eyeR2)
                    {
                        px[y * s + x] = Color.black; // Black eye
                        continue;
                    }

                    // Check for mouth (triangular cutout facing right)
                    // Mouth opening angle ~ 60 degrees (30 up, 30 down)
                    if (x > c && Mathf.Abs(dy) < dx * 0.577f) 
                    {
                        px[y * s + x] = Color.clear; // Cutout mouth
                    }
                    else
                    {
                        px[y * s + x] = Color.white; // Base body
                    }
                }
                else
                {
                    px[y * s + x] = Color.clear;
                }
            }
        }
        t.SetPixels(px);
        t.filterMode = FilterMode.Bilinear;
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
    }
}
