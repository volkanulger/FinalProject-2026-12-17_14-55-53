using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Builder
public static class BossFightBuilder
{
    const string ScenePath = "Assets/Scenes/BossFight.unity";
    const string PlayerSheets = "Assets/Sprites/Fantasy Warrior/";
    const string BossSheets = "Assets/Sprites/Monsters Creatures Fantasy/Sprites/Mushroom/";
    const string MinionSheets = "Assets/Sprites/Monsters Creatures Fantasy/Sprites/Flying eye/";
    const string BgPath = "Assets/FREE Parallax Forest Background HQ/Parallax Forest Background/";
    const string VfxPath = "Assets/VFX/Cartoon FX Remaster/CFXR Prefabs/";
    const string SporePath = "Assets/Sprites/Projectile/Spore.png";
    const string WhiteSpritePath = "Assets/Sprites/UI/White.png";
    const string AudioFolder = "Assets/Audio";
    const string PlayerAnimFolder = "Assets/Animations/Player";
    const string BossAnimFolder = "Assets/Animations/Boss";
    const string MinionAnimFolder = "Assets/Animations/Minion";
    const string PrefabFolder = "Assets/Prefabs";

    // Effects
    const string FxSlash = "Sword Trails/Plain/CFXR4 Sword Hit PLAIN (Cross).prefab";
    const string FxSwordHit = "Impacts/CFXR Hit A (Red).prefab";
    const string FxPlayerHurt = "Misc/CFXR3 Hit Misc A.prefab";
    const string FxBlock = "Magic Misc/CFXR3 Magic Aura A (Runic).prefab";
    const string FxBlockHit = "Impacts/CFXR Impact Glowing HDR (Blue).prefab";
    const string FxBossThrow = "Misc/CFXR Magic Poof.prefab";
    const string FxBossMelee = "Texts/CFXR2 _WHAM_ 3.prefab";
    const string FxPhase2 = "Explosions/CFXR3 Fire Explosion B.prefab";
    const string FxAngryAura = "Fire/CFXR Fire.prefab";
    const string FxBossDeath = "Eerie/CFXR2 Souls Escape.prefab";
    const string FxSporeGlow = "Light/CFXR3 LightGlow A (Loop).prefab";
    const string FxSporeExplode = "Explosions/CFXR Explosion 1.prefab";
    const string FxMinionBite = "Impacts/CFXR Hit A (Red).prefab";
    const string FxMinionDeath = "Eerie/CFXR2 WW Enemy Explosion.prefab";

    // Scale
    const float GroundTop = -3.4f;
    const float PlayerScale = 4f;
    const float BossScale = 9f;
    const float MinionScale = 3.5f;

