using System;
using System.Collections.Generic;
using System.Linq;
using AssemblyZero.Domain.EP04;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AssemblyZero.Unity.EP04
{
    /// <summary>
    /// Cyber-manga 2.5D cutout VN stage + hollow prop mini-games + non-blocking live factory banter.
    /// Characters stand directly over the live 3D isometric factory with neon offset silhouettes and bokeh DoF.
    /// </summary>
    public sealed class HardwareFounder : MonoBehaviour
    {
        private sealed class StandeeSlot
        {
            public RectTransform Root, Pedestal, PedestalSlash, NeonRect, DepthRect, BodyRect;
            public UnityEngine.UI.Image PedestalImage, SlashImage, NeonImage, DepthImage, BodyImage;
            public CanvasGroup Group;
            public Vector2 BaseOffset;
            public float SideSign;
            public string CurrentActor = "";
        }

        public static readonly string[] RequiredArt =
        {
            "suhan","laohuang","client_studio","client_gaming","client_research",
            "prop_contract","prop_oven_gpu","prop_wafer_die","prop_oc_rig"
        };

        private static readonly Color
            Cyan = new Color(.086f, .722f, .820f, 1f),
            Gold = new Color(.961f, .643f, .220f, 1f),
            Coral = new Color(1f, .302f, .427f, 1f),
            Mint = new Color(.220f, .835f, .545f, 1f),
            Violet = new Color(.455f, .620f, 1f, 1f),
            SlateDark = new Color(.038f, .072f, .112f, .94f),
            SlateCard = new Color(.062f, .108f, .165f, .95f),
            InkLight = new Color(.93f, .96f, .99f, 1f),
            InkDim = new Color(.62f, .73f, .82f, 1f);

        private HardwareGame game;
        private Canvas canvas;
        private RectTransform root, stageRoot, sceneUi, centerStage, propGroup, propCard, miniGameRoot, choices, overlay;
        private RectTransform dialogueDeck, speakerBadge, bossTag, dossierChip, topBar, shakeTarget;
        private RectTransform banterRoot, banterBubble;
        private StandeeSlot leftSlot, rightSlot, banterSlot;
        private UnityEngine.UI.Image dialogueAccent, dossierAccent, propShadow, propRim, propImage, stampSealImage;
        private UnityEngine.UI.Image laserBeamImage, laserCursorImage, ocSweetZoneImage, ocRedZoneImage;
        private UnityEngine.UI.RawImage productPreview;
        private UnityEngine.UI.Slider ocSlider;
        private TMP_Text heading, speaker, roleText, body, card, propTagText, nextLabel, autoBtnText;
        private TMP_Text ocReadoutText, ocStatusText, laserReadoutText, banterSpeakerText, banterBodyText;
        private CanvasGroup sceneAlpha, banterGroup;
        private TMP_InputField nameInput;

        private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        private readonly Dictionary<string, Texture2D> silhouettes = new Dictionary<string, Texture2D>();
        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private Sprite roundedSprite, gradientBottomSprite, circleSprite;
        private Texture2D roundedTex, gradientBottomTex, circleTex;

        private string mode = "", aux = "", sceneId = "", activeGuest = "";
        private bool replay, auto, hidden, resolving, decisionsVisible;
        private int replayLine, selectedStampMode = 2, currentOcMhz = 2740;
        private bool stampFinished, ocFinished, laserFinished;
        private float elapsed, autoWait, banterTimer, banterPollTimer, laserPhase;
        private float savedLensStrength = .5f;
        private bool lensOverridden;

        private FounderScene Scene => FounderStory.Find(sceneId);
        public bool PresentationEnabled { get; private set; } = true;
        public bool IsBlocking => PresentationEnabled && stageRoot != null && stageRoot.gameObject.activeSelf;
        public bool BanterVisible => PresentationEnabled && banterRoot != null && banterRoot.gameObject.activeSelf;
        public bool AllowsCommands => !IsBlocking || resolving;
        public bool ScenePlaying => mode == "scene" && IsBlocking;
        public string CurrentScene => sceneId;
        public int CurrentLine => game.World.Narrative.Line;
        public bool Replaying => replay;
        public bool DialogueVisible => !hidden;
        public string DisplayedText => body == null ? "" : body.text;
        private NarrativeProgress N => game.World.Narrative;

        public void Initialize(HardwareGame owner)
        {
            game = owner;
            BuildProceduralSprites();

            var obj = new GameObject("Founder on site", typeof(RectTransform), typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            obj.transform.SetParent(transform, false);
            canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 300;
            var scaler = obj.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;

            root = Rect("Founder canvas root", obj.transform, 0, 0, 1, 1);

            // 1. Non-blocking Live Side-Comms Banter layer (factory keeps running!)
            BuildBanterLayer();

            // 2. Main 2.5D Cutout Stage layer (transparent to the live 3D zoomed factory!)
            stageRoot = Rect("Founder stage", root, 0, 0, 1, 1);
            // Subtle raycast catcher so clicks during blocking stage don't place factory machines underneath, ZERO opaque fill!
            Fill(stageRoot, new Color(.01f, .025f, .045f, .10f), true);
            shakeTarget = Rect("Stage shake frame", stageRoot, 0, 0, 1, 1);

            // Soft bottom atmosphere fade (grounds waist-up standees without hiding the 3D factory center!)
            var bottomGrad = Rect("Bottom atmosphere", shakeTarget, 0, 0, 1, .38f).gameObject.AddComponent<UnityEngine.UI.Image>();
            bottomGrad.sprite = gradientBottomSprite;
            bottomGrad.color = new Color(.02f, .045f, .08f, .92f);
            bottomGrad.raycastTarget = false;

            // Stylized diagonal cyber corner slashes
            SlashDecor(shakeTarget, new Vector2(0, 1), new Vector2(360, 10), new Vector2(140, -96), -6f, new Color(Cyan.r, Cyan.g, Cyan.b, .35f));
            SlashDecor(shakeTarget, new Vector2(1, 0), new Vector2(420, 12), new Vector2(-160, 278), -6f, new Color(Gold.r, Gold.g, Gold.b, .32f));

            sceneUi = Rect("Dialogue interface", shakeTarget, 0, 0, 1, 1);
            sceneAlpha = sceneUi.gameObject.AddComponent<CanvasGroup>();

            // Left & Right 2.5D Stereoscopic Cutout Standee Rigs
            leftSlot = CreateStandee("Left standee", sceneUi, .01f, .20f, .33f, .88f, -1f);
            rightSlot = CreateStandee("Right standee", sceneUi, .67f, .20f, .99f, .88f, 1f);

            // Center Hollow-Prop & Mini-Game Stage (strictly between 0.30 and 0.70 so portraits never overlap!)
            centerStage = Rect("Center prop stage", sceneUi, .30f, .27f, .70f, .87f);
            BuildCenterPropStage();

            // Top sleek cyber header bar
            topBar = SlicedBox("Top header bar", sceneUi, 0f, .918f, 1f, 1f, new Color(.035f, .065f, .105f, .90f));
            Fill(Rect("Header cyan rule", topBar, 0, 0, 1, .05f), Cyan);
            heading = Text("Chapter and location", topBar, .025f, .12f, .60f, .90f, 22, FontStyles.Bold);
            CyberButton(topBar, "剧情记录", .645f, .16f, .745f, .84f, SlateCard, Cyan, OpenHistory, 18);
            CyberButton(topBar, "设置", .755f, .16f, .835f, .84f, SlateCard, Cyan, OpenSettings, 18);
            CyberButton(topBar, "剧场档案", .845f, .16f, .965f, .84f, new Color(.10f, .22f, .30f, .96f), Gold, OpenArchive, 18);

            // Compact Mission Objective Strip (top-left below header, clear of standees)
            dossierChip = SlicedBox("Mission dossier chip", sceneUi, .022f, .832f, .52f, .904f, new Color(.045f, .085f, .135f, .92f));
            dossierChip.localRotation = Quaternion.Euler(0, 0, -.5f);
            dossierAccent = FillImage(Rect("Dossier accent", dossierChip, 0, .08f, .012f, .92f), Gold);
            card = Text("Event facts", dossierChip, .028f, .10f, .98f, .90f, 18);
            card.enableAutoSizing = true; card.fontSizeMin = 14; card.fontSizeMax = 18;
            card.color = new Color(.85f, .93f, .98f);

            // Bottom Kinetic Cyber-Manga Dialogue Deck
            BuildDialogueDeck();

            // Modal Overlay for Archive / History / Settings
            overlay = Rect("Overlay", stageRoot, 0, 0, 1, 1);
            overlay.gameObject.SetActive(false);
            stageRoot.gameObject.SetActive(false);
        }

        private void BuildCenterPropStage()
        {
            propGroup = Rect("Hollow prop group", centerStage, .08f, .36f, .92f, .98f);
            // Stylized cyber ring / slash backing behind hollow prop (NOT a solid box — 3D factory shows right through!)
            var ring = Rect("Holo ring", propGroup, .16f, .08f, .84f, .90f).gameObject.AddComponent<UnityEngine.UI.Image>();
            ring.sprite = HardwareIcons.Get("ring");
            ring.color = new Color(Cyan.r, Cyan.g, Cyan.b, .24f);
            ring.preserveAspect = true;
            ring.raycastTarget = false;

            propCard = Rect("Floating prop pivot", propGroup, .06f, .06f, .94f, .94f);
            propRim = Rect("Prop neon rim", propCard, 0, 0, 1, 1).gameObject.AddComponent<UnityEngine.UI.Image>();
            propRim.preserveAspect = true; propRim.raycastTarget = false;
            propRim.rectTransform.anchoredPosition = new Vector2(10, 8);

            propShadow = Rect("Prop dark shadow", propCard, 0, 0, 1, 1).gameObject.AddComponent<UnityEngine.UI.Image>();
            propShadow.preserveAspect = true; propShadow.raycastTarget = false;
            propShadow.color = new Color(.02f, .04f, .08f, .82f);
            propShadow.rectTransform.anchoredPosition = new Vector2(-8, -12);

            propImage = Rect("Prop main cutout", propCard, 0, 0, 1, 1).gameObject.AddComponent<UnityEngine.UI.Image>();
            propImage.preserveAspect = true; propImage.raycastTarget = false;

            // Stamp seal overlay (slams onto prop_contract during Stamp mini-game!)
            var sealRect = Rect("Red seal stamp", propCard, .46f, .08f, .82f, .46f);
            stampSealImage = sealRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            stampSealImage.sprite = circleSprite;
            stampSealImage.color = new Color(.92f, .16f, .22f, .95f);
            stampSealImage.preserveAspect = true;
            stampSealImage.raycastTarget = false;
            var sealInner = Text("Seal text", sealRect, .08f, .08f, .92f, .92f, 18, FontStyles.Bold);
            sealInner.alignment = TextAlignmentOptions.Center;
            sealInner.text = "★ 星铸科技 ★\n军令必达";
            sealInner.color = new Color(1f, .95f, .88f);
            sealRect.localRotation = Quaternion.Euler(0, 0, -14f);
            sealRect.gameObject.SetActive(false);

            // Laser beam sweep overlay across prop_wafer_die during LaserKnife mini-game!
            var beamRect = Rect("Wafer laser beam", propCard, .12f, .48f, .88f, .52f);
            laserBeamImage = FillImage(beamRect, new Color(.2f, .95f, 1f, .92f));
            beamRect.localRotation = Quaternion.Euler(0, 0, -8f);
            beamRect.gameObject.SetActive(false);

            // Live 3D Custom SKU Preview (keeps exact name "Actual SKU preview" for PlayMode test verification!)
            var skuFrame = SlicedBox("SKU holo frame", centerStage, .14f, .38f, .86f, .96f, new Color(.04f, .09f, .15f, .82f));
            Border(skuFrame, Cyan, 2.5f);
            productPreview = Rect("Actual SKU preview", skuFrame, .04f, .06f, .96f, .94f).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            productPreview.raycastTarget = false;
            skuFrame.gameObject.SetActive(false);

            // Prop caption tag pill
            var tagBox = SlicedBox("Prop tag pill", propGroup, .18f, -.04f, .82f, .10f, new Color(.05f, .11f, .18f, .94f));
            tagBox.localRotation = Quaternion.Euler(0, 0, -1.5f);
            Border(tagBox, Gold, 2f);
            propTagText = Text("Prop tag", tagBox, .04f, .05f, .96f, .95f, 17, FontStyles.Bold);
            propTagText.alignment = TextAlignmentOptions.Center;
            propTagText.color = Gold;

            // Interactive Mini-Game & Choice Deck (occupies lower portion of centerStage: 0.00..0.42)
            miniGameRoot = Rect("MiniGame deck", centerStage, 0f, 0f, 1f, .44f);
            miniGameRoot.gameObject.SetActive(false);
            choices = Rect("Decisions", centerStage, .04f, .02f, .96f, .42f);
        }

        private void BuildDialogueDeck()
        {
            dialogueDeck = SlicedBox("Dialogue panel", sceneUi, .045f, .022f, .955f, .252f, SlateDark);
            dialogueDeck.localRotation = Quaternion.Euler(0, 0, -.35f);
            dialogueAccent = FillImage(Rect("Top accent bar", dialogueDeck, 0, .972f, 1, 1), Cyan);

            // Angled pop-out Speaker Nameplate Badge
            speakerBadge = SlicedBox("Speaker badge", dialogueDeck, .022f, .82f, .38f, 1.15f, new Color(.08f, .15f, .23f, .98f));
            speakerBadge.localRotation = Quaternion.Euler(0, 0, 1.1f);
            Border(speakerBadge, Cyan, 2f);
            speaker = Text("Name and role", speakerBadge, .05f, .10f, .95f, .92f, 23, FontStyles.Bold);
            speaker.alignment = TextAlignmentOptions.MidlineLeft;
            speaker.enableAutoSizing = true; speaker.fontSizeMin = 17; speaker.fontSizeMax = 23;

            roleText = Text("Role subtitle", dialogueDeck, .395f, .80f, .72f, .95f, 17, FontStyles.Bold);
            roleText.color = InkDim;

            // First-person Unseen Boss indicator pill (pops when player speaks!)
            bossTag = SlicedBox("Boss command tag", dialogueDeck, .73f, .81f, .975f, 1.10f, new Color(.06f, .28f, .36f, .98f));
            bossTag.localRotation = Quaternion.Euler(0, 0, -1.5f);
            Border(bossTag, Cyan, 2f);
            var bossTxt = Text("Boss label", bossTag, .04f, .08f, .96f, .92f, 17, FontStyles.Bold);
            bossTxt.alignment = TextAlignmentOptions.Center;
            bossTxt.color = Cyan;
            bossTxt.text = "⚡ 第一人称 · 厂长拍板";
            bossTag.gameObject.SetActive(false);

            // Main Dialogue Body (exact name "Dialogue body" kept!)
            body = Text("Dialogue body", dialogueDeck, .035f, .24f, .965f, .77f, 27);
            body.enableAutoSizing = true; body.fontSizeMin = 20; body.fontSizeMax = 27;
            body.lineSpacing = 6f;

            // Bottom quick-action strip inside dialogue deck
            CyberButton(dialogueDeck, "回看", .03f, .045f, .105f, .205f, SlateCard, InkDim, OpenHistory, 17);
            var autoBtn = CyberButton(dialogueDeck, "自动", .115f, .045f, .195f, .205f, SlateCard, InkDim, () => { auto = !auto; RefreshAutoLabel(); }, 17);
            autoBtnText = autoBtn.GetComponentInChildren<TMP_Text>();
            CyberButton(dialogueDeck, "隐藏界面", .205f, .045f, .305f, .205f, SlateCard, InkDim, ToggleHidden, 17);
            CyberButton(dialogueDeck, "跳过对白", .315f, .045f, .415f, .205f, SlateCard, InkDim, SkipDialogue, 17);
            nextLabel = CyberButton(dialogueDeck, "继续  ▶", .83f, .04f, .975f, .225f, new Color(.09f, .28f, .36f, .98f), Cyan, Next, 20).GetComponentInChildren<TMP_Text>();
        }

        private void BuildBanterLayer()
        {
            banterRoot = Rect("Live side comms", root, .62f, .68f, .988f, .915f);
            banterGroup = banterRoot.gameObject.AddComponent<CanvasGroup>();
            banterBubble = SlicedBox("Banter card", banterRoot, .24f, .08f, 1f, .88f, new Color(.045f, .09f, .145f, .95f));
            banterBubble.localRotation = Quaternion.Euler(0, 0, -.8f);
            Border(banterBubble, Cyan, 2.5f);
            banterBubble.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            var tag = SlicedBox("Live tag", banterBubble, .04f, .76f, .68f, 1.12f, new Color(.08f, .24f, .32f, .98f));
            tag.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            banterSpeakerText = Text("Banter speaker", tag, .06f, .06f, .94f, .94f, 16, FontStyles.Bold);
            banterSpeakerText.color = Cyan;

            banterBodyText = Text("Banter text", banterBubble, .05f, .10f, .92f, .74f, 18);
            banterBodyText.enableAutoSizing = true; banterBodyText.fontSizeMin = 14; banterBodyText.fontSizeMax = 18;

            var closeBtn = CyberButton(banterBubble, "×", .90f, .70f, .985f, .96f, SlateCard, InkDim, DismissBanter, 16);
            closeBtn.name = "Dismiss banter";

            // Cutout mini-standee popping out of the left side of the comms bubble!
            banterSlot = CreateStandee("Banter standee", banterRoot, 0f, 0f, .31f, 1.05f, -1f, withPedestal: false);
            banterRoot.gameObject.SetActive(false);
        }

        private StandeeSlot CreateStandee(string name, Transform parent, float x0, float y0, float x1, float y1, float sideSign, bool withPedestal = true)
        {
            var r = Rect(name, parent, x0, y0, x1, y1);
            r.pivot = new Vector2(.5f, 0f);
            var slot = new StandeeSlot { Root = r, SideSign = sideSign, Group = r.gameObject.AddComponent<CanvasGroup>() };

            if (withPedestal)
            {
                slot.Pedestal = SlicedBox("Standee pedestal", r, .08f, -.015f, .92f, .032f, new Color(.05f, .11f, .17f, .92f));
                slot.Pedestal.localRotation = Quaternion.Euler(0, 0, -sideSign * 1.8f);
                slot.PedestalImage = slot.Pedestal.GetComponent<UnityEngine.UI.Image>();
                slot.PedestalImage.raycastTarget = false;
                slot.PedestalSlash = Rect("Pedestal neon strip", slot.Pedestal, .04f, .68f, .96f, 1f);
                slot.SlashImage = FillImage(slot.PedestalSlash, Cyan);
            }

            slot.NeonRect = Rect("Neon offset silhouette", r, 0, 0, 1, 1);
            slot.NeonRect.pivot = new Vector2(.5f, 0f);
            slot.NeonRect.anchoredPosition = new Vector2(-sideSign * 15f, 11f);
            slot.NeonRect.localRotation = Quaternion.Euler(0, 0, -sideSign * 2.1f);
            slot.NeonImage = slot.NeonRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            slot.NeonImage.preserveAspect = true; slot.NeonImage.raycastTarget = false;

            slot.DepthRect = Rect("3D drop shadow", r, 0, 0, 1, 1);
            slot.DepthRect.pivot = new Vector2(.5f, 0f);
            slot.DepthRect.anchoredPosition = new Vector2(sideSign * 8f, -12f);
            slot.DepthRect.localScale = Vector3.one * 1.02f;
            slot.DepthImage = slot.DepthRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            slot.DepthImage.preserveAspect = true; slot.DepthImage.raycastTarget = false;
            slot.DepthImage.color = new Color(.015f, .035f, .065f, .80f);

            slot.BodyRect = Rect("Cutout portrait", r, 0, 0, 1, 1);
            slot.BodyRect.pivot = new Vector2(.5f, 0f);
            slot.BodyImage = slot.BodyRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            slot.BodyImage.preserveAspect = true; slot.BodyImage.raycastTarget = false;
            return slot;
        }

        private void BuildProceduralSprites()
        {
            roundedTex = new Texture2D(32, 32, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var px = new Color[1024];
            for (var y = 0; y < 32; y++)
                for (var x = 0; x < 32; x++)
                {
                    var dx = Mathf.Max(6 - x, x - 25);
                    var dy = Mathf.Max(6 - y, y - 25);
                    var d = new Vector2(Mathf.Max(0, dx), Mathf.Max(0, dy)).magnitude;
                    px[y * 32 + x] = new Color(1, 1, 1, Mathf.Clamp01(6.5f - d));
                }
            roundedTex.SetPixels(px); roundedTex.Apply();
            roundedSprite = Sprite.Create(roundedTex, new Rect(0, 0, 32, 32), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, new Vector4(8, 8, 8, 8));

            gradientBottomTex = new Texture2D(4, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var gpx = new Color[256];
            for (var y = 0; y < 64; y++)
            {
                var t = y / 63f;
                var a = Mathf.Pow(1f - t, 1.85f);
                for (var x = 0; x < 4; x++) gpx[y * 4 + x] = new Color(1, 1, 1, a);
            }
            gradientBottomTex.SetPixels(gpx); gradientBottomTex.Apply();
            gradientBottomSprite = Sprite.Create(gradientBottomTex, new Rect(0, 0, 4, 64), new Vector2(.5f, .5f));

            circleTex = new Texture2D(64, 64, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var cpx = new Color[4096];
            for (var y = 0; y < 64; y++)
                for (var x = 0; x < 64; x++)
                {
                    var dist = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
                    var outer = Mathf.Clamp01(30.5f - dist);
                    var ring = dist > 25.5f && dist < 28.5f ? 1f : dist <= 24.2f ? .88f : .35f;
                    cpx[y * 64 + x] = new Color(1, 1, 1, outer * ring);
                }
            circleTex.SetPixels(cpx); circleTex.Apply();
            circleSprite = Sprite.Create(circleTex, new Rect(0, 0, 64, 64), new Vector2(.5f, .5f));
        }

        private RectTransform Rect(string name, Transform parent, float x0, float y0, float x1, float y1)
        {
            var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            r.SetParent(parent, false);
            r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1);
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        private RectTransform SlicedBox(string name, Transform parent, float x0, float y0, float x1, float y1, Color color, bool block = false)
        {
            var r = Rect(name, parent, x0, y0, x1, y1);
            var img = r.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.sprite = roundedSprite; img.type = UnityEngine.UI.Image.Type.Sliced;
            img.color = color; img.raycastTarget = block;
            return r;
        }

        private void Fill(RectTransform r, Color color, bool block = false)
        {
            var i = r.gameObject.AddComponent<UnityEngine.UI.Image>();
            i.color = color; i.raycastTarget = block;
        }

        private UnityEngine.UI.Image FillImage(RectTransform r, Color color, bool block = false)
        {
            var i = r.gameObject.AddComponent<UnityEngine.UI.Image>();
            i.color = color; i.raycastTarget = block;
            return i;
        }

        private void SlashDecor(Transform parent, Vector2 anchor, Vector2 size, Vector2 pos, float angle, Color color)
        {
            var r = Rect("Cyber slash", parent, anchor.x, anchor.y, anchor.x, anchor.y);
            r.sizeDelta = size; r.anchoredPosition = pos; r.localRotation = Quaternion.Euler(0, 0, angle);
            Fill(r, color, false);
        }

        private TMP_Text Text(string name, Transform parent, float x0, float y0, float x1, float y1, int size, FontStyles style = FontStyles.Normal)
        {
            var t = Rect(name, parent, x0, y0, x1, y1).gameObject.AddComponent<TextMeshProUGUI>();
            t.font = game.Font; t.fontSize = size; t.fontStyle = style; t.color = InkLight;
            t.raycastTarget = false; t.richText = true;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            return t;
        }

        private UnityEngine.UI.Button CyberButton(Transform parent, string label, float x0, float y0, float x1, float y1, Color bg, Color borderCol, Action callback, int fontSize = 21)
        {
            var r = SlicedBox(label, parent, x0, y0, x1, y1, Color.white, true);
            Border(r, new Color(borderCol.r, borderCol.g, borderCol.b, .78f), 1.8f);
            var b = r.gameObject.AddComponent<UnityEngine.UI.Button>();
            r.gameObject.AddComponent<HardwareButtonFx>();
            b.targetGraphic = r.GetComponent<UnityEngine.UI.Image>();
            var colors = b.colors;
            colors.normalColor = bg;
            colors.highlightedColor = Color.Lerp(bg, borderCol, .35f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = Color.Lerp(bg, borderCol, .58f);
            colors.disabledColor = new Color(.06f, .09f, .13f, .48f);
            colors.fadeDuration = .08f;
            b.colors = colors;
            b.onClick.AddListener(() => { HardwareAudio.Play("click", .55f); callback(); });
            var t = Text("Label", r, .04f, .06f, .96f, .94f, fontSize, FontStyles.Bold);
            t.text = label; t.alignment = TextAlignmentOptions.Midline;
            t.enableAutoSizing = true; t.fontSizeMin = 14; t.fontSizeMax = fontSize;
            return b;
        }

        private void Border(RectTransform r, Color color, float px = 2f)
        {
            var top = Rect("BorderT", r, 0, 1, 1, 1); top.pivot = new Vector2(.5f, 1); top.sizeDelta = new Vector2(0, px); Fill(top, color);
            var bot = Rect("BorderB", r, 0, 0, 1, 0); bot.pivot = new Vector2(.5f, 0); bot.sizeDelta = new Vector2(0, px); Fill(bot, color);
            var lft = Rect("BorderL", r, 0, 0, 0, 1); lft.pivot = new Vector2(0, .5f); lft.sizeDelta = new Vector2(px, 0); Fill(lft, color);
            var rgt = Rect("BorderR", r, 1, 0, 1, 1); rgt.pivot = new Vector2(1, .5f); rgt.sizeDelta = new Vector2(px, 0); Fill(rgt, color);
        }

        private void Clear(Transform r)
        {
            for (var i = r.childCount - 1; i >= 0; i--)
            {
                var child = r.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
        }

        private Texture2D LoadTexture(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (!textures.TryGetValue(id, out var t))
            {
                t = Resources.Load<Texture2D>("Founder/Art/" + id);
                textures[id] = t;
            }
            return t;
        }

        // Generates a pure White-RGB + Original-Alpha texture so Unity UI Image.color produces
        // 100% vibrant solid neon silhouettes (ZZZ / Persona 5 style) and crisp drop shadows!
        private Texture2D SilhouetteTexture(string id)
        {
            if (silhouettes.TryGetValue(id, out var sil)) return sil;
            var src = LoadTexture(id);
            if (src == null) return null;

            Color32[] pixels;
            int w = src.width, h = src.height;
            if (src.isReadable)
            {
                pixels = src.GetPixels32();
            }
            else
            {
                w = Mathf.Min(512, src.width);
                h = Mathf.Min(512, src.height);
                var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(src, rt);
                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var readable = new Texture2D(w, h, TextureFormat.RGBA32, false);
                readable.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                readable.Apply();
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
                pixels = readable.GetPixels32();
                Destroy(readable);
            }

            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = new Color32(255, 255, 255, pixels[i].a);

            sil = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = id + "_silhouette",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            sil.SetPixels32(pixels);
            sil.Apply();
            silhouettes[id] = sil;
            return sil;
        }

        private static string ArtIdForActor(string actor) => actor switch
        {
            "suhan" or "partner" => "suhan",
            "laohuang" => "laohuang",
            "studio" => "client_studio",
            "gaming" => "client_gaming",
            "research" => "client_research",
            _ => ""
        };

        private static Color AccentForActor(string actor) => actor switch
        {
            "player" => Cyan,
            "suhan" or "partner" => Cyan,
            "laohuang" => Gold,
            "studio" => Coral,
            "gaming" => Mint,
            "research" => Violet,
            _ => Cyan
        };

        private static int CellIndexForExpression(string actor, string expr)
        {
            // 2x2 grid: 0 = Top-Left, 1 = Top-Right, 2 = Bottom-Left, 3 = Bottom-Right
            return (actor, expr) switch
            {
                (_, "panic" or "suspicious" or "doubt" or "obsessed" or "knife" or "questioning") => 1,
                (_, "focus" or "meltdown" or "shock" or "warning" or "king" or "tense" or "thinking") => 2,
                (_, "cheer" or "moved" or "rich" or "impressed" or "thumbsup" or "relieved") => 3,
                _ => 0
            };
        }

        private (Sprite Main, Sprite Sil) GetStandeeSprites(string actor, string expression)
        {
            var artId = ArtIdForActor(actor);
            if (string.IsNullOrEmpty(artId)) return (null, null);
            var idx = CellIndexForExpression(actor, expression);
            var mainKey = artId + ":" + idx;
            var silKey = artId + "_sil:" + idx;
            if (!sprites.TryGetValue(mainKey, out var mainSprite))
            {
                var tex = LoadTexture(artId);
                if (tex == null) return (null, null);
                var cw = tex.width * .5f; var ch = tex.height * .5f;
                var col = idx % 2; var rowFromTop = idx / 2;
                mainSprite = Sprite.Create(tex, new Rect(col * cw, (1 - rowFromTop) * ch, cw, ch), new Vector2(.5f, 0f), 100f);
                sprites[mainKey] = mainSprite;
            }
            if (!sprites.TryGetValue(silKey, out var silSprite))
            {
                var silTex = SilhouetteTexture(artId);
                if (silTex != null)
                {
                    var cw = silTex.width * .5f; var ch = silTex.height * .5f;
                    var col = idx % 2; var rowFromTop = idx / 2;
                    silSprite = Sprite.Create(silTex, new Rect(col * cw, (1 - rowFromTop) * ch, cw, ch), new Vector2(.5f, 0f), 100f);
                    sprites[silKey] = silSprite;
                }
            }
            return (mainSprite, silSprite);
        }

        private (Sprite Main, Sprite Sil) GetPropSprites(string propId)
        {
            if (string.IsNullOrEmpty(propId) || propId == "sku_preview") return (null, null);
            var mainKey = "prop:" + propId;
            var silKey = "prop_sil:" + propId;
            if (!sprites.TryGetValue(mainKey, out var mainSprite))
            {
                var tex = LoadTexture(propId);
                if (tex == null) return (null, null);
                mainSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(.5f, .5f), 100f);
                sprites[mainKey] = mainSprite;
            }
            if (!sprites.TryGetValue(silKey, out var silSprite))
            {
                var silTex = SilhouetteTexture(propId);
                if (silTex != null)
                {
                    silSprite = Sprite.Create(silTex, new Rect(0, 0, silTex.width, silTex.height), new Vector2(.5f, .5f), 100f);
                    sprites[silKey] = silSprite;
                }
            }
            return (mainSprite, silSprite);
        }

        private static string PropCaption(string propId) => propId switch
        {
            "prop_contract" => "★ 加急对赌协议 · 待盖红章 ★",
            "prop_oven_gpu" => "★ 烤箱直出 · 镀金核弹泰坦 ★",
            "prop_wafer_die" => "★ 原生硅晶圆 · 激光刀法台 ★",
            "prop_oc_rig" => "★ 狂暴超频测试架 · 现场烤机 ★",
            _ => ""
        };

        public void SetPresentationEnabled(bool enabled)
        {
            PresentationEnabled = enabled;
            if (!enabled) ResetPresentation();
        }

        public void ResetPresentation()
        {
            ReleaseStageCamera();
            if (stageRoot != null) stageRoot.gameObject.SetActive(false);
            if (overlay != null) overlay.gameObject.SetActive(false);
            if (banterRoot != null) banterRoot.gameObject.SetActive(false);
            game?.Hud?.SetNarrativeStage(false);
            mode = ""; aux = ""; sceneId = ""; activeGuest = "";
            replay = false; hidden = false; decisionsVisible = false;
        }

        public void ConfirmIdentity(int? founder = null, string name = null)
        {
            game.World.ChooseFounder(founder ?? 0, name ?? N.FounderName);
            nameInput = null;
            if (mode == "identity") Close();
        }

        private bool SafeToOpen => !game.Showcasing && !game.Paused && !game.Truck.Manual && !game.Placing.HasValue
            && !game.Hud.EquipmentDragging && !game.Hud.EquipmentLibraryOpen && !game.Hud.ProcurementOpen;

        private void EngageStageCamera(FounderScene scene)
        {
            if (scene == null || game == null) return;
            var f = game.World.Factory(game.Factory);
            if (f != null)
            {
                var node = game.World.State.Nodes.FirstOrDefault(n => n.Factory == game.Factory && n.Kind == scene.FocusBuilding && !n.PendingRemove);
                Vector2 gridPos;
                if (node != null) gridPos = new Vector2(node.X, node.Z);
                else
                {
                    var slot = game.Config.Economy.Hardware.Slots?.FirstOrDefault(s => s.Kind == scene.FocusBuilding);
                    gridPos = slot != null ? new Vector2(slot.X, slot.Z) : new Vector2(18, 12);
                }
                // Offset camera target slightly downward in Z so the 3D machine sits right in the upper-middle clear window above the dialogue deck!
                var worldTarget = new Vector3((f.X + gridPos.x) * 1.2f, 0f, (f.Z + gridPos.y - 1.5f) * 1.2f);
                game.SetStageCamera(worldTarget, Mathf.Clamp(scene.Zoom, 8.8f, 12f));
            }
            if (game.Lens != null && !lensOverridden)
            {
                savedLensStrength = game.Lens.Strength;
                lensOverridden = true;
                game.Lens.SetStrength(Mathf.Max(.82f, savedLensStrength));
            }
            game.Hud?.SetNarrativeStage(true);
        }

        private void ReleaseStageCamera()
        {
            game?.SetStageCamera(null, null);
            if (lensOverridden && game?.Lens != null)
            {
                game.Lens.SetStrength(savedLensStrength);
                lensOverridden = false;
            }
            game?.Hud?.SetNarrativeStage(false);
        }

        private void Update()
        {
            if (game?.World == null || !PresentationEnabled) return;
            var other = game.Hud.GetComponentInChildren<UnityEngine.UI.CanvasScaler>();
            if (other != null) canvas.GetComponent<UnityEngine.UI.CanvasScaler>().referenceResolution = other.referenceResolution;

            var dt = Time.unscaledDeltaTime;

            if (!IsBlocking)
            {
                UpdateBanter(dt);
                if (SafeToOpen)
                {
                    if (!N.IdentityChosen) game.World.ChooseFounder(0, "厂长");
                    if (!string.IsNullOrEmpty(N.Active)) Play(N.Active, false);
                    else if (!N.Disabled && N.Pending.Count > 0) Play(N.Pending[0], false);
                }
                return;
            }

            // Animate 2.5D standee breathing & active talking bounce
            AnimateStandeeIdle(leftSlot, dt);
            AnimateStandeeIdle(rightSlot, dt);
            AnimateFloatingProp(dt);

            if (mode != "scene" || aux != "") return;

            // Animate sweeping laser beam during LaserKnife mini-game!
            if (decisionsVisible && !replay && Scene?.MiniGame == FounderMiniGame.LaserKnife && !laserFinished)
            {
                laserPhase += dt * 1.55f;
                var pos01 = .5f + .44f * Mathf.Sin(laserPhase * 2.2f);
                UpdateLaserVisuals(pos01);
            }

            var k = Keyboard.current;
            if (k != null && (nameInput == null || !nameInput.isFocused))
            {
                if (k.tabKey.wasPressedThisFrame) { ToggleHidden(); return; }
                if (hidden) { if (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) ToggleHidden(); return; }
                if (k.escapeKey.wasPressedThisFrame) { OpenSettings(); return; }
                if ((k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) && !decisionsVisible) { Next(); return; }
            }
            if (hidden) return;

            elapsed += dt;
            var targetChars = Math.Min(body.text.Length, (int)(elapsed * 42f));
            if (targetChars > body.maxVisibleCharacters && targetChars % 3 == 0)
                HardwareAudio.Play("hover", .22f, 1.15f + (targetChars % 5) * .06f);
            body.maxVisibleCharacters = targetChars;

            if (auto && body.maxVisibleCharacters >= body.text.Length)
            {
                autoWait += dt;
                if (autoWait > 1.5f && !decisionsVisible)
                {
                    if (LineIndex < Scene.Lines.Length - 1) Next();
                    else ShowDecisions();
                }
            }
        }

        private void LateUpdate()
        {
            if (productPreview == null) return;
            var line = ScenePlaying && Scene != null ? Scene.Lines[Math.Clamp(LineIndex, 0, Scene.Lines.Length - 1)] : null;
            var showSku = ScenePlaying && sceneId == "product" && aux == "" && !hidden && (line?.Prop == "sku_preview" || !decisionsVisible && line?.Prop == "");
            var frame = productPreview.transform.parent.gameObject;
            if (frame.activeSelf != showSku) frame.SetActive(showSku);
            if (showSku)
            {
                var sku = game.World.Sku(N.ProductId);
                if (sku != null) productPreview.texture = game.View.SkuPreview(HardwareVisualKey.Of(HardwareCatalog.RawGPU, sku, WorldSimulation.GradeA));
            }
        }

        private void AnimateStandeeIdle(StandeeSlot slot, float dt)
        {
            if (slot?.Root == null || !slot.Root.gameObject.activeSelf) return;
            var t = Time.unscaledTime + (slot.SideSign > 0 ? 1.7f : 0f);
            var typing = mode == "scene" && !hidden && body != null && body.maxVisibleCharacters < body.text.Length;
            var isSpeaker = ScenePlaying && Scene != null && ArtIdForActor(Scene.Lines[Math.Clamp(LineIndex, 0, Scene.Lines.Length - 1)].Actor) == slot.CurrentActor;
            var talkHop = typing && isSpeaker ? Mathf.Abs(Mathf.Sin(Time.unscaledTime * 22f)) * 9f : 0f;
            var breathY = Mathf.Sin(t * 2.4f) * 4.5f + talkHop;
            slot.BodyRect.anchoredPosition = Vector2.Lerp(slot.BodyRect.anchoredPosition, new Vector2(0, breathY), 1 - Mathf.Exp(-14f * dt));
            var neonPulse = .68f + .22f * Mathf.Sin(t * 3.6f);
            if (slot.NeonImage != null)
            {
                var c = slot.NeonImage.color;
                c.a = (isSpeaker ? .85f : .26f) * neonPulse;
                slot.NeonImage.color = c;
            }
        }

        private void AnimateFloatingProp(float dt)
        {
            if (propGroup == null || !propGroup.gameObject.activeSelf) return;
            var t = Time.unscaledTime;
            propCard.anchoredPosition = new Vector2(0, Mathf.Sin(t * 2.3f) * 7f);
            if (!decisionsVisible) propCard.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.4f) * 2.2f);
            var ring = propGroup.GetChild(0);
            if (ring != null) ring.Rotate(0, 0, -18f * dt);
        }

        private void UpdateBanter(float dt)
        {
            if (BanterVisible)
            {
                banterTimer -= dt;
                if (banterSlot?.BodyRect != null)
                    banterSlot.BodyRect.anchoredPosition = new Vector2(0, Mathf.Sin(Time.unscaledTime * 3.5f) * 4f);
                if (banterTimer <= 0f) DismissBanter();
                return;
            }
            if (!SafeToOpen) return;
            banterPollTimer -= dt;
            if (banterPollTimer > 0f) return;
            banterPollTimer = .6f;
            var banter = game.World.PollLiveBanter();
            if (banter != null) TriggerBanter(banter);
        }

        public void TriggerBanter(FounderBanter banter)
        {
            if (banter == null || !PresentationEnabled || IsBlocking) return;
            var accent = AccentForActor(banter.Actor);
            var (mainSp, silSp) = GetStandeeSprites(banter.Actor, banter.Expression);
            banterSlot.CurrentActor = ArtIdForActor(banter.Actor);
            banterSlot.BodyImage.sprite = mainSp;
            banterSlot.NeonImage.sprite = silSp ?? mainSp;
            banterSlot.NeonImage.color = new Color(accent.r, accent.g, accent.b, .88f);
            banterSlot.DepthImage.sprite = silSp ?? mainSp;

            banterSpeakerText.text = "📡 " + FounderStory.ActorName(banter.Actor, N.FounderName);
            banterSpeakerText.color = accent;
            banterBodyText.text = banter.Text;
            banterTimer = 5.6f;

            banterRoot.gameObject.SetActive(true);
            banterGroup.alpha = 1f;
            var startPos = new Vector2(460f, 0f);
            banterRoot.anchoredPosition = startPos;
            HardwareAudio.Play("pop", .6f, 1.08f);
            HardwareTween.Cancel(banterRoot);
            HardwareTween.Run(banterRoot, .32f, p => banterRoot.anchoredPosition = Vector2.LerpUnclamped(startPos, Vector2.zero, p), HardwareTween.OutBack);
        }

        public void DismissBanter()
        {
            if (banterRoot == null || !banterRoot.gameObject.activeSelf) return;
            HardwareTween.Cancel(banterRoot);
            banterRoot.gameObject.SetActive(false);
        }

        public void RequestContract(int order)
        {
            if (IsBlocking) return;
            var o = game.World.State.Hardware.Orders.FirstOrDefault(x => x.Id == order);
            if (o == null) return;
            if (!PresentationEnabled || !N.IdentityChosen || o.Template <= 0 || N.Completed.Contains(o.Template == 1 ? "contract1" : "contract2"))
            {
                game.Submit(new WorldCommand { Kind = CommandKind.AcceptOrder, Order = order, Factory = game.Factory });
                game.Hud.RebuildDrawer();
                return;
            }
            N.Order = order;
            N.ContextFactory = game.Factory;
            Play(o.Template == 1 ? "contract1" : "contract2", false);
        }

        public void Play(string id, bool asReplay)
        {
            var scene = FounderStory.Find(id);
            if (scene == null) return;
            DismissBanter();
            sceneId = id; replay = asReplay; mode = "scene"; aux = ""; hidden = false; autoWait = 0;
            stampFinished = false; ocFinished = false; laserFinished = false;
            selectedStampMode = 2; currentOcMhz = 2740; laserPhase = .2f;

            // Identify guest character in this scene (if any) so Su Han and Guest face off across the 3D factory!
            activeGuest = scene.Lines.Select(l => l.Actor).FirstOrDefault(a => a != "player" && a != "suhan" && a != "partner") ?? "";

            if (asReplay) replayLine = 0;
            else if (N.Active != id) { N.Active = id; N.Line = 0; N.Pending.Remove(id); }

            stageRoot.gameObject.SetActive(true);
            sceneUi.gameObject.SetActive(true);
            overlay.gameObject.SetActive(false);
            sceneAlpha.alpha = 1; sceneAlpha.blocksRaycasts = true;
            EngageStageCamera(scene);

            // Pop-in entrance on standees!
            leftSlot.Root.localScale = Vector3.one;
            rightSlot.Root.localScale = Vector3.one;
            RenderLine(initialEntrance: true);
        }

        private int LineIndex => replay ? replayLine : N.Line;

        private string Resolve(string text) => (text ?? "")
            .Replace("{delivery}", string.IsNullOrEmpty(N.LastDelivery) ? "货款和口碑都已经稳稳落袋啦！" : N.LastDelivery)
            .Replace("{product}", string.IsNullOrEmpty(N.LastProduct) ? "星铸自研卡" : N.LastProduct);

        private void RenderLine(bool initialEntrance = false)
        {
            var index = Math.Clamp(LineIndex, 0, Scene.Lines.Length - 1);
            if (replay) replayLine = index; else N.Line = index;
            var line = Scene.Lines[index];
            var accent = AccentForActor(line.Actor);

            heading.text = "<color=#16B8D1>▍星铸剧场</color>   " + Scene.Chapter + "  ·  <color=#F5A638>" + Scene.Location + "</color>";
            var content = Resolve(line.Text);
            var sName = FounderStory.ActorName(line.Actor, N.FounderName);
            var sRole = FounderStory.ActorRole(line.Actor);

            speaker.text = sName;
            speaker.color = line.Actor == "player" ? Cyan : Color.white;
            roleText.text = "//  " + sRole;
            dialogueAccent.color = accent;
            dossierAccent.color = accent;
            bossTag.gameObject.SetActive(line.Actor == "player");
            if (line.Actor == "player") HardwareTween.PopIn(bossTag, .22f);

            body.text = content;
            body.maxVisibleCharacters = 0;
            elapsed = 0; autoWait = 0;

            // Update Left Standee (Su Han) & Right Standee (Guest, or Su Han solo if no guest? Keep Su Han on Left so center 3D factory is wide open!)
            UpdateStageStandees(line, initialEntrance);

            // Update Center Hollow Cutout Prop
            UpdateCenterProp(line.Prop, initialEntrance || line.Fx == "slam");

            // Stage FX cues!
            TriggerStageFx(line.Fx);

            card.text = Facts();
            Clear(choices);
            Clear(miniGameRoot);
            miniGameRoot.gameObject.SetActive(false);
            stampSealImage.transform.parent.gameObject.SetActive(false);
            laserBeamImage.transform.parent.gameObject.SetActive(false);
            decisionsVisible = false;
            RefreshAutoLabel();
            nextLabel.text = index == Scene.Lines.Length - 1 ? "拍板决定 ▶" : "继续  ▶";

            var record = "<b><color=#" + ColorUtility.ToHtmlStringRGB(accent) + ">" + sName + "</color></b>：" + content;
            var logKey = sceneId + ":" + index;
            if (!replay && N.LogKey != logKey)
            {
                N.History.Add(record); N.LogKey = logKey;
                if (N.History.Count > 160) N.History.RemoveAt(0);
            }
        }

        private void UpdateStageStandees(FounderLine line, bool entrance)
        {
            var suhanPresent = Scene.Lines.Any(l => l.Actor == "suhan" || l.Actor == "partner");
            leftSlot.Root.gameObject.SetActive(suhanPresent);
            if (suhanPresent)
            {
                var suhanExpr = (line.Actor == "suhan" || line.Actor == "partner") ? line.Expression : "smirk";
                var suhanSpeaking = line.Actor == "suhan" || line.Actor == "partner";
                ApplyStandeeState(leftSlot, "suhan", suhanExpr, suhanSpeaking, line.Actor == "player", entrance);
            }

            var hasGuest = !string.IsNullOrEmpty(activeGuest);
            rightSlot.Root.gameObject.SetActive(hasGuest);
            if (hasGuest)
            {
                // Keep guest on stage once introduced or from the start of the scene for dramatic face-off!
                var guestSpokeYet = Scene.Lines.Take(LineIndex + 1).Any(l => l.Actor == activeGuest) || Scene.Lines[0].Actor == activeGuest;
                rightSlot.Root.gameObject.SetActive(guestSpokeYet);
                if (guestSpokeYet)
                {
                    var lastGuestExpr = Scene.Lines.Take(LineIndex + 1).LastOrDefault(l => l.Actor == activeGuest)?.Expression ?? "smirk";
                    var guestSpeaking = line.Actor == activeGuest;
                    ApplyStandeeState(rightSlot, activeGuest, guestSpeaking ? line.Expression : lastGuestExpr, guestSpeaking, line.Actor == "player", entrance || (guestSpeaking && LineIndex > 0 && Scene.Lines[LineIndex - 1].Actor != activeGuest));
                }
            }
        }

        private void ApplyStandeeState(StandeeSlot slot, string actor, string expression, bool speaking, bool playerSpeaking, bool popEntrance)
        {
            var (mainSp, silSp) = GetStandeeSprites(actor, expression);
            if (mainSp == null) { slot.Root.gameObject.SetActive(false); return; }

            var accent = AccentForActor(actor);
            slot.CurrentActor = ArtIdForActor(actor);
            slot.BodyImage.sprite = mainSp;
            slot.NeonImage.sprite = silSp ?? mainSp;
            slot.NeonImage.color = new Color(accent.r, accent.g, accent.b, speaking ? .88f : .30f);
            slot.DepthImage.sprite = silSp ?? mainSp;
            if (slot.SlashImage != null) slot.SlashImage.color = accent;

            // Active speaker pops larger and crisp white; listener cools down slightly for instant visual hierarchy!
            var targetScale = speaking ? 1.05f : playerSpeaking ? .98f : .91f;
            slot.BodyImage.color = speaking ? Color.white : playerSpeaking ? new Color(.88f, .92f, .96f, 1f) : new Color(.64f, .72f, .80f, .96f);
            slot.BodyRect.localRotation = Quaternion.Euler(0, 0, speaking ? -slot.SideSign * 1.4f : 0f);

            HardwareTween.Cancel(slot.Root);
            if (popEntrance)
            {
                var startX = slot.SideSign * 160f;
                slot.Root.anchoredPosition = new Vector2(startX, 0f);
                slot.Root.localScale = Vector3.one * (.86f * targetScale);
                HardwareTween.Run(slot.Root, .30f, p =>
                {
                    slot.Root.anchoredPosition = new Vector2(startX * (1f - p), 0f);
                    slot.Root.localScale = Vector3.one * Mathf.LerpUnclamped(.86f * targetScale, targetScale, p);
                }, HardwareTween.OutBack, () => { slot.Root.anchoredPosition = Vector2.zero; slot.Root.localScale = Vector3.one * targetScale; });
            }
            else if (speaking)
            {
                HardwareTween.Punch(slot.Root, .065f, .22f, Vector3.one * targetScale);
            }
            else
            {
                slot.Root.localScale = Vector3.one * targetScale;
            }
        }

        private void UpdateCenterProp(string propId, bool popIn)
        {
            if (string.IsNullOrEmpty(propId) || propId == "sku_preview")
            {
                propGroup.gameObject.SetActive(false);
                return;
            }
            var (mainSp, silSp) = GetPropSprites(propId);
            if (mainSp == null) { propGroup.gameObject.SetActive(false); return; }

            var wasActive = propGroup.gameObject.activeSelf && propImage.sprite == mainSp;
            propGroup.gameObject.SetActive(true);
            propImage.sprite = mainSp;
            propShadow.sprite = silSp ?? mainSp;
            propRim.sprite = silSp ?? mainSp;
            var rimCol = propId == "prop_oven_gpu" ? Gold : propId == "prop_contract" ? Coral : Cyan;
            propRim.color = new Color(rimCol.r, rimCol.g, rimCol.b, .80f);
            propTagText.text = PropCaption(propId);
            propTagText.color = rimCol;

            if (popIn || !wasActive)
            {
                HardwareTween.Cancel(propGroup);
                propGroup.localScale = Vector3.zero;
                HardwareTween.Run(propGroup, .34f, p => propGroup.localScale = Vector3.one * p, HardwareTween.OutBack, () => propGroup.localScale = Vector3.one);
            }
        }

        private void TriggerStageFx(string fx)
        {
            if (string.IsNullOrEmpty(fx) || shakeTarget == null) return;
            HardwareTween.Cancel(shakeTarget);
            shakeTarget.anchoredPosition = Vector2.zero;
            switch (fx)
            {
                case "slam":
                    HardwareAudio.Play("thud", .65f, 1.05f);
                    HardwareTween.Run(shakeTarget, .26f, p =>
                    {
                        var amp = (1f - p) * 16f;
                        shakeTarget.anchoredPosition = new Vector2(Mathf.Sin(p * 38f) * amp, Mathf.Cos(p * 29f) * amp * .7f);
                    }, HardwareTween.Linear, () => shakeTarget.anchoredPosition = Vector2.zero);
                    break;
                case "shake":
                    HardwareAudio.Play("pop", .55f, .92f);
                    HardwareTween.Run(shakeTarget, .24f, p =>
                    {
                        shakeTarget.anchoredPosition = new Vector2(Mathf.Sin(p * 50f) * (1f - p) * 12f, 0f);
                    }, HardwareTween.Linear, () => shakeTarget.anchoredPosition = Vector2.zero);
                    break;
                case "spark":
                    HardwareAudio.Play("ready", .65f, 1.05f);
                    break;
                case "zoom":
                    HardwareAudio.Play("event", .65f, 1f);
                    break;
            }
        }

        private void RefreshAutoLabel()
        {
            if (autoBtnText != null) autoBtnText.text = auto ? "<color=#F5A638>自动 ●</color>" : "自动";
        }

        private string Facts()
        {
            if (sceneId == "contract1" || sceneId == "contract2")
            {
                var o = game.World.State.Hardware.Orders.FirstOrDefault(x => x.Id == N.Order);
                if (o != null)
                    return "<b>" + o.Name + "</b>  ·  数量 " + o.Quantity + " 张  ·  总额 <color=#F5A638>" + HardwareGame.Money(game.World.OrderValue(o)) + "</color>  ·  限期 " + o.Seconds + " 秒\n" + Resolve(Scene.Card);
            }
            return Resolve(Scene.Card) + "   |   <color=#16B8D1>" + game.World.NarrativeGoal() + "</color>";
        }

        public void Next()
        {
            if (!ScenePlaying || aux != "" || hidden) return;
            if (body.maxVisibleCharacters < body.text.Length)
            {
                body.maxVisibleCharacters = body.text.Length;
                elapsed = 1000;
                return;
            }
            if (LineIndex < Scene.Lines.Length - 1)
            {
                if (replay) replayLine++; else N.Line++;
                RenderLine();
                return;
            }
            ShowDecisions();
        }

        public void SkipDialogue()
        {
            if (!ScenePlaying || aux != "") return;
            if (replay) replayLine = Scene.Lines.Length - 1; else N.Line = Scene.Lines.Length - 1;
            RenderLine();
            body.maxVisibleCharacters = body.text.Length;
            elapsed = 1000;
            ShowDecisions();
        }

        private void ShowDecisions()
        {
            decisionsVisible = true;
            Clear(choices);
            Clear(miniGameRoot);
            miniGameRoot.gameObject.SetActive(false);
            nextLabel.text = "请拍板";

            if (replay)
            {
                Decision("结束回放", 0, Gold, () => { Close(); OpenArchive(); });
                return;
            }

            if (Scene.MiniGame == FounderMiniGame.ContractStamp) { BuildStampMiniGame(); return; }
            if (Scene.MiniGame == FounderMiniGame.OverclockSlider) { BuildOverclockMiniGame(); return; }
            if (Scene.MiniGame == FounderMiniGame.LaserKnife) { BuildLaserKnifeMiniGame(); return; }

            if (sceneId == "ai_invite")
            {
                Decision("⚡ 应战皮衣老黄！开启算力机柜试炼", 0, Gold, () => { game.World.StartNarrativeValidation(game.Factory); Finish(); game.SetDrawer("算力"); });
                Decision("暂缓试炼，先靠卖零售卡攒点家底", 1, Cyan, () => { N.AiDeferred = true; N.Active = ""; N.Line = 0; Close(); });
            }
            else
            {
                // Preserve exact button name "回到工厂 / 继续目标" for PlayMode test compatibility while styling it boldly!
                var btn = Decision("回到工厂 / 继续目标", 0, Cyan, Finish);
                btn.GetComponentInChildren<TMP_Text>().text = sceneId == "horizon" ? "⚡ 继续扩张星铸帝国  ▶" : "⚡ 回到车间 · 开工大吉  ▶";
            }
        }

        // ---- MINI-GAME 1: Hollow Contract Rush Stamp ----
        private void BuildStampMiniGame()
        {
            UpdateCenterProp("prop_contract", false);
            miniGameRoot.gameObject.SetActive(true);
            var box = SlicedBox("Stamp console", miniGameRoot, .02f, .02f, .98f, .98f, new Color(.045f, .085f, .14f, .95f), true);
            Border(box, Coral, 2f);

            UnityEngine.UI.Button mode1Btn = null, mode2Btn = null;
            void RefreshModes()
            {
                if (mode1Btn != null) mode1Btn.GetComponent<UnityEngine.UI.Image>().color = selectedStampMode == 1 ? new Color(.12f, .32f, .42f, .98f) : SlateCard;
                if (mode2Btn != null) mode2Btn.GetComponent<UnityEngine.UI.Image>().color = selectedStampMode == 2 ? new Color(.36f, .18f, .12f, .98f) : SlateCard;
            }

            mode1Btn = CyberButton(box, "条款 A · 稳妥保底（1 台检测机）", .03f, .62f, .485f, .92f, SlateCard, Cyan, () => { selectedStampMode = 1; RefreshModes(); }, 16);
            mode2Btn = CyberButton(box, "条款 B · 军令状对赌（2 台检测 · 立得 ¥180 定金）", .505f, .62f, .97f, .92f, SlateCard, Gold, () => { selectedStampMode = 2; RefreshModes(); }, 16);
            RefreshModes();

            var stampBtn = CyberButton(box, "💮 啪！往合同上盖下星铸红章", .03f, .18f, .68f, .55f, new Color(.55f, .11f, .18f, .98f), Coral, () => ExecuteInteractiveStamp(selectedStampMode), 20);
            stampBtn.name = "Stamp contract button";
            CyberButton(box, "暂缓签单", .70f, .18f, .97f, .55f, SlateCard, InkDim, DeferContract, 17);
        }

        private void ExecuteInteractiveStamp(int modeToSign)
        {
            if (stampFinished) return;
            var seal = stampSealImage.transform.parent;
            seal.gameObject.SetActive(true);
            seal.localScale = Vector3.one * 2.1f;
            HardwareAudio.Play("stamp", .9f, .95f);
            TriggerStageFx("slam");
            stampFinished = true;
            HardwareTween.Run(seal, .24f, p => seal.localScale = Vector3.one * Mathf.LerpUnclamped(2.1f, 1f, p), HardwareTween.OutBack, () => Sign(modeToSign));
        }

        // ---- MINI-GAME 2: Streamer Live Overclock Slider ----
        private void BuildOverclockMiniGame()
        {
            UpdateCenterProp("prop_oc_rig", false);
            miniGameRoot.gameObject.SetActive(true);
            var box = SlicedBox("Overclock console", miniGameRoot, .02f, .02f, .98f, .98f, new Color(.045f, .085f, .14f, .95f), true);
            Border(box, Mint, 2f);

            ocReadoutText = Text("OC readout", box, .04f, .72f, .96f, .95f, 19, FontStyles.Bold);
            ocStatusText = Text("OC status", box, .04f, .50f, .96f, .72f, 15);
            ocStatusText.color = Mint;

            // Frequency track with highlighted green sweet-spot (2650..2880 MHz out of 2200..3200 MHz -> 0.45..0.68) & red danger zone (0.68..1.0)
            var track = SlicedBox("OC track", box, .16f, .36f, .84f, .48f, new Color(.08f, .13f, .19f, 1f), true);
            ocSweetZoneImage = FillImage(Rect("Sweet zone", track, .45f, 0f, .68f, 1f), new Color(Mint.r, Mint.g, Mint.b, .55f));
            ocRedZoneImage = FillImage(Rect("Danger zone", track, .68f, 0f, 1f, 1f), new Color(Coral.r, Coral.g, Coral.b, .50f));
            var handleArea = Rect("Handle slide area", track, .02f, 0f, .98f, 1f);
            var handle = SlicedBox("Handle", handleArea, 0, 0, 0, 0, Color.white, true);
            handle.sizeDelta = new Vector2(22, 28);
            Border(handle, Cyan, 2f);

            ocSlider = track.gameObject.AddComponent<UnityEngine.UI.Slider>();
            ocSlider.minValue = 2200; ocSlider.maxValue = 3200; ocSlider.wholeNumbers = true;
            ocSlider.handleRect = handle; ocSlider.targetGraphic = handle.GetComponent<UnityEngine.UI.Image>();
            ocSlider.onValueChanged.AddListener(v => { currentOcMhz = Mathf.RoundToInt(v); RefreshOcReadout(); });
            ocSlider.value = currentOcMhz;
            RefreshOcReadout();

            CyberButton(box, "-100", .03f, .33f, .145f, .51f, SlateCard, Cyan, () => { ocSlider.value = Mathf.Clamp(currentOcMhz - 100, 2200, 3200); }, 16);
            CyberButton(box, "+100", .855f, .33f, .97f, .51f, SlateCard, Coral, () => { ocSlider.value = Mathf.Clamp(currentOcMhz + 100, 2200, 3200); }, 16);

            var runBtn = CyberButton(box, "🔥 锁定频率 · 开始直播跑分签单！", .03f, .05f, .70f, .28f, new Color(.08f, .36f, .26f, .98f), Mint, () => CommitOverclock(currentOcMhz), 18);
            runBtn.name = "Commit overclock button";
            CyberButton(box, "暂缓验货", .72f, .05f, .97f, .28f, SlateCard, InkDim, DeferContract, 16);
        }

        private void RefreshOcReadout()
        {
            if (ocReadoutText == null) return;
            var zone = currentOcMhz > 2880 ? "<color=#FF4D6D>⚠ 爆燃红区（小心蓝屏冒烟！）</color>"
                : currentOcMhz >= 2650 ? "<color=#38D58B>★ 狂暴甜点区（+¥150 火箭打赏 & 口碑 +4）</color>"
                : "<color=#16B8D1>● 保守安全区（稳过签单）</color>";
            var temp = 58 + (currentOcMhz - 2200) * 38 / 1000;
            ocReadoutText.text = "核心频率  <b>" + currentOcMhz + " MHz</b>   ·   核心温度 " + temp + "°C   ·   " + zone;
        }

        public void CommitOverclock(int mhz)
        {
            if (ocFinished || sceneId != "contract2") return;
            currentOcMhz = mhz;
            if (mhz > 2880)
            {
                // Hilarious non-punitive BSOD smoke gag!
                HardwareAudio.Play("defect", .85f, .9f);
                TriggerStageFx("shake");
                ApplyStandeeState(leftSlot, "suhan", "panic", true, false, false);
                ApplyStandeeState(rightSlot, "gaming", "shock", false, false, false);
                if (ocStatusText != null)
                {
                    ocStatusText.color = Coral;
                    ocStatusText.text = "💥 噗嗤！:( 蓝屏冒烟啦！阿焊一灭火器把频率拍回 2760 MHz 甜点区了，快再点锁定！";
                }
                currentOcMhz = 2760;
                if (ocSlider != null) ocSlider.value = 2760;
                return;
            }
            ocFinished = true;
            HardwareAudio.Play("ready", .85f, 1.12f);
            var bonusMsg = game.World.ApplyOverclockBonus(mhz);
            Sign(0);
            if (!string.IsNullOrEmpty(bonusMsg)) game.Message = bonusMsg;
        }

        // ---- MINI-GAME 3: Leather-Jacket Master's Precision Laser Knife ----
        private void BuildLaserKnifeMiniGame()
        {
            UpdateCenterProp("prop_wafer_die", false);
            laserBeamImage.transform.parent.gameObject.SetActive(true);
            miniGameRoot.gameObject.SetActive(true);
            var box = SlicedBox("Laser knife console", miniGameRoot, .02f, .02f, .98f, .98f, new Color(.045f, .085f, .14f, .95f), true);
            Border(box, Gold, 2f);

            laserReadoutText = Text("Laser readout", box, .04f, .68f, .96f, .94f, 18, FontStyles.Bold);
            laserReadoutText.text = "老黄祖传激光卡尺扫描中 · <color=#F5A638>盯准中央黄金刀法区（38%–64%）果断落刀！</color>";

            var gauge = SlicedBox("Laser gauge", box, .06f, .42f, .94f, .62f, new Color(.08f, .13f, .19f, 1f));
            FillImage(Rect("Golden slice zone", gauge, .36f, 0f, .64f, 1f), new Color(Gold.r, Gold.g, Gold.b, .58f));
            laserCursorImage = FillImage(Rect("Laser cursor", gauge, .49f, -.15f, .51f, 1.15f), Cyan);

            var sliceBtn = CyberButton(box, "⚡ 落刀！一刀切出甜点神卡", .12f, .06f, .88f, .34f, new Color(.40f, .25f, .06f, .98f), Gold, () => SliceLaserKnife(), 20);
            sliceBtn.name = "Slice laser button";
            UpdateLaserVisuals(.5f);
        }

        private void UpdateLaserVisuals(float pos01)
        {
            if (laserCursorImage != null)
            {
                var r = laserCursorImage.rectTransform;
                r.anchorMin = new Vector2(Mathf.Clamp01(pos01 - .012f), -.18f);
                r.anchorMax = new Vector2(Mathf.Clamp01(pos01 + .012f), 1.18f);
            }
            if (laserBeamImage != null)
            {
                var b = laserBeamImage.rectTransform;
                var y = Mathf.Lerp(.24f, .76f, pos01);
                b.anchorMin = new Vector2(.12f, y - .018f);
                b.anchorMax = new Vector2(.88f, y + .018f);
                var inSweet = pos01 >= .36f && pos01 <= .64f;
                laserBeamImage.color = inSweet ? Gold : Cyan;
            }
        }

        public void SliceLaserKnife(float? normalizedOverride = null)
        {
            if (laserFinished || sceneId != "product") return;
            laserFinished = true;
            var pos01 = normalizedOverride ?? (.5f + .44f * Mathf.Sin(laserPhase * 2.2f));
            UpdateLaserVisuals(pos01);
            var dist = Mathf.Abs(pos01 - .5f);
            var score = Mathf.Clamp(Mathf.RoundToInt(100f - dist * 165f), 45, 99);
            HardwareAudio.Play("stamp", .85f, 1.25f);
            HardwareAudio.Play("ready", .8f, 1.08f);
            TriggerStageFx("slam");
            ApplyStandeeState(rightSlot, "laohuang", "thumbsup", true, false, false);
            var msg = game.World.ApplyLaserKnifeBonus(score);
            Finish();
            if (!string.IsNullOrEmpty(msg)) game.Message = msg;
        }

        private UnityEngine.UI.Button Decision(string text, int row, Color accent, Action action)
        {
            var top = .94f - row * .46f;
            var bot = .52f - row * .46f;
            return CyberButton(choices, text, 0f, bot, 1f, top, new Color(.07f, .16f, .24f, .97f), accent, action, 20);
        }

        private void DeferContract() { N.Active = ""; N.Line = 0; Close(); }

        public void Sign(int qualityMode)
        {
            if (replay || !(sceneId == "contract1" || sceneId == "contract2")) return;
            resolving = true;
            CommandResult result;
            try { result = game.Submit(new WorldCommand { Kind = CommandKind.AcceptOrder, Order = N.Order, Factory = N.ContextFactory }); }
            finally { resolving = false; }

            if (!result.Success)
            {
                card.text = "<color=#FF4D6D>签署未完成：" + result.Message + "</color>";
                Clear(choices); Clear(miniGameRoot); miniGameRoot.gameObject.SetActive(false);
                Decision("返回订单板调整", 0, Coral, DeferContract);
                return;
            }
            string bonusMsg = "";
            if (sceneId == "contract1")
            {
                N.QualityMode = qualityMode;
                N.QualityStreak = 0;
                N.Factory = N.ContextFactory;
                bonusMsg = game.World.ApplyContractStampBonus(qualityMode);
                if (qualityMode == 2) HardwareAudio.Play("cash", .85f);
            }
            Finish();
            if (!string.IsNullOrEmpty(bonusMsg)) game.Message = bonusMsg;
            game.Hud.RebuildDrawer();
        }

        private void Finish()
        {
            var finishedScene = sceneId;
            game.World.CompleteNarrative(finishedScene);
            game.Message = game.World.NarrativeGoal();
            Close();
            game.Hud.Refresh();
        }

        private void Close()
        {
            if (sceneId == "product") game.View?.HideSkuPreview();
            ReleaseStageCamera();
            mode = ""; aux = ""; replay = false; hidden = false; decisionsVisible = false;
            stageRoot.gameObject.SetActive(false);
            overlay.gameObject.SetActive(false);
        }

        public void ToggleHidden()
        {
            if (mode != "scene") return;
            hidden = !hidden;
            sceneAlpha.alpha = hidden ? 0 : 1;
            sceneAlpha.blocksRaycasts = !hidden;
            if (hidden)
            {
                overlay.gameObject.SetActive(true);
                Clear(overlay);
                CyberButton(overlay, "显示剧场界面 [Tab]", .78f, .925f, .975f, .985f, SlateDark, Cyan, ToggleHidden, 18);
            }
            else overlay.gameObject.SetActive(false);
        }

        private RectTransform OpenPanel(string type, string title)
        {
            DismissBanter();
            stageRoot.gameObject.SetActive(true);
            game.Hud?.SetNarrativeStage(true);
            if (mode == "") { mode = "archive"; sceneUi.gameObject.SetActive(false); }
            aux = type;
            overlay.gameObject.SetActive(true);
            Clear(overlay);
            var panelBox = SlicedBox("Modal card", overlay, .06f, .06f, .94f, .94f, new Color(.035f, .068f, .108f, .96f), true);
            Border(panelBox, Cyan, 2.5f);
            Fill(Rect("Top accent", panelBox, 0, .992f, 1, 1), Gold);
            Text("Title", panelBox, .04f, .88f, .82f, .97f, 32, FontStyles.Bold).text = title;
            CyberButton(panelBox, "返回车间", .84f, .89f, .965f, .965f, SlateCard, Cyan, () =>
            {
                aux = "";
                overlay.gameObject.SetActive(false);
                if (mode == "archive") Close();
            }, 19);
            return panelBox;
        }

        public void OpenArchive()
        {
            if (!PresentationEnabled) return;
            var p = OpenPanel("archive", "⚡ 星铸剧场档案  /  车间名场面回放");
            var goalTxt = Text("Objective", p, .04f, .80f, .96f, .865f, 21, FontStyles.Bold);
            goalTxt.text = "当前头号目标：<color=#F5A638>" + game.World.NarrativeGoal() + "</color>";

            var scenes = FounderStory.Scenes.Where(s => s.Id != "recap").ToArray();
            for (var i = 0; i < scenes.Length; i++)
            {
                var s = scenes[i];
                var done = N.Completed.Contains(s.Id);
                var y = .72f - i * .072f;
                var label = (done ? "<color=#38D58B>● 可回放</color>  " : "<color=#6B7D8C>○ 待解锁</color>  ") + s.Chapter + " · " + s.Title;
                var b = CyberButton(p, label, .04f, y, .67f, y + .058f, SlateCard, done ? Cyan : InkDim, () => Play(s.Id, true), 18);
                b.interactable = done;
            }

            CyberButton(p, "前往当前经营目标", .71f, .68f, .96f, .76f, new Color(.09f, .28f, .36f, .98f), Cyan, () => { Close(); game.SetDrawer(N.ValidationAccepted ? "算力" : "订单"); }, 19);
            if (game.World.State.Hardware.ScriptedDone >= 2 && !N.ValidationAccepted)
                CyberButton(p, "⚡ 迎战深脉与皮衣老黄", .71f, .57f, .96f, .65f, new Color(.36f, .22f, .08f, .98f), Gold, () => Play("ai_invite", false), 19);
            CyberButton(p, N.Disabled ? "启用剧场与实时吐槽" : "免打扰（暂停新剧情弹出）", .71f, .46f, .96f, .54f, SlateCard, InkDim, () => { N.Disabled = !N.Disabled; OpenArchive(); }, 18);

            // Character Standee Showcase in bottom-right of Archive!
            var showcaseCard = SlicedBox("Cast card", p, .71f, .06f, .96f, .42f, new Color(.05f, .10f, .16f, .95f));
            Border(showcaseCard, Gold, 1.8f);
            var (lhSp, _) = GetStandeeSprites("laohuang", "showman");
            if (lhSp != null)
            {
                var img = Rect("LaoHuang badge", showcaseCard, .06f, .04f, .94f, .78f).gameObject.AddComponent<UnityEngine.UI.Image>();
                img.sprite = lhSp; img.preserveAspect = true; img.raycastTarget = false;
            }
            var quote = Text("Quote", showcaseCard, .05f, .78f, .95f, .96f, 15, FontStyles.Bold);
            quote.alignment = TextAlignmentOptions.Center; quote.color = Gold;
            quote.text = "“买得越多，省得越多！”";
        }

        public void OpenHistory() => ShowHistory(0);

        private void ShowHistory(int page)
        {
            page = Math.Clamp(page, 0, Math.Max(0, (N.History.Count - 1) / 8));
            var end = Math.Max(0, N.History.Count - page * 8);
            var start = Math.Max(0, end - 8);
            var p = OpenPanel("history", "📜 车间语录回看  /  第 " + (page + 1) + " 页");
            var text = Text("Recent dialogue", p, .05f, .16f, .95f, .84f, 23);
            text.text = N.History.Count == 0 ? "尚无对话记录" : string.Join("\n\n", N.History.Skip(start).Take(end - start));
            text.enableAutoSizing = true; text.fontSizeMin = 17; text.fontSizeMax = 23;
            var previous = CyberButton(p, "◀ 更早的语录", .05f, .04f, .28f, .12f, SlateCard, Cyan, () => ShowHistory(page + 1), 18);
            previous.interactable = start > 0;
            var recent = CyberButton(p, "更新的语录 ▶", .31f, .04f, .54f, .12f, SlateCard, Cyan, () => ShowHistory(page - 1), 18);
            recent.interactable = page > 0;
        }

        public void OpenSettings()
        {
            var p = OpenPanel("settings", "⚙ 剧场演出设置");
            CyberButton(p, auto ? "对白自动推进：开 ●" : "对白自动推进：关 ○", .08f, .68f, .58f, .78f, SlateCard, Cyan, () => { auto = !auto; OpenSettings(); }, 20);
            CyberButton(p, "立即保存当前战役与演出进度", .08f, .54f, .58f, .64f, SlateCard, Gold, () => { game.Save(); }, 20);

            Text("Callsign label", p, .08f, .42f, .58f, .49f, 19, FontStyles.Bold).text = "幕后厂长代号（第一人称呼号）：";
            var inputRect = SlicedBox("Boss callsign input", p, .08f, .31f, .40f, .41f, SlateCard, true);
            Border(inputRect, Cyan, 1.8f);
            var inputTxt = Text("Name", inputRect, .05f, .08f, .95f, .92f, 22, FontStyles.Bold);
            nameInput = inputRect.gameObject.AddComponent<TMP_InputField>();
            nameInput.textViewport = inputRect;
            nameInput.textComponent = (TextMeshProUGUI)inputTxt;
            nameInput.fontAsset = game.Font;
            nameInput.characterLimit = 12;
            nameInput.text = N.FounderName;
            CyberButton(p, "更新代号", .42f, .31f, .58f, .41f, new Color(.09f, .28f, .36f, .98f), Cyan, () =>
            {
                N.FounderName = FounderStory.CleanName(nameInput?.text, N.Founder);
                OpenSettings();
            }, 19);

            Text("Controls", p, .08f, .08f, .90f, .26f, 20).text =
                "<color=#16B8D1>空格 / 回车</color>：瞬间显示完整台词，再次按下推进下一句\n" +
                "<color=#16B8D1>Tab</color>：隐藏 UI 欣赏 3D 产线微距景深    <color=#16B8D1>Esc</color>：打开演出设置\n" +
                "主舞台剧情自动冻结订单倒计时；右侧实时吐槽小剧场不打断产线运转！";
        }

        private void OnDestroy()
        {
            foreach (var s in sprites.Values) if (s != null) Destroy(s);
            foreach (var sil in silhouettes.Values) if (sil != null) Destroy(sil);
            if (roundedSprite != null) Destroy(roundedSprite);
            if (roundedTex != null) Destroy(roundedTex);
            if (gradientBottomSprite != null) Destroy(gradientBottomSprite);
            if (gradientBottomTex != null) Destroy(gradientBottomTex);
            if (circleSprite != null) Destroy(circleSprite);
            if (circleTex != null) Destroy(circleTex);
        }
    }
}
