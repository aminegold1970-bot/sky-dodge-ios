using System.Collections.Generic;
using SkyDodge.Framework;
using UnityEngine;

namespace SkyDodge
{
    // Sky Dodge - a one-thumb endless dodger built entirely from runtime-generated art and audio.
    public sealed class SkyDodgeGame : MonoBehaviour
    {
        enum State { Ready, Playing, Over }

        const float HalfWidth = 3.1f;
        const float PlayerY = -3.4f;

        State state = State.Ready;
        Camera cam;
        Transform player;
        SpriteRenderer playerRenderer;
        GameHud hud;
        GameTuning tuning;
        readonly List<Transform> hazards = new List<Transform>();
        readonly List<Transform> gems = new List<Transform>();

        int score;
        int lives;
        int best;
        float speed;
        float spawnTimer;
        float scoreTimer;
        float invulnerable;
        float overDelay;
        Color playerColor = new Color(0.35f, 0.93f, 1f);

        GameTuning Tuning
        {
            get
            {
                if (tuning == null) tuning = ScriptableObject.CreateInstance<GameTuning>();
                return tuning;
            }
        }

        void Start()
        {
            tuning = Resources.Load<GameTuning>("GameTuning");
            best = PlayerPrefs.GetInt(Tuning.bestScoreKey, 0);
            BuildWorld();
            hud = gameObject.AddComponent<GameHud>();
            hud.Build();
            ResetRound();
            state = State.Ready;
            hud.SetTitle(true);
        }

        void BuildWorld()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                cam = cameraObject.GetComponent<Camera>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = new Color(0.03f, 0.05f, 0.16f);
            cam.transform.position = new Vector3(0, 0, -10);

            var background = new GameObject("Background", typeof(SpriteRenderer));
            var bgRenderer = background.GetComponent<SpriteRenderer>();
            bgRenderer.sprite = ProceduralArt.Background;
            bgRenderer.sortingOrder = -10;
            background.transform.position = new Vector3(0, 0, 5);
            background.transform.localScale = new Vector3(12, 14, 1);

            for (int i = 0; i < 26; i++)
            {
                var dot = new GameObject("Starfield", typeof(SpriteRenderer));
                var sr = dot.GetComponent<SpriteRenderer>();
                sr.sprite = ProceduralArt.Star;
                sr.color = new Color(1, 1, 1, Random.Range(0.15f, 0.5f));
                sr.sortingOrder = -5;
                dot.transform.position = new Vector3(Random.Range(-4f, 4f), Random.Range(-5f, 5f), 4);
                dot.transform.localScale = Vector3.one * Random.Range(0.02f, 0.07f);
            }

            var ship = new GameObject("Player", typeof(SpriteRenderer));
            player = ship.transform;
            playerRenderer = ship.GetComponent<SpriteRenderer>();
            playerRenderer.sprite = ProceduralArt.Circle;
            playerRenderer.color = playerColor;
            playerRenderer.sortingOrder = 5;
            player.position = new Vector3(0, PlayerY, 0);
            player.localScale = Vector3.one * 0.72f;

            var halo = new GameObject("Halo", typeof(SpriteRenderer));
            halo.transform.SetParent(player, false);
            halo.transform.localScale = Vector3.one * 1.7f;
            halo.transform.localPosition = new Vector3(0, 0, 0.1f);
            var haloRenderer = halo.GetComponent<SpriteRenderer>();
            haloRenderer.sprite = ProceduralArt.Circle;
            haloRenderer.color = new Color(0.35f, 0.93f, 1f, 0.16f);
            haloRenderer.sortingOrder = 4;
        }

        void Update()
        {
            if (state == State.Ready)
            {
                player.localPosition = new Vector3(Mathf.Sin(Time.time * 2f) * 0.25f, PlayerY, 0);
                if (PointerPressed()) BeginRound();
                return;
            }

            if (state == State.Over)
            {
                overDelay -= Time.deltaTime;
                if (overDelay <= 0f && PointerPressed()) BeginRound();
                return;
            }

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            invulnerable = Mathf.Max(0f, invulnerable - dt);
            playerRenderer.color = invulnerable > 0f && Mathf.FloorToInt(Time.time * 14f) % 2 == 0
                ? Color.white : playerColor;

            Vector2 pointer;
            if (PointerHeld(out pointer))
            {
                Vector3 world = cam.ScreenToWorldPoint(new Vector3(pointer.x, pointer.y, -cam.transform.position.z));
                float targetX = Mathf.Clamp(world.x, -HalfWidth, HalfWidth);
                float previousX = player.position.x;
                float t = 1f - Mathf.Exp(-14f * dt);
                player.position = new Vector3(Mathf.Lerp(previousX, targetX, t), PlayerY, 0);
                float tilt = Mathf.Clamp((player.position.x - previousX) / Mathf.Max(dt, 0.001f) * -0.035f, -22f, 22f);
                player.rotation = Quaternion.Lerp(player.rotation, Quaternion.Euler(0, 0, tilt), t);
            }

            speed = Tuning.baseFallSpeed + Mathf.Min(score * Tuning.speedPerPoint, Tuning.maxSpeedBonus);
            scoreTimer += dt;
            if (scoreTimer >= 1f)
            {
                scoreTimer -= 1f;
                score += Tuning.pointsPerSecond;
                hud.SetScore(score);
            }

            spawnTimer -= dt;
            if (spawnTimer <= 0f)
            {
                spawnTimer = Mathf.Max(Tuning.minimumSpawnInterval,
                    Tuning.baseSpawnInterval - score * Tuning.spawnIntervalReductionPerPoint) * Random.Range(0.8f, 1.2f);
                if (Random.value < Tuning.gemChance) SpawnGem(); else SpawnHazard();
            }

            MoveObjects(hazards, dt, true);
            MoveObjects(gems, dt, false);
        }