    // Prepare
    [MenuItem("Tools/Boss Fight/1 - Prepare Assets")]
    public static void PrepareAssets()
    {
        AddTag("Ground");

        // Slice
        foreach (string file in Directory.GetFiles(PlayerSheets, "*.png"))
        {
            SliceStrip(file.Replace('\\', '/'));
        }

        // Spore
        var imp = (TextureImporter)AssetImporter.GetAtPath(SporePath);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.filterMode = FilterMode.Point;
        imp.spritePixelsPerUnit = 32;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();

        // Sorting
        string[] fx = { FxSlash, FxSwordHit, FxPlayerHurt, FxBlock, FxBlockHit, FxBossThrow, FxBossMelee, FxPhase2,
                        FxAngryAura, FxBossDeath, FxSporeGlow, FxSporeExplode, FxMinionBite, FxMinionDeath };
        foreach (string f in fx.Distinct())
        {
            string path = VfxPath + f;
            var root = PrefabUtility.LoadPrefabContents(path);
            foreach (var r in root.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                r.sortingOrder = 20;
            }
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // Music
        if (Directory.Exists(AudioFolder))
        {
            foreach (string file in Directory.GetFiles(AudioFolder).Where(f => f.EndsWith(".mp3") || f.EndsWith(".wav")))
            {
                var a = (AudioImporter)AssetImporter.GetAtPath(file.Replace('\\', '/'));
                var s = a.defaultSampleSettings;
                s.loadType = AudioClipLoadType.Streaming;
                a.defaultSampleSettings = s;
                a.SaveAndReimport();
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("BOSSFIGHT: PrepareAssets done");
    }

    // Build
    [MenuItem("Tools/Boss Fight/2 - Build Scene")]
    public static void BuildScene()
    {
        Directory.CreateDirectory(PlayerAnimFolder);
        Directory.CreateDirectory(BossAnimFolder);
        Directory.CreateDirectory(MinionAnimFolder);
        Directory.CreateDirectory(PrefabFolder);
        AssetDatabase.Refresh();

        // PlayerAnimations
        var pIdle = LoadSprites(PlayerSheets + "Idle.png");
        var pRun = LoadSprites(PlayerSheets + "Run.png");
        var pJump = LoadSprites(PlayerSheets + "Jump.png").Concat(LoadSprites(PlayerSheets + "Fall.png")).ToArray();
        var pAttack = LoadSprites(PlayerSheets + "Attack1.png");
        var pHurt = LoadSprites(PlayerSheets + "Take hit.png");
        var pDeath = LoadSprites(PlayerSheets + "Death.png");
        var pBlock = new[] { pAttack[1] };   // Guard

        var playerIdle = MakeClip(PlayerAnimFolder + "/Player_Idle.anim", pIdle, 10, true);
        var playerRun = MakeClip(PlayerAnimFolder + "/Player_Run.anim", pRun, 12, true);
        var playerJump = MakeClip(PlayerAnimFolder + "/Player_Jump.anim", pJump, 10, false);
        var playerAttack = MakeClip(PlayerAnimFolder + "/Player_Attack.anim", pAttack, 16, false);
        var playerHurt = MakeClip(PlayerAnimFolder + "/Player_Hurt.anim", pHurt, 10, false);
        var playerDeath = MakeClip(PlayerAnimFolder + "/Player_Death.anim", pDeath, 10, false);
        var playerBlock = MakeClip(PlayerAnimFolder + "/Player_Block.anim", pBlock, 8, false);
        var playerCtrl = MakePlayerController(PlayerAnimFolder + "/PlayerController.controller",
            playerIdle, playerRun, playerJump, playerAttack, playerBlock, playerHurt, playerDeath);

        // BossAnimations
        var bossIdle = MakeClip(BossAnimFolder + "/Boss_Idle.anim", LoadSprites(BossSheets + "Idle.png"), 8, true);
        var bossRun = MakeClip(BossAnimFolder + "/Boss_Run.anim", LoadSprites(BossSheets + "Run.png"), 10, true);
        var bossAttack = MakeClip(BossAnimFolder + "/Boss_Attack.anim", LoadSprites(BossSheets + "Attack1.png"), 10, false);
        var bossThrow = MakeClip(BossAnimFolder + "/Boss_Throw.anim", LoadSprites(BossSheets + "Attack2.png"), 10, false);
        var bossHurt = MakeClip(BossAnimFolder + "/Boss_Hurt.anim", LoadSprites(BossSheets + "Take Hit.png"), 10, false);
        var bossDeath = MakeClip(BossAnimFolder + "/Boss_Death.anim", LoadSprites(BossSheets + "Death.png"), 8, false);
        var bossCtrl = MakeBossController(BossAnimFolder + "/BossController.controller",
            bossIdle, bossRun, bossAttack, bossThrow, bossHurt, bossDeath);

        // MinionAnimations
        var minionFly = MakeClip(MinionAnimFolder + "/Minion_Flight.anim", LoadSprites(MinionSheets + "Flight.png"), 12, true);
        var minionAttack = MakeClip(MinionAnimFolder + "/Minion_Attack.anim", LoadSprites(MinionSheets + "Attack1.png"), 16, false);
        var minionHurt = MakeClip(MinionAnimFolder + "/Minion_Hurt.anim", LoadSprites(MinionSheets + "Take Hit.png"), 12, false);
        var minionDeath = MakeClip(MinionAnimFolder + "/Minion_Death.anim", LoadSprites(MinionSheets + "Death.png"), 10, false);
        var minionCtrl = MakeMinionController(MinionAnimFolder + "/MinionController.controller",
            minionFly, minionAttack, minionHurt, minionDeath);

        // Prefabs
        var sporePrefab = MakeSporePrefab();
        var minionPrefab = MakeMinionPrefab(minionCtrl);

        // Scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camGO.tag = "MainCamera";
        camGO.transform.position = new Vector3(-3.4f, 0, -10);
        var cam = camGO.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.4f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.75f, 0.85f);
        camGO.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();

        // Light
        var lightGO = new GameObject("Global Light 2D");
        var light = lightGO.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
        light.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Global;
        light.intensity = 1f;

        // Parallax
        var bgRoot = new GameObject("Parallax Background").transform;
        string[] layers = { "01_Sky", "02_Forest", "03_Forest", "04_Forest", "05_Forest", "06_Particles", "07_Forest", "08_Particles", "09_Bushes", "10_Mist" };
        float[] effects = { 0.95f, 0.85f, 0.75f, 0.65f, 0.55f, 0.5f, 0.3f, 0.25f, 0f, -0.25f };
        for (int i = 0; i < layers.Length; i++)
        {
            int order = -100 + i;
            if (layers[i] == "10_Mist")
            {
                order = 30;   // Foreground
            }
            MakeParallaxLayer(bgRoot, layers[i], BgPath + layers[i] + ".png", effects[i], order, camGO.transform);
        }

        // Ground
        var ground = new GameObject("Ground");
        ground.tag = "Ground";
        ground.transform.position = new Vector3(0, GroundTop - 1, 0);
        ground.AddComponent<BoxCollider2D>().size = new Vector2(60, 2);

        var noFriction = new PhysicsMaterial2D("NoFriction") { friction = 0, bounciness = 0 };
        AssetDatabase.DeleteAsset("Assets/Settings/NoFriction.physicsMaterial2D");
        AssetDatabase.CreateAsset(noFriction, "Assets/Settings/NoFriction.physicsMaterial2D");

        var leftWall = new GameObject("Left Wall");
        leftWall.transform.position = new Vector3(-13.5f, 0, 0);
        leftWall.AddComponent<BoxCollider2D>().size = new Vector2(1, 30);
        var rightWall = new GameObject("Right Wall");
        rightWall.transform.position = new Vector3(13.5f, 0, 0);
        rightWall.AddComponent<BoxCollider2D>().size = new Vector2(1, 30);

        // Player
        var playerBox = OpaqueBounds(pIdle[0]);   // Bounds
        var player = new GameObject("Player");
        player.transform.localScale = new Vector3(PlayerScale, PlayerScale, 1);
        player.transform.position = new Vector3(-6, GroundTop - playerBox.yMin * PlayerScale + 0.05f, 0);
        var playerSr = player.AddComponent<SpriteRenderer>();
        playerSr.sprite = pIdle[0];
        playerSr.sortingOrder = 10;
        player.AddComponent<Animator>().runtimeAnimatorController = playerCtrl;
        var prb = player.AddComponent<Rigidbody2D>();
        prb.gravityScale = 3.5f;
        prb.freezeRotation = true;
        prb.interpolation = RigidbodyInterpolation2D.Interpolate;
        prb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var pcol = player.AddComponent<CapsuleCollider2D>();
        // Collider
        pcol.size = new Vector2(0.2f, playerBox.height);
        pcol.offset = new Vector2(-0.03f, playerBox.center.y);
        pcol.sharedMaterial = noFriction;

        var attackPoint = new GameObject("Attack Point").transform;
        attackPoint.SetParent(player.transform, false);
        attackPoint.localPosition = new Vector3(0.3f, playerBox.center.y, 0);

        var slashFx = MakeEffect(FxSlash, "Slash Effect", attackPoint, Vector3.zero, 1f / PlayerScale);
        var blockFx = MakeEffect(FxBlock, "Block Effect", player.transform, new Vector3(0, playerBox.yMin, 0), 0.8f / PlayerScale);

        // Boss
        var bIdle = LoadSprites(BossSheets + "Idle.png");
        var bossBox = OpaqueBounds(bIdle[0]);
        var boss = new GameObject("Boss - Mushroom King");
        boss.transform.localScale = new Vector3(-BossScale, BossScale, 1);
        boss.transform.position = new Vector3(5, GroundTop - bossBox.yMin * BossScale, 0);
        var bossSr = boss.AddComponent<SpriteRenderer>();
        bossSr.sprite = bIdle[0];
        bossSr.sortingOrder = 8;
        boss.AddComponent<Animator>().runtimeAnimatorController = bossCtrl;
        var brb = boss.AddComponent<Rigidbody2D>();
        brb.bodyType = RigidbodyType2D.Kinematic;
        var bcol = boss.AddComponent<BoxCollider2D>();
        bcol.isTrigger = true;
        bcol.size = bossBox.size;
        bcol.offset = bossBox.center;

        var throwPoint = new GameObject("Throw Point").transform;
        throwPoint.SetParent(boss.transform, false);
        throwPoint.localPosition = new Vector3(0.25f, -0.03f, 0);

        var aura = MakeEffect(FxAngryAura, "Angry Aura (Phase 2)", boss.transform, new Vector3(0, bossBox.yMax - 0.02f, 0), 1.2f / BossScale);
        // Cleanup
        foreach (Transform child in aura.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == "Smoke" || child.name == "Point Light") child.gameObject.SetActive(false);
        }

        var spawnRoot = new GameObject("Minion Spawn Points").transform;
        var spawns = new List<Transform>();
        Vector3[] spawnPos = { new Vector3(-11, 3, 0), new Vector3(0, 4, 0), new Vector3(11, 3, 0) };
        for (int i = 0; i < spawnPos.Length; i++)
        {
            var sp = new GameObject("Spawn Point " + (i + 1)).transform;
            sp.SetParent(spawnRoot, false);
            sp.position = spawnPos[i];
            spawns.Add(sp);
        }

        // Music
        var music = new GameObject("Background Music");
        var source = music.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = true;
        source.volume = 0.5f;
        if (Directory.Exists(AudioFolder))
        {
            string clipPath = Directory.GetFiles(AudioFolder).FirstOrDefault(f => f.EndsWith(".mp3") || f.EndsWith(".wav"));
            if (clipPath != null)
            {
                source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath.Replace('\\', '/'));
            }
        }

        // UI
        var canvasGO = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.layer = 5;
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        var canvas = canvasGO.transform;

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var white = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
        var buttonSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // PlayerHealth
        var playerText = MakeText(canvas, "Player Health Text", "Player: 100", new Vector2(0, 1), new Vector2(260, -50), new Vector2(460, 50), 36);
        playerText.alignment = TextAlignmentOptions.Left;
        var playerBar = MakeBar(canvas, "Player Health Bar", new Vector2(0, 1), new Vector2(230, -95), new Vector2(400, 30), white, new Color(0.2f, 0.85f, 0.3f));

        // BossHealth
        var bossText = MakeText(canvas, "Boss Health Text", "MUSHROOM KING: 150", new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(900, 50), 36);
        var bossBar = MakeBar(canvas, "Boss Health Bar", new Vector2(0.5f, 1), new Vector2(0, -95), new Vector2(800, 30), white, new Color(0.9f, 0.15f, 0.15f));

        // Controls
        var controls = MakeText(canvas, "Controls Text", "A/D Move  |  Space Jump  |  J / Left Click Attack  |  K / Right Click Block",
            new Vector2(0.5f, 0), new Vector2(0, 35), new Vector2(1600, 40), 26);
        controls.color = new Color(1, 1, 1, 0.8f);

        // GameOver
        var panel = new GameObject("GameOver Panel", typeof(RectTransform), typeof(Image));
        panel.layer = 5;
        var prt = panel.GetComponent<RectTransform>();
        prt.SetParent(canvas, false);
        prt.anchorMin = Vector2.zero;
        prt.anchorMax = Vector2.one;
        prt.offsetMin = Vector2.zero;
        prt.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0, 0, 0, 0.7f);
        var goText = MakeText(prt, "GameOver Text", "YOU WIN!", new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(1400, 250), 150);
        goText.fontStyle = FontStyles.Bold;
        var restartBtn = MakeButton(prt, "Restart Button", "RESTART", new Vector2(0, -120), buttonSprite);

        var gameUI = canvasGO.AddComponent<GameUI>();
        gameUI.gameOverPanel = panel;
        gameUI.gameOverText = goText;
        UnityEventTools.AddPersistentListener(restartBtn.onClick, gameUI.RestartGame);
        panel.SetActive(false);

        // References
        var pc = player.AddComponent<PlayerController>();
        pc.animController = player.GetComponent<Animator>();
        pc.rb = prb;
        pc.playerSprite = playerSr;
        pc.gameUI = gameUI;
        pc.healthText = playerText;
        pc.healthBar = playerBar;
        pc.attackPoint = attackPoint;
        pc.slashEffect = slashFx;
        pc.blockEffect = blockFx;
        pc.swordHitEffect = LoadFx(FxSwordHit);
        pc.hurtEffect = LoadFx(FxPlayerHurt);
        pc.blockHitEffect = LoadFx(FxBlockHit);

        var bc = boss.AddComponent<BossController>();
        bc.animController = boss.GetComponent<Animator>();
        bc.bossSprite = bossSr;
        bc.player = pc;
        bc.gameUI = gameUI;
        bc.healthText = bossText;
        bc.healthBar = bossBar;
        bc.throwPoint = throwPoint;
        bc.projectilePrefab = sporePrefab;
        bc.angryAura = aura;
        bc.minionPrefab = minionPrefab;
        bc.minionSpawnPoints = spawns.ToArray();
        bc.throwEffect = LoadFx(FxBossThrow);
        bc.meleeEffect = LoadFx(FxBossMelee);
        bc.phase2Effect = LoadFx(FxPhase2);
        bc.deathEffect = LoadFx(FxBossDeath);