        void MoveObjects(List<Transform> objects, float dt, bool dangerous)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                Transform item = objects[i];
                float drift = dangerous ? Mathf.Sin(Time.time * 1.4f + i) * 0.35f : 0f;
                item.position = new Vector3(item.position.x + drift * dt, item.position.y - speed * dt, item.position.z);

                float radius = dangerous ? 0.36f + item.localScale.x * 0.22f : 0.34f;
                if (Vector2.Distance(item.position, player.position) < radius)
                {
                    if (dangerous)
                    {
                        Destroy(item.gameObject);
                        objects.RemoveAt(i);
                        TakeHit();
                        if (state != State.Playing) return;
                    }
                    else
                    {
                        score += Tuning.gemScore;
                        hud.SetScore(score);
                        SoundFx.Coin();
                        Destroy(item.gameObject);
                        objects.RemoveAt(i);
                    }
                    continue;
                }

                if (item.position.y < -6.5f)
                {
                    Destroy(item.gameObject);
                    objects.RemoveAt(i);
                }
            }
        }

        void SpawnHazard()
        {
            var obj = new GameObject("Meteor", typeof(SpriteRenderer));
            var sr = obj.GetComponent<SpriteRenderer>();
            sr.sprite = ProceduralArt.Meteor;
            float size = Random.Range(0.48f, 0.92f);
            float heat = Random.Range(0f, 0.35f);
            sr.color = new Color(1f, 0.28f + heat, 0.24f);
            sr.sortingOrder = 3;
            obj.transform.position = new Vector3(Random.Range(-HalfWidth, HalfWidth), 5.7f, 0);
            obj.transform.localScale = Vector3.one * size;
            hazards.Add(obj.transform);
        }

        void SpawnGem()
        {
            var obj = new GameObject("Gem", typeof(SpriteRenderer));
            var sr = obj.GetComponent<SpriteRenderer>();
            sr.sprite = ProceduralArt.Gem;
            sr.color = new Color(1f, 0.85f, 0.25f);
            sr.sortingOrder = 4;
            obj.transform.position = new Vector3(Random.Range(-HalfWidth, HalfWidth), 5.7f, 0);
            obj.transform.localScale = Vector3.one * 0.58f;
            gems.Add(obj.transform);
        }

        void TakeHit()
        {
            if (invulnerable > 0f) return;
            lives--;
            invulnerable = Tuning.invulnerabilitySeconds;
            hud.SetLives(lives);
            SoundFx.Hit();
            if (lives <= 0) EndRound();
        }

        void ResetRound()
        {
            foreach (Transform item in hazards) if (item != null) Destroy(item.gameObject);
            foreach (Transform item in gems) if (item != null) Destroy(item.gameObject);
            hazards.Clear();
            gems.Clear();
            score = 0;
            lives = Tuning.startingLives;
            speed = Tuning.baseFallSpeed;
            spawnTimer = 0.6f;
            scoreTimer = 0f;
            invulnerable = 1.2f;
            player.position = new Vector3(0, PlayerY, 0);
            player.rotation = Quaternion.identity;
            playerRenderer.color = playerColor;
            hud.SetScore(score);
            hud.SetLives(lives);
        }

        void BeginRound()
        {
            ResetRound();
            state = State.Playing;
            hud.SetTitle(false);
            hud.SetGameOver(false, 0, 0);
            SoundFx.Start();
        }

        void EndRound()
        {
            state = State.Over;
            overDelay = 0.7f;
            if (score > best)
            {
                best = score;
                PlayerPrefs.SetInt(Tuning.bestScoreKey, best);
                PlayerPrefs.Save();
            }
            hud.SetGameOver(true, score, best);
        }

        static bool PointerPressed()
        {
#if UNITY_IOS || UNITY_ANDROID
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) return true;
#endif
            return Input.GetMouseButtonDown(0);
        }

        static bool PointerHeld(out Vector2 position)
        {
#if UNITY_IOS || UNITY_ANDROID
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
                {
                    position = touch.position;
                    return true;
                }
            }
#endif
            if (Input.GetMouseButton(0)) { position = Input.mousePosition; return true; }
            position = Vector2.zero;
            return false;
        }
    }
}