        var follow = camGO.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.minX = -3.4f;
        follow.maxX = 3.4f;

        EditorUtility.SetDirty(pc);
        EditorUtility.SetDirty(bc);
        EditorSceneManager.SaveScene(scene, ScenePath);

        // BuildSettings
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("BOSSFIGHT: BuildScene done");
    }

    // Prefabs
    static GameObject MakeSporePrefab()
    {
        var go = new GameObject("Spore Projectile");
        go.transform.localScale = new Vector3(1.4f, 1.4f, 1);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SporePath);
        sr.sortingOrder = 15;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.2f;
        var p = go.AddComponent<Projectile>();
        p.explodeEffect = LoadFx(FxSporeExplode);

        var glow = (GameObject)PrefabUtility.InstantiatePrefab(LoadFx(FxSporeGlow));
        glow.transform.SetParent(go.transform, false);
        glow.transform.localScale = Vector3.one * 0.5f;

        string path = PrefabFolder + "/Spore Projectile.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    static GameObject MakeMinionPrefab(AnimatorController ctrl)
    {
        var flight = LoadSprites(MinionSheets + "Flight.png");
        var box = OpaqueBounds(flight[0]);
        var go = new GameObject("Flying Eye Minion");
        go.transform.localScale = new Vector3(MinionScale, MinionScale, 1);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = flight[0];
        sr.sortingOrder = 12;
        go.AddComponent<Animator>().runtimeAnimatorController = ctrl;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = box.size;
        col.offset = box.center;
        var m = go.AddComponent<Minion>();
        m.animController = go.GetComponent<Animator>();
        m.minionSprite = sr;
        m.biteEffect = LoadFx(FxMinionBite);
        m.deathEffect = LoadFx(FxMinionDeath);

        string path = PrefabFolder + "/Flying Eye Minion.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    // Animators
    static AnimatorController MakePlayerController(string path, AnimationClip idle, AnimationClip run, AnimationClip jump,
        AnimationClip attack, AnimationClip block, AnimationClip hurt, AnimationClip death)
    {
        AssetDatabase.DeleteAsset(path);
        var c = AnimatorController.CreateAnimatorControllerAtPath(path);
        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        c.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        c.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Block", AnimatorControllerParameterType.Bool);
        c.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Death", AnimatorControllerParameterType.Bool);
        var sm = c.layers[0].stateMachine;
        sm.anyStatePosition = new Vector3(20, 260);
        sm.entryPosition = new Vector3(20, 120);
        sm.exitPosition = new Vector3(900, 120);

        var sIdle = AddState(sm, "Idle", idle, 280, 120);
        var sRun = AddState(sm, "Run", run, 560, 120);
        var sJump = AddState(sm, "Jump", jump, 420, -20);
        var sBlock = AddState(sm, "Block", block, 420, 260);
        var sAttack = AddState(sm, "Attack", attack, 280, 400);
        var sHurt = AddState(sm, "Hurt", hurt, 560, 400);
        var sDeath = AddState(sm, "Death", death, 20, 400);
        sm.defaultState = sIdle;

        // Locomotion
        Go(sIdle, sRun).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        Go(sRun, sIdle).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        // Jump
        Go(sIdle, sJump).AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        Go(sRun, sJump).AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        Go(sJump, sIdle).AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        // Block
        Go(sIdle, sBlock).AddCondition(AnimatorConditionMode.If, 0, "Block");
        Go(sRun, sBlock).AddCondition(AnimatorConditionMode.If, 0, "Block");
        Go(sBlock, sIdle).AddCondition(AnimatorConditionMode.IfNot, 0, "Block");
        // AnyState
        AnyGo(sm, sAttack).AddCondition(AnimatorConditionMode.If, 0, "Attack");
        Back(sAttack, sIdle);
        AnyGo(sm, sHurt).AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        Back(sHurt, sIdle);
        AnyGo(sm, sDeath).AddCondition(AnimatorConditionMode.If, 0, "Death");
        return c;
    }

    static AnimatorController MakeBossController(string path, AnimationClip idle, AnimationClip run, AnimationClip attack,
        AnimationClip throwClip, AnimationClip hurt, AnimationClip death)
    {
        AssetDatabase.DeleteAsset(path);
        var c = AnimatorController.CreateAnimatorControllerAtPath(path);
        c.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
        c.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Throw", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Death", AnimatorControllerParameterType.Bool);
        var sm = c.layers[0].stateMachine;
        sm.anyStatePosition = new Vector3(20, 260);
        sm.entryPosition = new Vector3(20, 120);
        sm.exitPosition = new Vector3(900, 120);

        var sIdle = AddState(sm, "Idle", idle, 280, 120);
        var sRun = AddState(sm, "Run", run, 560, 120);
        var sAttack = AddState(sm, "Attack", attack, 280, -40);
        var sThrow = AddState(sm, "Throw", throwClip, 560, -40);
        var sHurt = AddState(sm, "Hurt", hurt, 420, 300);
        var sDeath = AddState(sm, "Death", death, 20, 400);
        sm.defaultState = sIdle;

        Go(sIdle, sRun).AddCondition(AnimatorConditionMode.If, 0, "IsMoving");
        Go(sRun, sIdle).AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");
        Go(sIdle, sAttack).AddCondition(AnimatorConditionMode.If, 0, "Attack");
        Go(sRun, sAttack).AddCondition(AnimatorConditionMode.If, 0, "Attack");
        Back(sAttack, sIdle);
        Go(sIdle, sThrow).AddCondition(AnimatorConditionMode.If, 0, "Throw");
        Go(sRun, sThrow).AddCondition(AnimatorConditionMode.If, 0, "Throw");
        Back(sThrow, sIdle);
        AnyGo(sm, sHurt).AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        Back(sHurt, sIdle);
        AnyGo(sm, sDeath).AddCondition(AnimatorConditionMode.If, 0, "Death");
        return c;
    }

    static AnimatorController MakeMinionController(string path, AnimationClip fly, AnimationClip attack, AnimationClip hurt, AnimationClip death)
    {
        AssetDatabase.DeleteAsset(path);
        var c = AnimatorController.CreateAnimatorControllerAtPath(path);
        c.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Death", AnimatorControllerParameterType.Bool);
        var sm = c.layers[0].stateMachine;
        sm.anyStatePosition = new Vector3(20, 260);
        sm.entryPosition = new Vector3(20, 120);
        sm.exitPosition = new Vector3(900, 120);

        var sFly = AddState(sm, "Flight", fly, 280, 120);
        var sAttack = AddState(sm, "Attack", attack, 560, 40);
        var sHurt = AddState(sm, "Hurt", hurt, 560, 220);
        var sDeath = AddState(sm, "Death", death, 280, 360);
        sm.defaultState = sFly;

        Go(sFly, sAttack).AddCondition(AnimatorConditionMode.If, 0, "Attack");
        Back(sAttack, sFly);
        AnyGo(sm, sHurt).AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        Back(sHurt, sFly);
        AnyGo(sm, sDeath).AddCondition(AnimatorConditionMode.If, 0, "Death");
        return c;
    }

    static AnimatorState AddState(AnimatorStateMachine sm, string name, AnimationClip clip, float x, float y)
    {
        var s = sm.AddState(name, new Vector3(x, y));
        s.motion = clip;
        return s;
    }

    // Transition
    static AnimatorStateTransition Go(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0;
        return t;
    }

    // Return
    static void Back(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = true;
        t.exitTime = 1;
        t.duration = 0;
    }

    static AnimatorStateTransition AnyGo(AnimatorStateMachine sm, AnimatorState to)
    {
        var t = sm.AddAnyStateTransition(to);
        t.hasExitTime = false;
        t.duration = 0;
        t.canTransitionToSelf = false;
        return t;
    }

    // Helpers
    static void AddTag(string tag)
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tagManager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        }
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedPropertiesWithoutUndo();
    }

    // Slice
    static void SliceStrip(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.filterMode = FilterMode.Point;
        importer.spritePixelsPerUnit = 100;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(importer);
        dp.InitSpriteEditorDataProvider();

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        int cell = tex.height;
        int count = tex.width / cell;
        string baseName = Path.GetFileNameWithoutExtension(path).Replace(" ", "");
        var rects = new List<SpriteRect>();
        for (int i = 0; i < count; i++)
        {
            rects.Add(new SpriteRect
            {
                name = baseName + "_" + i,
                rect = new Rect(i * cell, 0, cell, cell),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
                spriteID = GUID.Generate()
            });
        }
        dp.SetSpriteRects(rects.ToArray());
        var idProvider = dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (idProvider != null)
            idProvider.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        dp.Apply();
        importer.SaveAndReimport();
    }

    static Sprite[] LoadSprites(string path)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
            .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1)))
            .ToArray();
    }

    // Bounds
    static Rect OpaqueBounds(Sprite sprite)
    {
        // Read
        string path = AssetDatabase.GetAssetPath(sprite);
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(path));
        Rect r = sprite.rect;
        int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
        for (int y = (int)r.y; y < (int)(r.y + r.height); y++)
        {
            for (int x = (int)r.x; x < (int)(r.x + r.width); x++)
            {
                if (tex.GetPixel(x, y).a > 0.1f)
                {
                    minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
                    minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                }
            }
        }
        Object.DestroyImmediate(tex);
        float ppu = sprite.pixelsPerUnit;
        float cx = r.x + sprite.pivot.x;
        float cy = r.y + sprite.pivot.y;
        return Rect.MinMaxRect((minX - cx) / ppu, (minY - cy) / ppu, (maxX + 1 - cx) / ppu, (maxY + 1 - cy) / ppu);
    }

    static AnimationClip MakeClip(string path, Sprite[] sprites, float fps, bool loop)
    {
        var clip = new AnimationClip { frameRate = fps };
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var keys = new ObjectReferenceKeyframe[sprites.Length + 1];
        for (int i = 0; i < sprites.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[i] };
        keys[sprites.Length] = new ObjectReferenceKeyframe { time = sprites.Length / fps, value = sprites[sprites.Length - 1] };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static void MakeParallaxLayer(Transform root, string name, string path, float effect, int order, Transform cam)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3(0, 0, 0);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        if (name == "10_Mist")
        {
            sr.color = new Color(1, 1, 1, 0.2f);
        }
        float width = sprite.bounds.size.x;
        // Copies
        for (int side = -1; side <= 1; side += 2)
        {
            var copy = new GameObject(name + (side < 0 ? " Left" : " Right"));
            copy.transform.SetParent(go.transform, false);
            copy.transform.localPosition = new Vector3(side * width, 0, 0);
            var csr = copy.AddComponent<SpriteRenderer>();
            csr.sprite = sprite;
            csr.sortingOrder = order;
            csr.color = sr.color;
        }
        var p = go.AddComponent<Parallax>();
        p.cam = cam;
        p.parallaxEffect = effect;
    }

    static GameObject LoadFx(string fx)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(VfxPath + fx);
    }

    // Effect
    static GameObject MakeEffect(string fx, string name, Transform parent, Vector3 localPos, float localScale)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(LoadFx(fx));
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = Vector3.one * localScale;
        foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb != null && mb.GetType().Name == "CFXR_Effect")
            {
                // Reusable
                var so = new SerializedObject(mb);
                so.FindProperty("clearBehavior").intValue = 1;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        go.SetActive(false);
        return go;
    }

    static TextMeshProUGUI MakeText(Transform parent, string name, string text, Vector2 anchor, Vector2 pos, Vector2 size, float fontSize)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.layer = 5;
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.fontSharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        return t;
    }

    static Image MakeBar(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Sprite white, Color fillColor)
    {
        var bg = new GameObject(name, typeof(RectTransform), typeof(Image));
        bg.layer = 5;
        var rt = bg.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var bgImg = bg.GetComponent<Image>();
        bgImg.sprite = white;
        bgImg.color = new Color(0, 0, 0, 0.75f);

        var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.layer = 5;
        var frt = fill.GetComponent<RectTransform>();
        frt.SetParent(rt, false);
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = Vector2.one;
        frt.offsetMin = new Vector2(4, 4);
        frt.offsetMax = new Vector2(-4, -4);
        var img = fill.GetComponent<Image>();
        img.sprite = white;
        img.color = fillColor;
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillOrigin = (int)Image.OriginHorizontal.Left;
        img.fillAmount = 1;
        return img;
    }

    static Button MakeButton(Transform parent, string name, string label, Vector2 pos, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.layer = 5;
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(320, 90);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = new Color(0.8f, 0.1f, 0.1f);
        var text = MakeText(rt, "Text", label, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 90), 44);
        text.fontStyle = FontStyles.Bold;
        return go.GetComponent<Button>();
    }
}
