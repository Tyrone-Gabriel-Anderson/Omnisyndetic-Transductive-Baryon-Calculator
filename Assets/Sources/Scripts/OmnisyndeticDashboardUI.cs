// OmnisyndeticDashboardUI: classifier presentation and interaction. btn = Button; rt = RectTransform; ts = table ScrollRect.
using System.Collections.Generic                                                                                                                                                       ;
using System.Globalization                                                                                                                                                             ;
using System.Linq                                                                                                                                                                      ;
using System.Text                                                                                                                                                                      ;
using System                                                                                                                                                                           ;
using TMPro                                                                                                                                                                            ;
using UnityEngine.EventSystems                                                                                                                                                         ;
using UnityEngine.UI                                                                                                                                                                   ;
using UnityEngine                                                                                                                                                                      ;


#region Dashboard, layout and controls
[DefaultExecutionOrder(-1000)]


public partial class OmnisyndeticDashboardUI : MonoBehaviour {

    #region Unity lifecycle and initialisation
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoBootstrap() {
        var calc = FindObjectOfType<OmnisyndeticBaryonCalculator>()                                                                                                                    ;
        if (null != calc && null == calc.GetComponent<OmnisyndeticDashboardUI>()) {
            calc.gameObject.AddComponent<OmnisyndeticDashboardUI>()                                                                                                                    ;
        }
    }


    private OmnisyndeticBaryonCalculator calc                                                                                                                                          ;
    private Canvas canvas                                                                                                                                                              ;
    private TMP_FontAsset font                                                                                                                                                         ;
    private Sprite circSpr                                                                                                                                                             ; // circle sprite
    private Sprite panelSpr                                                                                                                                                            ; // rounded panel sprite
    private Sprite ctrlSpr                                                                                                                                                             ; // rounded control sprite
    private Button resOvrBtn, resDtlBtn                                                                                                                                                ; // results overview/detail buttons
    private RectTransform hdrMtr, spinCard                                                                                                                                             ; // headline metrics / spin summary card
    private TextMeshProUGUI mtrQ, mtrJ, mtrE, mtrC, spinTxt                                                                                                                            ; // charge / spin / energy / coherence / spin partner readouts
    private bool resDtlOn                                                                                                                                                              ; // results details visible
    private RectTransform statusCard                                                                                                                                                   ; // right status card


    private static readonly Color BG      = Hex("08090E")                                                                                                                              ;
    private static readonly Color PANEL   = Hex("0C0C14")                                                                                                                              ;
    private static readonly Color CARD    = Hex("111019")                                                                                                                              ;
    private static readonly Color CARD2   = Hex("17151F")                                                                                                                              ;
    private static readonly Color BORDER  = Hex("62586E")                                                                                                                              ;
    private static readonly Color TEXT    = Hex("F6F0F7")                                                                                                                              ;
    private static readonly Color MUTED   = Hex("C3C9D6")                                                                                                                              ;
    private static readonly Color PURPLE  = Hex("C2B3E4")                                                                                                                              ;
    private static readonly Color VIOLET  = Hex("B7ACEA")                                                                                                                              ;
    private static readonly Color MAGENTA = Hex("E8A4C8")                                                                                                                              ;
    private static readonly Color CYAN    = Hex("7ABDDB")                                                                                                                              ;
    private static readonly Color CYAN2   = Hex("B8DEEC")                                                                                                                              ;
    private static readonly Color GOLD    = Hex("D9B8D1")                                                                                                                              ;
    private static readonly Color GOLD2   = Hex("EBC8E0")                                                                                                                              ;
    private static readonly Color GREEN   = Hex("8DDDCF")                                                                                                                              ;
    private static readonly Color RED     = Hex("FF8CA7")                                                                                                                              ;
    private static readonly Color PROBE   = Hex("EAC0FF")                                                                                                                              ;

    private RectTransform root, lPanel, cPanel, rPanel                                                                                                                                 ; // left controls panel / centre classifier panel / right results panel
    private RectTransform heroCard, aPanel, lamCard                                                                                                                                    ; // analysis panel / lambda axis card
    private RectTransform grCard, qCard, nCard, strtmCard                                                                                                                              ; // radial graph / Boolean charge / depth counts / stratum display
    private RectTransform heroStage                                                                                                                                                    ;
    private RectTransform tView, tBody                                                                                                                                                 ; // table viewport / table body
    private ScrollRect ts                                                                                                                                                              ; // table scroll rect
    private Scrollbar tVBar, tHBar                                                                                                                                                     ; // table vertical / horizontal scrollbars
    private RectTransform tHead                                                                                                                                                        ; // table header content
    private readonly List<TVRow> tRows = new List<TVRow>()                                                                                                                             ; // virtual table row / recycled table rows
    private int tFirst                 = -1                                                                                                                                            ; // first visible table row
    private bool tVirt                                                                                                                                                                 ; // virtual table enabled
    private const float tVRH = 37f                                                                                                                                                     ; // table virtual row height
    private sealed class TVRow { // table virtual row
        public RectTransform Root                                                                                                                                                      ;
        public Image Background                                                                                                                                                        ;
        public TextMeshProUGUI[] Cells                                                                                                                                                 ;
        public int Index = -1                                                                                                                                                          ;
    }
    private Button tCsvBtn, tTexBtn, aDtlBtn                                                                                                                                           ; // table export button / table latex button / audit detail button
    private TextMeshProUGUI tTitle, tDesc                                                                                                                                              ; // table title / table description
    private bool revBuilt                                                                                                                                                              ; // reverse rows built
    private bool aDtlOn                                                                                                                                                                ; // audit details visible
    private bool tBuilt                                                                                                                                                                ; // table rows built
    private enum FullTableMode { Windings, Cells, Outgoing }
    private FullTableMode tMode = FullTableMode.Windings                                                                                                                               ; // full table mode
    private int tPage                                                                                                                                                                  ; // table page
    private const int tPSize = 20                                                                                                                                                      ; // legacy table page size; not used by scrolling
    private Button tPrev, tNext                                                                                                                                                        ; // table page back / table page next
    private TextMeshProUGUI tPgLbl                                                                                                                                                     ; // table page label
    private sealed class FullGridRow {
        public string[] Values                                                                                                                                                         ;
        public string Input                                                                                                                                                            ;
        public double Spin                                                                                                                                                             ;
    }
    private List<FullGridRow> gridRows = new List<FullGridRow>()                                                                                                                       ;
    private string[] tHeads            = Array.Empty<string>()                                                                                                                         ; // grid headers
    private float[] tWidths            = Array.Empty<float>()                                                                                                                          ; // grid widths
    private RectTransform mScrollRt, mBody                                                                                                                                             ; // mobile scroll root / mobile content
    private ScrollRect mScroll                                                                                                                                                         ; // mobile scroll
    private TMP_Dropdown baryDD                                                                                                                                                        ; // baryon preset dropdown
    private TMP_InputField flavIn                                                                                                                                                      ; // flavour / WDV input
    private TMP_Dropdown spinDD                                                                                                                                                        ; // spin dropdown
    private TMP_InputField qIn                                                                                                                                                         ; // charge input
    private Slider lamSl                                                                                                                                                               ; // mini lambda slider
    private Slider lamAxisSl                                                                                                                                                           ; // main lambda slider
    private Slider eProbeSl                                                                                                                                                            ; // energy probe slider
    private TextMeshProUGUI lamTxt, lamAxisTxt, lamTwinTxt, eTxt                                                                                                                       ; // mini lambda value / lambda axis value / lambda twin value / energy value
    private TextMeshProUGUI radClassTxt                                                                                                                                                ; // radial class readout
    private TextMeshProUGUI stateBanner                                                                                                                                                ; // centre state banner
    private TextMeshProUGUI hdrWDV, hdrQ, hdrJ, hdrC                                                                                                                                   ; // winding dependency vector header / header charge / header spin / header c
    private TextMeshProUGUI modeBadge, flavHint, spinHint, qHint                                                                                                                       ; // control mode badge / flavour control detail / spin control detail / charge control detail
    private RectTransform lamTrack                                                                                                                                                     ; // lambda axis track
    private RectTransform lamTwin                                                                                                                                                      ; // lambda twin marker
    private RectTransform lamZero                                                                                                                                                      ; // lambda zero tick
    private RawImage radMap                                                                                                                                                            ; // radial support map
    private Texture2D radTex                                                                                                                                                           ; // radial support texture
    private string radKey = ""                                                                                                                                                         ; // radial support map key
    private RawImage triadImg                                                                                                                                                          ; // legacy triad image
    private RenderTexture triadTex                                                                                                                                                     ; // legacy triad texture
    private Camera triadCam                                                                                                                                                            ; // triad capture camera
    private Camera mainCam                                                                                                                                                             ; // legacy main camera
    private RawImage heroImg                                                                                                                                                           ; // hero image
    private Texture2D heroTex                                                                                                                                                          ; // hero texture
    private Image gapWash                                                                                                                                                              ; // radial gap wash
    private TextMeshProUGUI gapTxt                                                                                                                                                     ; // radial gap text
    private RawImage gapImg                                                                                                                                                            ; // radial-gap static image
    private RectTransform gapView                                                                                                                                                      ; // gap static viewport
    private Texture2D gapTex                                                                                                                                                           ; // radial-gap static texture
    private Color32[] gapPx                                                                                                                                                            ; // gap static pixels
    private uint gapSeed = 0xA321B47Du                                                                                                                                                 ; // gap static seed
    private float nextGapAt                                                                                                                                                            ; // next gap static frame
    private const int gapTexW = 480                                                                                                                                                    ; // gap static width
    private const int gapTexH = 270                                                                                                                                                    ; // gap static height
    private float radPopAt                                                                                                                                                             ; // radial state pop epoch
    private float gapBlend                                                                                                                                                             ;
    private readonly TextMeshProUGUI[] nodeLabels = new TextMeshProUGUI[6]                                                                                                             ;
    private readonly TextMeshProUGUI[] qLabels    = new TextMeshProUGUI[3]                                                                                                             ;
    private readonly RectTransform[] qLabelCards  = new RectTransform[3]                                                                                                               ;
    private readonly CanvasGroup[] qLabelGroups   = new CanvasGroup[3]                                                                                                                 ;
    private TextMeshProUGUI routeATxt, routeBTxt, routeCTxt                                                                                                                            ; // route label a / route label b / route label c
    private readonly RectTransform[] routeLabelCards = new RectTransform[3]                                                                                                            ;
    private readonly CanvasGroup[] routeLabelGroups  = new CanvasGroup[3]                                                                                                              ;
    private readonly RectTransform[] nodePulse       = new RectTransform[6]                                                                                                            ;
    private readonly Image[] nodePulseImages         = new Image[6]                                                                                                                    ;
    private RouteAnimator routeAnimA, routeAnimB, routeAnimC                                                                                                                           ;
    private Vector2[] hexNorm              = new Vector2[6]                                                                                                                            ;
    private readonly Vector2[] heroPoints  = new Vector2[6]                                                                                                                            ;
    private readonly Vector2[] heroHexPath = new Vector2[7]                                                                                                                            ;
    private Color32[] heroPx                                                                                                                                                           ; // hero pixels
    private Color32[] heroBasePx                                                                                                                                                       ; // hero base pixels
    private readonly Vector2[][] routePixelsA    = new Vector2[6][]                                                                                                                    ;
    private readonly Vector2[][] routePixelsB    = new Vector2[6][]                                                                                                                    ;
    private readonly Vector2[][] routePixelsC    = new Vector2[6][]                                                                                                                    ;
    private readonly Vector2[][] routeNormCacheA = new Vector2[6][]                                                                                                                    ;
    private readonly Vector2[][] routeNormCacheB = new Vector2[6][]                                                                                                                    ;
    private readonly Vector2[][] routeNormCacheC = new Vector2[6][]                                                                                                                    ;
    private Vector2[] routeNormA                 = Array.Empty<Vector2>()                                                                                                              ;
    private Vector2[] routeNormB                 = Array.Empty<Vector2>()                                                                                                              ;
    private Vector2[] routeNormC                 = Array.Empty<Vector2>()                                                                                                              ;
    private TextMeshProUGUI inputBody, finiteBody, positionBody, liftBody, intervalBody, probeBody, statusBody                                                                         ;
    private RawImage intGraphImg                                                                                                                                                       ; // interval graph image
    private Texture2D intGraphTex                                                                                                                                                      ; // interval graph texture
    private RectTransform grProbe, grTwin                                                                                                                                              ; // graph probe marker / graph twin marker
    private TextMeshProUGUI grSummary                                                                                                                                                  ; // graph summary
    private double grLamMin, grLamMax, grEMin, grEMax                                                                                                                                  ; // graph lambda min / graph lambda max / graph energy min / graph energy max
    private bool grReady                                                                                                                                                               ; // graph range ready
    private TextMeshProUGUI eMinTxt, eMaxTxt, eNowTxt                                                                                                                                  ; // energy min label / energy max label / energy current label
    private RectTransform eMid                                                                                                                                                         ; // energy midpoint marker
    private TextMeshProUGUI qAsmTxt, qBoolTxt, qTotalTxt                                                                                                                               ; // charge assembly / charge boolean / charge total
    private readonly RectTransform[] multiplicityBars     = new RectTransform[5]                                                                                                       ;
    private readonly TextMeshProUGUI[] multiplicityValues = new TextMeshProUGUI[5]                                                                                                     ;
    private readonly RectTransform[] strtmDots            = new RectTransform[7]                                                                                                       ; // seven returned stratum markers
    private readonly Image[] strtmImgs                    = new Image[7]                                                                                                               ; // stratum marker images
    private TextMeshProUGUI strtmSum                                                                                                                                                   ; // stratum display summary
    private TextMeshProUGUI cellLTxt, cellUTxt                                                                                                                                         ; // cell lower-stratum reading / cell upper-stratum reading
    private RectTransform cellLink                                                                                                                                                     ; // lower/upper cell connection
    private OmnisyndeticBaryonCalculator.Register.ReturnedEnergyIntervalResult cacheIntv                                                                                               ; // cached interval
    private OmnisyndeticBaryonCalculator.Register.ReturnedEnergyIntervalResult baseIntv                                                                                                ; // base position interval
    private OmnisyndeticBaryonCalculator.Register.ReturnedEnergyIntervalResult liftIntv                                                                                                ; // lifted position interval
    private bool liftReady                                                                                                                                                             ; // partner lift available
    private int baseL, liftL                                                                                                                                                           ;
    private int? baseU, liftU                                                                                                                                                          ;
    private string lastIntKey = ""                                                                                                                                                     ; // last interval key
    private string lastStKey  = ""                                                                                                                                                     ; // last state key
    private string refreshErr = ""                                                                                                                                                     ; // last refresh error
    private float animEpoch                                                                                                                                                            ; // animation epoch
    private bool built                                                                                                                                                                 ;
    private int lastStateRev = -1                                                                                                                                                      ; // last state revision
    private int lastProbeRev = -1                                                                                                                                                      ; // last probe revision
    private bool probeDirty                                                                                                                                                            ; // probe ui dirty
    private float nextProbeAt                                                                                                                                                          ; // next probe ui refresh
    private float nextLiftAt                                                                                                                                                           ; // next partner cache check
    private bool syncLam                                                                                                                                                               ; // syncing lambda
    private bool syncE                                                                                                                                                                 ; // syncing energy
    private Vector2Int screenSize                                                                                                                                                      ; // last screen size
    private bool mobileLayout                                                                                                                                                          ; // last mobile layout

    private const int HeroTexW  = 960                                                                                                                                                  ;
    private const int HeroTexH  = 540                                                                                                                                                  ;
    private const int GraphTexW = 480                                                                                                                                                  ;
    private const int GraphTexH = 150                                                                                                                                                  ;


    private void Awake() {
        calc = GetComponent<OmnisyndeticBaryonCalculator>()                                                                                                                            ;
        if (null == calc) {
            calc = FindObjectOfType<OmnisyndeticBaryonCalculator>()                                                                                                                    ;
        }
        if (null == calc) {
            return                                                                                                                                                                     ;
        }

        font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF")                                                                                                   ;
        if (null == font && null != calc.outputText) {
            font = calc.outputText.font                                                                                                                                                ;
        }
        if (null == font) {
            font = TMP_Settings.defaultFontAsset                                                                                                                                       ;
        }
        circSpr  = BuildCircleSprite(64)                                                                                                                                               ;
        panelSpr = BuildRoundedSprite(64, 13, 18)                                                                                                                                      ;
        ctrlSpr  = BuildRoundedSprite(64, 15, 20)                                                                                                                                      ;
        InitialiseCinematicAssets()                                                                                                                                                    ;

        BuildDashboard()                                                                                                                                                               ;
        BindCalculatorToDashboardControls()                                                                                                                                            ;
        HideLegacyVisuals()                                                                                                                                                            ;
        built = true                                                                                                                                                                   ;
    }

    private void Start() {
        if (!built || null == calc) {
            return                                                                                                                                                                     ;
        }
        ApplyResponsiveLayout(true)                                                                                                                                                    ;
        Canvas.ForceUpdateCanvases()                                                                                                                                                   ;
        calc.RecomputeAll()                                                                                                                                                            ;
        RefreshState(true)                                                                                                                                                             ;
        if (null != triadImg) {
            triadImg.gameObject.SetActive(false)                                                                                                                                       ;
        }
        lastStateRev = calc.StateRevision                                                                                                                                              ;
        lastProbeRev = calc.ProbeRevision                                                                                                                                              ;
    }

    private void Update() {
        if (!built || null == calc) {
            return                                                                                                                                                                     ;
        }
        ApplyResponsiveLayout(false)                                                                                                                                                   ;

        bool stateChanged = calc.StateRevision != lastStateRev                                                                                                                         ;
        bool probeChanged = calc.ProbeRevision != lastProbeRev                                                                                                                         ;

        if (stateChanged) {
            RefreshState(true)                                                                                                                                                         ;
            lastStateRev = calc.StateRevision                                                                                                                                          ;
            lastProbeRev = calc.ProbeRevision                                                                                                                                          ;
            probeDirty   = false                                                                                                                                                       ;
            nextProbeAt  = Time.unscaledTime + 1f / 30f                                                                                                                                ;
        }
        else if (probeChanged) {
            lastProbeRev = calc.ProbeRevision                                                                                                                                          ;
            probeDirty   = true                                                                                                                                                        ;
        }

        if (probeDirty && Time.unscaledTime >= nextProbeAt) {
            probeDirty  = false                                                                                                                                                        ;
            nextProbeAt = Time.unscaledTime + 1f / 30f                                                                                                                                 ;
            RefreshProbeOnly()                                                                                                                                                         ;
        }

        if (liftReady && !liftIntv.Ok && Time.unscaledTime >= nextLiftAt) {
            nextLiftAt = Time.unscaledTime + 0.25f                                                                                                                                     ;
            if (TryRefreshPartnerCache()) {
                UpdateStaticReadouts()                                                                                                                                                 ;
                UpdateAnalysisReadbacks()                                                                                                                                              ;
            }
        }

        if (viewMode == CentreViewMode.Register || viewMode == CentreViewMode.Dependency) {
            AnimateHero()                                                                                                                                                              ;
            if (calc.CurrentRadialScanGap && Time.unscaledTime >= nextGapAt) {
                UpdateRadialGapStatic()                                                                                                                                                ;
                nextGapAt = Time.unscaledTime + 0.085f                                                                                                                                 ;
            }
        }
        AnimateInteractivity()                                                                                                                                                         ;
        if (viewMode == CentreViewMode.Table && tVirt) {
            RefreshVirtualTable()                                                                                                                                                      ;
        }
        if (viewMode == CentreViewMode.Worked) {
            UpdateWorkedReplay()                                                                                                                                                       ;
        }
    }
    #endregion


    #region Layout and hero construction
    private void BuildDashboard() {
        EnsureEventSystem()                                                                                                                                                            ;

        var go = new GameObject("Omnisyndetic Dashboard Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))                                ;
        canvas              = go.GetComponent<Canvas>()                                                                                                                                ;
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay                                                                                                                            ;
        canvas.sortingOrder = 6000                                                                                                                                                     ;

        var scaler                 = go.GetComponent<CanvasScaler>()                                                                                                                   ;
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize                                                                                                        ;
        scaler.referenceResolution = new Vector2(1600f, 900f)                                                                                                                          ;
        scaler.screenMatchMode     = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight                                                                                                   ;
        scaler.matchWidthOrHeight  = 0.48f                                                                                                                                             ;

        root = go.GetComponent<RectTransform>()                                                                                                                                        ;
        Stretch(root)                                                                                                                                                                  ;
        AddImage(root, BG)                                                                                                                                                             ;

        lPanel = CreatePanel(root, "Classifier controls", new Vector2(0.006f, 0.010f), new Vector2(0.195f, 0.990f), PANEL)                                                             ;
        cPanel = CreatePanel(root, "Six-site register", new Vector2(0.201f, 0.010f), new Vector2(0.778f, 0.990f), PANEL)                                                               ;
        rPanel = CreatePanel(root, "Report", new Vector2(0.784f, 0.010f), new Vector2(0.994f, 0.990f), PANEL)                                                                          ;

        BuildLeftPanel()                                                                                                                                                               ;
        BuildCentrePanel()                                                                                                                                                             ;
        BuildRightPanel()                                                                                                                                                              ;
        BuildMobileScrollScaffold()                                                                                                                                                    ;
        BuildCinematicDecor()                                                                                                                                                          ;
    }

    private void BuildLeftPanel() {
        AddText(lPanel, "OMNISYNDETIC", 21.2f, TEXT, FontStyles.Bold, new Vector2(0.303f, 0.945f), new Vector2(0.967f, 0.991f), TextAlignmentOptions.Left, 0.65f)                      ;
        AddText(lPanel, "F R A M E W O R K", 9.4f, PURPLE, FontStyles.Bold,
            new Vector2(0.310f, 0.906f), new Vector2(0.94f, 0.942f), TextAlignmentOptions.Left)                                                                                        ;
        AddDivider(lPanel, 0.852f)                                                                                                                                                     ;
        AddText(lPanel, "CONTROLS", 14.2f, TEXT, FontStyles.Bold, new Vector2(0.065f, 0.818f), new Vector2(0.48f, 0.848f), TextAlignmentOptions.Left, 1.1f)                            ;
        modeBadge = AddText(lPanel, "5-STEP INPUT · Q DERIVED", 8.6f, CYAN2, FontStyles.Bold,
            new Vector2(0.49f, 0.818f), new Vector2(0.94f, 0.848f), TextAlignmentOptions.Right, 0.7f)                                                                                  ;

        float y = 0.780f                                                                                                                                                               ;
        BuildControlLabel(lPanel, "Baryon preset", "Choose a baryon or enter a WDV.", y, 0.050f)                                                                                       ;
        baryDD = CreateDashboardDropdown(lPanel, new Vector2(0.065f, y - 0.120f), new Vector2(0.94f, y - 0.066f))                                                                      ;
        y -= 0.135f                                                                                                                                                                    ;

        flavHint = BuildControlLabel(lPanel, "Flavour / WDV", "u d s c b  /  depths 1–5", y, 0.050f)                                                                                   ;
        flavIn   = CreateDashboardInput(lPanel, new Vector2(0.065f, y - 0.120f), new Vector2(0.94f, y - 0.066f), "uud")                                                                ;
        y -= 0.135f                                                                                                                                                                    ;

        spinHint = BuildControlLabel(lPanel, "Spin J", "", y, 0.055f)                                                                                                                  ;
        spinDD   = CreateDashboardDropdown(lPanel, new Vector2(0.065f, y - 0.120f), new Vector2(0.94f, y - 0.066f))                                                                    ;
        y -= 0.145f                                                                                                                                                                    ;

        BuildControlLabel(lPanel, "Radial support λ", "Scan λ", y, 0.055f)                                                                                                             ;
        var miniSliderBox = MakeRect(lPanel, "Mini radial probe", new Vector2(0.065f, y - 0.130f), new Vector2(0.94f, y - 0.065f))                                                     ;
        AddMiniLambdaGuide(miniSliderBox)                                                                                                                                              ;
        lamSl = CreateSlider(miniSliderBox, new Vector2(0f, 0.08f), new Vector2(0.74f, 0.58f),
            OmnisyndeticBaryonCalculator.Register.LambdaMin, OmnisyndeticBaryonCalculator.Register.LambdaMax, OmnisyndeticBaryonCalculator.Register.Lambda0, PROBE)                    ;
        lamTxt = AddText(miniSliderBox, "--", 13f, TEXT, FontStyles.Bold, new Vector2(0.75f, 0.05f), new Vector2(0.99f, 0.60f), TextAlignmentOptions.Center)                           ;
        AddText(miniSliderBox, "λmin", 8.2f, MUTED, FontStyles.Normal, new Vector2(0.00f, 0.60f), new Vector2(0.12f, 1.00f), TextAlignmentOptions.Left)                                ;
        AddText(miniSliderBox, "λ0", 8.2f, GOLD2, FontStyles.Bold, new Vector2(0.33f, 0.60f), new Vector2(0.42f, 1.00f), TextAlignmentOptions.Center)                                  ;
        AddText(miniSliderBox, "λmax", 8.2f, MUTED, FontStyles.Normal, new Vector2(0.59f, 0.60f), new Vector2(0.74f, 1.00f), TextAlignmentOptions.Right)                               ;
        y -= 0.155f                                                                                                                                                                    ;

        qHint = BuildControlLabel(lPanel, "Charge Q / energy", "", y, 0.055f)                                                                                                          ;
        qIn   = CreateDashboardInput(lPanel, new Vector2(0.065f, y - 0.112f), new Vector2(0.37f, y - 0.066f), "1")                                                                     ;
        if (qIn != null && qIn.textComponent != null) {
            qIn.textComponent.alignment          = TextAlignmentOptions.Center                                                                                                         ;
            qIn.textComponent.enableWordWrapping = false                                                                                                                               ;
        }
        eTxt = AddValueChip(lPanel, "live E_tot", "-- MeV", new Vector2(0.40f, y - 0.115f), new Vector2(0.94f, y - 0.062f))                                                            ;

        var replay = CreateButton(lPanel, "REPLAY", new Vector2(0.065f, 0.045f), new Vector2(0.485f, 0.102f), false)                                                                   ;
        replay.onClick.AddListener(() => {
            animEpoch = Time.unscaledTime                                                                                                                                              ;
            if (CentreViewMode.Worked == viewMode) {
                StartWorkedReplay()                                                                                                                                                    ;
            }
        })                                                                                                                                                                             ;
        var reset = CreateButton(lPanel, "RESET", new Vector2(0.515f, 0.045f), new Vector2(0.94f, 0.102f), true)                                                                       ;
        reset.onClick.AddListener(ResetToProton)                                                                                                                                       ;

    }

    private void BuildCentrePanel() {
        var classifierHeading=AddText(cPanel, "GEOMETRIC BARYON CLASSIFIER", 20.0f,
            TEXT, FontStyles.Bold, new Vector2(0.025f, 0.954f),
            new Vector2(0.575f, 0.993f), TextAlignmentOptions.Left, 0.15f)                                                                                                             ;
        classifierHeading.enableAutoSizing   = true                                                                                                                                    ;
        classifierHeading.fontSizeMin        = 16.5f                                                                                                                                   ;
        classifierHeading.fontSizeMax        = 20.0f                                                                                                                                   ;
        classifierHeading.enableWordWrapping = false                                                                                                                                   ;
        classifierHeading.overflowMode       = TextOverflowModes.Ellipsis                                                                                                              ;
        stateBanner = AddText(cPanel, "--", 10.2f, CYAN2, FontStyles.Bold,
            new Vector2(0.33f, 0.953f), new Vector2(0.975f, 0.990f), TextAlignmentOptions.Right, 0.8f)                                                                                 ;
        stateBanner.gameObject.SetActive(false)                                                                                                                                        ;
        AddText(cPanel, "SIX-SITE GEOMETRY", 9f, MUTED,
            FontStyles.Bold, new Vector2(.027f, .925f), new Vector2(.38f, .947f),
            TextAlignmentOptions.Left, .75f)                                                                                                                                           ;
        var returnStrip = CreatePanel(cPanel, "Current return",
            new Vector2(.588f, .932f), new Vector2(.983f, .991f), CARD2)                                                                                                               ;
        hdrWDV = AddHeaderStat(returnStrip, "WDV", "--", .00f, .32f)                                                                                                                   ;
        hdrQ   = AddHeaderStat(returnStrip, "Q", "--", .32f, .51f)                                                                                                                     ;
        hdrJ   = AddHeaderStat(returnStrip, "J", "--", .51f, .70f)                                                                                                                     ;
        hdrC   = AddHeaderStat(returnStrip, "C(live)", "--", .70f, 1f)                                                                                                                 ;

        BuildLambdaAxis()                                                                                                                                                              ;

        heroCard = CreatePanel(cPanel, "Hero", new Vector2(0.018f, 0.348f), new Vector2(0.982f, 0.836f), Hex("0D0C14"))                                                                ;
        aPanel   = CreatePanel(cPanel, "Analysis", new Vector2(0.018f, 0.018f), new Vector2(0.982f, 0.334f), PANEL)                                                                    ;

        BuildHero()                                                                                                                                                                    ;
        BuildTableView()                                                                                                                                                               ;
        BuildAnalysis()                                                                                                                                                                ;
    }

    private TextMeshProUGUI AddHeaderStat(RectTransform strip, string title, string initial, float left, float right) {
        if (left > 0f) {
            var separator       = MakeRect(strip, title + " rule", new Vector2(left, .20f), new Vector2(left, .80f))                                                                   ;
            separator.sizeDelta = new Vector2(1f, 0f)                                                                                                                                  ;
            AddImage(separator, new Color(PURPLE.r, PURPLE.g, PURPLE.b, .33f))                                                                                                         ;
        }
        AddText(strip, title, 8.8f, MUTED, FontStyles.Bold,
            new Vector2(left + .015f, .56f), new Vector2(right - .015f, .96f),
            TextAlignmentOptions.Center, .65f)                                                                                                                                         ;
        var value = AddText(strip, initial, 14.3f, TEXT, FontStyles.Bold,
            new Vector2(left + .015f, .055f), new Vector2(right - .015f, .56f),
            TextAlignmentOptions.Center)                                                                                                                                               ;
        value.enableAutoSizing   = true                                                                                                                                                ;
        value.fontSizeMin        = 10.7f                                                                                                                                               ;
        value.fontSizeMax        = 14.3f                                                                                                                                               ;
        value.enableWordWrapping = false                                                                                                                                               ;
        return value                                                                                                                                                                   ;
    }

    private void BuildLambdaAxis() {
        lamCard = CreatePanel(cPanel, "Radial axis", new Vector2(0.018f, 0.844f), new Vector2(0.982f, 0.918f), CARD2)                                                                  ;
        AddText(lamCard, "RADIAL SUPPORT  Λ", 9.7f, PURPLE, FontStyles.Bold, new Vector2(0.015f, 0.30f), new Vector2(0.135f, 0.70f), TextAlignmentOptions.Left, 1.0f)                  ;

        var sliderArea = MakeRect(lamCard, "Lambda axis slider", new Vector2(0.13f, 0.06f), new Vector2(0.80f, 0.94f))                                                                 ;
        lamAxisSl = CreateSlider(sliderArea, new Vector2(0f, 0.31f), new Vector2(1f, 0.56f),
            OmnisyndeticBaryonCalculator.Register.LambdaMin, OmnisyndeticBaryonCalculator.Register.LambdaMax, OmnisyndeticBaryonCalculator.Register.Lambda0, PROBE)                    ;
        lamTrack = lamAxisSl.GetComponent<RectTransform>()                                                                                                                             ;

        var sliderBg = lamAxisSl.transform.Find("Background") as RectTransform                                                                                                         ;
        if (null != sliderBg) {
            radMap = MakeRect(sliderBg, "Returned radial support map", Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>()                                                  ;
            radMap.raycastTarget = false                                                                                                                                               ;
            radTex               = new Texture2D(32, 6, TextureFormat.RGBA32, false, false)                                                                                            ;
            radTex.name          = "Omnisyndetic Radial Classifier Strip"                                                                                                              ;
            radTex.filterMode    = FilterMode.Point                                                                                                                                    ;
            radTex.wrapMode      = TextureWrapMode.Clamp                                                                                                                               ;
            radMap.texture       = radTex                                                                                                                                              ;
        }

        double min  = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                                  ;
        double zero = OmnisyndeticBaryonCalculator.Register.Lambda0                                                                                                                    ;
        double max  = OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                                                  ;
        float zNorm = (float)((zero - min) / (max - min))                                                                                                                              ;

        AddText(sliderArea, "λmin  0.4142", 8.8f, CYAN2, FontStyles.Bold, new Vector2(0.00f, 0.66f), new Vector2(0.20f, 0.98f), TextAlignmentOptions.Left)                             ;
        var zeroLabel = AddText(sliderArea, "λ0  0.7071", 8.8f, GOLD2, FontStyles.Bold, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center)                                       ;
        SetAnchoredLabel(zeroLabel.rectTransform, new Vector2(zNorm, 0.82f), 82f, 20f)                                                                                                 ;
        AddText(sliderArea, "λmax  1.0000", 8.8f, CYAN2, FontStyles.Bold, new Vector2(0.80f, 0.66f), new Vector2(1.00f, 0.98f), TextAlignmentOptions.Right)                            ;

        lamZero           = MakeRect(sliderArea, "lambda0 tick", Vector2.zero, Vector2.zero)                                                                                           ;
        lamZero.anchorMin = lamZero.anchorMax = new Vector2(zNorm, 0.44f)                                                                                                              ;
        lamZero.sizeDelta = new Vector2(2f, 19f)                                                                                                                                       ;
        AddImage(lamZero, new Color(GOLD2.r, GOLD2.g, GOLD2.b, 0.75f))                                                                                                                 ;

        lamTwin           = MakeRect(sliderArea, "lambda twin", Vector2.zero, Vector2.zero)                                                                                            ;
        lamTwin.anchorMin = lamTwin.anchorMax = new Vector2(zNorm, 0.44f)                                                                                                              ;
        lamTwin.sizeDelta = new Vector2(12f, 12f)                                                                                                                                      ;
        var twinImg       = AddImage(lamTwin, CYAN); twinImg.sprite = circSpr; twinImg.preserveAspect = true                                                                          ;
        var twinOutline = lamTwin.gameObject.AddComponent<Outline>(); twinOutline.effectColor = new Color(CYAN.r, CYAN.g, CYAN.b, 0.30f); twinOutline.effectDistance = new Vector2(1.2f, -1.2f);

        radClassTxt = AddText(sliderArea, "radial return --", 8.6f, TEXT, FontStyles.Bold,
            new Vector2(0.02f, 0.00f), new Vector2(0.98f, 0.24f), TextAlignmentOptions.Center, 0.25f)                                                                                  ;
        radClassTxt.enableAutoSizing = true                                                                                                                                            ;
        radClassTxt.fontSizeMin      = 7.6f                                                                                                                                            ;
        radClassTxt.fontSizeMax      = 8.6f                                                                                                                                            ;

        lamAxisTxt = AddValueChip(lamCard, "λ probe", "--", new Vector2(0.815f, 0.35f), new Vector2(0.985f, 0.88f))                                                                    ;
        lamTwinTxt = AddText(lamCard, "λ twin --", 8.6f, CYAN2, FontStyles.Normal, new Vector2(0.815f, 0.06f), new Vector2(0.985f, 0.34f), TextAlignmentOptions.Center)                ;
    }

    private void BuildHero() {
        heroStage               = MakeRect(heroCard, "Six-site geometry stage", Vector2.zero, Vector2.one)                                                                             ;
        var stageFitter         = heroStage.gameObject.AddComponent<AspectRatioFitter>()                                                                                               ;
        stageFitter.aspectMode  = AspectRatioFitter.AspectMode.FitInParent                                                                                                             ;
        stageFitter.aspectRatio = (float)HeroTexW / HeroTexH                                                                                                                           ;

        triadImg               = MakeRect(heroStage, "Original live triad", Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>()                                             ;
        triadImg.raycastTarget = false                                                                                                                                                 ;
        triadImg.color         = Color.clear                                                                                                                                           ;
        triadImg.gameObject.SetActive(false)                                                                                                                                           ;
        heroImg = MakeRect(heroStage, "Register illustration · native RGBA", Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>()                                            ;
        heroImg.raycastTarget = false                                                                                                                                                  ;
        heroTex               = new Texture2D(HeroTexW, HeroTexH, TextureFormat.RGBA32, false, false)                                                                                  ;
        heroTex.name          = "Omnisyndetic Register Texture"                                                                                                                        ;
        heroTex.filterMode    = FilterMode.Bilinear                                                                                                                                    ;
        heroTex.wrapMode      = TextureWrapMode.Clamp                                                                                                                                  ;
        heroImg.texture       = heroTex                                                                                                                                                ;
        gapView = MakeRect(heroStage, "Gap signal viewport",
            Vector2.zero, Vector2.one)                                                                                                                                                 ;
        gapView.gameObject.AddComponent<RectMask2D>()                                                                                                                                  ;
        gapImg = MakeRect(gapView, "CRT static", Vector2.zero, Vector2.one)
            .gameObject.AddComponent<RawImage>()                                                                                                                                       ;
        gapImg.raycastTarget = false                                                                                                                                                   ;
        gapTex = new Texture2D(gapTexW, gapTexH,
            TextureFormat.RGBA32, false, false)                                                                                                                                        ;
        gapTex.name       = "Omnisyndetic · radial gap television static"                                                                                                              ;
        gapTex.wrapMode   = TextureWrapMode.Clamp                                                                                                                                      ;
        gapTex.filterMode = FilterMode.Point                                                                                                                                           ;
        gapPx             = new Color32[gapTexW * gapTexH]                                                                                                                             ;
        gapImg.texture    = gapTex                                                                                                                                                     ;
        gapImg.color      = Color.clear                                                                                                                                                ;
        gapImg.gameObject.SetActive(false)                                                                                                                                             ;

        string[] names = { "dwA\n(direct)", "iwC\n(inherited)", "dwB\n(direct)", "iwA\n(inherited)", "dwC\n(direct)", "iwB\n(inherited)" }                                             ;
        bool[] direct = { true, false, true, false, true, false }                                                                                                                      ;
        for (int i = 0; i < 6; i++) {
            nodeLabels[i] = AddText(heroStage, names[i], 14.1f, direct[i] ? MAGENTA : PURPLE, FontStyles.Bold, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center)                ;
            nodePulse[i]       = CreateGlowDot(heroStage, direct[i] ? MAGENTA : VIOLET, 38f)                                                                                           ;
            nodePulseImages[i] = nodePulse[i].GetComponent<Image>()                                                                                                                    ;
        }

        string[] qText = { "qA · dwA\n100 · step —", "qB · dwB\n010 · step —", "qC · dwC\n001 · step —" }                                                                              ;
        for (int i = 0; i < 3; i++) {
            qLabelCards[i] = MakeRect(heroStage, "q label " + i, Vector2.zero, Vector2.zero)                                                                                           ;
            AddImage(qLabelCards[i], new Color(CARD.r, CARD.g, CARD.b, 0.04f))                                                                                                         ;
            qLabelGroups[i] = qLabelCards[i].gameObject.AddComponent<CanvasGroup>()                                                                                                    ;
            qLabels[i] = AddText(qLabelCards[i], qText[i], 12.5f, TEXT, FontStyles.Bold, new Vector2(0.05f, 0.04f), new Vector2(0.95f, 0.96f), TextAlignmentOptions.Center)            ;
            qLabels[i].outlineWidth = 0.12f                                                                                                                                            ;
            qLabels[i].outlineColor = new Color32(28, 13, 21, 220)                                                                                                                     ;
        }

        routeLabelCards[0] = MakeRect(heroStage, "A route label", Vector2.zero, Vector2.zero); AddImage(routeLabelCards[0], new Color(CARD.r, CARD.g, CARD.b, 0.08f));
        routeLabelCards[1] = MakeRect(heroStage, "B route label", Vector2.zero, Vector2.zero); AddImage(routeLabelCards[1], new Color(CARD.r, CARD.g, CARD.b, 0.08f));
        routeLabelCards[2] = MakeRect(heroStage, "C route label", Vector2.zero, Vector2.zero); AddImage(routeLabelCards[2], new Color(CARD.r, CARD.g, CARD.b, 0.08f));
        for (int i = 0; i < 3; i++) {
            routeLabelGroups[i] = routeLabelCards[i].gameObject.AddComponent<CanvasGroup>()                                                                                            ;
        }
        routeATxt = AddText(routeLabelCards[0], "A  dwA → iwC", 9.6f, GOLD2, FontStyles.Bold, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f), TextAlignmentOptions.Center)       ;
        routeBTxt = AddText(routeLabelCards[1], "B  dwB → iwA", 9.6f, CYAN2, FontStyles.Bold, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f), TextAlignmentOptions.Center)       ;
        routeCTxt = AddText(routeLabelCards[2], "C  dwC → iwB", 9.6f, PURPLE, FontStyles.Bold, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.95f), TextAlignmentOptions.Center)      ;

        routeAnimA = CreateRouteAnimator(heroStage, MAGENTA)                                                                                                                           ;
        routeAnimB = CreateRouteAnimator(heroStage, PURPLE)                                                                                                                            ;
        routeAnimC = CreateRouteAnimator(heroStage, VIOLET)                                                                                                                            ;

        for (int i = 0; i < 6; i++) {
            nodeLabels[i].outlineWidth = 0.12f                                                                                                                                         ;
            nodeLabels[i].outlineColor = new Color32(26, 13, 20, 230)                                                                                                                  ;
        }


        var gapRt             = MakeRect(heroStage, "Radial gap wash", Vector2.zero, Vector2.one)                                                                                      ;
        gapWash               = AddImage(gapRt, new Color(0.025f, 0.045f, 0.080f, 0f))                                                                                                 ;
        gapWash.raycastTarget = false                                                                                                                                                  ;
        gapTxt = AddText(gapRt, "RADIAL GAP\nNO RETURNED FINITE CONFIGURATION", 20f, CYAN2, FontStyles.Bold,
            new Vector2(0.045f, 0.388f), new Vector2(0.955f, 0.612f), TextAlignmentOptions.Center, 0.55f)                                                                              ;
        gapTxt.enableWordWrapping = false                                                                                                                                              ;
        gapTxt.enableAutoSizing   = true                                                                                                                                               ;
        gapTxt.fontSizeMin        = 15.5f                                                                                                                                              ;
        gapTxt.fontSizeMax        = 20f                                                                                                                                                ;
        gapTxt.overflowMode       = TextOverflowModes.Truncate                                                                                                                         ;
        gapTxt.outlineColor       = new Color32(4, 10, 19, 245)                                                                                                                        ;
        gapTxt.outlineWidth       = 0.20f                                                                                                                                              ;
        gapTxt.alpha              = 0f                                                                                                                                                 ;
        BuildHeroInteractivity()                                                                                                                                                       ;
    }

    #endregion

    #region Classifier tables and scrolling
    private void BuildTableView() {
        tView       = CreatePanel(heroCard, "Complete table", new Vector2(0.012f, 0.012f), new Vector2(0.988f, 0.988f), CARD)                                                          ;
        var blocker = tView.GetComponent<Image>()                                                                                                                                      ;
        if (null != blocker) {
            blocker.raycastTarget = true                                                                                                                                               ;
        }
        tTitle = AddText(tView, "ALL 125 WINDING RECORDS", 15f, CYAN2, FontStyles.Bold,
            new Vector2(0.024f, 0.920f), new Vector2(0.595f, 0.987f), TextAlignmentOptions.Left)                                                                                       ;
        tDesc = AddText(tView, "Full classifier · row opens its returned register", 9.4f, MUTED,
            FontStyles.Normal, new Vector2(0.024f, 0.842f), new Vector2(0.650f, 0.908f), TextAlignmentOptions.Left)                                                                    ;

        aDtlBtn = CreateButton(tView, "NEXT VIEW", new Vector2(0.614f, 0.926f), new Vector2(0.737f, 0.986f), false)                                                                    ;
        aDtlBtn.onClick.AddListener(() => {
            if(viewMode==CentreViewMode.ReverseAudit) { aDtlOn=!aDtlOn; RebuildReverseRows(); return; }
            tMode = (FullTableMode)(((int)tMode + 1) % 3)                                                                                                                              ;
            tPage = 0                                                                                                                                                                  ;
            RebuildTableRows()                                                                                                                                                         ;
        })                                                                                                                                                                             ;
        aDtlBtn.gameObject.SetActive(true)                                                                                                                                             ;
        tCsvBtn = CreateButton(tView, "CSV ALL", new Vector2(0.745f, 0.926f), new Vector2(0.863f, 0.986f), false)                                                                      ;
        tCsvBtn.onClick.AddListener(() => {
            if(viewMode==CentreViewMode.ReverseAudit) {
                if(aDtlOn) {
                    OmnisyndeticTableExporter.ExportReverseAuditCandidates()                                                                                                           ;
                }
                else OmnisyndeticTableExporter.ExportReverseAudit()                                                                                                                    ;
                return                                                                                                                                                                 ;
            }
            if (tMode == FullTableMode.Cells) {
                OmnisyndeticTableExporter.ExportCompleteCellTable()                                                                                                                    ;
            }
            else if (tMode == FullTableMode.Outgoing) {
                OmnisyndeticTableExporter.ExportCompleteDecayTable()                                                                                                                   ;
            }
            else OmnisyndeticTableExporter.ExportCompleteOrderedTable()                                                                                                                ;
        })                                                                                                                                                                             ;
        tTexBtn = CreateButton(tView, "PRINT ALL", new Vector2(0.871f, 0.926f), new Vector2(0.986f, 0.986f), false)                                                                    ;
        tTexBtn.onClick.AddListener(() => {
            if(viewMode==CentreViewMode.ReverseAudit) { OmnisyndeticTableExporter.ExportReverseAuditLatex(); return; }
            OmnisyndeticTableExporter.ExportPrintTable(
                tMode == FullTableMode.Cells ? "cells" : tMode == FullTableMode.Outgoing ? "decay" : "windings")                                                                       ;
        })                                                                                                                                                                             ;
        // The one full-manuscript export is the central EXPORT FULL DERIVATION action.
        tCsvBtn.gameObject.SetActive(false);
        tTexBtn.gameObject.SetActive(false);
        tPgLbl = AddText(tView,"",10.0f,CYAN2,FontStyles.Bold,
            new Vector2(0.700f,0.847f),new Vector2(0.985f,0.916f),TextAlignmentOptions.Right)                                                                                          ;
        var headerClip = MakeRect(tView,"Sticky column heading viewport",
            new Vector2(0.023f, 0.747f),new Vector2(0.955f,0.831f))                                                                                                                    ;
        AddImage(headerClip,Hex("151C2B")).raycastTarget=false                                                                                                                         ;
        headerClip.gameObject.AddComponent<RectMask2D>()                                                                                                                               ;
        tHead                  = MakeRect(headerClip,"Sticky column headings",Vector2.zero,Vector2.zero)                                                                               ;
        tHead.anchorMin        = tHead.anchorMax=new Vector2(0f,1f)                                                                                                                    ;
        tHead.pivot            = new Vector2(0f,1f)                                                                                                                                    ;
        tHead.anchoredPosition = Vector2.zero                                                                                                                                          ;

        var scrollHost = MakeRect(tView,"Full table scroll",new Vector2(0.018f,0.022f),new Vector2(0.982f,0.741f))                                                                     ;
        AddImage(scrollHost,Hex("0E0E17")).raycastTarget=true                                                                                                                          ;
        ts                   = scrollHost.gameObject.AddComponent<ScrollRect>()                                                                                                        ;
        ts.horizontal        = true                                                                                                                                                    ;
        ts.vertical          = true                                                                                                                                                    ;
        ts.movementType      = ScrollRect.MovementType.Clamped                                                                                                                         ;
        ts.scrollSensitivity = 35f                                                                                                                                                     ;
        ts.inertia           = true                                                                                                                                                    ;
        ts.decelerationRate  = 0.15f                                                                                                                                                   ;
        var viewport         = MakeRect(scrollHost,"Viewport",new Vector2(0.005f,0.075f),new Vector2(0.971f,0.991f))                                                                   ;
        AddImage(viewport,new Color(0f,0f,0f,0.001f)).raycastTarget=true                                                                                                               ;
        viewport.gameObject.AddComponent<RectMask2D>()                                                                                                                                 ;
        ts.viewport            = viewport                                                                                                                                              ;
        tBody                  = MakeRect(viewport,"Content",Vector2.zero,Vector2.zero)                                                                                                ;
        tBody.anchorMin        = tBody.anchorMax=new Vector2(0f,1f)                                                                                                                    ;
        tBody.pivot            = new Vector2(0f,1f)                                                                                                                                    ;
        tBody.anchoredPosition = Vector2.zero                                                                                                                                          ;
        ts.content             = tBody                                                                                                                                                 ;
        tVBar = CreateTableScrollbar(scrollHost,"Vertical table scrollbar",
            new Vector2(0.975f,0.075f),new Vector2(0.995f,0.989f),true)                                                                                                                ;
        tHBar = CreateTableScrollbar(scrollHost,"Horizontal table scrollbar",
            new Vector2(0.006f,0.012f),new Vector2(0.970f,0.062f),false)                                                                                                               ;
        ts.verticalScrollbar             = tVBar                                                                                                                                       ;
        ts.horizontalScrollbar           = tHBar                                                                                                                                       ;
        ts.verticalScrollbarVisibility   = ScrollRect.ScrollbarVisibility.Permanent                                                                                                    ;
        ts.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent                                                                                                    ;
        ts.onValueChanged.AddListener(_ => RefreshVirtualTable())                                                                                                                      ;
        tView.gameObject.SetActive(false)                                                                                                                                              ;
    }

    private void OpenTable() {
        tMode = FullTableMode.Windings                                                                                                                                                 ;
        tPage = 0                                                                                                                                                                      ;
        RebuildTableRows()                                                                                                                                                             ;
        SetCentreView(CentreViewMode.Table)                                                                                                                                            ;
    }

    private void RebuildTableRows() {
        if (null == tBody) {
            return                                                                                                                                                                     ;
        }
        ClearVirtualTableRows()                                                                                                                                                        ;
        for (int i=tBody.childCount-1;i>=0;i--) {
            Destroy(tBody.GetChild(i).gameObject)                                                                                                                                      ;
        }
        tBuilt   = false                                                                                                                                                               ;
        revBuilt = false                                                                                                                                                               ;
        BuildFullGridData()                                                                                                                                                            ;
        lastTableProbeRevision = calc != null ? calc.ProbeRevision : -1;
        EnsureTableRows()                                                                                                                                                              ;
    }

    private static string TableCellPosition(int lower, int? upper) {
        return "L" + lower + " / U" + (upper.HasValue ? upper.Value.ToString() : "none")                                                                                               ;
    }
    private static string FmtCell(int lower, int? upper) { // seven-stratum display of cell ⟨L,U⟩
        return "1 2 3 4 5 6 7  [" + lower + ".." +
            (upper.HasValue ? upper.Value.ToString() : "none") + "]"                                                                                                                   ;
    }

    // The ordered WDV census has interval predictions, not 125 measured masses.
    // At a selected radius the same live energy law gives E(lambda,Q) for each WDV.
    // Observed masses are explicitly listed only for named records whose ordered
    // depth vector matches the row; several different baryons can share one WDV.
    private static Dictionary<string,string> BuildObservedMassesByWdv() {
        var mapping = new Dictionary<string,List<string>>(StringComparer.Ordinal);
        foreach (var measured in OmnisyndeticBaryonCalculator.GetAtlasAuditRecords()) {
            if (!double.IsFinite(measured.ObservedMassMeV)) continue;
            var v = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(measured.Flavour);
            if (!v.IsComplete) continue;
            string key = "" + v.StepA + v.StepB + v.StepC;
            if (!mapping.TryGetValue(key, out var list)) {
                list = new List<string>();
                mapping.Add(key, list);
            }
            list.Add(measured.Name + ": " +
                measured.ObservedMassMeV.ToString("F6", CultureInfo.InvariantCulture));
        }
        return mapping.ToDictionary(k => k.Key, k => string.Join(" | ", k.Value));
    }

    private static string MeasuredForWdv(Dictionary<string,string> mapping, string wdv) {
        return mapping.TryGetValue(wdv, out var result) ? result : "not measured";
    }

    private static Dictionary<int,string> CurrentLiveEnergyByCharge(double lambda) {
        var data = new Dictionary<int,string>();
        if (!double.IsFinite(lambda)) return data;
        lambda = Math.Max(OmnisyndeticBaryonCalculator.Register.LambdaMin,
            Math.Min(OmnisyndeticBaryonCalculator.Register.LambdaMax, lambda));
        for (int q = -1; q <= 2; q++) {
            try {
                double phi = OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lambda,q);
                var st = OmnisyndeticBaryonCalculator.Register.State(lambda,phi);
                var energy = OmnisyndeticBaryonCalculator.Register.Energies(
                    lambda, st.ClosureDeviationMagnitude, st.C);
                data[q] = double.IsFinite(energy.ETot) ?
                    energy.ETot.ToString("F6", CultureInfo.InvariantCulture) : "unavailable";
            }
            catch (Exception) { data[q] = "unavailable"; }
        }
        return data;
    }

    private int lastTableProbeRevision = -1;
    private void RefreshLiveTableNumbers() {
        if (viewMode != CentreViewMode.Table || calc == null || !tVirt ||
            tMode == FullTableMode.Outgoing || calc.ProbeRevision == lastTableProbeRevision) return;
        lastTableProbeRevision = calc.ProbeRevision;
        BuildFullGridData(); // recalculates numbers, without destroying virtual UI rows or resetting scroll
        tFirst = -1;
        RefreshVirtualTable();
    }

    private void BuildFullGridData() {
        var observedMasses = BuildObservedMassesByWdv();
        double selectedLambda = calc != null && double.IsFinite(calc.CurrentLambda) ?
            calc.CurrentLambda : OmnisyndeticBaryonCalculator.Register.Lambda0;
        var liveEnergies = CurrentLiveEnergyByCharge(selectedLambda);
        string lambdaText = selectedLambda.ToString("F8", CultureInfo.InvariantCulture);
        gridRows.Clear()                                                                                                                                                               ;
        if (tMode == FullTableMode.Windings) {
            tHeads = new[]{"#","WDV","T/F","Q","I=−Q","FLAVOUR","SPIN COUNTS","CELL POSITIONS","STRATUM MEASURES (rad)",
                "κ INTERVALS","C INTERVALS","ENERGY (MeV)","λ SELECTED","E(λ) MODEL MeV","OBSERVED M (MeV) / NAME","E1/2 MIN","E1/2 MAX","E3/2 MIN","E3/2 MAX","SIX WITNESSES","CURVATURE K2 / K3 / K4"}                                       ;
            tWidths = new float[]{38,80,60,42,52,92,100,280,190,340,340,250,115,132,490,105,105,105,105,235,290}                                                                                   ;
            foreach(var row in OmnisyndeticTableExporter.BuildDisplayRows()) {
                string winding = row.StepVector.Replace("(","").Replace(")","").Replace(",","")                                                                                        ;
                var parsed     = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(winding)                                                                                 ;
                var returns    = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(parsed,row.Q)                                                            ;
                var kap        = new List<string>()                                                                                                                                    ;
                var coh        = new List<string>()                                                                                                                                    ;
                var cellMsrs   = new List<string>()                                                                                                                                    ; // paired stratum measures P_L and P_U
                var labels     = new List<string>()                                                                                                                                    ; // returned cell labels
                foreach(var pos in returns) {
                    labels.Add(TableCellPosition(pos.L,pos.U))                                                                                                                         ;
                    cellMsrs.Add(OmnisyndeticCompletionDecay.CellP(pos.L,pos.U))                                                                                                       ;
                    if(OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(pos.L,pos.U,row.Q,out var i)) {
                        kap.Add(OmnisyndeticCompletionDecay.Num(i.KappaMin,6)+"–"+OmnisyndeticCompletionDecay.Num(i.KappaMax,6))                                                       ;
                        coh.Add(OmnisyndeticCompletionDecay.Num(i.CMin,6)+"–"+OmnisyndeticCompletionDecay.Num(i.CMax,6))                                                               ;
                    }
                }
                gridRows.Add(new FullGridRow {Input=winding, Spin=row.GroundSpinHalf>0?0.5:1.5,
                    Values=new[]{row.Row.ToString(),winding,row.TerminalTF,row.Q.ToString(),(-row.Q).ToString(),row.OrderedFlavour,
                        row.GroundSpinHalf+" × 1/2; "+row.GroundSpinThreeHalf+" × 3/2",string.Join(" | ",labels),string.Join(" | ",cellMsrs),
                        string.Join(" | ",kap),string.Join(" | ",coh),row.Intervals,
                    lambdaText,liveEnergies.TryGetValue(row.Q,out var atLambda) ? atLambda : "unavailable",
                    MeasuredForWdv(observedMasses,winding),row.ELowerHalf,row.EUpperHalf,row.ELowerThreeHalf,row.EUpperThreeHalf,
                        row.WitnessSides,"K2="+OmnisyndeticCompletionDecay.Num(OmnisyndeticCompletionDecay.CurvatureK(2),6)+
                        " / K3="+OmnisyndeticCompletionDecay.Num(OmnisyndeticCompletionDecay.CurvatureK(3),6)+
                        " / K4="+OmnisyndeticCompletionDecay.Num(OmnisyndeticCompletionDecay.CurvatureK(4),6) }})                                                                      ;
            }
        }
        else if (tMode == FullTableMode.Cells) {
            tHeads=new[]{"#","WDV","FLAVOUR","Q","I=−Q","SPIN SIDE","CELL","STRATA","STRATUM MEASURES","WIDTH",
                "κ MIN","κ MAX","C MIN","C MAX","E MIN","E MAX","E MID","λ SELECTED","E(λ) MODEL MeV","OBSERVED M (MeV) / NAME","E IN MIN","E IN MAX","E OUT MIN","E OUT MAX",
                "λ LOWER","λ UPPER","CURVATURE K2/K3/K4"}                                                                                                                              ;
            tWidths=new float[]{42,74,85,42,50,160,85,235,180,70,130,130,130,130,120,120,120,115,132,490,120,120,120,120,195,195,240}                                                              ;
            int index=0                                                                                                                                                                ;
            foreach(var row in OmnisyndeticTableExporter.BuildDisplayRows()) {
                string winding = row.StepVector.Replace("(","").Replace(")","").Replace(",","")                                                                                        ;
                var parsed     = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(winding)                                                                                 ;
                var returns    = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(parsed,row.Q)                                                            ;
                for(int i=0;i<returns.Count;i++) {
                    var pos    = returns[i]                                                                                                                                            ;
                    bool found = OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(pos.L,pos.U,row.Q,out var x)                                                                ;
                    gridRows.Add(new FullGridRow {Input=winding,Spin=returns.Count>1&&i>0?1.5:row.GroundSpinHalf>0?0.5:1.5,
                        Values=new[]{(++index).ToString(),winding,row.OrderedFlavour,row.Q.ToString(),(-row.Q).ToString(),
                        returns.Count>1?(i==0?"J 1/2 base":"J 3/2 outward"):"shared / single",
                        TableCellPosition(pos.L,pos.U),
                        FmtCell(pos.L,pos.U),OmnisyndeticCompletionDecay.CellP(pos.L,pos.U),
                        pos.U.HasValue?(pos.U.Value-pos.L).ToString():"∅",
                        found?OmnisyndeticCompletionDecay.Num(x.KappaMin):"",found?OmnisyndeticCompletionDecay.Num(x.KappaMax):"",
                        found?OmnisyndeticCompletionDecay.Num(x.CMin):"",found?OmnisyndeticCompletionDecay.Num(x.CMax):"",
                        found?OmnisyndeticCompletionDecay.Num(x.EMin,3):"",found?OmnisyndeticCompletionDecay.Num(x.EMax,3):"",
                        found?OmnisyndeticCompletionDecay.Num((x.EMin+x.EMax)/2.0,3):"",
                    lambdaText,liveEnergies.TryGetValue(row.Q,out var atLambdaCell) ? atLambdaCell : "unavailable",
                    MeasuredForWdv(observedMasses,winding),
                    found?OmnisyndeticCompletionDecay.Num(x.EInMin,3):"",found?OmnisyndeticCompletionDecay.Num(x.EInMax,3):"",
                        found?OmnisyndeticCompletionDecay.Num(x.EOutMin,3):"",found?OmnisyndeticCompletionDecay.Num(x.EOutMax,3):"",
                        found?OmnisyndeticCompletionDecay.Num(x.LambdaLMin,6)+"…"+OmnisyndeticCompletionDecay.Num(x.LambdaLMax,6):"",
                        found?OmnisyndeticCompletionDecay.Num(x.LambdaUMin,6)+"…"+OmnisyndeticCompletionDecay.Num(x.LambdaUMax,6):"",
                        "K2="+OmnisyndeticCompletionDecay.Num(OmnisyndeticCompletionDecay.CurvatureK(2),6)+
                        " K3="+OmnisyndeticCompletionDecay.Num(OmnisyndeticCompletionDecay.CurvatureK(3),6)+
                        " K4="+OmnisyndeticCompletionDecay.Num(OmnisyndeticCompletionDecay.CurvatureK(4),6)}})                                                                         ;
                }
            }
        }
        else {
            tHeads=new[]{"#","PARENT","P CELL","P J","DAUGHTER","D CELL","D J","Qp−Qd","F + / −","ROLE FLIPS",
                "WDV COMPARISON","F/T Δ BY INDEX","U CHECK","WIDTH Δ","D1/D2 d","PARENT C BAND","DAUGHTER C BAND","P CL→D CL","P CU→D CU","C BRANCH","RULE","STRATUM RETURN"}          ;
            tWidths=new float[]{46,185,84,58,185,84,58,75,85,84,120,105,140,70,95,195,195,185,185,205,225,235}                                                                         ;
            int n=0                                                                                                                                                                    ;
            foreach(var e in OmnisyndeticCompletionDecay.Calculate().Links) {
                gridRows.Add(new FullGridRow {Input=e.Daughter.Profile,Spin=e.Daughter.Spin,
                    Values=new[]{(++n).ToString(),e.Parent.IdText,TableCellPosition(e.Parent.L,e.Parent.U),e.Parent.Spin==0.5?"1/2":"3/2",
                        e.Daughter.IdText,TableCellPosition(e.Daughter.L,e.Daughter.U),e.Daughter.Spin==0.5?"1/2":"3/2",e.ChargeOut.ToString(),e.FGain+" / "+e.FLoss,
                        e.RoleChanges.ToString(),e.Witness,e.SignedDifference,e.UStatus,
                        e.WidthComparable?e.WidthChange.ToString():"U=∅",e.DDistance<0?"U=∅":e.DDistance.ToString(),
                        e.Parent.HasInterval?OmnisyndeticCompletionDecay.Num(e.Parent.CMin,6)+"…"+OmnisyndeticCompletionDecay.Num(e.Parent.CMax,6):"",
                        e.Daughter.HasInterval?OmnisyndeticCompletionDecay.Num(e.Daughter.CMin,6)+"…"+OmnisyndeticCompletionDecay.Num(e.Daughter.CMax,6):"",
                        OmnisyndeticCompletionDecay.Num(e.Parent.CL,6)+" → "+OmnisyndeticCompletionDecay.Num(e.Daughter.CL,6),
                        OmnisyndeticCompletionDecay.Num(e.Parent.CU,6)+" → "+OmnisyndeticCompletionDecay.Num(e.Daughter.CU,6),
                        e.CStatus,e.Operation,TableCellPosition(e.Parent.L,e.Parent.U)+" > "+TableCellPosition(e.Daughter.L,e.Daughter.U)}})                                           ;
            }
        }
        if(tTitle!=null)tTitle.text=tMode==FullTableMode.Windings?"125 WDVs · COMPLETE CLASSIFIER":
            tMode==FullTableMode.Cells?"ALL RETURNED CELLS · κ / C / STRATA":"ALL PRELIMINARY BARYON-DAUGHTER PATHS"                                                                   ;
        if(tDesc!=null)tDesc.text=tMode==FullTableMode.Outgoing?
            "HYPOTHESIS · daughter candidates, not confirmed channels; all rows export":
            tMode==FullTableMode.Windings?
            "125 WDVs · E(λ) is evaluated live at the displayed radius; observations remain separate":
            "C/κ below are CELL INTERVALS; selected λ gives a separate LIVE evaluation"                                                                                                ;
        if(aDtlBtn!=null)aDtlBtn.GetComponentInChildren<TextMeshProUGUI>().text=
            tMode==FullTableMode.Windings?"VIEW CELLS":tMode==FullTableMode.Cells?"VIEW DECAY":"VIEW WDVs"                                                                             ;
        if(tCsvBtn!=null) {
            tCsvBtn.GetComponentInChildren<TextMeshProUGUI>().text="CSV ALL"                                                                                                           ;
        }
        if(tTexBtn!=null) {
            tTexBtn.GetComponentInChildren<TextMeshProUGUI>().text="PRINT ALL"                                                                                                         ;
        }
    }
    private Scrollbar CreateTableScrollbar(RectTransform parent,string name,
        Vector2 min,Vector2 max,bool vertical) {
        var track = MakeRect(parent,name,min,max)                                                                                                                                      ;
        AddImage(track,Hex("101726")).raycastTarget = true                                                                                                                             ;
        var sliding               = MakeRect(track,"Sliding area",new Vector2(0.04f,0.04f),new Vector2(0.96f,0.96f))                                                                   ;
        var handle                = MakeRect(sliding,"Handle",Vector2.zero,Vector2.one)                                                                                                ;
        var handleImage           = AddImage(handle,Hex("AAA5D2"))                                                                                                                     ;
        handleImage.sprite        = idleSpr                                                                                                                                            ;
        handleImage.type          = Image.Type.Sliced                                                                                                                                  ;
        handleImage.raycastTarget = true                                                                                                                                               ;
        var bar                   = track.gameObject.AddComponent<Scrollbar>()                                                                                                         ;
        bar.targetGraphic         = handleImage                                                                                                                                        ;
        bar.handleRect            = handle                                                                                                                                             ;
        bar.direction             = vertical ? Scrollbar.Direction.BottomToTop : Scrollbar.Direction.LeftToRight                                                                       ;
        bar.size                  = 0.18f                                                                                                                                              ;
        var colours               = bar.colors                                                                                                                                         ;
        colours.normalColor       = Color.white                                                                                                                                        ;
        colours.highlightedColor  = Hex("DCD5F5")                                                                                                                                      ;
        colours.pressedColor      = Hex("CAC2E8")                                                                                                                                      ;
        colours.disabledColor     = Hex("52586D")                                                                                                                                      ;
        bar.colors                = colours                                                                                                                                            ;
        return bar                                                                                                                                                                     ;
    }

    private void ClearVirtualTableRows() {
        tVirt  = false                                                                                                                                                                 ;
        tFirst = -1                                                                                                                                                                    ;
        tRows.Clear()                                                                                                                                                                  ;
        if (tHead != null)
            for(int i=tHead.childCount-1;i>=0;i--) {
                Destroy(tHead.GetChild(i).gameObject)                                                                                                                                  ;
            }
    }

    private void EnsureTableRows() {
        if (tBuilt || tBody == null) {
            return                                                                                                                                                                     ;
        }
        ClearVirtualTableRows()                                                                                                                                                        ;
        tPage=0                                                                                                                                                                        ;
        if(tPgLbl!=null) {
            tPgLbl.text=gridRows.Count+" ROWS  /  SCROLL"                                                                                                                              ;
        }
        float fullWidth=0f                                                                                                                                                             ;
        foreach(float w in tWidths) {
            fullWidth+=w                                                                                                                                                               ;
        }
        tBody.sizeDelta=new Vector2(fullWidth,Mathf.Max(tVRH,gridRows.Count*tVRH))                                                                                                     ;
        if(tHead!=null) {
            tHead.sizeDelta = new Vector2(fullWidth,tVRH)                                                                                                                              ;
            float offset    = 0f                                                                                                                                                       ;
            for(int c=0;c<tHeads.Length;c++) {
                AddTableCell(tHead,tHeads[c],offset,tWidths[c],
                    tVRH,CYAN2,true)                                                                                                                                                   ;
                offset+=tWidths[c]                                                                                                                                                     ;
            }
        }
        for(int i=0;i<18;i++) {
            tRows.Add(CreateVirtualTableRow(fullWidth))                                                                                                                                ;
        }
        tVirt                           = true                                                                                                                                         ;
        ts.horizontalNormalizedPosition = 0f                                                                                                                                           ;
        ts.verticalNormalizedPosition   = 1f                                                                                                                                           ;
        tFirst                          = -1                                                                                                                                           ;
        RefreshVirtualTable()                                                                                                                                                          ;
        tBuilt=true                                                                                                                                                                    ;
    }

    private TVRow CreateVirtualTableRow(float fullWidth) {
        var item                 = new TVRow()                                                                                                                                         ;
        var rt                   = MakeRect(tBody,"Recycled table row",Vector2.zero,Vector2.zero)                                                                                      ;
        rt.anchorMin             = rt.anchorMax=new Vector2(0f,1f)                                                                                                                     ;
        rt.pivot                 = new Vector2(0f,1f)                                                                                                                                  ;
        rt.anchoredPosition      = Vector2.zero                                                                                                                                        ;
        rt.sizeDelta             = new Vector2(fullWidth,tVRH)                                                                                                                         ;
        var image                = AddImage(rt,Hex("0C111C"))                                                                                                                          ;
        image.raycastTarget      = true                                                                                                                                                ;
        var btn                  = rt.gameObject.AddComponent<Button>()                                                                                                                ;
        btn.targetGraphic        = image                                                                                                                                               ;
        var colours              = btn.colors                                                                                                                                          ;
        colours.normalColor      = Color.white                                                                                                                                         ;
        colours.highlightedColor = Hex("9AAACA")                                                                                                                                       ;
        colours.pressedColor     = Hex("707F9B")                                                                                                                                       ;
        btn.colors               = colours                                                                                                                                             ;
        item.Root                = rt                                                                                                                                                  ;
        item.Background          = image                                                                                                                                               ;
        item.Cells               = new TextMeshProUGUI[tHeads.Length]                                                                                                                  ;
        btn.onClick.AddListener(()=>{
            int index=item.Index                                                                                                                                                       ;
            if(index>=0 && index<gridRows.Count) {
                SelectGridRow(gridRows[index])                                                                                                                                         ;
            }
        })                                                                                                                                                                             ;
        float offset=0f                                                                                                                                                                ;
        for(int c=0;c<item.Cells.Length;c++) {
            var labelRt              = MakeRect(rt,"Value "+c,Vector2.zero,Vector2.zero)                                                                                               ;
            labelRt.anchorMin        = labelRt.anchorMax=new Vector2(0f,.5f)                                                                                                           ;
            labelRt.pivot            = new Vector2(0f,.5f)                                                                                                                             ;
            labelRt.anchoredPosition = new Vector2(offset+5f,0f)                                                                                                                       ;
            labelRt.sizeDelta        = new Vector2(tWidths[c]-10f,tVRH)                                                                                                                ;
            var label                = labelRt.gameObject.AddComponent<TextMeshProUGUI>()                                                                                              ;
            if(font!=null) {
                label.font=font                                                                                                                                                        ;
            }
            label.fontSize           = 11.7f                                                                                                                                           ;
            label.fontSizeMin        = 10.6f                                                                                                                                           ;
            label.fontSizeMax        = 11.7f                                                                                                                                           ;
            label.enableAutoSizing   = true                                                                                                                                            ;
            label.enableWordWrapping = false                                                                                                                                           ;
            label.color=c==1||c==4?CYAN2:c==6||c==12?GOLD2:TEXT                                                                                                                        ;
            label.alignment     = TextAlignmentOptions.MidlineLeft                                                                                                                     ;
            label.overflowMode  = TextOverflowModes.Ellipsis                                                                                                                           ;
            label.raycastTarget = false                                                                                                                                                ;
            label.richText      = false                                                                                                                                                ;
            item.Cells[c]       = label                                                                                                                                                ;
            offset+=tWidths[c]                                                                                                                                                         ;
        }
        rt.gameObject.SetActive(false)                                                                                                                                                 ;
        return item                                                                                                                                                                    ;
    }

    private void RefreshVirtualTable() {
        if(!tVirt || tBody==null || ts==null ||
           ts.viewport==null || viewMode!=CentreViewMode.Table) return                                                                                                                 ;
        if(tHead!=null) {
            Vector2 h              = tHead.anchoredPosition                                                                                                                            ;
            h.x                    = tBody.anchoredPosition.x                                                                                                                          ;
            tHead.anchoredPosition = h                                                                                                                                                 ;
        }
        float viewHeight=ts.viewport.rect.height                                                                                                                                       ;
        int wanted=Mathf.Clamp(Mathf.CeilToInt(viewHeight/tVRH)+4,
            14,35)                                                                                                                                                                     ;
        float width=tBody.sizeDelta.x                                                                                                                                                  ;
        while(tRows.Count<wanted) {
            tRows.Add(CreateVirtualTableRow(width))                                                                                                                                    ;
        }
        int first = Mathf.Max(0,Mathf.FloorToInt(Mathf.Max(0f,tBody.anchoredPosition.y)/tVRH)-1)                                                                                       ;
        first     = Mathf.Min(first,Mathf.Max(0,gridRows.Count-1))                                                                                                                     ;
        if(first==tFirst) {
            return                                                                                                                                                                     ;
        }
        tFirst=first                                                                                                                                                                   ;
        for(int i=0;i<tRows.Count;i++) {
            var row   = tRows[i]                                                                                                                                                       ;
            int index = first+i                                                                                                                                                        ;
            bool show = i<wanted && index<gridRows.Count                                                                                                                               ;
            row.Root.gameObject.SetActive(show)                                                                                                                                        ;
            if(!show){row.Index=-1;continue;}
            row.Index                 = index                                                                                                                                          ;
            row.Root.anchoredPosition = new Vector2(0f,-index*tVRH)                                                                                                                    ;
            row.Background.color=index%2==0?Hex("0C111C"):Hex("121725")                                                                                                                ;
            var values=gridRows[index].Values                                                                                                                                          ;
            for(int c=0;c<row.Cells.Length;c++) {
                row.Cells[c].text=c<values.Length?TableReadableText(values[c]):""                                                                                                      ;
            }
        }
    }

    private void SelectGridRow(FullGridRow row) {
        if(calc==null || flavIn==null || string.IsNullOrEmpty(row.Input)) {
            return                                                                                                                                                                     ;
        }
        if(spinDD!=null) {
            int idx=0                                                                                                                                                                  ;
            for(int i=0;i<spinDD.options.Count;i++)
                if(row.Spin>1.0 && spinDD.options[i].text.Contains("3/2")) {idx=i;break;}
            spinDD.SetValueWithoutNotify(idx)                                                                                                                                          ;
            spinDD.RefreshShownValue()                                                                                                                                                 ;
        }
        flavIn.SetTextWithoutNotify(row.Input)                                                                                                                                         ;
        calc.DashboardFlavourEndEdit(row.Input)                                                                                                                                        ;
        SetCentreView(CentreViewMode.Register)                                                                                                                                         ;
    }

    private static string TableReadableText(string value) {
        if (string.IsNullOrEmpty(value)) {
            return ""                                                                                                                                                                  ;
        }
        return value.Replace("⟨", "[").Replace("⟩", "]")
            .Replace("∅", "none").Replace("◆", "*").Replace("●", "o")
            .Replace("→", ">").Replace("−", "-")                                                                                                                                       ;
    }

    private void AddTableCell(RectTransform parent, string value, float x, float width, float rowHeight, Color colour, bool header) {
        var rt              = MakeRect(parent, "Cell", Vector2.zero, Vector2.zero)                                                                                                     ;
        rt.anchorMin        = rt.anchorMax = new Vector2(0f, 0.5f)                                                                                                                     ;
        rt.pivot            = new Vector2(0f, 0.5f)                                                                                                                                    ;
        rt.anchoredPosition = new Vector2(x + 4f, 0f)                                                                                                                                  ;
        rt.sizeDelta        = new Vector2(width - 8f, rowHeight)                                                                                                                       ;

        var cell = rt.gameObject.AddComponent<TextMeshProUGUI>()                                                                                                                       ;
        if (null != font) {
            cell.font = font                                                                                                                                                           ;
        }
        cell.text               = TableReadableText(value)                                                                                                                             ;
        cell.fontSize           = header ? 11.0f : 11.7f                                                                                                                               ;
        cell.enableAutoSizing   = false                                                                                                                                                ;
        cell.color              = colour                                                                                                                                               ;
        cell.fontStyle          = header ? FontStyles.Bold : FontStyles.Normal                                                                                                         ;
        cell.alignment          = TextAlignmentOptions.MidlineLeft                                                                                                                     ;
        cell.enableWordWrapping = false                                                                                                                                                ;
        cell.richText           = false                                                                                                                                                ;
        cell.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                           ;
        cell.raycastTarget      = false                                                                                                                                                ;
    }

    #endregion

    #region Analytic panels and result cards
    private void BuildAnalysis() {
        grCard         = CreatePanel(aPanel, "Radial-energy image", new Vector2(0.010f, 0.035f), new Vector2(0.408f, 0.800f), CARD)                                                    ;
        qCard          = CreatePanel(aPanel, "Charge", new Vector2(0.418f, 0.035f), new Vector2(0.598f, 0.820f), CARD)                                                                 ;
        nCard          = CreatePanel(aPanel, "Multiplicity", new Vector2(0.608f, 0.035f), new Vector2(0.753f, 0.820f), CARD)                                                           ;
        strtmCard      = CreatePanel(aPanel, "Returned pair", new Vector2(0.763f, 0.035f), new Vector2(0.990f, 0.820f), CARD)                                                          ;
        var chargeCard = qCard                                                                                                                                                         ;
        var multCard   = nCard                                                                                                                                                         ;

        AddText(grCard, "RADIAL ENERGY", 11.9f, PURPLE, FontStyles.Bold, new Vector2(0.04f, 0.805f), new Vector2(0.96f, 0.957f), TextAlignmentOptions.Left, 0.9f)                      ;
        var graphRT               = MakeRect(grCard, "Graph", new Vector2(0.05f, 0.35f), new Vector2(0.95f, 0.79f))                                                                    ;
        intGraphImg               = graphRT.gameObject.AddComponent<RawImage>()                                                                                                        ;
        intGraphImg.raycastTarget = false                                                                                                                                              ;
        intGraphTex               = new Texture2D(GraphTexW, GraphTexH, TextureFormat.RGBA32, false, false)                                                                            ;
        intGraphTex.filterMode    = FilterMode.Bilinear                                                                                                                                ;
        intGraphTex.wrapMode      = TextureWrapMode.Clamp                                                                                                                              ;
        intGraphImg.texture       = intGraphTex                                                                                                                                        ;
        grProbe                   = CreateGlowDot(graphRT, PROBE, 11f)                                                                                                                 ;
        grTwin                    = CreateGlowDot(graphRT, CYAN2, 10f)                                                                                                                 ;
        grSummary = AddText(grCard, "--", 9.8f, MUTED, FontStyles.Normal,
            new Vector2(.05f,.226f),new Vector2(.95f,.345f),TextAlignmentOptions.Left)                                                                                                 ;
        grSummary.enableAutoSizing   = true                                                                                                                                            ;
        grSummary.fontSizeMin        = 9.2f                                                                                                                                            ;
        grSummary.fontSizeMax        = 9.8f                                                                                                                                            ;
        grSummary.enableWordWrapping = false                                                                                                                                           ;
        grSummary.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                      ;

        eProbeSl = CreateSlider(grCard, new Vector2(0.07f, 0.105f), new Vector2(0.93f, 0.205f), 0, 1, 0.5, GOLD2)                                                                      ;
        eMid     = CreateGlowDot(grCard, PURPLE, 9f)                                                                                                                                   ;
        AddText(grCard, "E_c", 7.8f, PURPLE, FontStyles.Bold, new Vector2(0.45f, 0.205f), new Vector2(0.55f, 0.275f), TextAlignmentOptions.Center)                                     ;
        eMinTxt = AddText(grCard, "--", 8.4f, MUTED, FontStyles.Normal, new Vector2(0.04f, 0.012f), new Vector2(0.33f, 0.095f), TextAlignmentOptions.Left)                             ;
        eNowTxt = AddText(grCard, "--", 8.8f, GOLD2, FontStyles.Bold, new Vector2(0.31f, 0.012f), new Vector2(0.69f, 0.095f), TextAlignmentOptions.Center)                             ;
        eMaxTxt = AddText(grCard, "--", 8.4f, MUTED, FontStyles.Normal, new Vector2(0.67f, 0.012f), new Vector2(0.96f, 0.095f), TextAlignmentOptions.Right)                            ;

        AddText(chargeCard, "BOOLEAN / CHARGE", 9.6f, PURPLE, FontStyles.Bold, new Vector2(0.06f, 0.84f), new Vector2(0.96f, 0.98f), TextAlignmentOptions.Left, 0.25f)                 ;
        qBoolTxt = AddText(chargeCard, "T/F: --", 12f, CYAN2, FontStyles.Bold, new Vector2(0.04f, 0.54f), new Vector2(0.96f, 0.83f), TextAlignmentOptions.Center)                      ;
        qAsmTxt = AddText(chargeCard, "--", 11.8f, TEXT, FontStyles.Bold, new Vector2(0.04f, 0.27f), new Vector2(0.96f, 0.56f), TextAlignmentOptions.Center)                           ;
        qTotalTxt = AddText(chargeCard, "Q = --", 14.5f, GOLD2, FontStyles.Bold, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.28f), TextAlignmentOptions.Center)                    ;
        qBoolTxt.enableAutoSizing    = true                                                                                                                                            ;
        qBoolTxt.fontSizeMin         = 8.0f                                                                                                                                            ;
        qBoolTxt.fontSizeMax         = 12.0f                                                                                                                                           ;
        qAsmTxt.enableAutoSizing     = true                                                                                                                                            ;
        qAsmTxt.fontSizeMin          = 7.7f                                                                                                                                            ;
        qAsmTxt.fontSizeMax          = 11.8f                                                                                                                                           ;
        qTotalTxt.enableAutoSizing   = true                                                                                                                                            ;
        qTotalTxt.fontSizeMin        = 10.2f                                                                                                                                           ;
        qTotalTxt.fontSizeMax        = 13.7f                                                                                                                                           ;
        qTotalTxt.enableWordWrapping = false                                                                                                                                           ;
        qTotalTxt.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                      ;

        AddText(multCard, "n1–n5", 10.7f, PURPLE, FontStyles.Bold, new Vector2(0.08f, 0.82f), new Vector2(0.92f, 0.98f), TextAlignmentOptions.Left)                                    ;
        Color[] barCols = { MAGENTA, VIOLET, PURPLE, CYAN, Hex("8CE3EE") }                                                                                                             ;
        for (int i = 0; i < 5; i++) {
            float x0 = 0.08f + i * 0.18f                                                                                                                                               ;
            var bg   = MakeRect(multCard, "bar bg " + i, new Vector2(x0, 0.22f), new Vector2(x0 + 0.11f, 0.73f))                                                                       ;
            AddImage(bg, Hex("1B2230"))                                                                                                                                                ;
            var bar = MakeRect(multCard, "bar " + i, new Vector2(x0, 0.22f), new Vector2(x0 + 0.11f, 0.22f))                                                                           ;
            AddImage(bar, barCols[i])                                                                                                                                                  ;
            multiplicityBars[i] = bar                                                                                                                                                  ;
            multiplicityValues[i] = AddText(multCard, "0", 10f, TEXT, FontStyles.Bold, new Vector2(x0 - 0.015f, 0.73f), new Vector2(x0 + 0.125f, 0.83f), TextAlignmentOptions.Center)  ;
            AddText(multCard, "n" + (i + 1), 8f, MUTED, FontStyles.Normal, new Vector2(x0 - 0.015f, 0.08f), new Vector2(x0 + 0.125f, 0.20f), TextAlignmentOptions.Center)              ;
        }

        AddText(strtmCard, "CELL POSITIONS", 10.7f, PURPLE, FontStyles.Bold,
            new Vector2(0.06f, 0.82f), new Vector2(0.94f, 0.98f), TextAlignmentOptions.Left, 0.5f)                                                                                     ;
        cellLink=MakeRect(strtmCard,"Visible lower–upper stratum link",
            new Vector2(.09f,.55f),new Vector2(.225f,.575f))                                                                                                                           ;
        AddImage(cellLink,new Color(VIOLET.r,VIOLET.g,VIOLET.b,.64f)).raycastTarget=false                                                                                              ;
        for (int i = 0; i < 7; i++) {
            float x      = 0.09f + i * 0.135f                                                                                                                                          ;
            strtmDots[i] = CreateGlowDot(strtmCard, Hex("273144"), 12f)                                                                                                                ;
            strtmImgs[i] = strtmDots[i].GetComponent<Image>()                                                                                                                          ;
            SetAnchor(strtmDots[i], new Vector2(x, 0.56f), 12f, 12f)                                                                                                                   ;
            AddText(strtmCard, (i + 1).ToString(), 8.2f, TEXT, FontStyles.Normal, new Vector2(x - 0.045f, 0.63f), new Vector2(x + 0.045f, 0.73f), TextAlignmentOptions.Center)         ;
        }
        AddText(strtmCard, "LOWER  /  UPPER", 9.0f, MUTED, FontStyles.Bold,
            new Vector2(0.05f, 0.35f), new Vector2(0.95f, 0.49f), TextAlignmentOptions.Center)                                                                                         ;
        strtmSum = AddText(strtmCard, "--", 11.2f, TEXT, FontStyles.Bold,
            new Vector2(0.04f, 0.055f), new Vector2(0.96f, 0.34f), TextAlignmentOptions.Center)                                                                                        ;
        strtmSum.enableAutoSizing   = true                                                                                                                                             ;
        strtmSum.fontSizeMin        = 10.0f                                                                                                                                            ;
        strtmSum.fontSizeMax        = 12.0f                                                                                                                                            ;
        strtmSum.enableWordWrapping = false                                                                                                                                            ;
        strtmSum.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                       ;
        BuildAnalysisInteractivity()                                                                                                                                                   ;
    }

    private void BuildRightPanel() {
        AddText(rPanel, "RESULTS", 19.5f, TEXT, FontStyles.Bold,
            new Vector2(0.045f, 0.946f), new Vector2(0.955f, 0.989f), TextAlignmentOptions.Left, 0.6f)                                                                                 ;
        resOvrBtn = CreateButton(rPanel, "OVERVIEW",
            new Vector2(0.045f, 0.900f), new Vector2(0.493f, 0.946f), false)                                                                                                           ;
        resDtlBtn = CreateButton(rPanel, "DETAILS",
            new Vector2(0.507f, 0.900f), new Vector2(0.955f, 0.946f), true)                                                                                                            ;
        resOvrBtn.onClick.AddListener(() => ShowResultDetails(false))                                                                                                                  ;
        resDtlBtn.onClick.AddListener(() => ShowResultDetails(true))                                                                                                                   ;

        hdrMtr = CreatePanel(rPanel, "Key returned values",
            new Vector2(0.045f, 0.822f), new Vector2(0.955f, 0.888f), CARD2)                                                                                                           ;
        mtrQ = AddMetricCell(hdrMtr, "CHARGE", "--", 0)                                                                                                                                ;
        mtrJ = AddMetricCell(hdrMtr, "SPIN", "--", 1)                                                                                                                                  ;
        mtrE = AddMetricCell(hdrMtr, "E LIVE", "--", 2)                                                                                                                                ;
        mtrC = AddMetricCell(hdrMtr, "C LIVE", "--", 3)                                                                                                                                ;

        inputBody    = BuildInfoCard(rPanel, "INPUTS", 0.723f, 0.888f, 12.1f)                                                                                                          ;
        finiteBody   = BuildInfoCard(rPanel, "WITNESS RETURN", 0.470f, 0.707f, 11.5f)                                                                                                  ;
        positionBody = BuildInfoCard(rPanel, "RETURNED CELL", 0.634f, 0.812f, 12.0f)                                                                                                   ;
        var cellCard = positionBody.transform.parent as RectTransform                                                                                                                  ;
        Place(positionBody.rectTransform,new Vector2(.067f,.075f),new Vector2(.933f,.350f))                                                                                            ;
        AddText(cellCard,"LOWER",9.0f,MUTED,FontStyles.Bold,
            new Vector2(.075f,.650f),new Vector2(.480f,.758f),TextAlignmentOptions.Center)                                                                                             ;
        AddText(cellCard,"UPPER",9.0f,MUTED,FontStyles.Bold,
            new Vector2(.520f,.650f),new Vector2(.925f,.758f),TextAlignmentOptions.Center)                                                                                             ;
        var split=MakeRect(cellCard,"Stratum pair separator",
            new Vector2(.499f,.425f),new Vector2(.501f,.726f))                                                                                                                         ;
        AddImage(split,new Color(PURPLE.r,PURPLE.g,PURPLE.b,.27f)).raycastTarget=false                                                                                                 ;
        cellLTxt=AddText(cellCard,"—",31f,MAGENTA,FontStyles.Bold,
            new Vector2(.075f,.366f),new Vector2(.480f,.665f),TextAlignmentOptions.Center)                                                                                             ;
        cellUTxt=AddText(cellCard,"—",31f,CYAN2,FontStyles.Bold,
            new Vector2(.520f,.366f),new Vector2(.925f,.665f),TextAlignmentOptions.Center)                                                                                             ;
        foreach(var number in new[]{cellLTxt,cellUTxt}) {
            number.enableAutoSizing   = true                                                                                                                                           ;
            number.fontSizeMin        = 19f                                                                                                                                            ;
            number.fontSizeMax        = 31f                                                                                                                                            ;
            number.enableWordWrapping = false                                                                                                                                          ;
        }
        liftBody     = BuildInfoCard(rPanel, "SPIN PARTNERS", 0.110f, 0.222f, 11.5f)                                                                                                   ;
        intervalBody = BuildInfoCard(rPanel, "ENERGY BAND / MIDPOINT", 0.438f, 0.620f, 12.6f)                                                                                          ;
        probeBody    = BuildInfoCard(rPanel, "LIVE C / CELL C", 0.228f, 0.425f, 12.2f)                                                                                                 ;
        spinCard = CreatePanel(rPanel, "Partner summary",
            new Vector2(.045f, .106f), new Vector2(.955f, .191f), CARD)                                                                                                                ;
        AddText(spinCard, "PARTNER RETURN", 10.8f, MAGENTA, FontStyles.Bold,
            new Vector2(.055f, .54f), new Vector2(.945f, .95f), TextAlignmentOptions.Left, .5f)                                                                                        ;
        spinTxt = AddText(spinCard, "--", 12.2f, TEXT, FontStyles.Bold,
            new Vector2(.055f, .08f), new Vector2(.945f, .56f), TextAlignmentOptions.Left)                                                                                             ;
        spinTxt.enableAutoSizing = true                                                                                                                                                ;
        spinTxt.fontSizeMin      = 10f                                                                                                                                                 ;
        spinTxt.fontSizeMax      = 12.2f                                                                                                                                               ;

        statusCard = CreatePanel(rPanel, "Status",
            new Vector2(0.045f, 0.020f), new Vector2(0.955f, 0.095f), Hex("102D2D"))                                                                                                   ;

        statusBody = AddText(statusCard, "CLASSIFIER", 10.4f, GREEN, FontStyles.Bold,
            Vector2.zero, Vector2.one, TextAlignmentOptions.Center, 0.4f)                                                                                                              ;
        ShowResultDetails(false)                                                                                                                                                       ;
    }

    private TextMeshProUGUI AddMetricCell(RectTransform parent, string label, string value, int index) {
        float left  = index * .25f                                                                                                                                                     ;
        float right = left + .25f                                                                                                                                                      ;
        if (index != 0) {
            var separator       = MakeRect(parent, "Metric divider", new Vector2(left, .18f), new Vector2(left, .82f))                                                                 ;
            separator.sizeDelta = new Vector2(1f, 0f)                                                                                                                                  ;
            AddImage(separator, new Color(PURPLE.r, PURPLE.g, PURPLE.b, .25f))                                                                                                         ;
        }
        AddText(parent, label, 8.7f, MUTED, FontStyles.Bold,
            new Vector2(left + .01f, .55f), new Vector2(right - .01f, .95f), TextAlignmentOptions.Center, .45f)                                                                        ;
        var readout = AddText(parent, value, 13.2f,
            index == 0 ? GOLD2 : index == 2 ? TEXT : CYAN2,
            FontStyles.Bold, new Vector2(left + .008f, .08f),
            new Vector2(right - .008f, .55f), TextAlignmentOptions.Center)                                                                                                             ;
        readout.enableAutoSizing   = true                                                                                                                                              ;
        readout.fontSizeMin        = 10.3f                                                                                                                                             ;
        readout.fontSizeMax        = 13.2f                                                                                                                                             ;
        readout.enableWordWrapping = false                                                                                                                                             ;
        return readout                                                                                                                                                                 ;
    }

    private void UpdateHeadlineMetrics() {
        if (calc == null) {
            return                                                                                                                                                                     ;
        }
        if (mtrQ != null) {
            mtrQ.text = Signed(calc.CurrentQ)                                                                                                                                          ;
        }
        if (mtrJ != null) mtrJ.text = spinDD != null && spinDD.options.Count > 0
            ? spinDD.options[spinDD.value].text : "--"                                                                                                                                 ;
        if (mtrE != null) {
            mtrE.text = F(calc.CurrentETot, 1)                                                                                                                                         ;
        }
        if (mtrC != null) {
            mtrC.text = F(calc.CurrentC, 4)                                                                                                                                            ;
        }
        if (spinTxt != null) spinTxt.text = calc.CurrentRadialScanGap
            ? "No partner return at this λ"
            : liftReady ? "Upper J=3/2 lift available" : "No separate upper lift"                                                                                                      ;
    }

    private static RectTransform InfoParent(TextMeshProUGUI t) {
        return t == null ? null : t.transform.parent as RectTransform                                                                                                                  ;
    }

    private void ShowResultDetails(bool showDetails) {
        resDtlOn      = showDetails                                                                                                                                                    ;
        var inputs    = InfoParent(inputBody)                                                                                                                                          ;
        var witness   = InfoParent(finiteBody)                                                                                                                                         ;
        var position  = InfoParent(positionBody)                                                                                                                                       ;
        var spin      = InfoParent(liftBody)                                                                                                                                           ;
        var energy    = InfoParent(intervalBody)                                                                                                                                       ;
        var coherence = InfoParent(probeBody)                                                                                                                                          ;
        if (hdrMtr != null) {
            hdrMtr.gameObject.SetActive(!showDetails)                                                                                                                                  ;
        }
        if (spinCard != null) {
            spinCard.gameObject.SetActive(!showDetails)                                                                                                                                ;
        }
        if (inputs != null) {
            inputs.gameObject.SetActive(showDetails)                                                                                                                                   ;
        }
        if (witness != null) {
            witness.gameObject.SetActive(showDetails)                                                                                                                                  ;
        }
        if (position != null) {
            position.gameObject.SetActive(!showDetails)                                                                                                                                ;
        }
        if (energy != null) {
            energy.gameObject.SetActive(!showDetails)                                                                                                                                  ;
        }
        if (spin != null) {
            spin.gameObject.SetActive(showDetails)                                                                                                                                     ;
        }
        if (coherence != null) {
            Place(coherence,
                showDetails ? new Vector2(.045f, .111f) : new Vector2(.045f, .204f),
                showDetails ? new Vector2(.955f, .254f) : new Vector2(.955f, .426f))                                                                                                   ;
        }
        if (spin != null && showDetails) {
            Place(spin, new Vector2(.045f, .270f), new Vector2(.955f, .454f))                                                                                                          ;
        }
        SetPillSelection(resOvrBtn, !showDetails)                                                                                                                                      ;
        SetPillSelection(resDtlBtn, showDetails)                                                                                                                                       ;
        if (built && calc!=null) {
            UpdateLiveReadouts()                                                                                                                                                       ;
        }
    }

    private void SetPillSelection(Button btn, bool selected) {
        if (btn == null || btn.targetGraphic == null) {
            return                                                                                                                                                                     ;
        }
        var surface = btn.targetGraphic as Image                                                                                                                                       ;
        if (surface != null) {
            surface.sprite = selected ? activeSpr : idleSpr                                                                                                                            ;
            surface.type   = Image.Type.Sliced                                                                                                                                         ;
            surface.color  = Color.white                                                                                                                                               ;
        }
        var activeRim = btn.GetComponent<Outline>()                                                                                                                                    ;
        if(activeRim!=null) {
            activeRim.enabled=false                                                                                                                                                    ;
        }
        var label = btn.GetComponentInChildren<TextMeshProUGUI>()                                                                                                                      ;
        if (label != null) {
            label.color = selected ? Hex("22182D") : Hex("E4E7EF")                                                                                                                     ;
        }
    }


    #endregion

    #region Input binding and live state
    private void BindCalculatorToDashboardControls() {
        if (null == calc) {
            return                                                                                                                                                                     ;
        }
        if (null != flavIn) {
            calc.flavourOrStepsInput = flavIn                                                                                                                                          ;
        }
        if (null != qIn) {
            calc.chargeInput = qIn                                                                                                                                                     ;
        }
        if (null != spinDD) {
            calc.spinDropdown = spinDD                                                                                                                                                 ;
        }
        if (null != lamAxisSl) {
            calc.lambdaProbeSlider = lamAxisSl                                                                                                                                         ;
        }
        calc.LambdaProbeExternallyBound       = true                                                                                                                                   ;
        calc.DashboardControlsExternallyBound = true                                                                                                                                   ;
        if (null != baryDD) {
            calc.baryonDropdown = baryDD                                                                                                                                               ;
        }
        calc.autoCreateBaryonDropdown = false                                                                                                                                          ;
        calc.PrepareDashboardControls()                                                                                                                                                ;

        if (null != flavIn) {
            flavIn.onValueChanged.AddListener(calc.DashboardFlavourValueChanged)                                                                                                       ;
            flavIn.onSubmit.AddListener(calc.DashboardFlavourSubmit)                                                                                                                   ;
            flavIn.onEndEdit.AddListener(calc.DashboardFlavourEndEdit)                                                                                                                 ;
        }
        if (null != qIn) {
            qIn.onEndEdit.AddListener(calc.DashboardChargeEndEdit)                                                                                                                     ;
        }
        if (null != spinDD) {
            spinDD.onValueChanged.AddListener(calc.DashboardSpinChanged)                                                                                                               ;
        }
        if (null != baryDD) {
            baryDD.onValueChanged.AddListener(calc.DashboardBaryonPresetChanged)                                                                                                       ;
        }

        if (null != lamSl) {
            lamSl.onValueChanged.AddListener(v => {
                if (syncLam) {
                    return                                                                                                                                                             ;
                }
                syncLam = true                                                                                                                                                         ;
                if (null != lamAxisSl) {
                    lamAxisSl.SetValueWithoutNotify(v)                                                                                                                                 ;
                }
                calc.QueueProbeLambdaFromUI(v)                                                                                                                                         ;
                syncLam = false                                                                                                                                                        ;
            })                                                                                                                                                                         ;
        }
        if (null != lamAxisSl) {
            lamAxisSl.onValueChanged.AddListener(v => {
                if (syncLam) {
                    return                                                                                                                                                             ;
                }
                syncLam = true                                                                                                                                                         ;
                if (null != lamSl) {
                    lamSl.SetValueWithoutNotify(v)                                                                                                                                     ;
                }
                calc.QueueProbeLambdaFromUI(v)                                                                                                                                         ;
                syncLam = false                                                                                                                                                        ;
            })                                                                                                                                                                         ;
        }
        if (null != eProbeSl) {
            eProbeSl.onValueChanged.AddListener(v => {
                if (syncE || !cacheIntv.Ok) {
                    return                                                                                                                                                             ;
                }
                calc.QueueProbeEnergyFromUI(v)                                                                                                                                         ;
            })                                                                                                                                                                         ;
        }
    }


    private void HideLegacyVisuals() {
        foreach (var c in Resources.FindObjectsOfTypeAll<Canvas>()) {
            if (null == c || c == canvas) {
                continue                                                                                                                                                               ;
            }
            if (!c.gameObject.scene.IsValid()) {
                continue                                                                                                                                                               ;
            }
            if (null != canvas && c.transform.IsChildOf(canvas.transform)) { c.enabled = true; continue; }
            c.enabled = false                                                                                                                                                          ;
        }
    }

    private void OnDestroy() {
        if (null != stepHexTex) {
            Destroy(stepHexTex)                                                                                                                                                        ;
        }
        if (null != heroTex) {
            Destroy(heroTex)                                                                                                                                                           ;
        }
        if (null != gapTex) {
            Destroy(gapTex)                                                                                                                                                            ;
        }
        if (null != intGraphTex) {
            Destroy(intGraphTex)                                                                                                                                                       ;
        }
        if (null != radTex) {
            Destroy(radTex)                                                                                                                                                            ;
        }
        if (null != qHexTex) {
            Destroy(qHexTex)                                                                                                                                                           ;
        }
        if (null != circSpr) { var source = circSpr.texture; Destroy(circSpr); if (null != source) Destroy(source); }
        if (null != panelSpr) { var source = panelSpr.texture; Destroy(panelSpr); if (null != source) Destroy(source); }
        if (null != ctrlSpr) { var source = ctrlSpr.texture; Destroy(ctrlSpr); if (null != source) Destroy(source); }
        ReleaseCinematicAssets()                                                                                                                                                       ;
        if (null != mainCam) {
            mainCam.enabled = true                                                                                                                                                     ;
        }
        if (null != triadCam) {
            Destroy(triadCam.gameObject)                                                                                                                                               ;
        }
        if (null != triadTex) {
            triadTex.Release()                                                                                                                                                         ;
            Destroy(triadTex)                                                                                                                                                          ;
        }
    }


    private void RefreshProbeOnly() {
        UpdateLiveReadouts()                                                                                                                                                           ;
        UpdateLambdaAxis()                                                                                                                                                             ;
        UpdateIntervalMarkers()                                                                                                                                                        ;
        RefreshInteractiveProbe()                                                                                                                                                      ;
        RefreshWorkedExample()                                                                                                                                                         ;
    }

    private void RefreshState(bool force) {
        if (null == calc) {
            return                                                                                                                                                                     ;
        }
        try {
        string key = string.Join("|", calc.CurrentStepA, calc.CurrentStepB, calc.CurrentStepC, calc.CurrentQ,
            calc.CurrentL, calc.CurrentU.HasValue ? calc.CurrentU.Value.ToString() : "none", calc.CurrentSector,
            calc.CurrentFiniteLayer, calc.CurrentBaryonPreset, calc.CurrentRadialScanGap,
            calc.CurrentRadialScanVector, calc.CurrentRadialScanFlavour, calc.IsRadialScanMode,
            calc.SpinAutoLocked, null != spinDD ? spinDD.value.ToString() : "0")                                                                                                       ;

        if (force || key != lastStKey) {
            lastStKey = key                                                                                                                                                            ;
            RefreshIntervalCache()                                                                                                                                                     ;
            RefreshPartnerLiftMetrics()                                                                                                                                                ;
            UpdateStaticReadouts()                                                                                                                                                     ;
            RebuildHero()                                                                                                                                                              ;
            RenderIntervalGraph()                                                                                                                                                      ;
            animEpoch = Time.unscaledTime                                                                                                                                              ;
            radPopAt  = Time.unscaledTime                                                                                                                                              ;
        }

        RefreshLiveTableNumbers();
        UpdateControlAffordances()                                                                                                                                                     ;
        UpdateLiveReadouts()                                                                                                                                                           ;
        UpdateLambdaAxis()                                                                                                                                                             ;
        UpdateIntervalMarkers()                                                                                                                                                        ;
        UpdateAnalysisReadbacks()                                                                                                                                                      ;
        RefreshInteractivityState()                                                                                                                                                    ;
        refreshErr = ""                                                                                                                                                                ;
        }
        catch (Exception ex) {
            string sig = ex.GetType().Name + ":" + ex.Message                                                                                                                          ;
            if (!string.Equals(sig, refreshErr, StringComparison.Ordinal)) {
                refreshErr = sig                                                                                                                                                       ;
                Debug.LogException(ex)                                                                                                                                                 ;
            }
            lastStKey = ""                                                                                                                                                             ;
        }
    }

    private void RefreshIntervalCache() {
        if (calc.CurrentRadialScanGap || calc.IntervalPending || !calc.HasReturnedEnergyInterval) {
            cacheIntv = default                                                                                                                                                        ;
            return                                                                                                                                                                     ;
        }
        cacheIntv = calc.CurrentReturnedEnergyIntervalSnapshot                                                                                                                         ;
    }

    private void RefreshPartnerLiftMetrics() {
        liftReady = false                                                                                                                                                              ;
        baseIntv  = default                                                                                                                                                            ;
        liftIntv  = default                                                                                                                                                            ;
        baseL     = calc.CurrentL; baseU = calc.CurrentU                                                                                                                              ;
        liftL     = calc.CurrentL; liftU = calc.CurrentU                                                                                                                              ;
        if (calc.CurrentRadialScanGap) {
            return                                                                                                                                                                     ;
        }

        var parsed = new OmnisyndeticBaryonCalculator.InputParser.ParsedInput {
            HasStepVector = true,
            StepA = calc.CurrentStepA,
            StepB = calc.CurrentStepB,
            StepC = calc.CurrentStepC,
            StepCount = 3
        }                                                                                                                                                                              ;
        List<OmnisyndeticBaryonCalculator.FinitePosition> structural =
            OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(parsed, calc.CurrentQ)                                                                        ;
        if (structural.Count > 0) {
            baseL     = structural[0].L                                                                                                                                                ;
            baseU     = structural[0].U                                                                                                                                                ;
            liftL     = structural.Count > 1 ? structural[1].L : structural[0].L                                                                                                       ;
            liftU     = structural.Count > 1 ? structural[1].U : structural[0].U                                                                                                       ;
            liftReady = structural.Count > 1                                                                                                                                           ;
        }
        if (!calc.HasReturnedPosition) {
            return                                                                                                                                                                     ;
        }

        baseIntv = calc.IntervalPending ? default : cacheIntv                                                                                                                          ;
        if (liftReady && !OmnisyndeticBaryonCalculator.Register.TryGetCachedReturnedEnergyInterval(liftL, liftU, calc.CurrentQ, calc.CurrentSector, out liftIntv)) {
            OmnisyndeticBaryonCalculator.Register.WarmReturnedEnergyInterval(liftL, liftU, calc.CurrentQ, calc.CurrentSector)                                                          ;
        }
    }

    private bool TryRefreshPartnerCache() {
        if (!liftReady || liftIntv.Ok) {
            return false                                                                                                                                                               ;
        }
        if (!OmnisyndeticBaryonCalculator.Register.TryGetCachedReturnedEnergyInterval(liftL, liftU, calc.CurrentQ, calc.CurrentSector, out var interval)) {
            return false                                                                                                                                                               ;
        }
        liftIntv = interval                                                                                                                                                            ;
        return true                                                                                                                                                                    ;
    }

    private static string PositionLabel(int L,int? U) {
        return "L"+L+" / U"+(U.HasValue?U.Value.ToString(CultureInfo.InvariantCulture):"none")                                                                                         ;
    }

    private static string ReturnedPairLabel(int L, int? U) {
        return "L" + L + " / U" + (U.HasValue ? U.Value.ToString(CultureInfo.InvariantCulture) : "none")                                                                               ;
    }

    private static double Midpoint(OmnisyndeticBaryonCalculator.Register.ReturnedEnergyIntervalResult b) {
        return b.Ok ? 0.5 * (b.EMin + b.EMax) : double.NaN                                                                                                                             ;
    }

    private void UpdateStaticReadouts() {
        string raw = null != flavIn ? flavIn.text : ""                                                                                                                                 ;
        string spin = null != spinDD && spinDD.options.Count > 0 ? spinDD.options[spinDD.value].text : "--"                                                                            ;

        if (calc.CurrentRadialScanGap) {
            inputBody.text =
                Row("Raw", "radial scan") + "\n" +
                Row("Flavour", "—") + "\n" +
                Row("Steps", "—") + "\n" +
                Row("Charge", Signed(calc.CurrentQ) + " scan constraint") + "\n" +
                Row("Spin", spin) + "\n" +
                Row("Preset", "Radial scan")                                                                                                                                           ;

            finiteBody.text =
                "<color=#C9F4EA><b>NO RETURNED FINITE CONFIGURATION</b></color>\n" +
                Row("λ", F(calc.CurrentLambda)) + "\n" +
                Row("Returned pair", ReturnedPairLabel(calc.CurrentRadialScanL, calc.CurrentRadialScanU)) + "\n" +
                "<color=#A39CB5>" + Escape(calc.CurrentRadialScanGapReason) + "</color>"                                                                                               ;
            positionBody.text =
                Row("Radial state", "gap / unavailable") + "\n" +
                Row("Q", Signed(calc.CurrentQ))                                                                                                                                        ;
            UpdateRightCellPair(calc.CurrentRadialScanL,calc.CurrentRadialScanU)                                                                                                       ;
            liftBody.text     = "<color=#A39CB5>The J = 1/2 → J = 3/2 lift is not returned inside this radial gap.</color>"                                                            ;
            intervalBody.text = "<color=#A39CB5>No returned cell energy support exists at the current radial point.</color>"                                                           ;
            statusBody.text   = "RADIAL GAP  —  NO FINITE RETURN"                                                                                                                      ;
            return                                                                                                                                                                     ;
        }
        if (calc.CurrentStepA < 1 || calc.CurrentStepB < 1 || calc.CurrentStepC < 1) {
            finiteBody.text   = Row("Six-site circuit", "No complete active vector returned")                                                                                          ;
            positionBody.text = Row("Returned cell", "none")                                                                                                                           ;
            UpdateRightCellPair(0,null)                                                                                                                                                ;
            liftBody.text = Row("Spin lift", "unavailable")                                                                                                                            ;
            return                                                                                                                                                                     ;
        }
        inputBody.text = calc.IsRadialScanMode
            ? Row("Mode", "radial scan") + "\n" +
              Row("Flavour", string.IsNullOrWhiteSpace(calc.CurrentRadialScanFlavour) ? calc.CurrentFlavour : calc.CurrentRadialScanFlavour) + "\n" +
              Row("Steps", string.IsNullOrWhiteSpace(calc.CurrentRadialScanVector) ? $"({calc.CurrentStepA},{calc.CurrentStepB},{calc.CurrentStepC})" : calc.CurrentRadialScanVector) + "\n" +
              Row("Charge", Signed(calc.CurrentQ) + " constraint") + "\n" +
              Row("Spin", spin + (calc.SpinAutoLocked ? " · auto" : "")) + "\n" +
              Row("Preset", "Radial scan")
            : Row("Raw", raw) + "\n" +
              Row("Flavour", calc.CurrentFlavour) + "\n" +
              Row("Steps", $"({calc.CurrentStepA},{calc.CurrentStepB},{calc.CurrentStepC})") + "\n" +
              Row("Charge", Signed(calc.CurrentQ) + " returned") + "\n" +
              Row("Spin", spin + (calc.SpinAutoLocked ? " · auto" : "")) + "\n" +
              Row("Preset", calc.CurrentBaryonPreset)                                                                                                                                  ;

        var booleanCharge = OmnisyndeticBaryonCalculator.DeriveBooleanCharge(
            calc.CurrentStepA, calc.CurrentStepB, calc.CurrentStepC)                                                                                                                   ;
        finiteBody.text =
            Row("S6 witnesses", "dwA · iwC · dwB · iwA · dwC · iwB") + "\n" +
            Row("Terminal T/F", booleanCharge.TerminalTF + " (A/B/C)") + "\n" +
            Row("Is F?", (OmnisyndeticBaryonCalculator.IsFTerminal(calc.CurrentStepA) ? "yes" : "no") + " / " +
                (OmnisyndeticBaryonCalculator.IsFTerminal(calc.CurrentStepB) ? "yes" : "no") + " / " +
                (OmnisyndeticBaryonCalculator.IsFTerminal(calc.CurrentStepC) ? "yes" : "no")) + "\n" +
            Row("Charge", "N+ = " + booleanCharge.NPlus + "; Qcnt = " + booleanCharge.NPlus + " − 1 = " + Signed(booleanCharge.QCount)) + "\n" +
            Row("Flavour after count", calc.CurrentFlavour) + "\n" +
            RouteRow("A", calc.CurrentRouteA, calc.CurrentRoleA, calc.CurrentChiA) + "\n" +
            RouteRow("B", calc.CurrentRouteB, calc.CurrentRoleB, calc.CurrentChiB) + "\n" +
            RouteRow("C", calc.CurrentRouteC, calc.CurrentRoleC, calc.CurrentChiC)                                                                                                     ;

        string alternatives=string.IsNullOrWhiteSpace(calc.CurrentCompatiblePositions)
            ? "--" : calc.CurrentCompatiblePositions.Replace("⟨","(").Replace("⟩",")")                                                                                                 ;
        positionBody.text = Row("Sector", string.IsNullOrWhiteSpace(calc.CurrentSector)?"--":calc.CurrentSector)
            + "\n" + Row("Alternatives",alternatives)                                                                                                                                  ;
        UpdateRightCellPair(calc.CurrentL,calc.CurrentU)                                                                                                                               ;

        if (liftReady && liftIntv.Ok) {
            liftBody.text =
                Row("J 1/2", PositionLabel(baseL,baseU)+"   "+F(Midpoint(baseIntv),1)+" MeV") + "\n" +
                Row("J 3/2", PositionLabel(liftL,liftU)+"   "+F(Midpoint(liftIntv),1)+" MeV") + "\n" +
                Row("Upper lift", "available") + "\n" +
                Row("Charge", Signed(calc.CurrentQ))                                                                                                                                   ;
        }
        else {
            liftBody.text =
                Row("Available", "no separate upper-stratum lift") + "\n" +
                Row("Current cell", PositionLabel(calc.CurrentL, calc.CurrentU)) + "\n" +
                Row("Returned pair", ReturnedPairLabel(calc.CurrentL, calc.CurrentU)) + "\n" +
                Row("E_c", F(Midpoint(cacheIntv), 2) + " MeV") + "\n" +
                Row("Charge", Signed(calc.CurrentQ))                                                                                                                                   ;
        }

        // The physical mass comes from the catalogue, never from the forward band.
        bool namedObserved = !calc.IsRadialScanMode && !calc.ManualRouteActive &&
            double.IsFinite(calc.CurrentPresetObservedMassMeV);

        intervalBody.text = calc.IntervalPending
            ? "<color=#A39CB5>Returning the cell and energy interval...</color>"
            : cacheIntv.Ok
                ? Row("λ support", "[" + F(cacheIntv.LambdaMin) + ", " + F(cacheIntv.LambdaMax) + "]") + "\n" +
                  Row("I_E", "[" + F(cacheIntv.EMin, 2) + ", " + F(cacheIntv.EMax, 2) + "] MeV") + "\n" +
                  Row("E_c", F(Midpoint(cacheIntv), 2) + " MeV") + "\n" +
                  Row("Returned pair", ReturnedPairLabel(calc.CurrentL, calc.CurrentU)) + "\n" +
                  Row("partition", "exact events")
                : "<color=#D97A94>No returned energy interval for this state.</color>"                                                                                                 ;

        // Four rows fit the energy card; the smaller spin card is kept unchanged.
        if (namedObserved && cacheIntv.Ok && !calc.IntervalPending) {
            intervalBody.text =

                Row("I_E", "[" + F(cacheIntv.EMin,2) + ", " + F(cacheIntv.EMax,2) + "] MeV") + "\n" +
                Row("E_c", F(Midpoint(cacheIntv),2) + " MeV") + "\n" +
                Row("M observed", F(calc.CurrentPresetObservedMassMeV,9) + " MeV") + "\n" +
                Row("E(λ) model", F(calc.CurrentETot,9) + " MeV");
        }

        statusBody.text = calc.HasReturnedEnergyInterval
            ? (namedObserved ? (Math.Abs(calc.CurrentETot - calc.CurrentPresetObservedMassMeV) <= 0.00005 ? "CLASSIFIER + INVERSE MATCH" : "INVERSE RECONSTRUCTION MISMATCH") : "CLASSIFIER CONSISTENT")
            : "CHECK CURRENT STATE"                                                                                                                                                    ;
    }

    private void UpdateRightCellPair(int lower,int? upper) {
        if (calc != null && calc.CurrentRadialScanGap) {
            if (cellLTxt != null) {
                cellLTxt.text = "--"                                                                                                                                                   ;
            }
            if (cellUTxt != null) {
                cellUTxt.text = "--"                                                                                                                                                   ;
            }
            return                                                                                                                                                                     ;
        }
        if(cellLTxt!=null) cellLTxt.text = lower>=1&&lower<=7
            ? lower.ToString(CultureInfo.InvariantCulture) : "—"                                                                                                                       ;
        if(cellUTxt!=null) cellUTxt.text = upper.HasValue
            ? upper.Value.ToString(CultureInfo.InvariantCulture) : "--"                                                                                                                ;
    }

    private void UpdateControlAffordances() {
        bool scan = null != calc && calc.IsRadialScanMode                                                                                                                              ;
        if (null != modeBadge) {
            modeBadge.text  = scan ? "RADIAL SCAN · Q INPUT" : "5-STEP INPUT · Q DERIVED"                                                                                              ;
            modeBadge.color = scan ? CYAN2 : PURPLE                                                                                                                                    ;
        }
        if (null != qIn) {
            qIn.readOnly = !calc.ChargeIsEditable                                                                                                                                      ;
            var bg       = qIn.GetComponent<Image>()                                                                                                                                   ;
            if (null != bg) {
                bg.color = scan ? Hex("17302D") : Hex("202638")                                                                                                                        ;
            }
        }
        if (null != qHint)
            qHint.text = scan
                ? "Q editable in radial scan"
                : "Q derived from WDV"                                                                                                                                                 ;

        if (null != flavHint)
            flavHint.text = scan
                ? "λ scan · enter WDV to switch back"
                : "u d s c b  /  1–5"                                                                                                                                                  ;
        if (null != flavIn) {
            var fbg = flavIn.GetComponent<Image>()                                                                                                                                     ;
            if (null != fbg) {
                fbg.color = scan ? Hex("172A2A") : Hex("202638")                                                                                                                       ;
            }
        }

        if (null != spinDD) {
            spinDD.interactable = !calc.SpinAutoLocked                                                                                                                                 ;
            var sbg             = spinDD.GetComponent<Image>()                                                                                                                         ;
            if (null != sbg) {
                sbg.color = calc.SpinAutoLocked ? Hex("252839") : Hex("1D2230")                                                                                                        ;
            }
        }
        if (null != spinHint)
            spinHint.text = calc.SpinAutoLocked
                ? "Spin locked: " + calc.SpinAvailabilityLabel
                : ""                                                                                                                                                                   ;
    }

    private void UpdateLiveReadouts() {
        if (!syncLam) {
            syncLam = true                                                                                                                                                             ;
            if (null != lamAxisSl) {
                lamAxisSl.SetValueWithoutNotify((float)calc.CurrentLambda)                                                                                                             ;
            }
            if (null != lamSl) {
                lamSl.SetValueWithoutNotify((float)calc.CurrentLambda)                                                                                                                 ;
            }
            syncLam = false                                                                                                                                                            ;
        }

        lamTxt.text     = F(calc.CurrentLambda)                                                                                                                                        ;
        lamAxisTxt.text = F(calc.CurrentLambda)                                                                                                                                        ;
        lamTwinTxt.text = "λ twin  " + F(calc.CurrentLambdaTwin)                                                                                                                       ;
        eTxt.text       = "E(λ)  " + F(calc.CurrentETot, 6) + " MeV"                                                                                                                  ;
        UpdateHeadlineMetrics()                                                                                                                                                        ;
        if (null != radClassTxt) {
            if (calc.CurrentRadialScanGap) {
                radClassTxt.text = "GAP  ·  " + calc.CurrentRadialScanGapReason                                                                                                        ;
            }
            else if (!string.IsNullOrWhiteSpace(calc.CurrentRadialScanVector)) {
                radClassTxt.text = calc.CurrentRadialScanVector + "  ·  " + calc.CurrentRadialScanFlavour + "  ·  " + (calc.IsRadialScanMode ? "Q constraint " : "Q ") + Signed(calc.CurrentQ);
            }
            else
                radClassTxt.text = $"({calc.CurrentStepA},{calc.CurrentStepB},{calc.CurrentStepC})  ·  {calc.CurrentFlavour}  ·  Q {Signed(calc.CurrentQ)}"                            ;
        }
        UpdateCentreStateBanner()                                                                                                                                                      ;
        UpdateHeroStateLabels()                                                                                                                                                        ;

        double cCellMin = double.NaN, cCellMax = double.NaN, kCellMin = double.NaN, kCellMax = double.NaN                                                                              ;
        if(OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(calc.CurrentL,calc.CurrentU,calc.CurrentQ,out var cellExact)) {
            cCellMin = cellExact.CMin;cCellMax=cellExact.CMax                                                                                                                         ;
            kCellMin = cellExact.KappaMin;kCellMax=cellExact.KappaMax                                                                                                                 ;
        }
        string cellC=double.IsFinite(cCellMin)?F(cCellMin,6)+"…"+F(cCellMax,6):"unavailable"                                                                                           ;
        probeBody.text = !resDtlOn
            ? Row("C live", F(calc.CurrentC, 6)) + "\n" +
              Row("C cell", cellC) + "\n" +
              Row("κ live", F(calc.CurrentKappa, 6)) + "\n" +
              Row("λ probe", F(calc.CurrentLambda, 6))
            : Row("C live", F(calc.CurrentC, 6)) + "\n" +
              Row("C cell", cellC) + "\n" +
              Row("κ live", F(calc.CurrentKappa, 6)) + "\n" +
              Row("κ cell", double.IsFinite(kCellMin)?F(kCellMin,6)+"…"+F(kCellMax,6):"unavailable") + "\n" +
              Row("λ / twin", F(calc.CurrentLambda,6)+" / "+F(calc.CurrentLambdaTwin,6))                                                                                               ;
    }

    private void UpdateLambdaAxis() {
        RebuildRadialSupportMapIfNeeded()                                                                                                                                              ;
        double min  = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                                  ;
        double max  = OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                                                  ;
        double twin = calc.CurrentLambdaTwin                                                                                                                                           ;
        if (null != lamTwin) {
            float n           = double.IsFinite(twin) ? Mathf.Clamp01((float)((twin - min) / (max - min))) : 0.5f                                                                      ;
            lamTwin.anchorMin = lamTwin.anchorMax = new Vector2(n, 0.46f)                                                                                                              ;
        }
    }

    private void UpdateCentreStateBanner() {
        if (null == stateBanner || null == calc) {
            return                                                                                                                                                                     ;
        }
        string spin = null != spinDD && spinDD.options.Count > 0 ? spinDD.options[spinDD.value].text : "--"                                                                            ;
        if (hdrWDV != null) hdrWDV.text = string.IsNullOrWhiteSpace(calc.CurrentRadialScanVector)
            ? (calc.IsRadialScanMode && (calc.CurrentStepA < 1 || calc.CurrentStepB < 1 || calc.CurrentStepC < 1)
                ? "SCAN" : $"({calc.CurrentStepA},{calc.CurrentStepB},{calc.CurrentStepC})")
            : calc.CurrentRadialScanVector                                                                                                                                             ;
        if (hdrQ != null) {
            hdrQ.text = Signed(calc.CurrentQ)                                                                                                                                          ;
        }
        if (hdrJ != null) {
            hdrJ.text = spin                                                                                                                                                           ;
        }
        if (hdrC != null) {
            hdrC.text  = calc.CurrentRadialScanGap ? "GAP" : F(calc.CurrentC, 5)                                                                                                       ;
            hdrC.color = calc.CurrentRadialScanGap ? RED : CYAN2                                                                                                                       ;
        }
        if (calc.CurrentRadialScanGap) {
            stateBanner.text = $"λ {F(calc.CurrentLambda)}  ·  gap  ·  {ReturnedPairLabel(calc.CurrentRadialScanL, calc.CurrentRadialScanU)}  ·  Q {Signed(calc.CurrentQ)}"            ;
            stateBanner.color = RED                                                                                                                                                    ;
            return                                                                                                                                                                     ;
        }

        string flavour = !string.IsNullOrWhiteSpace(calc.CurrentRadialScanFlavour) ? calc.CurrentRadialScanFlavour : calc.CurrentFlavour                                               ;
        string vector = !string.IsNullOrWhiteSpace(calc.CurrentRadialScanVector) ? calc.CurrentRadialScanVector : $"({calc.CurrentStepA},{calc.CurrentStepB},{calc.CurrentStepC})"     ;
        string manual = calc.ManualRouteActive ? "MANUAL ROUTE · " : ""                                                                                                                ;
        string terminal = calc.CurrentStepA > 0 && calc.CurrentStepB > 0 && calc.CurrentStepC > 0
            ? OmnisyndeticBaryonCalculator.DeriveBooleanCharge(calc.CurrentStepA, calc.CurrentStepB, calc.CurrentStepC).TerminalTF
            : "unavailable"                                                                                                                                                            ;
        stateBanner.text = manual + flavour + "  ·  " + vector + "  ·  Q " + Signed(calc.CurrentQ) +
            "  ·  J " + spin + "  ·  " + PositionLabel(calc.CurrentL,calc.CurrentU) + "  ·  " + terminal +
            "  ·  C(live) " + F(calc.CurrentC,5)                                                                                                                                       ;
        stateBanner.color = CYAN2                                                                                                                                                      ;
    }

    private void UpdateHeroStateLabels() {
        if (calc == null) {
            return                                                                                                                                                                     ;
        }
        bool detail = viewMode == CentreViewMode.Dependency                                                                                                                            ;
        int[] w = { calc.CurrentStepA, calc.CurrentStepB, calc.CurrentStepC }                                                                                                          ;
        string[] loc = { calc.CurrentLandingA, calc.CurrentLandingB, calc.CurrentLandingC }                                                                                            ;
        for(int i=0;i<3;i++) {
            if(qLabels[i]==null) {
                continue                                                                                                                                                               ;
            }
            string name = "q"+(char)('A'+i)                                                                                                                                            ;
            string tf   = w[i]>=1&&w[i]<=5?OmnisyndeticBaryonCalculator.TerminalForStep(w[i]):"?"                                                                                      ;
            qLabels[i].text=detail ? name+" · s="+w[i]+"\n→ "+loc[i]+" ("+tf+")" : name+" · "+w[i]+" · "+tf                                                                            ;
        }
        for(int i=0;i<routeLabelGroups.Length;i++)
            if(routeLabelGroups[i]!=null) {
                routeLabelGroups[i].alpha=detail?1f:0f                                                                                                                                 ;
                routeLabelGroups[i].blocksRaycasts=detail                                                                                                                              ;
            }
        string[] directNames={"dwA","iwC","dwB","iwA","dwC","iwB"}                                                                                                                     ;
        string[] longNames={"dwA\n(direct)","iwC\n(inherited)","dwB\n(direct)","iwA\n(inherited)","dwC\n(direct)","iwB\n(inherited)"}                                                  ;
        for(int i=0;i<6;i++)if(nodeLabels[i]!=null)nodeLabels[i].text=detail?longNames[i]:directNames[i];
        if(!calc.CurrentRadialScanGap) {
            if(routeATxt!=null) {
                routeATxt.text="A · "+calc.CurrentStepA+"   dwA → "+calc.CurrentLandingA                                                                                               ;
            }
            if(routeBTxt!=null) {
                routeBTxt.text="B · "+calc.CurrentStepB+"   dwB → "+calc.CurrentLandingB                                                                                               ;
            }
            if(routeCTxt!=null) {
                routeCTxt.text="C · "+calc.CurrentStepC+"   dwC → "+calc.CurrentLandingC                                                                                               ;
            }
        }
    }

    private void BuildMobileScrollScaffold() {
        mScrollRt         = MakeRect(root, "Mobile vertical scroll", Vector2.zero, Vector2.one)                                                                                        ;
        var hit           = AddImage(mScrollRt, new Color(BG.r, BG.g, BG.b, 0.001f))                                                                                                   ;
        hit.raycastTarget = true                                                                                                                                                       ;
        mScrollRt.gameObject.AddComponent<RectMask2D>()                                                                                                                                ;
        mScroll                   = mScrollRt.gameObject.AddComponent<ScrollRect>()                                                                                                    ;
        mScroll.horizontal        = false                                                                                                                                              ;
        mScroll.vertical          = true                                                                                                                                               ;
        mScroll.movementType      = ScrollRect.MovementType.Clamped                                                                                                                    ;
        mScroll.inertia           = true                                                                                                                                               ;
        mScroll.decelerationRate  = 0.12f                                                                                                                                              ;
        mScroll.scrollSensitivity = 55f                                                                                                                                                ;
        mScroll.viewport          = mScrollRt                                                                                                                                          ;

        mBody                  = MakeRect(mScrollRt, "Mobile content", new Vector2(0f, 1f), new Vector2(1f, 1f))                                                                       ;
        mBody.pivot            = new Vector2(0.5f, 1f)                                                                                                                                 ;
        mBody.anchoredPosition = Vector2.zero                                                                                                                                          ;
        mBody.sizeDelta        = new Vector2(0f, 2820f)                                                                                                                                ;
        mScroll.content        = mBody                                                                                                                                                 ;
        mScrollRt.gameObject.SetActive(false)                                                                                                                                          ;
    }

    private static void PlaceMobilePanel(RectTransform rt, float top, float height) {
        rt.anchorMin        = new Vector2(0.012f, 1f)                                                                                                                                  ;
        rt.anchorMax        = new Vector2(0.988f, 1f)                                                                                                                                  ;
        rt.pivot            = new Vector2(0.5f, 1f)                                                                                                                                    ;
        rt.anchoredPosition = new Vector2(0f, -top)                                                                                                                                    ;
        rt.sizeDelta        = new Vector2(0f, height)                                                                                                                                  ;
        rt.localScale       = Vector3.one                                                                                                                                              ;
    }

    private void ApplyResponsiveLayout(bool force) {
        if (null == root || null == lPanel || null == cPanel || null == rPanel) {
            return                                                                                                                                                                     ;
        }
        var size    = new Vector2Int(Screen.width, Screen.height)                                                                                                                      ;
        bool mobile = Screen.width < 1100 || (float)Screen.width / Mathf.Max(1f, Screen.height) < 1.25f                                                                                ;
        if (!force && size == screenSize && mobile == mobileLayout) {
            return                                                                                                                                                                     ;
        }
        bool modeChanged = mobile != mobileLayout                                                                                                                                      ;
        screenSize   = size                                                                                                                                                            ;
        mobileLayout = mobile                                                                                                                                                          ;

        if (null != canvas) {
            var scaler = canvas.GetComponent<CanvasScaler>()                                                                                                                           ;
            if (null != scaler) {
                scaler.matchWidthOrHeight = mobile ? 0.94f : 0.48f                                                                                                                     ;
            }
        }

        if (mobile) {
            if (null != mScrollRt) {
                mScrollRt.gameObject.SetActive(true)                                                                                                                                   ;
            }
            if (cPanel.parent != mBody) {
                cPanel.SetParent(mBody, false)                                                                                                                                         ;
            }
            if (lPanel.parent != mBody) {
                lPanel.SetParent(mBody, false)                                                                                                                                         ;
            }
            if (rPanel.parent != mBody) {
                rPanel.SetParent(mBody, false)                                                                                                                                         ;
            }

            float centreH   = Screen.width < 650 ? 1160f : 1040f                                                                                                                       ;
            float controlsH = Screen.width < 650 ? 980f : 920f                                                                                                                         ;
            float reportH   = Screen.width < 650 ? 1180f : 980f                                                                                                                        ;
            float gap       = 16f                                                                                                                                                      ;
            PlaceMobilePanel(cPanel, 12f, centreH)                                                                                                                                     ;
            PlaceMobilePanel(lPanel, 12f + centreH + gap, controlsH)                                                                                                                   ;
            PlaceMobilePanel(rPanel, 12f + centreH + gap + controlsH + gap, reportH)                                                                                                   ;
            mBody.sizeDelta = new Vector2(0f, 12f + centreH + gap + controlsH + gap + reportH + 24f)                                                                                   ;
            if (modeChanged && null != mScroll) {
                mScroll.verticalNormalizedPosition = 1f                                                                                                                                ;
            }
            if (null != lamCard) {
                Place(lamCard, new Vector2(0.018f, 0.846f), new Vector2(0.982f, 0.918f))                                                                                               ;
            }
            if (null != heroCard) {
                Place(heroCard,       new Vector2(0.018f, 0.425f), new Vector2(0.982f, 0.838f))                                                                                        ;
            }
            if (null != aPanel) {
                Place(aPanel,  new Vector2(0.018f, 0.018f), new Vector2(0.982f, 0.410f))                                                                                               ;
            }
            if (null != depthRail) {
                Place(depthRail,          new Vector2(0.010f, 0.920f), new Vector2(0.990f, 0.988f))                                                                                    ;
            }
            if (null != grCard) {
                Place(grCard,          new Vector2(0.010f, 0.622f), new Vector2(0.990f, 0.907f))                                                                                       ;
            }
            if (null != qCard) {
                Place(qCard, new Vector2(0.010f, 0.325f), new Vector2(0.490f, 0.612f))                                                                                                 ;
            }
            if (null != nCard) {
                Place(nCard,   new Vector2(0.510f, 0.325f), new Vector2(0.990f, 0.612f))                                                                                               ;
            }
            if (null != strtmCard) {
                Place(strtmCard,    new Vector2(0.010f, 0.014f), new Vector2(0.990f, 0.313f))                                                                                          ;
            }
        }
        else {
            if (lPanel.parent != root) {
                lPanel.SetParent(root, false)                                                                                                                                          ;
            }
            if (cPanel.parent != root) {
                cPanel.SetParent(root, false)                                                                                                                                          ;
            }
            if (rPanel.parent != root) {
                rPanel.SetParent(root, false)                                                                                                                                          ;
            }
            Place(lPanel,   new Vector2(0.006f, 0.010f), new Vector2(0.195f, 0.990f))                                                                                                  ;
            Place(cPanel, new Vector2(0.201f, 0.010f), new Vector2(0.778f, 0.990f))                                                                                                    ;
            Place(rPanel,  new Vector2(0.784f, 0.010f), new Vector2(0.994f, 0.990f))                                                                                                   ;
            if (null != lamCard) {
                Place(lamCard, new Vector2(0.018f, 0.844f), new Vector2(0.982f, 0.918f))                                                                                               ;
            }
            if (null != heroCard) {
                Place(heroCard,       new Vector2(0.018f, 0.348f), new Vector2(0.982f, 0.836f))                                                                                        ;
            }
            if (null != aPanel) {
                Place(aPanel,  new Vector2(0.018f, 0.018f), new Vector2(0.982f, 0.334f))                                                                                               ;
            }
            if (null != depthRail) {
                Place(depthRail,          new Vector2(0.010f, 0.845f), new Vector2(0.990f, 0.965f))                                                                                    ;
            }
            if (null != grCard) {
                Place(grCard,          new Vector2(0.010f, 0.035f), new Vector2(0.408f, 0.800f))                                                                                       ;
            }
            if (null != qCard) {
                Place(qCard, new Vector2(0.418f, 0.035f), new Vector2(0.598f, 0.820f))                                                                                                 ;
            }
            if (null != nCard) {
                Place(nCard,   new Vector2(0.608f, 0.035f), new Vector2(0.753f, 0.820f))                                                                                               ;
            }
            if (null != strtmCard) {
                Place(strtmCard,    new Vector2(0.763f, 0.035f), new Vector2(0.990f, 0.820f))                                                                                          ;
            }
            if (null != mScrollRt) {
                mScrollRt.gameObject.SetActive(false)                                                                                                                                  ;
            }
        }

        ApplyHeroTabLayout(mobile)                                                                                                                                                     ;
        PositionHeroOverlays()                                                                                                                                                         ;
        Canvas.ForceUpdateCanvases()                                                                                                                                                   ;
    }


    private void RebuildRadialSupportMapIfNeeded() {
        if (null == radTex || null == calc) {
            return                                                                                                                                                                     ;
        }
        string key = calc.CurrentQ.ToString(CultureInfo.InvariantCulture) + "|" + ReadSpinKey()                                                                                        ;
        if (key == radKey) {
            return                                                                                                                                                                     ;
        }
        radKey = key                                                                                                                                                                   ;

        int w       = radTex.width, h = radTex.height                                                                                                                                  ;
        var px      = new Color32[w * h]                                                                                                                                               ;
        double lmin = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                                  ;
        double lmax = OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                                                  ;
        for (int x = 0; x < w; x++) {
            double lam = lmin + (lmax - lmin) * x / Math.Max(1.0, w - 1.0)                                                                                                             ;
            var r      = calc.EvaluateRadialReturn(lam)                                                                                                                                ;
            Color c    = r.Available ? RadialFamilyColour(r.Flavour) : new Color(0.077f, 0.046f, 0.066f, 1f)                                                                           ;
            if (!r.Available && r.ContinuousReturn) {
                c = new Color(VIOLET.r, VIOLET.g, VIOLET.b, 0.13f)                                                                                                                     ;
            }
            for (int y = 0; y < h; y++) {
                float edge = (0 == y || y == h - 1) ? 0.45f : 0.82f                                                                                                                    ;
                px[y * w + x] = (Color32)new Color(c.r, c.g, c.b, c.a * edge)                                                                                                          ;
            }
        }
        radTex.SetPixels32(px)                                                                                                                                                         ;
        radTex.Apply(false, false)                                                                                                                                                     ;
    }

    private string ReadSpinKey() {
        if (null == spinDD || null == spinDD.options || 0 == spinDD.options.Count) {
            return "1/2"                                                                                                                                                               ;
        }
        return spinDD.options[Mathf.Clamp(spinDD.value, 0, spinDD.options.Count - 1)].text ?? "1/2"                                                                                    ;
    }

    private Color RadialFamilyColour(string flavour) {
        string f = flavour ?? ""                                                                                                                                                       ;
        if (f.Contains("b")) {
            return new Color(GOLD.r, GOLD.g, GOLD.b, 0.88f)                                                                                                                            ;
        }
        if (f.Contains("c")) {
            return new Color(VIOLET.r, VIOLET.g, VIOLET.b, 0.88f)                                                                                                                      ;
        }
        if (f.Contains("s")) {
            return new Color(PURPLE.r, PURPLE.g, PURPLE.b, 0.82f)                                                                                                                      ;
        }
        return new Color(CYAN.r, CYAN.g, CYAN.b, 0.82f)                                                                                                                                ;
    }


    private void UpdateAnalysisReadbacks() {
        if (calc.CurrentRadialScanGap || calc.CurrentStepA < 1 ||
            calc.CurrentStepB < 1 || calc.CurrentStepC < 1) {
            qBoolTxt.text  = "No finite T/F return"                                                                                                                                    ;
            qAsmTxt.text   = "radial charge constraint"                                                                                                                                ;
            qTotalTxt.text = "Q constraint = " + Signed(calc.CurrentQ)                                                                                                                 ;
            for (int i = 0; i < 5; i++) {
                multiplicityBars[i].anchorMax = new Vector2(multiplicityBars[i].anchorMax.x, 0.22f)                                                                                    ;
                multiplicityValues[i].text = "—"                                                                                                                                       ;
            }
            for (int i = 0; i < 7; i++) {
                var img   = strtmImgs[i]                                                                                                                                               ;
                int strtm = i + 1                                                                                                                                                      ; // stratum
                bool geometric = calc.CurrentRadialScanL == strtm || (calc.CurrentRadialScanU.HasValue && calc.CurrentRadialScanU.Value == strtm)                                      ;
                img.color = geometric ? new Color(CYAN.r, CYAN.g, CYAN.b, 0.42f) : Hex("49333E")                                                                                       ;
                strtmDots[i].localScale = Vector3.one * (geometric ? 1.12f : 0.92f)                                                                                                    ;
            }
            if(cellLink!=null) {
                cellLink.gameObject.SetActive(false)                                                                                                                                   ;
            }
            strtmSum.text="RADIAL GAP\nL "+calc.CurrentRadialScanL+"   U "+
                (calc.CurrentRadialScanU.HasValue?calc.CurrentRadialScanU.Value.ToString(CultureInfo.InvariantCulture):"∅")                                                            ;
            return                                                                                                                                                                     ;
        }

        var booleanCharge = OmnisyndeticBaryonCalculator.DeriveBooleanCharge(
            calc.CurrentStepA, calc.CurrentStepB, calc.CurrentStepC)                                                                                                                   ;
        qBoolTxt.text = "T/F " + booleanCharge.TerminalTF + "  ·  F count " + booleanCharge.NPlus                                                                                      ;
        qAsmTxt.text = ColourFraction(calc.CurrentChiA) + " + " +
            ColourFraction(calc.CurrentChiB) + " + " + ColourFraction(calc.CurrentChiC)                                                                                                ;
        qTotalTxt.text = "N+ " + booleanCharge.NPlus + " - 1 = " + Signed(booleanCharge.QCount)                                                                                        ;

        int[] values = { calc.CurrentN1, calc.CurrentN2, calc.CurrentN3, calc.CurrentN4, calc.CurrentN5 }                                                                              ;
        for (int i = 0; i < 5; i++) {
            float h = 0.22f + Mathf.Clamp01(values[i] / 3f) * 0.51f                                                                                                                    ;
            multiplicityBars[i].anchorMax = new Vector2(multiplicityBars[i].anchorMax.x, h)                                                                                            ;
            multiplicityValues[i].text = values[i].ToString()                                                                                                                          ;
        }

        for (int i = 0; i < 7; i++) {
            var img     = strtmImgs[i]                                                                                                                                                 ;
            int strtm   = i + 1                                                                                                                                                        ; // stratum
            Color c     = Hex("273144")                                                                                                                                                ;
            float scale = 1f                                                                                                                                                           ;
            bool isLower = calc.CurrentL == strtm                                                                                                                                      ;
            bool isUpper = calc.CurrentU.HasValue && calc.CurrentU.Value == strtm                                                                                                      ;
            bool isLift = liftReady && liftU.HasValue && liftU.Value == strtm && (!calc.CurrentU.HasValue || calc.CurrentU.Value != strtm)                                             ;
            bool inCell = calc.CurrentU.HasValue && strtm > calc.CurrentL && strtm < calc.CurrentU.Value                                                                               ;

            if (isLower && isUpper) { c = TEXT; scale = 1.34f; }
            else if (isLower) { c = MAGENTA; scale = 1.25f; }
            else if (isUpper) { c = CYAN2; scale = 1.25f; }
            else if (isLift) { c = PURPLE; scale = 1.22f; }
            else if (inCell) { c = new Color(CYAN.r,CYAN.g,CYAN.b,0.53f); scale=1.08f; }
            img.color = c                                                                                                                                                              ;
            strtmDots[i].localScale = Vector3.one * scale                                                                                                                              ;
        }

        if(cellLink!=null) {
            bool hasPair=calc.CurrentL>=1 && calc.CurrentL<=7 &&
                calc.CurrentU.HasValue && calc.CurrentU.Value>=1 && calc.CurrentU.Value<=7 &&
                calc.CurrentL!=calc.CurrentU.Value                                                                                                                                     ;
            cellLink.gameObject.SetActive(hasPair)                                                                                                                                     ;
            if(hasPair) {
                float a = 0.09f + (Math.Min(calc.CurrentL,calc.CurrentU.Value)-1)*0.135f                                                                                               ;
                float b = 0.09f + (Math.Max(calc.CurrentL,calc.CurrentU.Value)-1)*0.135f                                                                                               ;
                Place(cellLink,new Vector2(a,.548f),new Vector2(b,.574f))                                                                                                              ;
            }
        }
        strtmSum.text="LOWER "+calc.CurrentL+"   /   UPPER "+
            (calc.CurrentU.HasValue?calc.CurrentU.Value.ToString(CultureInfo.InvariantCulture):"none")+
            (liftReady?"\nJ=3/2: L"+liftL+" / U"+
                (liftU.HasValue?liftU.Value.ToString(CultureInfo.InvariantCulture):"none"):
                "\nNo separate spin lift")                                                                                                                                             ;
    }

    private void UpdateIntervalMarkers() {
        if (null != calc && calc.IntervalPending) {
            if (null != grSummary) {
                grSummary.text = "returning cell energy interval..."                                                                                                                   ;
            }
            if (null != eProbeSl) {
                eProbeSl.interactable = false                                                                                                                                          ;
            }
            return                                                                                                                                                                     ;
        }
        if (!cacheIntv.Ok || null == cacheIntv.SampleLams || null == cacheIntv.SampleEnergies || 0 == cacheIntv.SampleLams.Length) {
            grProbe.gameObject.SetActive(false)                                                                                                                                        ;
            grTwin.gameObject.SetActive(false)                                                                                                                                         ;
            if (null != eMid) {
                eMid.gameObject.SetActive(false)                                                                                                                                       ;
            }
            if (null != eProbeSl) {
                eProbeSl.interactable = false                                                                                                                                          ;
            }
            grSummary.text = calc.CurrentRadialScanGap ? "Radial gap — no returned cell energy support." : "No returned cell energy support for this state."                           ;
            if (null != eMinTxt) {
                eMinTxt.text = ""                                                                                                                                                      ;
            }
            if (null != eNowTxt) {
                eNowTxt.text = ""                                                                                                                                                      ;
            }
            if (null != eMaxTxt) {
                eMaxTxt.text = ""                                                                                                                                                      ;
            }
            return                                                                                                                                                                     ;
        }

        grProbe.gameObject.SetActive(true)                                                                                                                                             ;
        grTwin.gameObject.SetActive(double.IsFinite(calc.CurrentLambdaTwin))                                                                                                           ;

        double xmin = grReady ? grLamMin : OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                             ;
        double xmax = grReady ? grLamMax : OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                             ;
        double ymin = grReady ? grEMin : cacheIntv.EMin                                                                                                                                ;
        double ymax = grReady ? grEMax : cacheIntv.EMax                                                                                                                                ;
        float px    = GraphX(calc.CurrentLambda, xmin, xmax)                                                                                                                           ;
        float py    = GraphY(calc.CurrentETot, ymin, ymax)                                                                                                                             ;
        SetAnchor(grProbe, new Vector2(px, py), 11f, 11f)                                                                                                                              ;
        if (double.IsFinite(calc.CurrentLambdaTwin)) {
            SetAnchor(
                grTwin,
                new Vector2(GraphX(calc.CurrentLambdaTwin, xmin, xmax), py),
                10f,
                10f)                                                                                                                                                                   ;
        }

        grSummary.text = "Band " + F(cacheIntv.EMin,1) + "-" +
            F(cacheIntv.EMax,1) + " MeV   /   Live " + F(calc.CurrentETot,1)                                                                                                           ;

        if (null != eProbeSl) {
            syncE             = true                                                                                                                                                   ;
            eProbeSl.minValue = (float)cacheIntv.EMin                                                                                                                                  ;
            eProbeSl.maxValue = (float)cacheIntv.EMax                                                                                                                                  ;
            eProbeSl.SetValueWithoutNotify((float)Math.Max(cacheIntv.EMin, Math.Min(cacheIntv.EMax, calc.CurrentETot)))                                                                ;
            eProbeSl.interactable = true                                                                                                                                               ;
            syncE                 = false                                                                                                                                              ;
        }
        eMinTxt.text = F(cacheIntv.EMin, 1)                                                                                                                                            ;
        eNowTxt.text = F(calc.CurrentETot, 1) + " MeV"                                                                                                                                 ;
        eMaxTxt.text = F(cacheIntv.EMax, 1)                                                                                                                                            ;
        if (null != eMid) {
            double ec = Midpoint(cacheIntv)                                                                                                                                            ;
            float nEc = Norm(ec, cacheIntv.EMin, cacheIntv.EMax)                                                                                                                       ;
            SetAnchor(eMid, new Vector2(0.07f + nEc * 0.86f, 0.155f), 9f, 9f)                                                                                                          ;
            eMid.gameObject.SetActive(double.IsFinite(ec))                                                                                                                             ;
        }
    }


    #endregion

    #region Six-site geometry and instrument drawing
    private void RebuildHero() {
        if (heroPx == null || heroPx.Length != HeroTexW * HeroTexH) {
            heroPx = new Color32[HeroTexW * HeroTexH]                                                                                                                                  ;
            BuildHeroGeometryCache()                                                                                                                                                   ;
            BuildHeroBaseTexture()                                                                                                                                                     ;
        }
        if (heroBasePx == null) {
            BuildHeroBaseTexture()                                                                                                                                                     ;
        }
        Array.Copy(heroBasePx, heroPx, heroPx.Length)                                                                                                                                  ;
        if (!calc.CurrentRadialScanGap) {
            int a = Mathf.Clamp(calc.CurrentStepA, 1, 5)                                                                                                                               ;
            int b = Mathf.Clamp(calc.CurrentStepB, 1, 5)                                                                                                                               ;
            int c = Mathf.Clamp(calc.CurrentStepC, 1, 5)                                                                                                                               ;
            PaintHeroPath(heroPx, routePixelsA[a], GOLD2, 0.75f)                                                                                                                       ;
            PaintHeroPath(heroPx, routePixelsB[b], CYAN2, 0.75f)                                                                                                                       ;
            PaintHeroPath(heroPx, routePixelsC[c], MAGENTA, 0.74f)                                                                                                                     ;
            routeNormA = routeNormCacheA[a]                                                                                                                                            ;
            routeNormB = routeNormCacheB[b]                                                                                                                                            ;
            routeNormC = routeNormCacheC[c]                                                                                                                                            ;
        }
        else routeNormA = routeNormB = routeNormC = Array.Empty<Vector2>()                                                                                                             ;
        PaintHeroNodes(heroPx)                                                                                                                                                         ;
        heroTex.SetPixels32(heroPx)                                                                                                                                                    ;
        heroTex.Apply(false, false)                                                                                                                                                    ;
        PositionHeroOverlays()                                                                                                                                                         ;
    }

    private void BuildHeroBaseTexture() {
        if (heroBasePx == null || heroBasePx.Length != HeroTexW * HeroTexH) {
            heroBasePx = new Color32[HeroTexW * HeroTexH]                                                                                                                              ;
        }
        PaintHeroAtmosphere(heroBasePx, HeroTexW, HeroTexH)                                                                                                                            ;
        Vector2 centre = new Vector2(HeroTexW * 0.50f, HeroTexH * 0.50f)                                                                                                               ;
        float radius   = Mathf.Min(HeroTexW * 0.31f, HeroTexH * 0.423f)                                                                                                                ;

        PaintSoftRing(heroBasePx, HeroTexW, HeroTexH,
            centre, radius * 1.105f, VIOLET, 1.05f, 0.36f)                                                                                                                             ;
        PaintSoftRing(heroBasePx, HeroTexW, HeroTexH,
            centre, radius * 1.27f, PURPLE, 0.85f, 0.18f)                                                                                                                              ;
        PaintCinematicOuterArcs(heroBasePx, HeroTexW, HeroTexH, centre, radius)                                                                                                        ;
        PaintSoftRing(heroBasePx, HeroTexW, HeroTexH,
            centre, radius * 1.19f, Hex("7885B6"), 0.75f, 0.20f)                                                                                                                       ;
        for (int side = -1; side <= 1; side += 2) {
            float centreX = centre.x + side * radius * 1.49f                                                                                                                           ;
            PaintSoftSegment(heroBasePx, HeroTexW, HeroTexH,
                new Vector2(centreX - 24f, centre.y),
                new Vector2(centreX + 24f, centre.y),
                Hex("91BDFF"), 1.30f, 4.8f, 0.48f)                                                                                                                                     ;
            for (int tick = -17; tick <= 17; tick++) {
                float yy = centre.y + tick * 6.7f                                                                                                                                      ;
                float offset = (tick % 5 == 0) ? 11.5f : 5.5f                                                                                                                          ;
                float xx = centreX + side * offset                                                                                                                                     ;
                PaintSoftSegment(heroBasePx, HeroTexW, HeroTexH,
                    new Vector2(xx, yy), new Vector2(xx + side * 5.5f, yy),
                    Hex("679DD5"), .60f, 1.9f, tick % 5 == 0 ? .39f : .22f)                                                                                                            ;
            }
        }
        PaintSoftSegment(heroBasePx, HeroTexW, HeroTexH,
            new Vector2(28f, centre.y), new Vector2(HeroTexW - 28f, centre.y),
            Hex("A88BDC"), 0.7f, 3.0f, 0.115f)                                                                                                                                         ;

        int[] directed = { 0, 2, 4 }                                                                                                                                                   ;
        for (int i = 0; i < directed.Length; i++) {
            PaintSoftSegment(heroBasePx, HeroTexW, HeroTexH,
                heroPoints[directed[i]], heroPoints[directed[(i + 1) % directed.Length]],
                MAGENTA, 1.85f, 4.7f, 0.94f)                                                                                                                                           ;
        }

        for (int i = 0; i < 6; i++)
            PaintSoftSegment(heroBasePx, HeroTexW, HeroTexH,
                heroPoints[i], heroPoints[(i + 1) % 6], VIOLET, 1.60f, 4.2f, 0.90f)                                                                                                    ;

    }

    private void PaintHeroNodes(Color32[] heroPx) {
        Vector2 centre = new Vector2(HeroTexW * .5f, HeroTexH * .5f)                                                                                                                   ;
        for (int i = 0; i < 6; i++) {
            Color col = (i & 1) == 0 ? MAGENTA : VIOLET                                                                                                                                ;
            PaintSoftDot(heroPx, HeroTexW, HeroTexH, heroPoints[i], 24f, col, 0.39f)                                                                                                   ;
            PaintSoftRing(heroPx, HeroTexW, HeroTexH, heroPoints[i], 10.4f, col, 2.35f, 1f)                                                                                            ;
            PaintSoftDot(heroPx, HeroTexW, HeroTexH, heroPoints[i], 4.2f, TEXT, 0.95f)                                                                                                 ;
        }
        PaintSoftRing(heroPx, HeroTexW, HeroTexH, centre, 8f, MAGENTA, 1.2f, 0.46f)                                                                                                    ;
        PaintSoftDot(heroPx, HeroTexW, HeroTexH, centre, 4f, MAGENTA, 0.92f)                                                                                                           ;

    }

    private static void PaintHeroAtmosphere(Color32[] px, int w, int h) {
        for (int y = 0; y < h; y++) {
            float v = (y + 0.5f) / h * 2f - 1f                                                                                                                                         ;
            for (int x = 0; x < w; x++) {
                float u    = (x + 0.5f) / w * 2f - 1f                                                                                                                                  ;
                float r2   = u * u * 1.12f + v * v * 0.72f                                                                                                                             ;
                float fade = Mathf.Clamp01(1f - r2)                                                                                                                                    ;
                fade       = fade * fade * (3f - 2f * fade)                                                                                                                            ;
                float glow = Mathf.Exp(-r2 * 2.3f)                                                                                                                                     ;
                float rose = Mathf.Exp(-((u + .34f) * (u + .34f) * 3.5f + (v - .3f) * (v - .3f) * 2f))                                                                                 ;
                byte alpha = (byte)Mathf.RoundToInt((0.012f + .045f * glow + .012f * rose) * fade * 255f)                                                                              ;
                px[y * w + x] = new Color32(
                    (byte)(28 + 8 * rose), (byte)(36 + 7 * glow), (byte)(55 + 9 * glow), alpha)                                                                                        ;
            }
        }
        uint seed = 13745u                                                                                                                                                             ;
        for (int i = 0; i < 24; i++) {
            seed       = seed * 1664525u + 1013904223u                                                                                                                                 ;
            int x      = (int)(seed % (uint)w)                                                                                                                                         ;
            seed       = seed * 1664525u + 1013904223u                                                                                                                                 ;
            int y      = (int)(seed % (uint)h)                                                                                                                                         ;
            float dx   = (x - w * .5f) / (w * .42f)                                                                                                                                    ;
            float dy   = (y - h * .5f) / (h * .6f)                                                                                                                                     ;
            float fade = Mathf.Clamp01(1f - (dx * dx + dy * dy) * .45f)                                                                                                                ;
            Plot(px, w, h, x, y, new Color32(223, 178, 199, (byte)(17f * fade)))                                                                                                       ;
        }
    }

    private static void PaintHeroPath(Color32[] px, Vector2[] path, Color hue, float opacity) {
        if (path == null || path.Length < 2) {
            return                                                                                                                                                                     ;
        }
        for (int i = 0; i < path.Length - 1; i++) {
            PaintSoftSegment(px, HeroTexW, HeroTexH, path[i], path[i + 1], hue, 1.5f, 3.2f, opacity)                                                                                   ;
        }
    }

    private static void PaintSoftSegment(Color32[] px, int w, int h, Vector2 a, Vector2 b,
        Color colour, float stroke, float halo, float strength) {
        float spread  = Mathf.Max(2.5f, halo * 2.6f)                                                                                                                                   ;
        int x0        = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - spread))                                                                                                   ;
        int x1        = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + spread))                                                                                                ;
        int y0        = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - spread))                                                                                                   ;
        int y1        = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + spread))                                                                                                ;
        Vector2 ab    = b - a                                                                                                                                                          ;
        float inverse = 1f / Mathf.Max(.0001f, ab.sqrMagnitude)                                                                                                                        ;
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) {
            Vector2 p    = new Vector2(x + .5f, y + .5f)                                                                                                                               ;
            float t      = Mathf.Clamp01(Vector2.Dot(p - a, ab) * inverse)                                                                                                             ;
            float d      = Vector2.Distance(p, a + ab * t)                                                                                                                             ;
            float core   = Mathf.Clamp01(stroke * .5f + .75f - d)                                                                                                                      ;
            float soft   = Mathf.Exp(-d * d / (2f * halo * halo)) * .17f                                                                                                               ;
            float aPixel = Mathf.Clamp01((core + soft) * strength)                                                                                                                     ;
            if (aPixel < .008f) {
                continue                                                                                                                                                               ;
            }
            Plot(px, w, h, x, y, new Color32(
                (byte)(colour.r * 255f), (byte)(colour.g * 255f),
                (byte)(colour.b * 255f), (byte)(aPixel * 255f)))                                                                                                                       ;
        }
    }

    private static void PaintSoftRing(Color32[] px, int w, int h, Vector2 c,
        float radius, Color hue, float stroke, float opacity) {
        float extent = radius + stroke + 7f                                                                                                                                            ;
        int xmin     = Mathf.Max(0, Mathf.FloorToInt(c.x - extent))                                                                                                                    ;
        int xmax     = Mathf.Min(w - 1, Mathf.CeilToInt(c.x + extent))                                                                                                                 ;
        int ymin     = Mathf.Max(0, Mathf.FloorToInt(c.y - extent))                                                                                                                    ;
        int ymax     = Mathf.Min(h - 1, Mathf.CeilToInt(c.y + extent))                                                                                                                 ;
        for (int y = ymin; y <= ymax; y++) for (int x = xmin; x <= xmax; x++) {
            float distance = Mathf.Abs(Vector2.Distance(new Vector2(x + .5f, y + .5f), c) - radius)                                                                                    ;
            if (distance > stroke + 5f) {
                continue                                                                                                                                                               ;
            }
            float core = Mathf.Clamp01(stroke + .60f - distance)                                                                                                                       ;
            float halo = Mathf.Exp(-distance * distance / 12f) * .13f                                                                                                                  ;
            float a    = Mathf.Clamp01((core + halo) * opacity)                                                                                                                        ;
            if (a < .008f) {
                continue                                                                                                                                                               ;
            }
            Plot(px, w, h, x, y, new Color32(
                (byte)(hue.r * 255f), (byte)(hue.g * 255f),
                (byte)(hue.b * 255f), (byte)(a * 255f)))                                                                                                                               ;
        }
    }

    private static void PaintSoftDot(Color32[] px, int w, int h, Vector2 c,
        float radius, Color hue, float opacity) {
        int pad = Mathf.CeilToInt(radius + 5f)                                                                                                                                         ;
        for (int y = Mathf.Max(0, (int)c.y - pad); y <= Mathf.Min(h - 1, (int)c.y + pad); y++)
        for (int x = Mathf.Max(0, (int)c.x - pad); x <= Mathf.Min(w - 1, (int)c.x + pad); x++) {
            float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), c)                                                                                                               ;
            float a = Mathf.Clamp01((radius + .5f - d) / Mathf.Max(2f, radius * .55f)) * opacity                                                                                       ;
            if (a <= .005f) {
                continue                                                                                                                                                               ;
            }
            Plot(px, w, h, x, y, new Color32((byte)(hue.r * 255f),
                (byte)(hue.g * 255f), (byte)(hue.b * 255f), (byte)(a * 255f)))                                                                                                         ;
        }
    }

    private void BuildHeroGeometryCache() {
        Vector2 centre = new Vector2(HeroTexW * 0.50f, HeroTexH * 0.50f)                                                                                                               ;
        float radius   = Mathf.Min(HeroTexW * 0.31f, HeroTexH * 0.423f)                                                                                                                ;
        for (int i = 0; i < 6; i++) {
            float angle    = (90f - i * 60f) * Mathf.Deg2Rad                                                                                                                           ;
            heroPoints[i]  = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius                                                                                         ;
            heroHexPath[i] = heroPoints[i]                                                                                                                                             ;
            hexNorm[i]     = new Vector2(heroPoints[i].x / HeroTexW, heroPoints[i].y / HeroTexH)                                                                                       ;
        }
        heroHexPath[6] = heroPoints[0]                                                                                                                                                 ;
        for (int step = 1; step <= 5; step++) {
            routePixelsA[step]    = BuildPixelRoute(heroPoints, 0, step)                                                                                                               ;
            routePixelsB[step]    = BuildPixelRoute(heroPoints, 2, step)                                                                                                               ;
            routePixelsC[step]    = BuildPixelRoute(heroPoints, 4, step)                                                                                                               ;
            routeNormCacheA[step] = NormaliseRoute(routePixelsA[step])                                                                                                                 ;
            routeNormCacheB[step] = NormaliseRoute(routePixelsB[step])                                                                                                                 ;
            routeNormCacheC[step] = NormaliseRoute(routePixelsC[step])                                                                                                                 ;
        }
    }

    private static Vector2[] NormaliseRoute(Vector2[] path) {
        var output = new Vector2[path.Length]                                                                                                                                          ;
        for (int i = 0; i < path.Length; i++) {
            output[i] = new Vector2(path[i].x / HeroTexW, path[i].y / HeroTexH)                                                                                                        ;
        }
        return output                                                                                                                                                                  ;
    }

    private void PositionHeroOverlays() {
        bool phone      = Screen.width < 650                                                                                                                                           ;
        float nodeW     = phone ? 82f : 122f                                                                                                                                           ;
        float nodeH     = phone ? 30f : 34f                                                                                                                                            ;
        float pulseSize = phone ? 27f : 34f                                                                                                                                            ;
        Vector2[] labelOffsets = {
            new Vector2(0f, 0.048f), new Vector2(0.108f, 0.018f), new Vector2(0.110f, -0.014f),
            new Vector2(0.048f, -0.035f), new Vector2(-0.110f, -0.014f), new Vector2(-0.108f, 0.018f)
        }                                                                                                                                                                              ;
        for (int i = 0; i < 6; i++) {
            Vector2 a = hexNorm[i] + labelOffsets[i]                                                                                                                                   ;
            SetAnchor(nodeLabels[i].rectTransform, a, nodeW, nodeH)                                                                                                                    ;
            nodeLabels[i].fontSize = phone ? 9.6f : 12.2f                                                                                                                              ;
            nodeLabels[i].alignment = TextAlignmentOptions.Center                                                                                                                      ;
            if (1 == i || 2 == i || 3 == i) {
                nodeLabels[i].alignment = TextAlignmentOptions.Left                                                                                                                    ;
            }
            else if (4 == i || 5 == i) {
                nodeLabels[i].alignment = TextAlignmentOptions.Right                                                                                                                   ;
            }
            SetAnchor(nodePulse[i], hexNorm[i], pulseSize, pulseSize)                                                                                                                  ;
        }
        float qW   = phone ? 64f : 82f                                                                                                                                                 ;
        float qH   = phone ? 31f : 38f                                                                                                                                                 ;
        Vector2 qA = (hexNorm[0] + hexNorm[5] + hexNorm[4]) / 3f                                                                                                                       ;
        Vector2 qB = (hexNorm[0] + hexNorm[1] + hexNorm[2]) / 3f                                                                                                                       ;
        Vector2 qC = (hexNorm[2] + hexNorm[3] + hexNorm[4]) / 3f                                                                                                                       ;
        SetAnchor(qLabelCards[0], qA, qW, qH)                                                                                                                                          ;
        SetAnchor(qLabelCards[1], qB, qW, qH)                                                                                                                                          ;
        SetAnchor(qLabelCards[2], qC, qW + 34f, qH + 4f)                                                                                                                               ;
        for (int i = 0; i < qLabels.Length; i++) if (null != qLabels[i]) qLabels[i].fontSize = phone ? 8.8f : 10.8f;
        float routeW = phone ? 82f : 112f                                                                                                                                              ;
        float routeH = phone ? 20f : 24f                                                                                                                                               ;
        SetAnchor(routeLabelCards[0], new Vector2(0.792f, 0.785f), routeW, routeH)                                                                                                     ;
        SetAnchor(routeLabelCards[1], new Vector2(0.792f, 0.175f), routeW, routeH)                                                                                                     ;
        SetAnchor(routeLabelCards[2], new Vector2(0.208f, 0.175f), routeW, routeH)                                                                                                     ;
        if (null != routeATxt) {
            routeATxt.fontSize = phone ? 7.5f : 9.0f                                                                                                                                   ;
        }
        if (null != routeBTxt) {
            routeBTxt.fontSize = phone ? 7.5f : 9.0f                                                                                                                                   ;
        }
        if (null != routeCTxt) {
            routeCTxt.fontSize = phone ? 7.5f : 9.0f                                                                                                                                   ;
        }
    }

    private void AnimateHero() {
        float popAge = Time.unscaledTime - radPopAt                                                                                                                                    ;
        float pop    = popAge < 0.30f ? Mathf.Sin(Mathf.Clamp01(popAge / 0.30f) * Mathf.PI) : 0f                                                                                       ;
        float scale = 1f + pop * (null != calc && calc.CurrentRadialScanGap ? 0.012f : 0.009f)                                                                                         ;
        if (null != heroImg) {
            heroImg.rectTransform.localScale = Vector3.one                                                                                                                             ;
        }

        bool gap = null != calc && calc.CurrentRadialScanGap                                                                                                                           ;
        gapBlend          = Mathf.MoveTowards(gapBlend, gap ? 1f : 0f, Time.unscaledDeltaTime * 7f)                                                                                    ;
        float returnAlpha = 1f - gapBlend                                                                                                                                              ;
        for (int i = 0; i < 3; i++) {
            if (null != routeLabelGroups[i]) {
                routeLabelGroups[i].alpha = viewMode == CentreViewMode.Dependency ? returnAlpha : 0f                                                                                   ;
            }
            if (null != qLabelGroups[i]) {
                qLabelGroups[i].alpha = returnAlpha                                                                                                                                    ;
            }
        }
        if (null != gapWash) gapWash.color =
            new Color(0.030f, 0.054f, 0.082f, gapBlend * 0.065f)                                                                                                                       ;
        if (null != gapTxt) {
            gapTxt.alpha = gapBlend                                                                                                                                                    ;
        }
        if (null != gapImg) {
            gapImg.gameObject.SetActive(gapBlend > 0.015f)                                                                                                                             ;
            gapImg.color = new Color(0.96f, 0.985f, 1f, gapBlend * 0.82f)                                                                                                              ;
        }
        if (null != triadImg) {
            triadImg.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.10f, gapBlend))                                                                                                    ;
        }
        if (null != heroImg) {
            heroImg.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.48f, gapBlend))                                                                                                     ;
        }

        float t = Mathf.Repeat((Time.unscaledTime - animEpoch) / 5f, 1f)                                                                                                               ;
        AnimateRoute(routeAnimA, routeNormA, Mathf.Repeat(t * 1.18f, 1f))                                                                                                              ;
        AnimateRoute(routeAnimB, routeNormB, Mathf.Repeat(t * 1.18f + 0.34f, 1f))                                                                                                      ;
        AnimateRoute(routeAnimC, routeNormC, Mathf.Repeat(t * 1.18f + 0.68f, 1f))                                                                                                      ;
        SetRouteAlpha(routeAnimA, returnAlpha); SetRouteAlpha(routeAnimB, returnAlpha); SetRouteAlpha(routeAnimC, returnAlpha);

        Vector2 headA = null != routeAnimA && null != routeAnimA.head ? routeAnimA.head.anchorMin : new Vector2(-2f, -2f)                                                              ;
        Vector2 headB = null != routeAnimB && null != routeAnimB.head ? routeAnimB.head.anchorMin : new Vector2(-2f, -2f)                                                              ;
        Vector2 headC = null != routeAnimC && null != routeAnimC.head ? routeAnimC.head.anchorMin : new Vector2(-2f, -2f)                                                              ;
        for (int i = 0; i < nodePulse.Length; i++) {
            float near = 0f                                                                                                                                                            ;
            if (returnAlpha > 0.01f) {
                near = Mathf.Max(near, 1f - Mathf.Clamp01(Vector2.Distance(headA, hexNorm[i]) / 0.10f))                                                                                ;
                near = Mathf.Max(near, 1f - Mathf.Clamp01(Vector2.Distance(headB, hexNorm[i]) / 0.10f))                                                                                ;
                near = Mathf.Max(near, 1f - Mathf.Clamp01(Vector2.Distance(headC, hexNorm[i]) / 0.10f))                                                                                ;
            }
            bool inherited = 1 == (i & 1)                                                                                                                                              ;
            bool dependency = CentreViewMode.Dependency == viewMode                                                                                                                    ;
            bool selectedInherited =
                routeMenuOn &&
                (('A' == routeAnchor && 3 == i) ||
                 ('B' == routeAnchor && 5 == i) ||
                 ('C' == routeAnchor && 1 == i))                                                                                                                                       ;

            float dependencyScale = dependency && inherited ? (selectedInherited ? 0.18f : 0.09f) : 0f                                                                                 ;
            nodePulse[i].localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(Time.unscaledTime * 3f + i) + near * 0.30f + dependencyScale)                                              ;

            Image image = nodePulseImages[i]                                                                                                                                           ;
            if (null == image) {
                continue                                                                                                                                                               ;
            }

            Color baseColour = 0 == (i & 1) ? GOLD : CYAN                                                                                                                              ;
            float alpha = 0.08f + near * 0.22f                                                                                                                                         ;
            if (dependency && inherited) {
                baseColour = selectedInherited ? GOLD2 : CYAN2                                                                                                                         ;
                alpha      = selectedInherited ? 0.34f : 0.18f                                                                                                                         ;
            }
            image.color = new Color(baseColour.r, baseColour.g, baseColour.b, alpha)                                                                                                   ;
        }
    }

    private void UpdateRadialGapStatic() {
        if (gapTex == null || gapPx == null) {
            return                                                                                                                                                                     ;
        }
        int w     = gapTexW, h = gapTexH                                                                                                                                               ;
        int bandY = (int)(Time.unscaledTime * 27f) % h                                                                                                                                 ;
        for (int y = 0; y < h; y++) {
            gapSeed        = gapSeed * 1664525u + 1013904223u                                                                                                                          ;
            float rowNoise = (gapSeed & 255u) / 255f                                                                                                                                   ;
            float scanline = ((y & 1) == 0) ? 0.60f : 1f                                                                                                                               ;
            int dy             = Mathf.Abs(y - bandY)                                                                                                                                  ;
            dy                 = Mathf.Min(dy, h - dy)                                                                                                                                 ;
            float interference = Mathf.Clamp01(1f - dy / 12f) * 0.27f                                                                                                                  ;
            float vy           = Mathf.Abs((y + 0.5f) / h * 2f - 1f)                                                                                                                   ;
            for (int x = 0; x < w; x++) {
                gapSeed ^= gapSeed << 13                                                                                                                                               ;
                gapSeed ^= gapSeed >> 17                                                                                                                                               ;
                gapSeed ^= gapSeed << 5                                                                                                                                                ;
                float grain     = (gapSeed & 255u) / 255f                                                                                                                              ;
                float vx        = Mathf.Abs((x + 0.5f) / w * 2f - 1f)                                                                                                                  ;
                float vignette  = Mathf.Clamp01((1f - vx * vx * .65f) * (1f - vy * vy * .28f))                                                                                         ;
                float luminance = Mathf.Clamp01((grain * .76f + rowNoise * .24f + interference) * scanline)                                                                            ;
                byte grey       = (byte)Mathf.RoundToInt(36f + 184f * luminance)                                                                                                       ;
                byte opacity    = (byte)Mathf.RoundToInt((0.10f + 0.56f * grain + interference) * vignette * 255f)                                                                     ;
                gapPx[y * w + x] = new Color32(
                    (byte)Mathf.Max(0, grey - 5), grey,
                    (byte)Mathf.Min(255, grey + 11), opacity)                                                                                                                          ;
            }
        }
        gapTex.SetPixels32(gapPx)                                                                                                                                                      ;
        gapTex.Apply(false, false)                                                                                                                                                     ;
    }

    private void SetRouteAlpha(RouteAnimator anim, float alpha) {
        if (null == anim) {
            return                                                                                                                                                                     ;
        }
        if (null != anim.headImage) {
            anim.headImage.color = new Color(anim.colour.r, anim.colour.g, anim.colour.b, alpha)                                                                                       ;
        }
        for (int i = 0; i < anim.tailImages.Count; i++) {
            Image image = anim.tailImages[i]                                                                                                                                           ;
            if (null == image) {
                continue                                                                                                                                                               ;
            }
            float n     = i / Mathf.Max(1f, anim.tailImages.Count - 1f)                                                                                                                ;
            image.color = new Color(anim.colour.r, anim.colour.g, anim.colour.b, alpha * Mathf.Lerp(0.20f, 0.018f, n))                                                                 ;
        }
    }

    private void AnimateRoute(RouteAnimator anim, Vector2[] path, float t) {
        if (null == anim || null == path || path.Length < 2) {
            return                                                                                                                                                                     ;
        }
        Vector2 p = EvaluatePolyline(path, t)                                                                                                                                          ;
        SetAnchor(anim.head, p, 9f, 9f)                                                                                                                                                ;
        for (int i = 0; i < anim.tail.Count; i++) {
            float tt = Mathf.Repeat(t - (i + 1) * 0.035f, 1f)                                                                                                                          ;
            float sz = Mathf.Max(3.0f, 6.0f - i * 0.42f)                                                                                                                               ;
            SetAnchor(anim.tail[i], EvaluatePolyline(path, tt), sz, sz)                                                                                                                ;
            Image im = anim.tailImages[i]                                                                                                                                              ;
            if (null != im) {
                im.color = new Color(anim.colour.r, anim.colour.g, anim.colour.b, Mathf.Lerp(0.24f, 0.025f, i / Mathf.Max(1f, anim.tail.Count - 1f)))                                  ;
            }
        }
    }

    private void RenderIntervalGraphLegacy() {
        Color32[] pixels = new Color32[GraphTexW * GraphTexH]                                                                                                                          ;
        Fill(pixels, ToC32(Hex("0C101B")))                                                                                                                                             ;

        const int sampleCount = 257                                                                                                                                                    ;
        const int left        = 12                                                                                                                                                     ;
        const int right       = GraphTexW - 12                                                                                                                                         ;
        const int bottom      = 10                                                                                                                                                     ;
        const int top         = GraphTexH - 10                                                                                                                                         ;

        double lambdaMin  = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                            ;
        double lambdaMax  = OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                                            ;
        double[] lambdas  = new double[sampleCount]                                                                                                                                    ;
        double[] energies = new double[sampleCount]                                                                                                                                    ;
        double energyMin  = double.PositiveInfinity                                                                                                                                    ;
        double energyMax  = double.NegativeInfinity                                                                                                                                    ;

        for (int i = 0; i < sampleCount; i++) {
            double t      = i / (double)(sampleCount - 1)                                                                                                                              ;
            double lambda = lambdaMin + (lambdaMax - lambdaMin) * t                                                                                                                    ;
            double phi    = OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lambda, calc.CurrentQ)                                                                                    ;
            var state     = OmnisyndeticBaryonCalculator.Register.State(lambda, phi)                                                                                                   ;
            double energy = OmnisyndeticBaryonCalculator.Register.Energies(lambda, state.ClosureDeviationMagnitude, state.C).ETot                                                      ;

            lambdas[i]  = lambda                                                                                                                                                       ;
            energies[i] = energy                                                                                                                                                       ;

            if (double.IsFinite(energy) && 0.0 < energy) {
                energyMin = Math.Min(energyMin, energy)                                                                                                                                ;
                energyMax = Math.Max(energyMax, energy)                                                                                                                                ;
            }
        }

        grReady = double.IsFinite(energyMin) && double.IsFinite(energyMax) && energyMax > energyMin                                                                                    ;
        if (!grReady) {
            intGraphTex.SetPixels32(pixels)                                                                                                                                            ;
            intGraphTex.Apply(false, false)                                                                                                                                            ;
            return                                                                                                                                                                     ;
        }

        grLamMin = lambdaMin                                                                                                                                                           ;
        grLamMax = lambdaMax                                                                                                                                                           ;
        grEMin   = energyMin / 1.06                                                                                                                                                    ;
        grEMax   = energyMax * 1.06                                                                                                                                                    ;

        for (int i = 0; i <= 4; i++) {
            int x = left + (right - left) * i / 4                                                                                                                                      ;
            int y = bottom + (top - bottom) * i / 4                                                                                                                                    ;
            DrawLine(
                pixels,
                GraphTexW,
                GraphTexH,
                new Vector2(x, bottom),
                new Vector2(x, top),
                1,
                new Color32(119, 142, 175, 28))                                                                                                                                        ;
            DrawLine(
                pixels,
                GraphTexW,
                GraphTexH,
                new Vector2(left, y),
                new Vector2(right, y),
                1,
                new Color32(119, 142, 175, 28))                                                                                                                                        ;
        }

        int lambdaZeroX = Mathf.RoundToInt(Mathf.Lerp(
            left,
            right,
            Norm(OmnisyndeticBaryonCalculator.Register.Lambda0, grLamMin, grLamMax)))                                                                                                  ;
        DrawLine(
            pixels,
            GraphTexW,
            GraphTexH,
            new Vector2(lambdaZeroX, bottom),
            new Vector2(lambdaZeroX, top),
            1,
            new Color32(176, 155, 213, 92))                                                                                                                                            ;

        if (cacheIntv.Ok) {
            int bandLowY = Mathf.RoundToInt(Mathf.Lerp(
                bottom,
                top,
                LogNorm(cacheIntv.EMin, grEMin, grEMax)))                                                                                                                              ;
            int bandHighY = Mathf.RoundToInt(Mathf.Lerp(
                bottom,
                top,
                LogNorm(cacheIntv.EMax, grEMin, grEMax)))                                                                                                                              ;

            DrawLine(
                pixels,
                GraphTexW,
                GraphTexH,
                new Vector2(left, bandLowY),
                new Vector2(right, bandLowY),
                1,
                new Color32(138, 165, 203, 58))                                                                                                                                        ;
            DrawLine(
                pixels,
                GraphTexW,
                GraphTexH,
                new Vector2(left, bandHighY),
                new Vector2(right, bandHighY),
                1,
                new Color32(138, 165, 203, 58))                                                                                                                                        ;
        }

        Vector2[] fullCurve = new Vector2[sampleCount]                                                                                                                                 ;
        for (int i = 0; i < sampleCount; i++) {
            fullCurve[i] = new Vector2(
                Mathf.Lerp(left, right, Norm(lambdas[i], grLamMin, grLamMax)),
                Mathf.Lerp(bottom, top, LogNorm(energies[i], grEMin, grEMax)))                                                                                                         ;
        }

        DrawPolyGlow(
            pixels,
            GraphTexW,
            GraphTexH,
            fullCurve,
            new Color32(204, 177, 255, 240),
            1,
            4,
            22)                                                                                                                                                                        ;

        if (cacheIntv.Ok &&
            OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(
                calc.CurrentL,
                calc.CurrentU,
                calc.CurrentQ,
                out var interval)) {
            for (int i = 0; i < sampleCount - 1; i++) {
                double midLambda = 0.5 * (lambdas[i] + lambdas[i + 1])                                                                                                                 ;
                bool lower =
                    interval.LambdaLMin <= midLambda &&
                    midLambda <= interval.LambdaLMax                                                                                                                                   ;
                bool upper =
                    double.IsFinite(interval.LambdaUMin) &&
                    interval.LambdaUMin <= midLambda &&
                    midLambda <= interval.LambdaUMax                                                                                                                                   ;

                if (!lower && !upper) {
                    continue                                                                                                                                                           ;
                }

                DrawLine(
                    pixels,
                    GraphTexW,
                    GraphTexH,
                    fullCurve[i],
                    fullCurve[i + 1],
                    3,
                    ToC32(PROBE))                                                                                                                                                      ;
            }
        }

        intGraphTex.SetPixels32(pixels)                                                                                                                                                ;
        intGraphTex.Apply(false, false)                                                                                                                                                ;
    }


    #endregion

    #region UI controls and drawing helpers
    private TextMeshProUGUI BuildInfoCard(RectTransform parent, string title, float yMin, float yMax, float bodySize) {
        var card     = CreatePanel(parent, title, new Vector2(0.045f, yMin), new Vector2(0.955f, yMax), CARD)                                                                          ;
        Color accent = PURPLE                                                                                                                                                          ;
        if (title.Contains("FINITE")) {
            accent = CYAN                                                                                                                                                              ;
        }
        else if (title.Contains("ENERGY")) {
            accent = CYAN2                                                                                                                                                             ;
        }
        else if (title.Contains("RETURNED CELL")) {
            accent = MAGENTA                                                                                                                                                           ;
        }
        else if (title.Contains("POSITION")) {
            accent = PURPLE                                                                                                                                                            ;
        }
        else if (title.Contains("SPIN") || title.Contains("PARTNER")) {
            accent = MAGENTA                                                                                                                                                           ;
        }
        else if (title.Contains("INTERACTION")) {
            accent = PURPLE                                                                                                                                                            ;
        }
        else if (title.Contains("LIVE")) {
            accent = CYAN2                                                                                                                                                             ;
        }

        var heading=AddText(card, title, 12.9f, accent, FontStyles.Bold,
            new Vector2(.060f,.805f),new Vector2(.94f,.960f),
            TextAlignmentOptions.Left,.45f)                                                                                                                                            ;
        heading.enableAutoSizing   = true                                                                                                                                              ;
        heading.fontSizeMin        = 11.5f                                                                                                                                             ;
        heading.fontSizeMax        = 12.9f                                                                                                                                             ;
        heading.enableWordWrapping = false                                                                                                                                             ;
        heading.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                        ;
        var line                   = MakeRect(card, "Title rule", new Vector2(.061f,.776f), new Vector2(.939f,.779f))                                                                  ;
        AddImage(line, new Color(accent.r, accent.g, accent.b,.15f))                                                                                                                   ;
        var body = AddText(card,"--",bodySize,TEXT,FontStyles.Normal,
            new Vector2(.062f,.080f),new Vector2(.938f,.748f),TextAlignmentOptions.TopLeft)                                                                                            ;
        body.lineSpacing      = 4.2f                                                                                                                                                   ;
        body.enableAutoSizing = true                                                                                                                                                   ;
        body.fontSizeMin      = 10.8f                                                                                                                                                  ;
        body.fontSizeMax      = bodySize                                                                                                                                               ;
        body.overflowMode     = TextOverflowModes.Truncate                                                                                                                             ;
        return body                                                                                                                                                                    ;
    }

    private TextMeshProUGUI BuildControlLabel(RectTransform parent, string title, string detail, float y, float detailHeight = 0.045f) {
        var titleText = AddText(parent, title, 12.6f, TEXT, FontStyles.Bold, new Vector2(0.06f, y - 0.022f), new Vector2(0.94f, y + 0.010f), TextAlignmentOptions.Left)                ;
        titleText.enableAutoSizing = false                                                                                                                                             ;
        var detailText = AddText(parent, detail, 9.5f, MUTED, FontStyles.Italic, new Vector2(0.06f, y - 0.058f), new Vector2(0.94f, y - 0.024f), TextAlignmentOptions.TopLeft)         ;
        detailText.lineSpacing      = 2f                                                                                                                                               ;
        detailText.enableAutoSizing = true                                                                                                                                             ;
        detailText.fontSizeMin      = 8.4f                                                                                                                                             ;
        detailText.fontSizeMax      = 9.5f                                                                                                                                             ;
        detailText.overflowMode     = TextOverflowModes.Overflow                                                                                                                       ;
        return detailText                                                                                                                                                              ;
    }

    private void AddMiniLambdaGuide(RectTransform parent) {
        var rail = MakeRect(parent, "Mini axis rail", new Vector2(0.0f, 0.22f), new Vector2(0.74f, 0.42f))                                                                             ;
        AddImage(rail, new Color(TEXT.r, TEXT.g, TEXT.b, 0.10f))                                                                                                                       ;

        void Tick(string name, float x, Color c, float h, float yMin, float yMax) {
            var t       = MakeRect(parent, name, new Vector2(x, yMin), new Vector2(x, yMax))                                                                                           ;
            t.sizeDelta = new Vector2(2f, h)                                                                                                                                           ;
            AddImage(t, c)                                                                                                                                                             ;
        }

        Tick("Mini λ0", 0.37f, new Color(GOLD.r, GOLD.g, GOLD.b, 0.75f), 0f, 0.12f, 0.56f)                                                                                             ;
        Tick("Mini λ twin", 0.61f, new Color(CYAN.r, CYAN.g, CYAN.b, 0.60f), 0f, 0.15f, 0.53f)                                                                                         ;
    }

    private TMP_InputField CreateDashboardInput(RectTransform parent, Vector2 min, Vector2 max, string initialText) {
        var rt                   = MakeRect(parent, "Input", min, max)                                                                                                                 ;
        var background           = AddImage(rt, Hex("22202E"))                                                                                                                         ;
        background.sprite        = inputSpr                                                                                                                                            ;
        background.color         = Color.white                                                                                                                                         ;
        background.type          = Image.Type.Sliced                                                                                                                                   ;
        background.raycastTarget = true                                                                                                                                                ;
        var input                = rt.gameObject.AddComponent<TMP_InputField>()                                                                                                        ;
        input.targetGraphic      = background                                                                                                                                          ;
        input.lineType           = TMP_InputField.LineType.SingleLine                                                                                                                  ;
        input.contentType        = TMP_InputField.ContentType.Standard                                                                                                                 ;
        input.interactable       = true                                                                                                                                                ;

        var viewport = MakeRect(rt, "Text Area", new Vector2(0.035f, 0.08f), new Vector2(0.965f, 0.92f))                                                                               ;
        viewport.gameObject.AddComponent<RectMask2D>()                                                                                                                                 ;
        var text = AddText(viewport, initialText ?? "", 13.2f, TEXT, FontStyles.Normal, Vector2.zero, Vector2.one, TextAlignmentOptions.MidlineLeft)                                   ;
        text.enableWordWrapping = false                                                                                                                                                ;
        text.overflowMode       = TextOverflowModes.Masking                                                                                                                            ;
        text.raycastTarget      = false                                                                                                                                                ;
        input.textViewport      = viewport                                                                                                                                             ;
        input.textComponent     = text                                                                                                                                                 ;
        input.SetTextWithoutNotify(initialText ?? "")                                                                                                                                  ;
        input.ForceLabelUpdate()                                                                                                                                                       ;
        return input                                                                                                                                                                   ;
    }

    private TMP_Dropdown CreateDashboardDropdown(RectTransform parent, Vector2 min, Vector2 max) {
        var rt                   = MakeRect(parent, "Dropdown", min, max)                                                                                                              ;
        var background           = AddImage(rt, Hex("22202E"))                                                                                                                         ;
        background.sprite        = inputSpr                                                                                                                                            ;
        background.color         = Color.white                                                                                                                                         ;
        background.type          = Image.Type.Sliced                                                                                                                                   ;
        background.raycastTarget = true                                                                                                                                                ;
        var dropdown             = rt.gameObject.AddComponent<TMP_Dropdown>()                                                                                                          ;
        dropdown.targetGraphic   = background                                                                                                                                          ;
        dropdown.interactable    = true                                                                                                                                                ;

        var caption = AddText(rt, "", 13f, TEXT, FontStyles.Normal, new Vector2(0.04f, 0.06f), new Vector2(0.88f, 0.94f), TextAlignmentOptions.MidlineLeft)                            ;
        caption.enableWordWrapping = false                                                                                                                                             ;
        caption.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                        ;
        dropdown.captionText       = caption                                                                                                                                           ;

        var arrow = AddText(rt, "⌄", 15f, MUTED, FontStyles.Bold, new Vector2(0.88f, 0.04f), new Vector2(0.98f, 0.96f), TextAlignmentOptions.Center)                                   ;
        arrow.raycastTarget = false                                                                                                                                                    ;

        var template                = MakeRect(rt, "Template", new Vector2(0f, 0f), new Vector2(1f, 0f))                                                                               ;
        template.pivot              = new Vector2(0.5f, 1f)                                                                                                                            ;
        template.anchoredPosition   = new Vector2(0f, -3f)                                                                                                                             ;
        template.sizeDelta          = new Vector2(0f, 220f)                                                                                                                            ;
        var templateImage           = AddImage(template, Hex("191721"))                                                                                                                ;
        templateImage.sprite        = panelSpr                                                                                                                                         ;
        templateImage.type          = Image.Type.Sliced                                                                                                                                ;
        templateImage.raycastTarget = true                                                                                                                                             ;
        var scroll                  = template.gameObject.AddComponent<ScrollRect>()                                                                                                   ;
        scroll.horizontal           = false                                                                                                                                            ;
        scroll.vertical             = true                                                                                                                                             ;
        scroll.movementType         = ScrollRect.MovementType.Clamped                                                                                                                  ;

        var viewport                = MakeRect(template, "Viewport", new Vector2(0.015f, 0.02f), new Vector2(0.985f, 0.98f))                                                           ;
        var viewportImage           = AddImage(viewport, new Color(0f, 0f, 0f, 0.001f))                                                                                                ;
        viewportImage.raycastTarget = true                                                                                                                                             ;
        viewport.gameObject.AddComponent<RectMask2D>()                                                                                                                                 ;
        scroll.viewport = viewport                                                                                                                                                     ;

        var content       = MakeRect(viewport, "Content", new Vector2(0f, 1f), new Vector2(1f, 1f))                                                                                    ;
        content.pivot     = new Vector2(0.5f, 1f)                                                                                                                                      ;
        content.sizeDelta = Vector2.zero                                                                                                                                               ;
        scroll.content    = content                                                                                                                                                    ;

        var item                     = MakeRect(content, "Item", new Vector2(0f, 1f), new Vector2(1f, 1f))                                                                             ;
        item.pivot                   = new Vector2(0.5f, 1f)                                                                                                                           ;
        item.sizeDelta               = new Vector2(0f, 30f)                                                                                                                            ;
        var itemBackground           = AddImage(item, Hex("22202E"))                                                                                                                   ;
        itemBackground.raycastTarget = true                                                                                                                                            ;
        var toggle                   = item.gameObject.AddComponent<Toggle>()                                                                                                          ;
        toggle.targetGraphic         = itemBackground                                                                                                                                  ;

        var check                 = MakeRect(item, "Item Checkmark", new Vector2(0.025f, 0.24f), new Vector2(0.075f, 0.76f))                                                           ;
        var checkImage            = AddImage(check, CYAN)                                                                                                                              ;
        checkImage.sprite         = circSpr                                                                                                                                            ;
        checkImage.preserveAspect = true                                                                                                                                               ;
        toggle.graphic            = checkImage                                                                                                                                         ;

        var itemText = AddText(item, "Option", 12f, TEXT, FontStyles.Normal, new Vector2(0.10f, 0.05f), new Vector2(0.97f, 0.95f), TextAlignmentOptions.MidlineLeft)                   ;
        itemText.enableWordWrapping = false                                                                                                                                            ;
        itemText.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                       ;

        dropdown.template = template                                                                                                                                                   ;
        dropdown.itemText = itemText                                                                                                                                                   ;
        dropdown.options  = new List<TMP_Dropdown.OptionData>()                                                                                                                        ;
        template.gameObject.SetActive(false)                                                                                                                                           ;
        return dropdown                                                                                                                                                                ;
    }

    private Slider CreateSlider(RectTransform parent, Vector2 min, Vector2 max, double minVal, double maxVal, double value, Color handleColour) {
        var rt                = MakeRect(parent, "Slider", min, max)                                                                                                                   ;
        var hitArea           = rt.gameObject.AddComponent<Image>()                                                                                                                    ;
        hitArea.color         = new Color(1f, 1f, 1f, 0.001f)                                                                                                                          ;
        hitArea.raycastTarget = true                                                                                                                                                   ;

        var slider          = rt.gameObject.AddComponent<Slider>()                                                                                                                     ;
        slider.minValue     = (float)minVal                                                                                                                                            ;
        slider.maxValue     = (float)maxVal                                                                                                                                            ;
        slider.value        = (float)value                                                                                                                                             ;
        slider.wholeNumbers = false                                                                                                                                                    ;
        slider.direction    = Slider.Direction.LeftToRight                                                                                                                             ;

        var bg = MakeRect(rt, "Background", new Vector2(0f, 0.45f), new Vector2(1f, 0.55f))                                                                                            ;
        AddImage(bg, Hex("584253"))                                                                                                                                                    ;

        var leftTint = MakeRect(rt, "Outer half", new Vector2(0f, 0.46f), new Vector2(0.50f, 0.54f))                                                                                   ;
        AddImage(leftTint, new Color(CYAN.r, CYAN.g, CYAN.b, 0.18f))                                                                                                                   ;
        var rightTint = MakeRect(rt, "Inner half", new Vector2(0.50f, 0.46f), new Vector2(1f, 0.54f))                                                                                  ;
        AddImage(rightTint, new Color(PURPLE.r, PURPLE.g, PURPLE.b, 0.20f))                                                                                                            ;

        var fillArea    = MakeRect(rt, "Fill Area", new Vector2(0.01f, 0.35f), new Vector2(0.99f, 0.65f))                                                                              ;
        var fill        = MakeRect(fillArea, "Fill", Vector2.zero, Vector2.one)                                                                                                        ;
        var fillImg     = AddImage(fill, new Color(handleColour.r, handleColour.g, handleColour.b, 0.14f))                                                                             ;
        slider.fillRect = fill                                                                                                                                                         ;

        var handleArea   = MakeRect(rt, "Handle Slide Area", new Vector2(0.01f, 0f), new Vector2(0.99f, 1f))                                                                           ;
        var handle       = MakeRect(handleArea, "Handle", Vector2.zero, Vector2.zero)                                                                                                  ;
        handle.sizeDelta = new Vector2(15f, 15f)                                                                                                                                       ;
        var handleImg    = AddImage(handle, handleColour); handleImg.sprite = circSpr; handleImg.preserveAspect = true                                                                ;
        var outline = handle.gameObject.AddComponent<Outline>(); outline.effectColor = new Color(handleColour.r, handleColour.g, handleColour.b, 0.34f); outline.effectDistance = new Vector2(2f, -2f);
        slider.handleRect       = handle                                                                                                                                               ;
        handleImg.raycastTarget = false                                                                                                                                                ;
        slider.targetGraphic    = hitArea                                                                                                                                              ;
        slider.interactable     = true                                                                                                                                                 ;
        var trigger             = rt.gameObject.AddComponent<EventTrigger>()                                                                                                           ;
        trigger.triggers        = new List<EventTrigger.Entry>()                                                                                                                       ;
        AddSliderTrigger(trigger, EventTriggerType.PointerDown, slider, rt)                                                                                                            ;
        AddSliderTrigger(trigger, EventTriggerType.Drag, slider, rt)                                                                                                                   ;

        return slider                                                                                                                                                                  ;
    }

    private void AddSliderTrigger(EventTrigger trigger, EventTriggerType type, Slider slider, RectTransform surface) {
        var entry = new EventTrigger.Entry { eventID = type }                                                                                                                          ;
        entry.callback.AddListener(data => SetSliderFromPointer(slider, surface, data))                                                                                                ;
        trigger.triggers.Add(entry)                                                                                                                                                    ;
    }

    private void SetSliderFromPointer(Slider slider, RectTransform surface, BaseEventData data) {
        if (null == slider || null == surface || !slider.interactable) {
            return                                                                                                                                                                     ;
        }
        var eventData = data as PointerEventData                                                                                                                                       ;
        if (null == eventData) {
            return                                                                                                                                                                     ;
        }
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(surface, eventData.position, eventData.pressEventCamera, out var local)) {
            return                                                                                                                                                                     ;
        }
        Rect r       = surface.rect                                                                                                                                                    ;
        float n      = Mathf.InverseLerp(r.xMin, r.xMax, local.x)                                                                                                                      ;
        slider.value = Mathf.Lerp(slider.minValue, slider.maxValue, Mathf.Clamp01(n))                                                                                                  ;
    }

    private RouteAnimator CreateRouteAnimator(RectTransform parent, Color c) {
        var r = new RouteAnimator { colour = c, head = CreateGlowDot(parent, c, 9f) }                                                                                                  ;
        r.headImage = r.head.GetComponent<Image>()                                                                                                                                     ;
        for (int i = 0; i < 6; i++) {
            RectTransform dot = CreateGlowDot(parent, c, 5f)                                                                                                                           ;
            r.tail.Add(dot)                                                                                                                                                            ;
            r.tailImages.Add(dot.GetComponent<Image>())                                                                                                                                ;
        }
        return r                                                                                                                                                                       ;
    }

    private RectTransform CreateGlowDot(RectTransform parent, Color c, float size) {
        var rt       = MakeRect(parent, "Glow dot", Vector2.zero, Vector2.zero)                                                                                                        ;
        rt.sizeDelta = new Vector2(size, size)                                                                                                                                         ;
        var img      = AddImage(rt, c); img.sprite = circSpr; img.preserveAspect = true                                                                                               ;
        var ol = rt.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(c.r, c.g, c.b, 0.35f); ol.effectDistance = new Vector2(2f, -2f);
        return rt                                                                                                                                                                      ;
    }

    private TextMeshProUGUI AddValueChip(RectTransform parent, string label, string value, Vector2 min, Vector2 max) {
        var rt = CreatePanel(parent, "Value " + label, min, max, Hex("33232D"))                                                                                                        ;
        AddText(rt, label, 7.7f, MUTED, FontStyles.Normal, new Vector2(0.04f, 0.56f), new Vector2(0.96f, 0.95f), TextAlignmentOptions.Center)                                          ;
        return AddText(rt, value, 11.5f, TEXT, FontStyles.Bold, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.64f), TextAlignmentOptions.Center)                                     ;
    }

    private Button CreateButton(RectTransform parent, string label, Vector2 min, Vector2 max, bool secondary = false) {
        var rt=MakeRect(parent,label,min,max)                                                                                                                                          ; // RectTransform
        bool mint=label.Equals("RESET",StringComparison.OrdinalIgnoreCase) ||
            label.Equals("RESET ROUTE",StringComparison.OrdinalIgnoreCase)                                                                                                             ;
        var img             = AddImage(rt,Color.white)                                                                                                                                 ;
        img.sprite          = mint?statusSpr:(secondary?idleSpr:activeSpr)                                                                                                             ;
        img.color           = Color.white                                                                                                                                              ;
        img.type            = Image.Type.Sliced                                                                                                                                        ;
        img.raycastTarget   = true                                                                                                                                                     ;
        var btn             = rt.gameObject.AddComponent<Button>()                                                                                                                     ; // Button
        btn.targetGraphic   = img                                                                                                                                                      ;
        btn.transition      = Selectable.Transition.ColorTint                                                                                                                          ;
        var cb              = btn.colors                                                                                                                                               ;
        cb.normalColor      = Color.white                                                                                                                                              ;
        cb.highlightedColor = secondary?Hex("D7D9E7"):Hex("FFF6FF")                                                                                                                    ;
        cb.pressedColor     = secondary?Hex("9AA0BA"):Hex("B98CD8")                                                                                                                    ;
        cb.selectedColor    = Color.white                                                                                                                                              ;
        cb.disabledColor    = Hex("887D90")                                                                                                                                            ;
        cb.colorMultiplier  = 1f                                                                                                                                                       ;
        cb.fadeDuration     = .11f                                                                                                                                                     ;
        btn.colors          = cb                                                                                                                                                       ;
        var title=AddText(rt,label,11.9f,mint?CYAN2:(secondary?Hex("EDEBF5"):Hex("20122F")),
            FontStyles.Bold,new Vector2(.05f,0),new Vector2(.95f,1),TextAlignmentOptions.Center,.28f)                                                                                  ;
        title.enableAutoSizing   = true                                                                                                                                                ;
        title.enableWordWrapping = false                                                                                                                                               ;
        title.fontSizeMin        = 9.7f                                                                                                                                                ;
        title.fontSizeMax        = 11.9f                                                                                                                                               ;
        title.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                          ;
        return btn                                                                                                                                                                     ;
    }

    private RectTransform CreatePanel(RectTransform parent,string name,Vector2 min,Vector2 max,Color colour) {
        var rt  = MakeRect(parent,name,min,max)                                                                                                                                        ;
        var img = AddImage(rt,Color.white)                                                                                                                                             ;
        bool shell=name=="Controls"||name=="Register"||name=="Report"||
            name=="Classifier controls"||name=="Geometric baryon classifier"||
            name=="Six-site register"||name=="Results"||name=="Classifier"                                                                                                             ;
        bool stage=name=="Hero"||name=="Complete table"||name=="Decay focus"||
            name=="Worked derivation"||name=="Reverse audit"||name=="Register workspace"||
            name=="Workspace"                                                                                                                                                          ;
        img.sprite = shell?frameSpr:stage?stageSpr:insetSpr                                                                                                                            ;
        img.type   = Image.Type.Sliced                                                                                                                                                 ;
        img.color  = Color.white                                                                                                                                                       ;
        return rt                                                                                                                                                                      ;
    }

    private TextMeshProUGUI AddText(RectTransform parent, string text, float size, Color colour, FontStyles style, Vector2 min, Vector2 max, TextAlignmentOptions align, float spacing = 0f) {
        var rt  = MakeRect(parent, "Text", min, max)                                                                                                                                   ;
        var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>()                                                                                                                        ;
        if (null != font) {
            tmp.font = font                                                                                                                                                            ;
        }
        tmp.text = text; tmp.fontSize = size; tmp.color = colour; tmp.fontStyle = style; tmp.alignment = align; tmp.characterSpacing = spacing;
        tmp.enableWordWrapping = true; tmp.overflowMode = TextOverflowModes.Overflow; tmp.raycastTarget = false;
        return tmp                                                                                                                                                                     ;
    }

    private void StyleControl(GameObject go) {
        foreach (var img in go.GetComponentsInChildren<Image>(true)) {
            string n = img.gameObject.name.ToLowerInvariant()                                                                                                                          ;
            if (n.Contains("arrow") || n.Contains("checkmark")) {
                img.color = TEXT                                                                                                                                                       ;
            }
            else if (n.Contains("scrollbar")) {
                img.color = new Color(PURPLE.r, PURPLE.g, PURPLE.b, 0.30f)                                                                                                             ;
            }
            else if (n.Contains("background") || n.Contains("viewport") || n.Contains("template") || n.Contains("dropdown")) {
                img.color = Hex("17151F")                                                                                                                                              ;
            }
            else if (n.Contains("fill")) {
                img.color = new Color(PURPLE.r, PURPLE.g, PURPLE.b, 0.16f)                                                                                                             ;
            }
            else img.color = Hex("1C2331")                                                                                                                                             ;
        }
        foreach (var t in go.GetComponentsInChildren<TMP_Text>(true)) {
            if (null != font) {
                t.font = font                                                                                                                                                          ;
            }
            t.color              = TEXT                                                                                                                                                ;
            t.enableWordWrapping = false                                                                                                                                               ;
            t.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                          ;
        }
    }

    private void AddDivider(RectTransform parent, float y) {
        var rt       = MakeRect(parent, "Divider", new Vector2(0.055f, y), new Vector2(0.945f, y))                                                                                     ;
        rt.sizeDelta = new Vector2(0f, 1.2f); AddImage(rt, BORDER)                                                                                                                    ;
    }

    private Image AddImage(RectTransform rt, Color colour) {
        var img = rt.gameObject.GetComponent<Image>(); if (null == img) img = rt.gameObject.AddComponent<Image>();
        img.color = colour; img.raycastTarget = false; return img;
    }

    private RectTransform MakeRect(RectTransform parent, string name, Vector2 min, Vector2 max) {
        var go = new GameObject(name, typeof(RectTransform))                                                                                                                           ;
        var rt = go.GetComponent<RectTransform>(); rt.SetParent(parent, false); Place(rt, min, max); return rt                                                                        ;
    }

    private static void Place(RectTransform rt, Vector2 min, Vector2 max) {
        rt.anchorMin = min; rt.anchorMax = max; rt.pivot = new Vector2(0.5f, 0.5f); rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; rt.localScale = Vector3.one;
    }

    private static void Stretch(RectTransform rt) {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    private static void SetAnchor(RectTransform rt, Vector2 anchor, float w, float h) {
        rt.anchorMin = rt.anchorMax = anchor; rt.anchoredPosition = Vector2.zero; rt.sizeDelta = new Vector2(w, h);
    }

    private static void SetAnchoredLabel(RectTransform rt, Vector2 anchor, float w, float h) => SetAnchor(rt, anchor, w, h)                                                            ;

    private void EnsureEventSystem() {
        if (null == FindObjectOfType<EventSystem>()) {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule))                                                                                          ;
        }
    }

    private void ResetToProton() {
        calc.ResetToProtonFromUI()                                                                                                                                                     ;
        lastStKey = ""                                                                                                                                                                 ;
        animEpoch = Time.unscaledTime                                                                                                                                                  ;
    }


    private static void Fill(Color32[] px, Color32 c) {
        for (int i = 0; i < px.Length; i++) {
            px[i] = c                                                                                                                                                                  ;
        }
    }

    private static void Plot(Color32[] px, int w, int h, int x, int y, Color32 src) {
        if (x < 0 || y < 0 || x >= w || y >= h) {
            return                                                                                                                                                                     ;
        }
        int idx = y * w + x                                                                                                                                                            ;
        px[idx] = Blend(px[idx], src)                                                                                                                                                  ;
    }

    private static Color32 Blend(Color32 dst, Color32 src) {
        float sourceAlpha = src.a / 255f                                                                                                                                               ;
        if (sourceAlpha <= 0f) {
            return dst                                                                                                                                                                 ;
        }
        if (sourceAlpha >= 1f) {
            return src                                                                                                                                                                 ;
        }
        float destAlpha = dst.a / 255f                                                                                                                                                 ;
        float outAlpha  = sourceAlpha + destAlpha * (1f - sourceAlpha)                                                                                                                 ;
        if (outAlpha <= 0f) {
            return new Color32(0, 0, 0, 0)                                                                                                                                             ;
        }
        float sourceWeight = sourceAlpha / outAlpha                                                                                                                                    ;
        float destWeight   = destAlpha * (1f - sourceAlpha) / outAlpha                                                                                                                 ;
        return new Color32(
            (byte)Mathf.Clamp(Mathf.RoundToInt(src.r * sourceWeight + dst.r * destWeight), 0, 255),
            (byte)Mathf.Clamp(Mathf.RoundToInt(src.g * sourceWeight + dst.g * destWeight), 0, 255),
            (byte)Mathf.Clamp(Mathf.RoundToInt(src.b * sourceWeight + dst.b * destWeight), 0, 255),
            (byte)Mathf.RoundToInt(outAlpha * 255f))                                                                                                                                   ;
    }

    private static void DrawLine(Color32[] px, int w, int h, Vector2 a, Vector2 b, int thickness, Color32 c) {
        float len = Vector2.Distance(a, b)                                                                                                                                             ;
        int steps = Mathf.Max(1, Mathf.CeilToInt(len * 1.25f))                                                                                                                         ;
        int r     = Mathf.Max(0, thickness / 2)                                                                                                                                        ;
        for (int i = 0; i <= steps; i++) {
            Vector2 p = Vector2.Lerp(a, b, i / (float)steps)                                                                                                                           ;
            int cx    = Mathf.RoundToInt(p.x), cy = Mathf.RoundToInt(p.y)                                                                                                              ;
            for (int yy = -r; yy <= r; yy++)
                for (int xx = -r; xx <= r; xx++)
                    if (xx * xx + yy * yy <= r * r + 1) {
                        Plot(px, w, h, cx + xx, cy + yy, c)                                                                                                                            ;
                    }
        }
    }

    private static void DrawPolyGlow(Color32[] px, int w, int h, Vector2[] p, Color32 core, int coreWidth, int glowWidth, byte glowAlpha) {
        if (null == p || p.Length < 2) {
            return                                                                                                                                                                     ;
        }
        Color32 glow = new Color32(core.r, core.g, core.b, glowAlpha)                                                                                                                  ;
        for (int i = 0; i < p.Length - 1; i++) {
            DrawLine(px, w, h, p[i], p[i + 1], glowWidth, glow)                                                                                                                        ;
        }
        for (int i = 0; i < p.Length - 1; i++) {
            DrawLine(px, w, h, p[i], p[i + 1], coreWidth, core)                                                                                                                        ;
        }
    }

    private static void DrawFilledCircle(Color32[] px, int w, int h, Vector2 c, int r, Color32 col) {
        int cx = Mathf.RoundToInt(c.x), cy = Mathf.RoundToInt(c.y), rr = r * r                                                                                                         ;
        for (int y = -r; y <= r; y++)
            for (int x = -r; x <= r; x++)
                if (x * x + y * y <= rr) {
                    Plot(px, w, h, cx + x, cy + y, col)                                                                                                                                ;
                }
    }

    private static void DrawCircleOutline(Color32[] px, int w, int h, Vector2 c, float radius, int thickness, Color32 col) {
        int segments = Mathf.Max(64, Mathf.RoundToInt(radius * 1.5f))                                                                                                                  ;
        Vector2 prev = c + Vector2.right * radius                                                                                                                                      ;
        for (int i = 1; i <= segments; i++) {
            float a     = i * Mathf.PI * 2f / segments                                                                                                                                 ;
            Vector2 cur = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius                                                                                                         ;
            DrawLine(px, w, h, prev, cur, thickness, col)                                                                                                                              ;
            prev = cur                                                                                                                                                                 ;
        }
    }

    private static void FillTriangle(Color32[] px, int w, int h, Vector2 a, Vector2 b, Vector2 c, Color32 col) {
        int xmin    = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))))                                                                                              ;
        int xmax    = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))))                                                                                           ;
        int ymin    = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))))                                                                                              ;
        int ymax    = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))))                                                                                           ;
        float denom = (b.y - c.y) * (a.x - c.x) + (c.x - b.x) * (a.y - c.y)                                                                                                            ;
        if (Mathf.Abs(denom) < 0.00001f) {
            return                                                                                                                                                                     ;
        }
        for (int y = ymin; y <= ymax; y++) {
            for (int x = xmin; x <= xmax; x++) {
                float u = ((b.y - c.y) * (x - c.x) + (c.x - b.x) * (y - c.y)) / denom                                                                                                  ;
                float v = ((c.y - a.y) * (x - c.x) + (a.x - c.x) * (y - c.y)) / denom                                                                                                  ;
                float t = 1f - u - v                                                                                                                                                   ;
                if (u >= 0f && v >= 0f && t >= 0f) {
                    Plot(px, w, h, x, y, col)                                                                                                                                          ;
                }
            }
        }
    }

    private static void DrawArrowOnSegment(Color32[] px, int w, int h, Vector2 a, Vector2 b, float t, Color32 col) {
        Vector2 p   = Vector2.Lerp(a, b, t)                                                                                                                                            ;
        Vector2 d   = (b - a).normalized                                                                                                                                               ;
        Vector2 n   = new Vector2(-d.y, d.x)                                                                                                                                           ;
        Vector2 tip = p + d * 10f                                                                                                                                                      ;
        Vector2 l   = p - d * 8f + n * 6f                                                                                                                                              ;
        Vector2 r   = p - d * 8f - n * 6f                                                                                                                                              ;
        FillTriangle(px, w, h, tip, l, r, col)                                                                                                                                         ;
    }

    private static Vector2[] BuildPixelRoute(Vector2[] hex, int start, int steps) {
        var list = new List<Vector2>()                                                                                                                                                 ;
        for (int k = 0; k <= steps; k++) {
            list.Add(hex[(start + k) % 6])                                                                                                                                             ;
        }
        return list.ToArray()                                                                                                                                                          ;
    }

    private static Vector2 EvaluatePolyline(Vector2[] p, float t) {
        if (null == p || 0 == p.Length) {
            return Vector2.zero                                                                                                                                                        ;
        }
        if (1 == p.Length) {
            return p[0]                                                                                                                                                                ;
        }
        float total = 0f                                                                                                                                                               ;
        for (int i = 0; i < p.Length - 1; i++) {
            total += Vector2.Distance(p[i], p[i + 1])                                                                                                                                  ;
        }
        if (total <= 0.0001f) {
            return p[0]                                                                                                                                                                ;
        }
        float target = Mathf.Clamp01(t) * total, acc = 0f                                                                                                                              ;
        for (int i = 0; i < p.Length - 1; i++) {
            float len = Vector2.Distance(p[i], p[i + 1])                                                                                                                               ;
            if (acc + len >= target) {
                return Vector2.Lerp(p[i], p[i + 1], (target - acc) / Mathf.Max(len, 0.0001f))                                                                                          ;
            }
            acc += len                                                                                                                                                                 ;
        }
        return p[p.Length - 1]                                                                                                                                                         ;
    }

    private Sprite BuildRoundedSprite(int size, int radius, int border) {
        var tex    = new Texture2D(size, size, TextureFormat.RGBA32, false, false)                                                                                                     ;
        var pixels = new Color32[size * size]                                                                                                                                          ;
        float rr   = Mathf.Max(2f, radius) - 0.5f                                                                                                                                      ;
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) {
            float dx             = Mathf.Max(0f, Mathf.Max(rr - x, x - (size - rr - 1f)))                                                                                              ;
            float dy             = Mathf.Max(0f, Mathf.Max(rr - y, y - (size - rr - 1f)))                                                                                              ;
            float a              = Mathf.Clamp01(rr + .75f - Mathf.Sqrt(dx * dx + dy * dy))                                                                                            ;
            byte shade           = (byte)Mathf.RoundToInt(Mathf.Lerp(228f, 255f, y / (float)(size - 1)))                                                                               ;
            pixels[y * size + x] = new Color32(shade, shade, shade, (byte)Mathf.RoundToInt(a * 255f))                                                                                  ;
        }
        tex.SetPixels32(pixels)                                                                                                                                                        ;
        tex.Apply(false, false)                                                                                                                                                        ;
        tex.filterMode = FilterMode.Bilinear                                                                                                                                           ;
        tex.wrapMode   = TextureWrapMode.Clamp                                                                                                                                         ;
        tex.name       = "Omnisyndetic UI rounded 9-slice"                                                                                                                             ;
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(.5f, .5f),
            100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border))                                                                                             ;
    }

    private Sprite BuildCircleSprite(int size) {
        var tex  = new Texture2D(size, size, TextureFormat.RGBA32, false, false)                                                                                                       ;
        var data = new Color32[size * size]                                                                                                                                            ;
        float c  = (size - 1) * 0.5f, r = size * 0.47f                                                                                                                                 ;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++) {
            float d            = Vector2.Distance(new Vector2(x, y), new Vector2(c, c))                                                                                                ;
            float a            = Mathf.Clamp01((r - d + 1.2f) / 1.2f)                                                                                                                  ;
            data[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255))                                                                                                           ;
        }
        tex.SetPixels32(data); tex.Apply(); tex.filterMode = FilterMode.Bilinear;
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f)                                                                                           ;
    }


    private static string Row(string label, string value) => "<color=#76DDD0>" + Escape(label) + "</color>  <color=#F4EAF0>" + Escape(value) + "</color>"                              ;
    private static string RouteRow(string label, string route, string role, double chi) =>
        "<color=#76DDD0>" + label + "</color>  <color=#F4EAF0>" + Escape(Short(route, 34)) + "</color>  <color=#A39CB5>" + Escape(role) + "; χ=" + chi.ToString("+0.###;-0.###;0", CultureInfo.InvariantCulture) + "</color>";
    private static string ColourFraction(double v) {
        string s                                                                                                                                                                       ;
        if (Math.Abs(v - 2.0 / 3.0) < 0.02) {
            s = "+2/3"                                                                                                                                                                 ;
        }
        else if (Math.Abs(v + 1.0 / 3.0) < 0.02) {
            s = "−1/3"                                                                                                                                                                 ;
        }
        else {
            s = v.ToString("+0.###;-0.###;0", CultureInfo.InvariantCulture)                                                                                                            ;
        }
        string c = v >= 0 ? "#F6E3B9" : "#D9A0C9"                                                                                                                                      ;
        return "<color=" + c + ">" + s + "</color>"                                                                                                                                    ;
    }
    private static string Short(string s, int n) { if (string.IsNullOrWhiteSpace(s)) return "--"; return s.Length <= n ? s : s.Substring(0, n - 3) + "..."; }
    private static string Signed(int q) => q > 0 ? "+" + q : q.ToString(CultureInfo.InvariantCulture)                                                                                  ;
    private static string F(double x, int d = 6) => double.IsFinite(x) ? x.ToString("F" + d, CultureInfo.InvariantCulture) : "--"                                                      ;
    private static string Escape(string s) => (s ?? "")
        .Replace("->", "→").Replace("<-", "←")
        .Replace("<", "⟨").Replace(">", "⟩")                                                                                                                                           ;

    private static float Norm(double x, double min, double max) {
        return Math.Abs(max - min) < 1e-12
            ? 0.5f
            : Mathf.Clamp01((float)((x - min) / (max - min)))                                                                                                                          ;
    }

    private static float LogNorm(double x, double min, double max) {
        if (!(0.0 < x) || !(0.0 < min) || !(min < max)) {
            return 0.5f                                                                                                                                                                ;
        }

        double logMin = Math.Log10(min)                                                                                                                                                ;
        double logMax = Math.Log10(max)                                                                                                                                                ;
        return Norm(Math.Log10(x), logMin, logMax)                                                                                                                                     ;
    }

    private static float GraphX(double lambda, double min, double max) {
        float left  = 12f / GraphTexW                                                                                                                                                  ;
        float right = 1f - left                                                                                                                                                        ;
        return Mathf.Lerp(left, right, Norm(lambda, min, max))                                                                                                                         ;
    }

    private static float GraphY(double energy, double min, double max) {
        float bottom = 10f / GraphTexH                                                                                                                                                 ;
        float top    = 1f - bottom                                                                                                                                                     ;
        return Mathf.Lerp(bottom, top, LogNorm(energy, min, max))                                                                                                                      ;
    }

    private static Color Hex(string hex) { if (!hex.StartsWith("#")) hex = "#" + hex; return ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.white; }
    private static Color32 ToC32(Color c) => (Color32)c                                                                                                                                ;


    private class RouteAnimator {
        public Color colour                                                                                                                                                            ;
        public RectTransform head                                                                                                                                                      ;
        public Image headImage                                                                                                                                                         ;
        public readonly List<RectTransform> tail = new List<RectTransform>(6)                                                                                                          ;
        public readonly List<Image> tailImages   = new List<Image>(6)                                                                                                                  ;
    }

}


    #endregion

#endregion

#region Navigation, tables and daughter selection
public partial class OmnisyndeticDashboardUI {

    private enum CentreViewMode {
        Register,
        Table,
        Dependency,
        Decay,
        Worked,
        ReverseAudit
    }

    private CentreViewMode viewMode = CentreViewMode.Register                                                                                                                          ; // centre view mode
    private RectTransform modeBar                                                                                                                                                      ; // hero mode bar
    private Button geoBtn, tableBtn, depBtn, decayBtn, workedBtn, auditBtn, resetBtn                                                                                                   ; // geometry view button / table view button / dependency view button / decay view button / worked view button / audit view button / reset route button
    private TextMeshProUGUI modeHint                                                                                                                                                   ; // hero mode hint
    private RectTransform decayView, decayRoot                                                                                                                                         ; // decay focus view / decay tree root
    private TextMeshProUGUI decayTxt, ruleTxt                                                                                                                                          ; // decay current readout / decay rule readout

    private RectTransform routeMenu                                                                                                                                                    ; // route flyout
    private TextMeshProUGUI routeMenuHdr, routeMenuHint                                                                                                                                ; // route flyout title / route flyout hint
    private Button routeMenuX                                                                                                                                                          ; // route flyout close
    private readonly Button[] routeChoiceButtons         = new Button[5]                                                                                                               ;
    private readonly TextMeshProUGUI[] routeChoiceLabels = new TextMeshProUGUI[5]                                                                                                      ;
    private char routeAnchor                             = 'A'                                                                                                                         ; // selected route anchor
    private bool routeMenuOn                                                                                                                                                           ; // route selection visible

    private RectTransform depthRail                                                                                                                                                    ;
    private readonly Image[] depthSegmentImages           = new Image[10]                                                                                                              ;
    private readonly TextMeshProUGUI[] depthSegmentLabels = new TextMeshProUGUI[10]                                                                                                    ;
    private TextMeshProUGUI depthStatus                                                                                                                                                ;
    private int lastDepIdx = -1                                                                                                                                                        ; // last depth index
    private float depPulse                                                                                                                                                             ; // depth pulse epoch

    private RawImage qHexImg                                                                                                                                                           ; // charge hex image
    private Texture2D qHexTex                                                                                                                                                          ; // charge hex texture
    private TextMeshProUGUI qHexCap, qFocusTxt                                                                                                                                         ; // charge hex caption / charge focus label
    private Button qPrevBtn, qNextBtn                                                                                                                                                  ; // charge prev button / charge next button
    private int qFocus                                                                                                                                                                 ; // charge focus

    private const int qTexW = 240                                                                                                                                                      ; // charge tex w
    private const int qTexH = 176                                                                                                                                                      ; // charge tex h
    private Color32[] qPxBuf                                                                                                                                                           ; // charge pixels buffer
    private float nextQAt                                                                                                                                                              ; // next charge render at

    private Button expFullBtn                                                                                                                                                ; // export current button / export bundle button
    private TextMeshProUGUI modeTitle                                                                                                                                                  ; // hero mode title
    private RectTransform geoStage                                                                                                                                                     ; // register workspace

    private void BuildHeroInteractivity() {
        geoStage = MakeRect(heroCard, "Register workspace",
            new Vector2(0.012f, 0.012f), new Vector2(0.988f, 0.865f))                                                                                                                  ;
        heroStage.SetParent(geoStage, false)                                                                                                                                           ;
        Place(heroStage, Vector2.zero, Vector2.one)                                                                                                                                    ;
        if (gapView != null) {
            gapView.SetParent(geoStage, false)                                                                                                                                         ;
            Place(gapView, new Vector2(.006f, .014f), new Vector2(.994f, .986f))                                                                                                       ;
            gapView.SetAsFirstSibling()                                                                                                                                                ;
        }

        decayView = CreatePanel(heroCard, "Decay focus",
            new Vector2(0.012f, 0.012f), new Vector2(0.988f, 0.865f), CARD)                                                                                                            ;
        AddText(decayView, "STRUCTURAL DAUGHTERS", 16.6f, CYAN2, FontStyles.Bold,
            new Vector2(0.026f, 0.934f), new Vector2(0.974f, 0.989f), TextAlignmentOptions.Left, 0.7f)                                                                                 ;
        decayTxt = AddText(decayView, "--", 13.6f, GOLD2, FontStyles.Bold,
            new Vector2(0.027f, 0.827f), new Vector2(0.974f, 0.936f), TextAlignmentOptions.Left)                                                                                       ;
        decayRoot = MakeRect(decayView, "Daughter overview",
            new Vector2(0.023f, 0.110f), new Vector2(0.977f, 0.825f))                                                                                                                  ;
        ruleTxt = AddText(decayView, "--", 10.1f, MUTED, FontStyles.Normal,
            new Vector2(0.031f, 0.016f), new Vector2(0.973f, 0.103f), TextAlignmentOptions.Left, 0.05f)                                                                                ;
        ruleTxt.enableAutoSizing = true                                                                                                                                                ;
        ruleTxt.fontSizeMin      = 9.0f                                                                                                                                                ;
        ruleTxt.fontSizeMax      = 10.1f                                                                                                                                               ;

        modeBar = CreatePanel(heroCard, "Register navigation",
            new Vector2(0.012f, 0.016f), new Vector2(0.154f, 0.984f), CARD)                                                                                                            ;
        modeTitle = AddText(modeBar, "WORKSPACE", 9.6f, PURPLE, FontStyles.Bold,
            new Vector2(0.015f, 0.67f), new Vector2(0.985f, 0.99f), TextAlignmentOptions.Left, 0.5f)                                                                                   ;
        geoBtn    = CreateButton(modeBar, "GEOMETRY", new Vector2(0.014f, 0.11f), new Vector2(0.124f, 0.68f), true)                                                                    ;
        tableBtn  = CreateButton(modeBar, "TABLE", new Vector2(0.131f, 0.11f), new Vector2(0.215f, 0.68f), true)                                                                       ;
        depBtn    = CreateButton(modeBar, "DEPENDENCY", new Vector2(0.222f, 0.11f), new Vector2(0.363f, 0.68f), true)                                                                  ;
        decayBtn  = CreateButton(modeBar, "DECAYS", new Vector2(0.370f, 0.11f), new Vector2(0.468f, 0.68f), true)                                                                      ;
        workedBtn = CreateButton(modeBar, "WORKED", new Vector2(0.475f, 0.11f), new Vector2(0.580f, 0.68f), true)                                                                      ;
        auditBtn  = CreateButton(modeBar, "AUDIT", new Vector2(0.587f, 0.11f), new Vector2(0.678f, 0.68f), true)                                                                       ;
        expFullBtn = CreateButton(modeBar, "EXPORT FULL DERIVATION", new Vector2(0.702f, 0.11f), new Vector2(0.985f, 0.68f), true);
        modeHint = AddText(modeBar, "Live geometry", 8.9f, MUTED, FontStyles.Normal,
            new Vector2(0.55f, 0.705f), new Vector2(0.985f, 0.985f), TextAlignmentOptions.Right)                                                                                       ;
        modeHint.enableAutoSizing = true                                                                                                                                               ;
        modeHint.fontSizeMin      = 8.0f                                                                                                                                               ;
        modeHint.fontSizeMax      = 8.9f                                                                                                                                               ;
        resetBtn = CreateButton(modeBar, "RESET ROUTE",
            new Vector2(0.840f, 0.11f), new Vector2(0.985f, 0.68f), true)                                                                                                              ;

        geoBtn.onClick.AddListener(() => SetCentreView(CentreViewMode.Register))                                                                                                       ;
        tableBtn.onClick.AddListener(OpenTable)                                                                                                                                        ;
        depBtn.onClick.AddListener(() => {
            routeMenuOn = false                                                                                                                                                        ;
            SetCentreView(CentreViewMode.Dependency)                                                                                                                                   ;
        })                                                                                                                                                                             ;
        decayBtn.onClick.AddListener(() => SetCentreView(CentreViewMode.Decay))                                                                                                        ;
        workedBtn.onClick.AddListener(() => SetCentreView(CentreViewMode.Worked))                                                                                                      ;
        auditBtn.onClick.AddListener(OpenReverseAudit)                                                                                                                                 ;
        expFullBtn.onClick.AddListener(() => OmnisyndeticReconstructionExporter.ExportCompleteDocument());
        resetBtn.onClick.AddListener(() => {
            calc.ResetManualRouteFromUI()                                                                                                                                              ;
            routeMenuOn = false                                                                                                                                                        ;
            SetCentreView(CentreViewMode.Register)                                                                                                                                     ;
        })                                                                                                                                                                             ;

        MakeRouteCardInteractive(nodePulse[3], 'A')                                                                                                                                    ;
        MakeRouteCardInteractive(nodePulse[5], 'B')                                                                                                                                    ;
        MakeRouteCardInteractive(nodePulse[1], 'C')                                                                                                                                    ;
        MakeWitnessLabelInteractive(nodeLabels[3], 'A')                                                                                                                                ;
        MakeWitnessLabelInteractive(nodeLabels[5], 'B')                                                                                                                                ;
        MakeWitnessLabelInteractive(nodeLabels[1], 'C')                                                                                                                                ;

        routeMenu = CreatePanel(heroStage, "Dependency route flyout", new Vector2(0.74f, 0.42f), new Vector2(0.985f, 0.94f), CARD2)                                                    ;
        routeMenuHdr = AddText(routeMenu, "iwA · qA CLOSING SITE", 9.6f, GOLD2, FontStyles.Bold,
            new Vector2(0.07f, 0.875f), new Vector2(0.82f, 0.975f), TextAlignmentOptions.Left, 0.25f)                                                                                  ;
        routeMenuHint = AddText(routeMenu, "Choose depth · target witness", 7.9f, MUTED, FontStyles.Normal,
            new Vector2(0.07f, 0.810f), new Vector2(0.90f, 0.875f), TextAlignmentOptions.Left, 0.15f)                                                                                  ;
        routeMenuX = CreateButton(routeMenu, "×", new Vector2(0.84f, 0.885f), new Vector2(0.96f, 0.970f), true)                                                                        ;
        routeMenuX.onClick.AddListener(() => {
            routeMenuOn = false                                                                                                                                                        ;
            UpdateRouteChoiceButtons()                                                                                                                                                 ;
        })                                                                                                                                                                             ;

        for (int i = 0; i < 5; i++) {
            int step              = i + 1                                                                                                                                              ;
            float y1              = 0.755f - i * 0.137f                                                                                                                                ;
            float y0              = y1 - 0.105f                                                                                                                                        ;
            routeChoiceButtons[i] = CreateButton(routeMenu, "1 · witness", new Vector2(0.07f, y0), new Vector2(0.93f, y1), true)                                                       ;
            routeChoiceLabels[i]  = routeChoiceButtons[i].GetComponentInChildren<TextMeshProUGUI>()                                                                                    ;
            routeChoiceButtons[i].onClick.AddListener(() => ApplyRouteChoice(step))                                                                                                    ;
        }

        BuildWorkedExampleView()                                                                                                                                                       ;
        routeMenu.gameObject.SetActive(false)                                                                                                                                          ;
        decayView.gameObject.SetActive(false)                                                                                                                                          ;
        resetBtn.gameObject.SetActive(false)                                                                                                                                           ;
        SetCentreView(CentreViewMode.Register)                                                                                                                                         ;
    }

    private void MakeRouteCardInteractive(RectTransform card, char anchor) {
        if (null == card) {
            return                                                                                                                                                                     ;
        }
        Image image = card.GetComponent<Image>()                                                                                                                                       ;
        if (null == image) {
            image = AddImage(card, new Color(CARD.r, CARD.g, CARD.b, 0.08f))                                                                                                           ;
        }
        image.raycastTarget = true                                                                                                                                                     ;
        Button btn          = card.GetComponent<Button>()                                                                                                                              ;
        if (null == btn) {
            btn = card.gameObject.AddComponent<Button>()                                                                                                                               ;
        }
        btn.targetGraphic        = image                                                                                                                                               ;
        Color baseColour         = image.color                                                                                                                                         ;
        var colours              = btn.colors                                                                                                                                          ;
        colours.normalColor      = baseColour                                                                                                                                          ;
        colours.highlightedColor = Color.Lerp(baseColour, PURPLE, 0.55f)                                                                                                               ;
        colours.pressedColor     = Color.Lerp(baseColour, CYAN, 0.68f)                                                                                                                 ;
        colours.selectedColor    = colours.highlightedColor                                                                                                                            ;
        colours.disabledColor    = baseColour                                                                                                                                          ;
        btn.colors               = colours                                                                                                                                             ;
        btn.onClick.AddListener(() => SelectRouteAnchor(anchor))                                                                                                                       ;
    }

    private void MakeWitnessLabelInteractive(TextMeshProUGUI label, char anchor) {
        if (null == label) {
            return                                                                                                                                                                     ;
        }
        label.raycastTarget = true                                                                                                                                                     ;
        Button btn          = label.gameObject.GetComponent<Button>()                                                                                                                  ;
        if (null == btn) {
            btn = label.gameObject.AddComponent<Button>()                                                                                                                              ;
        }
        btn.targetGraphic        = label                                                                                                                                               ;
        Color baseColour         = label.color                                                                                                                                         ;
        var colours              = btn.colors                                                                                                                                          ;
        colours.normalColor      = baseColour                                                                                                                                          ;
        colours.highlightedColor = GOLD2                                                                                                                                               ;
        colours.pressedColor     = CYAN2                                                                                                                                               ;
        colours.selectedColor    = GOLD2                                                                                                                                               ;
        colours.disabledColor    = baseColour                                                                                                                                          ;
        btn.colors               = colours                                                                                                                                             ;
        btn.onClick.AddListener(() => SelectRouteAnchor(anchor))                                                                                                                       ;
    }

    private void SelectRouteAnchor(char anchor) {
        if (null == calc || calc.CurrentRadialScanGap) {
            return                                                                                                                                                                     ;
        }
        routeAnchor = char.ToUpperInvariant(anchor)                                                                                                                                    ;
        routeMenuOn = true                                                                                                                                                             ;
        SetCentreView(CentreViewMode.Dependency)                                                                                                                                       ;
        UpdateRouteChoiceButtons()                                                                                                                                                     ;
    }

    private void ApplyRouteChoice(int step) {
        if (null == calc || !routeMenuOn) {
            return                                                                                                                                                                     ;
        }
        calc.ApplyManualRouteFromUI(routeAnchor, step)                                                                                                                                 ;
        routeMenuOn = true                                                                                                                                                             ;
        SetCentreView(CentreViewMode.Dependency)                                                                                                                                       ;
    }

    private void SetCentreView(CentreViewMode mode) {

        viewMode = mode                                                                                                                                                                ;
        bool showRegister = CentreViewMode.Register == mode || CentreViewMode.Dependency == mode                                                                                       ;

        if (null != heroStage) {
            heroStage.gameObject.SetActive(showRegister)                                                                                                                               ;
        }
        if (null != aDtlBtn) {
            aDtlBtn.gameObject.SetActive(CentreViewMode.ReverseAudit == mode || CentreViewMode.Table == mode)                                                                          ;
        }
        if(tPrev!=null) {
            tPrev.gameObject.SetActive(false)                                                                                                                                          ;
        }
        if(tNext!=null) {
            tNext.gameObject.SetActive(false)                                                                                                                                          ;
        }
        if(tPgLbl!=null) {
            tPgLbl.gameObject.SetActive(CentreViewMode.Table==mode)                                                                                                                    ;
        }
        if (null != tView) {
            if (tHead != null) {
                tHead.parent.gameObject.SetActive(CentreViewMode.Table == mode)                                                                                                        ;
            }
            if (CentreViewMode.Table == mode) {
                EnsureTableRows()                                                                                                                                                      ;
            }
            if (CentreViewMode.ReverseAudit == mode) {
                EnsureReverseRows()                                                                                                                                                    ;
            }
            tView.gameObject.SetActive(CentreViewMode.Table == mode || CentreViewMode.ReverseAudit == mode)                                                                            ;
            if (CentreViewMode.Table == mode) {
                Canvas.ForceUpdateCanvases()                                                                                                                                           ;
                tFirst = -1                                                                                                                                                            ;
                RefreshVirtualTable()                                                                                                                                                  ;
            }
        }
        if (null != decayView) {
            decayView.gameObject.SetActive(CentreViewMode.Decay == mode)                                                                                                               ;
        }
        if (CentreViewMode.Decay == mode) {
            TryRebuildDecayView()                                                                                                                                                      ;
        }
        if (null != stepView) {
            stepView.gameObject.SetActive(CentreViewMode.Worked == mode)                                                                                                               ;
        }
        if (CentreViewMode.Worked == mode) {
            RefreshWorkedExample()                                                                                                                                                     ;
        }

        if (CentreViewMode.Dependency != mode) {
            routeMenuOn = false                                                                                                                                                        ;
        }

        UpdateRouteChoiceButtons()                                                                                                                                                     ;
        UpdateModeButtons()                                                                                                                                                            ;
        UpdateHeroStateLabels()                                                                                                                                                        ;
    }

    private void UpdateModeButtons() {
        SetModeButton(geoBtn, CentreViewMode.Register == viewMode)                                                                                                                     ;
        SetModeButton(tableBtn, CentreViewMode.Table == viewMode)                                                                                                                      ;
        SetModeButton(depBtn, CentreViewMode.Dependency == viewMode)                                                                                                                   ;
        SetModeButton(workedBtn, CentreViewMode.Worked == viewMode)                                                                                                                    ;
        SetModeButton(auditBtn, CentreViewMode.ReverseAudit == viewMode)                                                                                                               ;

        if (null != decayBtn) {
            decayBtn.interactable = calc != null && !calc.CurrentRadialScanGap                                                                                                         ;
        }
        SetModeButton(decayBtn, CentreViewMode.Decay == viewMode)                                                                                                                      ;

        if (null != resetBtn) {
            resetBtn.gameObject.SetActive(null != calc && calc.ManualRouteActive)                                                                                                      ;
        }

        UpdateDependencyWitnessLabels()                                                                                                                                                ;

        if (null == modeHint || null == calc) {
            return                                                                                                                                                                     ;
        }

        if (expFullBtn != null) {
            expFullBtn.gameObject.SetActive(true);
        }
        switch (viewMode) {
            case CentreViewMode.ReverseAudit: modeHint.text = "Audit and correspondence"; break;
            case CentreViewMode.Table: modeHint.text = "125 WDVs · click a row"; break;
            case CentreViewMode.Decay: modeHint.text = "Structural candidates · inspect paths"; break;
            case CentreViewMode.Worked: modeHint.text = "Step-by-step return"; break;
            case CentreViewMode.Dependency: modeHint.text = routeMenuOn ? "Select a closing site" : "Select an inherited witness"; break;
            default: modeHint.text = calc.ManualRouteActive ? "Manual route active" : "Live six-site register"; break;
        }
    }

    private void SetModeButton(Button btn, bool selected) {
        if (null == btn || null == btn.targetGraphic) {
            return                                                                                                                                                                     ;
        }
        SetPillSelection(btn, selected)                                                                                                                                                ;
    }

    private void ApplyHeroTabLayout(bool mobile) {
        if (modeBar == null || geoStage == null) {
            return                                                                                                                                                                     ;
        }
        if (!mobile) {
            Place(modeBar, new Vector2(0.012f, 0.016f), new Vector2(0.154f, 0.984f))                                                                                                   ;
            Place(geoStage, new Vector2(0.165f, 0.014f), new Vector2(0.989f, 0.984f))                                                                                                  ;
            Place(decayView, new Vector2(0.165f, 0.014f), new Vector2(0.989f, 0.984f))                                                                                                 ;
            Place(tView, new Vector2(0.165f, 0.014f), new Vector2(0.989f, 0.984f))                                                                                                     ;
            if (stepView != null) {
                Place(stepView, new Vector2(0.165f, 0.014f), new Vector2(0.989f, 0.984f))                                                                                              ;
            }

            Button[] tabs = {geoBtn, tableBtn, depBtn,
                decayBtn, workedBtn, auditBtn}                                                                                                                                         ;
            for (int i = 0; i < tabs.Length; i++) {
                float top = .892f - i * .108f                                                                                                                                          ;
                Place(tabs[i].GetComponent<RectTransform>(),
                    new Vector2(.065f, top - .088f), new Vector2(.935f, top))                                                                                                          ;
            }
            Place(expFullBtn.GetComponent<RectTransform>(),
                new Vector2(.065f, .035f), new Vector2(.935f, .181f));
            Place(resetBtn.GetComponent<RectTransform>(),
                new Vector2(.065f, .202f), new Vector2(.935f, .253f))                                                                                                                  ;
            Place(modeTitle.rectTransform, new Vector2(.070f, .936f),
                new Vector2(.935f, .990f))                                                                                                                                             ;
            if (modeHint != null) {
                modeHint.gameObject.SetActive(false)                                                                                                                                   ;
            }
            if (modeTitle != null) {
                modeTitle.gameObject.SetActive(true)                                                                                                                                   ;
            }
        } else {
            Place(modeBar, new Vector2(0.012f, 0.774f), new Vector2(0.988f, 0.989f))                                                                                                   ;
            Place(geoStage, new Vector2(0.012f, 0.012f), new Vector2(0.988f, 0.765f))                                                                                                  ;
            Place(decayView, new Vector2(0.012f, 0.012f), new Vector2(0.988f, 0.765f))                                                                                                 ;
            Place(tView, new Vector2(0.012f, 0.012f), new Vector2(0.988f, 0.765f))                                                                                                     ;
            if (stepView != null) Place(stepView,
                new Vector2(0.012f, 0.012f), new Vector2(0.988f, 0.765f))                                                                                                              ;
            Button[] tabs = {geoBtn, tableBtn, depBtn,
                decayBtn, workedBtn, auditBtn}                                                                                                                                         ;
            for (int i = 0; i < tabs.Length; i++) {
                int column = i % 3, row = i / 3                                                                                                                                        ;
                float left = .014f + column * .329f                                                                                                                                    ;
                float top = row == 0 ? .94f : .62f                                                                                                                                     ;
                Place(tabs[i].GetComponent<RectTransform>(),
                    new Vector2(left, top - .28f), new Vector2(left + .318f, top))                                                                                                     ;
            }
            Place(expFullBtn.GetComponent<RectTransform>(),
                new Vector2(.014f, .035f), new Vector2(.985f, .185f));
            Place(resetBtn.GetComponent<RectTransform>(),
                new Vector2(.014f, .205f), new Vector2(.985f, .302f))                                                                                                                  ;
            if (modeHint != null) {
                modeHint.gameObject.SetActive(false)                                                                                                                                   ;
            }
            if (modeTitle != null) {
                modeTitle.gameObject.SetActive(false)                                                                                                                                  ;
            }
        }
    }

    private void UpdateDependencyWitnessLabels() {
        bool active = CentreViewMode.Dependency == viewMode                                                                                                                            ;

        if (null != nodeLabels[3]) {
            nodeLabels[3].text = active ? "iwA\n(inherited)\nSELECT" : "iwA\n(inherited)"                                                                                              ;
        }
        if (null != nodeLabels[5]) {
            nodeLabels[5].text = active ? "iwB\n(inherited)\nSELECT" : "iwB\n(inherited)"                                                                                              ;
        }
        if (null != nodeLabels[1]) {
            nodeLabels[1].text = active ? "iwC\n(inherited)\nSELECT" : "iwC\n(inherited)"                                                                                              ;
        }
    }

    private void UpdateRouteChoiceButtons() {
        if (null == calc || null == routeMenu) {
            return                                                                                                                                                                     ;
        }

        bool show = routeMenuOn &&
            CentreViewMode.Dependency == viewMode &&
            !calc.CurrentRadialScanGap                                                                                                                                                 ;

        routeMenu.gameObject.SetActive(show)                                                                                                                                           ;
        if (!show) {
            UpdateModeButtons()                                                                                                                                                        ;
            return                                                                                                                                                                     ;
        }

        int current      = CurrentStepForAnchor(routeAnchor)                                                                                                                           ;
        string inherited = InheritedWitnessForAnchor(routeAnchor)                                                                                                                      ;

        if ('B' == routeAnchor) {
            Place(routeMenu, new Vector2(0.015f, 0.42f), new Vector2(0.255f, 0.94f))                                                                                                   ;
        }
        else if ('C' == routeAnchor) {
            Place(routeMenu, new Vector2(0.745f, 0.42f), new Vector2(0.985f, 0.94f))                                                                                                   ;
        }
        else {
            Place(routeMenu, new Vector2(0.745f, 0.055f), new Vector2(0.985f, 0.575f))                                                                                                 ;
        }

        if (null != routeMenuHdr) {
            routeMenuHdr.text = inherited + " · q" + routeAnchor + " CLOSING SITE"                                                                                                     ;
        }

        if (null != routeMenuHint) {
            routeMenuHint.text = "Current s" + routeAnchor + "=" + current + " · choose 1–5 target witness"                                                                            ;
        }

        for (int i = 0; i < 5; i++) {
            int step       = i + 1                                                                                                                                                     ;
            string[] path  = OmnisyndeticBaryonCalculator.ReturnPathFor(routeAnchor, step)                                                                                             ;
            string landing = path[path.Length - 1]                                                                                                                                     ;

            if (null != routeChoiceLabels[i]) {
                routeChoiceLabels[i].text = step.ToString(CultureInfo.InvariantCulture) + " · " + landing                                                                              ;
                routeChoiceLabels[i].fontSize = 9.0f                                                                                                                                   ;
                routeChoiceLabels[i].color = step == current ? GOLD2 : TEXT                                                                                                            ;
            }

            if (null != routeChoiceButtons[i] && null != routeChoiceButtons[i].targetGraphic) {
                routeChoiceButtons[i].targetGraphic.color = step == current
                    ? Hex("263242")
                    : Hex("1B2230")                                                                                                                                                    ;
            }
        }

        UpdateModeButtons()                                                                                                                                                            ;
    }


    private static string InheritedWitnessForAnchor(char anchor) {
        if ('A' == anchor) {
            return "iwA"                                                                                                                                                               ;
        }
        if ('B' == anchor) {
            return "iwB"                                                                                                                                                               ;
        }
        return "iwC"                                                                                                                                                                   ;
    }

    private int CurrentStepForAnchor(char anchor) {
        if ('A' == anchor) {
            return calc.CurrentStepA                                                                                                                                                   ;
        }
        if ('B' == anchor) {
            return calc.CurrentStepB                                                                                                                                                   ;
        }
        return calc.CurrentStepC                                                                                                                                                       ;
    }

    private double CurrentChargeForAnchor(char anchor) {
        if ('A' == anchor) {
            return calc.CurrentChiA                                                                                                                                                    ;
        }
        if ('B' == anchor) {
            return calc.CurrentChiB                                                                                                                                                    ;
        }
        return calc.CurrentChiC                                                                                                                                                        ;
    }

    private static char ChargeAnchor(int focus) {
        if (0 == focus) {
            return 'A'                                                                                                                                                                 ;
        }
        if (1 == focus) {
            return 'B'                                                                                                                                                                 ;
        }
        return 'C'                                                                                                                                                                     ;
    }


    private void BuildAnalysisInteractivity() {
        Place(grCard, new Vector2(0.010f, 0.035f), new Vector2(0.408f, 0.800f))                                                                                                        ;
        Place(qCard, new Vector2(0.418f, 0.035f), new Vector2(0.598f, 0.820f))                                                                                                         ;
        Place(nCard, new Vector2(0.608f, 0.035f), new Vector2(0.753f, 0.820f))                                                                                                         ;
        Place(strtmCard, new Vector2(0.763f, 0.035f), new Vector2(0.990f, 0.820f))                                                                                                     ;

        depthRail = CreatePanel(aPanel, "Structural depth", new Vector2(0.010f, 0.845f), new Vector2(0.99f, 0.965f), Hex("111723"))                                                    ;
        string[] labels = { "LIGHT", "S1", "S2", "S3", "C1", "C2", "C3", "B1", "B2", "B3" }                                                                                            ;
        float left  = 0.02f                                                                                                                                                            ;
        float right = 0.71f                                                                                                                                                            ;
        float width = (right - left) / labels.Length                                                                                                                                   ;
        for (int i = 0; i < labels.Length; i++) {
            float x0              = left + i * width                                                                                                                                   ;
            var segment           = MakeRect(depthRail, "depth " + labels[i], new Vector2(x0, 0.24f), new Vector2(x0 + width - 0.006f, 0.78f))                                         ;
            depthSegmentImages[i] = AddImage(segment, Hex("1C2230"))                                                                                                                   ;
            depthSegmentLabels[i] = AddText(segment, labels[i], 8.2f, MUTED, FontStyles.Bold, Vector2.zero, Vector2.one, TextAlignmentOptions.Center, 0.35f)                           ;
        }
        depthStatus = AddText(depthRail, "LIGHT · inner circuit", 9.2f, CYAN2, FontStyles.Bold,
            new Vector2(0.73f, 0.06f), new Vector2(0.985f, 0.94f), TextAlignmentOptions.Center, 0.2f)                                                                                  ;

        if (null != qAsmTxt) {
            qAsmTxt.gameObject.SetActive(false)                                                                                                                                        ;
        }
        if (null != qTotalTxt) {
            Place(qTotalTxt.rectTransform, new Vector2(0.05f, 0.025f), new Vector2(0.95f, 0.168f))                                                                                     ;
        }

        var chargeRt          = MakeRect(qCard, "Charge closure hexagon", new Vector2(0.08f, 0.365f), new Vector2(0.92f, 0.79f))                                                       ;
        qHexImg               = chargeRt.gameObject.AddComponent<RawImage>()                                                                                                           ;
        qHexImg.raycastTarget = false                                                                                                                                                  ;
        qHexTex               = new Texture2D(qTexW, qTexH, TextureFormat.RGBA32, false, false)                                                                                        ;
        qHexTex.filterMode    = FilterMode.Bilinear                                                                                                                                    ;
        qHexTex.wrapMode      = TextureWrapMode.Clamp                                                                                                                                  ;
        qHexImg.texture       = qHexTex                                                                                                                                                ;

        qPrevBtn = CreateButton(qCard, "◀", new Vector2(0.07f, 0.245f), new Vector2(0.24f, 0.325f), true)                                                                              ;
        qNextBtn = CreateButton(qCard, "▶", new Vector2(0.76f, 0.245f), new Vector2(0.93f, 0.325f), true)                                                                              ;
        qFocusTxt = AddText(qCard, "qA", 10.2f, GOLD2, FontStyles.Bold,
            new Vector2(0.26f, 0.245f), new Vector2(0.74f, 0.325f), TextAlignmentOptions.Center, 0.2f)                                                                                 ;

        qPrevBtn.onClick.AddListener(() => {
            qFocus = (qFocus + 2) % 3                                                                                                                                                  ;
            RenderChargeClosure()                                                                                                                                                      ;
        })                                                                                                                                                                             ;
        qNextBtn.onClick.AddListener(() => {
            qFocus = (qFocus + 1) % 3                                                                                                                                                  ;
            RenderChargeClosure()                                                                                                                                                      ;
        })                                                                                                                                                                             ;

        qHexCap = AddText(qCard, "--", 9.4f, CYAN2, FontStyles.Bold,
            new Vector2(.07f,.172f),new Vector2(.93f,.247f),TextAlignmentOptions.Center)                                                                                               ;
        qHexCap.enableAutoSizing   = true                                                                                                                                              ;
        qHexCap.fontSizeMin        = 8.7f                                                                                                                                              ;
        qHexCap.fontSizeMax        = 9.4f                                                                                                                                              ;
        qHexCap.enableWordWrapping = false                                                                                                                                             ;
        qHexCap.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                        ;
    }

    private int CurrentDepthIndex() {
        if (null == calc || calc.CurrentRadialScanGap) {
            return 0                                                                                                                                                                   ;
        }
        if (0 < calc.CurrentN5) {
            if (1 == calc.CurrentN5) {
                return 7                                                                                                                                                               ;
            }
            if (2 == calc.CurrentN5) {
                return 8                                                                                                                                                               ;
            }
            return 9                                                                                                                                                                   ;
        }
        if (0 < calc.CurrentN4) {
            if (1 == calc.CurrentN4) {
                return 4                                                                                                                                                               ;
            }
            if (2 == calc.CurrentN4) {
                return 5                                                                                                                                                               ;
            }
            return 6                                                                                                                                                                   ;
        }
        if (0 < calc.CurrentN3) {
            if (1 == calc.CurrentN3) {
                return 1                                                                                                                                                               ;
            }
            if (2 == calc.CurrentN3) {
                return 2                                                                                                                                                               ;
            }
            return 3                                                                                                                                                                   ;
        }
        return 0                                                                                                                                                                       ;
    }

    private string CurrentDepthLabel() {
        if (null == calc || calc.CurrentRadialScanGap) {
            return "RADIAL GAP · no finite return"                                                                                                                                     ;
        }
        if (0 < calc.CurrentN5) {
            if (3 <= calc.CurrentN5) {
                return "TRIPLE BOTTOM · terminal [7,0] · upper branch absent"                                                                                                          ;
            }
            if (2 == calc.CurrentN5) {
                return "DOUBLE BOTTOM · lower return saturates at 7 · upper absent"                                                                                                    ;
            }
            return 0 < calc.CurrentN4 ? "MIXED CHARM/BOTTOM · upper branch absent" : "SINGLE BOTTOM · upper branch absent"                                                             ;
        }
        if (0 < calc.CurrentN4) {
            if (3 == calc.CurrentN4) {
                return "TRIPLE CHARM · terminal [7,7] closure"                                                                                                                         ;
            }
            if (2 == calc.CurrentN4) {
                return "DOUBLE CHARM · deeper class-4 return · U=7"                                                                                                                    ;
            }
            return "SINGLE CHARM · class-4 entry · U=7"                                                                                                                                ;
        }
        if (0 < calc.CurrentN3) {
            return "STRANGENESS ×" + calc.CurrentN3 + " · upper position advances"                                                                                                     ;
        }
        return "LIGHT · inner circuit"                                                                                                                                                 ;
    }

    private void UpdateDepthRail() {
        int active = CurrentDepthIndex()                                                                                                                                               ;
        if (active != lastDepIdx) {
            lastDepIdx = active                                                                                                                                                        ;
            depPulse   = Time.unscaledTime                                                                                                                                             ;
        }

        for (int i = 0; i < depthSegmentImages.Length; i++) {
            if (null == depthSegmentImages[i]) {
                continue                                                                                                                                                               ;
            }
            depthSegmentImages[i].rectTransform.localScale = Vector3.one                                                                                                               ;
            Color c                                                                                                                                                                    ;
            if (i == active) {
                if (7 <= i) {
                    c = RED                                                                                                                                                            ;
                }
                else if (4 <= i) {
                    c = PURPLE                                                                                                                                                         ;
                }
                else if (1 <= i) {
                    c = CYAN                                                                                                                                                           ;
                }
                else c = GOLD                                                                                                                                                          ;
            }
            else if (i < active) {
                c = new Color(CYAN.r, CYAN.g, CYAN.b, 0.22f)                                                                                                                           ;
            }
            else c = Hex("202637")                                                                                                                                                     ;
            depthSegmentImages[i].color = c                                                                                                                                            ;
            if (null != depthSegmentLabels[i]) {
                depthSegmentLabels[i].color = i == active ? TEXT : MUTED                                                                                                               ;
            }
        }
        if (null != depthStatus) {
            depthStatus.text = CurrentDepthLabel()                                                                                                                                     ;
        }
    }


    private void RenderChargeClosure() {
        if (null == qHexTex || null == calc) {
            return                                                                                                                                                                     ;
        }

        if (qPxBuf == null || qPxBuf.Length != qTexW * qTexH) {
            qPxBuf = new Color32[qTexW * qTexH]                                                                                                                                        ;
        }
        var px = qPxBuf                                                                                                                                                                ;
        Fill(px, ToC32(Hex("0B111B")))                                                                                                                                                 ;

        Vector2 centre = new Vector2(qTexW * 0.50f, qTexH * 0.50f)                                                                                                                     ;
        float radius   = Mathf.Min(qTexW * 0.30f, qTexH * 0.39f)                                                                                                                       ;
        var hex        = new Vector2[7]                                                                                                                                                ;

        for (int i = 0; i < 6; i++) {
            float a = (90f - i * 60f) * Mathf.Deg2Rad                                                                                                                                  ;
            hex[i]  = centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius                                                                                                        ;
        }
        hex[6] = hex[0]                                                                                                                                                                ;

        DrawPolyGlow(px, qTexW, qTexH, hex, new Color32(110, 180, 173, 120), 1, 3, 12)                                                                                                 ;

        int focus   = Mathf.Clamp(qFocus, 0, 2)                                                                                                                                        ;
        char anchor = ChargeAnchor(focus)                                                                                                                                              ;
        if (null != qFocusTxt) {
            qFocusTxt.text = "q" + anchor                                                                                                                                              ;
        }

        if (calc.CurrentRadialScanGap) {
            for (int i = 0; i < 6; i++) {
                DrawFilledCircle(px, qTexW, qTexH, hex[i], 5, new Color32(163, 156, 181, 150))                                                                                         ;
            }

            qHexTex.SetPixels32(px)                                                                                                                                                    ;
            qHexTex.Apply(false, false)                                                                                                                                                ;
            if (null != qHexCap) {
                qHexCap.text = "no finite charge closure at this radial probe"                                                                                                         ;
            }
            return                                                                                                                                                                     ;
        }

        int[] direct = { 0, 2, 4 }                                                                                                                                                     ;
        int start  = direct[focus]                                                                                                                                                     ;
        int step   = CurrentStepForAnchor(anchor)                                                                                                                                      ;
        double chi = CurrentChargeForAnchor(anchor)                                                                                                                                    ;

        var route = new Vector2[step + 1]                                                                                                                                              ;
        for (int k = 0; k <= step; k++) {
            route[k] = hex[(start + k) % 6]                                                                                                                                            ;
        }

        float phase = Mathf.Repeat(Time.unscaledTime * 0.38f, 1f)                                                                                                                      ;
        DrawAnimatedPolyline(px, qTexW, qTexH, route, phase, ToC32(CYAN2))                                                                                                             ;

        Vector2 radial     = (hex[start] - centre).normalized                                                                                                                          ;
        bool positive      = 0.0 < chi                                                                                                                                                 ;
        float signedLength = radius * (positive ? 0.68f : -0.34f)                                                                                                                      ;
        float reveal       = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((phase - 0.40f) / 0.34f))                                                                                          ;
        Vector2 endpoint   = centre + radial * signedLength * reveal                                                                                                                   ;
        Color radialColour = positive ? GOLD2 : PURPLE                                                                                                                                 ;

        DrawLine(px, qTexW, qTexH, centre, endpoint, 4, ToC32(radialColour))                                                                                                           ;
        DrawArrowOnSegment(px, qTexW, qTexH, centre, endpoint, 0.93f, ToC32(radialColour))                                                                                             ;
        DrawFilledCircle(px, qTexW, qTexH, centre, 4, new Color32(245, 244, 248, 255))                                                                                                 ;

        int landingIndex = (start + step) % 6                                                                                                                                          ;
        for (int i = 0; i < 6; i++) {
            bool isDirect = 0 == (i & 1)                                                                                                                                               ;
            Color32 c = ToC32(isDirect ? GOLD : CYAN)                                                                                                                                  ;
            int size = i == start || i == landingIndex ? 7 : 5                                                                                                                         ;
            DrawFilledCircle(px, qTexW, qTexH, hex[i], size, new Color32(c.r, c.g, c.b, 230))                                                                                          ;
        }

        qHexTex.SetPixels32(px)                                                                                                                                                        ;
        qHexTex.Apply(false, false)                                                                                                                                                    ;

        string[] path     = OmnisyndeticBaryonCalculator.ReturnPathFor(anchor, step)                                                                                                   ;
        string fraction   = positive ? "+2/3" : "−1/3"                                                                                                                                 ;
        string radiusText = positive ? "radius OUT" : "radius REVERSED · 1/2"                                                                                                          ;

        if (null != qHexCap) {
            qHexCap.text = path[0] + " > " + path[path.Length - 1] + " / " + fraction                                                                                                  ;
        }
    }

    private static void DrawAnimatedPolyline(Color32[] px, int w, int h, Vector2[] path, float phase, Color32 colour) {
        if (null == path || path.Length < 2) {
            return                                                                                                                                                                     ;
        }
        float scaled = Mathf.Clamp01(phase / 0.62f) * (path.Length - 1)                                                                                                                ;
        int full     = Mathf.FloorToInt(scaled)                                                                                                                                        ;
        for (int i = 0; i < full && i < path.Length - 1; i++) {
            DrawLine(px, w, h, path[i], path[i + 1], 3, colour)                                                                                                                        ;
        }
        if (full < path.Length - 1) {
            float t = scaled - full                                                                                                                                                    ;
            DrawLine(px, w, h, path[full], Vector2.Lerp(path[full], path[full + 1], t), 3, colour)                                                                                     ;
        }
    }


    private void RenderIntervalGraph() {
        if (null != intGraphTex) {
            grReady = RenderEnergyGraphTexture(
                intGraphTex,
                GraphTexW,
                GraphTexH,
                out grLamMin,
                out grLamMax,
                out grEMin,
                out grEMax)                                                                                                                                                            ;
        }

    }

    private bool RenderEnergyGraphTexture(Texture2D texture, int width, int height,
        out double lambdaMin, out double lambdaMax, out double energyMin, out double energyMax) {
        lambdaMin = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                                    ;
        lambdaMax = OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                                                    ;
        energyMin = double.PositiveInfinity                                                                                                                                            ;
        energyMax = double.NegativeInfinity                                                                                                                                            ;
        if (null == calc || null == texture) {
            return false                                                                                                                                                               ;
        }

        var px = new Color32[width * height]                                                                                                                                           ;
        Fill(px, ToC32(Hex("0C101B")))                                                                                                                                                 ;
        int left     = 12                                                                                                                                                              ;
        int right    = width - 12                                                                                                                                                      ;
        int bottom   = 10                                                                                                                                                              ;
        int top      = height - 10                                                                                                                                                     ;
        int samples  = 281                                                                                                                                                             ;
        var lambdas  = new double[samples]                                                                                                                                             ;
        var energies = new double[samples]                                                                                                                                             ;

        for (int i = 0; i < samples; i++) {
            double t      = i / (double)(samples - 1)                                                                                                                                  ;
            double lambda = lambdaMin + (lambdaMax - lambdaMin) * t                                                                                                                    ;
            double phi    = OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lambda, calc.CurrentQ)                                                                                    ;
            var state     = OmnisyndeticBaryonCalculator.Register.State(lambda, phi)                                                                                                   ;
            double energy = OmnisyndeticBaryonCalculator.Register.Energies(lambda, state.ClosureDeviationMagnitude, state.C).ETot                                                      ;
            lambdas[i]    = lambda                                                                                                                                                     ;
            energies[i]   = energy                                                                                                                                                     ;
            if (double.IsFinite(energy) && 0.0 < energy) {
                energyMin = Math.Min(energyMin, energy)                                                                                                                                ;
                energyMax = Math.Max(energyMax, energy)                                                                                                                                ;
            }
        }

        if (!double.IsFinite(energyMin) || !double.IsFinite(energyMax) || energyMax <= energyMin) {
            texture.SetPixels32(px)                                                                                                                                                    ;
            texture.Apply(false, false)                                                                                                                                                ;
            return false                                                                                                                                                               ;
        }

        energyMin /= 1.08                                                                                                                                                              ;
        energyMax *= 1.06                                                                                                                                                              ;
        var rows                 = OmnisyndeticBaryonCalculator.Register.GetExactIntervalRows(Math.Abs(calc.CurrentQ))                                                                 ;
        HashSet<string> occupied = OmnisyndeticTableExporter.BuildOccupiedPositionSet(calc.CurrentQ)                                                                                   ;

        for (int y = bottom; y <= top; y++) {
            double t               = (y - bottom) / (double)Math.Max(1, top - bottom)                                                                                                  ;
            double energy          = Math.Pow(10.0, Math.Log10(energyMin) + t * (Math.Log10(energyMax) - Math.Log10(energyMin)))                                                       ;
            bool inOccupied        = false                                                                                                                                             ;
            bool inExactUnoccupied = false                                                                                                                                             ;
            bool inCurrent         = false                                                                                                                                             ;

            for (int r = 0; r < rows.Length; r++) {
                var row = rows[r]                                                                                                                                                      ;
                if (energy < row.EMin || row.EMax < energy) {
                    continue                                                                                                                                                           ;
                }
                string key       = PositionLabel(row.L, row.U)                                                                                                                         ;
                bool rowOccupied = occupied.Contains(key)                                                                                                                              ;
                inOccupied |= rowOccupied                                                                                                                                              ;
                inExactUnoccupied |= !rowOccupied                                                                                                                                      ;
                inCurrent |= row.L == calc.CurrentL && row.U == calc.CurrentU                                                                                                          ;
            }

            if (inOccupied) {
                Color32 fill = inCurrent
                    ? new Color32(94, 167, 210, 29)
                    : new Color32(97, 115, 160, 13)                                                                                                                                    ;
                for (int x = left; x <= right; x++) {
                    Plot(px, width, height, x, y, fill)                                                                                                                                ;
                }
            }
            else {
                Color32 fill = inExactUnoccupied
                    ? new Color32(78, 95, 135, 12)
                    : new Color32(49, 68, 102, 8)                                                                                                                                      ;
                Color32 hatch = inExactUnoccupied
                    ? new Color32(120, 135, 176, 12)
                    : new Color32(88, 109, 148, 8)                                                                                                                                     ;
                int stride = inExactUnoccupied ? 17 : 23                                                                                                                               ;
                for (int x = left; x <= right; x++) {
                    Plot(px, width, height, x, y, fill)                                                                                                                                ;
                    if ((x + y * 2) % stride == 0) {
                        Plot(px, width, height, x, y, hatch)                                                                                                                           ;
                    }
                }
            }
        }

        for (int i = 0; i <= 4; i++) {
            int x = left + (right - left) * i / 4                                                                                                                                      ;
            int y = bottom + (top - bottom) * i / 4                                                                                                                                    ;
            DrawLine(px, width, height, new Vector2(x, bottom), new Vector2(x, top), 1, new Color32(127, 146, 184, 26))                                                                ;
            DrawLine(px, width, height, new Vector2(left, y), new Vector2(right, y), 1, new Color32(127, 146, 184, 26))                                                                ;
        }

        int zeroX = Mathf.RoundToInt(Mathf.Lerp(left, right, Norm(OmnisyndeticBaryonCalculator.Register.Lambda0, lambdaMin, lambdaMax)))                                               ;
        DrawLine(px, width, height, new Vector2(zeroX, bottom), new Vector2(zeroX, top), 1, new Color32(188, 169, 232, 105))                                                           ;

        double producedCap = 0.0                                                                                                                                                       ;
        for (int r = 0; r < rows.Length; r++) {
            var row     = rows[r]                                                                                                                                                      ;
            producedCap = Math.Max(producedCap, row.EMax)                                                                                                                              ;
            int y0      = Mathf.RoundToInt(Mathf.Lerp(bottom, top, LogNorm(row.EMin, energyMin, energyMax)))                                                                           ;
            int y1      = Mathf.RoundToInt(Mathf.Lerp(bottom, top, LogNorm(row.EMax, energyMin, energyMax)))                                                                           ;
            bool current = row.L == calc.CurrentL && row.U == calc.CurrentU                                                                                                            ;
            Color32 line = current ? new Color32(183, 231, 250, 145) : new Color32(128, 144, 181, 38)                                                                                  ;
            DrawLine(px, width, height, new Vector2(left, y0), new Vector2(right, y0), 1, line)                                                                                        ;
            DrawLine(px, width, height, new Vector2(left, y1), new Vector2(right, y1), 1, line)                                                                                        ;
        }

        int capY = Mathf.RoundToInt(Mathf.Lerp(bottom, top, LogNorm(producedCap, energyMin, energyMax)))                                                                               ;
        for (int x = left; x < right; x += 7) {
            DrawLine(px, width, height, new Vector2(x, capY), new Vector2(Math.Min(right, x + 3), capY), 1, new Color32(176, 160, 221, 106))                                           ;
        }

        var curve = new Vector2[samples]                                                                                                                                               ;
        for (int i = 0; i < samples; i++) {
            curve[i] = new Vector2(
                Mathf.Lerp(left, right, Norm(lambdas[i], lambdaMin, lambdaMax)),
                Mathf.Lerp(bottom, top, LogNorm(energies[i], energyMin, energyMax)))                                                                                                   ;
        }
        DrawPolyGlow(px, width, height, curve, new Color32(167, 185, 244, 220), 1, 4, 22)                                                                                              ;

        if (OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(calc.CurrentL, calc.CurrentU, calc.CurrentQ, out var interval)) {
            for (int i = 0; i < samples - 1; i++) {
                double mid = 0.5 * (lambdas[i] + lambdas[i + 1])                                                                                                                       ;
                bool lower = interval.LambdaLMin <= mid && mid <= interval.LambdaLMax                                                                                                  ;
                bool upper = double.IsFinite(interval.LambdaUMin) && interval.LambdaUMin <= mid && mid <= interval.LambdaUMax                                                          ;
                if (lower || upper) {
                    DrawLine(px, width, height, curve[i], curve[i + 1], 3, ToC32(CYAN2))                                                                                               ;
                }
            }
        }

        if (double.IsFinite(calc.CurrentETot) && 0.0 < calc.CurrentETot) {
            int currentY = Mathf.RoundToInt(Mathf.Lerp(bottom, top, LogNorm(calc.CurrentETot, energyMin, energyMax)))                                                                  ;
            for (int x = left; x < right; x += 9) {
                DrawLine(px, width, height, new Vector2(x, currentY), new Vector2(Math.Min(right, x + 4), currentY), 1, new Color32(216, 182, 242, 119))                               ;
            }
        }

        texture.SetPixels32(px)                                                                                                                                                        ;
        texture.Apply(false, false)                                                                                                                                                    ;
        return true                                                                                                                                                                    ;
    }


    private int decayPage                                                                                                                                                              ;
    private string dParentKey = ""                                                                                                                                                     ; // decay parent key
    private string dProfile   = ""                                                                                                                                                     ; // decay selected profile
    private int dVariant                                                                                                                                                               ; // decay selected variant
    private string dErr=""                                                                                                                                                             ; // last decay display error

    private void TryRebuildDecayView() {
        if (decayRoot == null || calc == null) {
            return                                                                                                                                                                     ;
        }
        try {
            RebuildDecayView()                                                                                                                                                         ;
            dErr=""                                                                                                                                                                    ;
        }
        catch (Exception ex) {
            string signature=ex.GetType().Name+": "+ex.Message                                                                                                                         ;
            if (!string.Equals(dErr,signature,StringComparison.Ordinal)) {
                dErr=signature                                                                                                                                                         ;
                Debug.LogError("Omnisyndetic DECAY display: "+signature)                                                                                                               ;
                Debug.LogException(ex)                                                                                                                                                 ;
            }
            for(int i=decayRoot.childCount-1;i>=0;i--) {
                Destroy(decayRoot.GetChild(i).gameObject)                                                                                                                              ;
            }
            if(decayTxt!=null)
                decayTxt.text="CANDIDATE DISPLAY ERROR · "+
                    calc.CurrentStepA+calc.CurrentStepB+calc.CurrentStepC                                                                                                              ;
            if(ruleTxt!=null) {
                ruleTxt.text=signature+"\nSee Unity Console for the full exception. The candidate rules have not been bypassed."                                                       ;
            }
            AddText(decayRoot,"DECAY CANDIDATES COULD NOT BE GENERATED\n"+signature,
                12f,RED,FontStyles.Bold,new Vector2(0.04f,0.19f),
                new Vector2(0.96f,0.79f),TextAlignmentOptions.Center)                                                                                                                  ;
        }
    }

    private static int RetainedHeavySteps(string parent, string daughter) {
        int retained=0                                                                                                                                                                 ;
        foreach(char heavy in new [] {'4','5'}) {
            int nParent=parent.Count(x=>x==heavy)                                                                                                                                      ;
            int nDaughter=daughter.Count(x=>x==heavy)                                                                                                                                  ;
            retained+=Math.Min(nParent,nDaughter)                                                                                                                                      ;
        }
        return retained                                                                                                                                                                ;
    }

    private static string DecayOperationCaption(string operation) {
        switch(operation) {
            case "CROSS_UPPER_COMPLETED_DESCENT": return "Lower upper-return stratum"                                                                                                  ;
            case "LIGHT_UPPER_C_GAIN": return "Upper coherence gain"                                                                                                                   ;
            case "LIGHT_SPIN_RESOLUTION": return "Spin-partner resolution"                                                                                                             ;
            case "LIGHT_CYCLIC_RESOLUTION": return "Cyclic resolution"                                                                                                                 ;
            case "SAT_DIVERSIFICATION": return "Saturated-sector diversification"                                                                                                      ;
            case "SAT_SPIN_RESOLUTION": return "Saturated spin resolution"                                                                                                             ;
            case "SAT_CYCLIC_RESOLUTION": return "Saturated cyclic resolution"                                                                                                         ;
            case "SAT_LOWER_ARC_ECHO_DESCENT": return "Lower-arc echo descent"                                                                                                         ;
            case "PROPOSED_SAME_UPPER_LOWER_ARC_COMPLETION": return "Proposed lower-arc completion"                                                                                    ;
            default: return operation.Replace('_',' ')                                                                                                                                 ;
        }
    }

    private static string DecaySpinLabel(double spin) => spin>1.0?"3/2":"1/2"                                                                                                          ;

    private static string ReadOnlyBaryonCaption(OmnisyndeticCompletionDecay.Slot slot) {
        var names=OmnisyndeticBaryonCalculator.GetAtlasDeclaredRecords()
            .Where(x=>x.Flavour==slot.Flavour && x.SigmaLift==(slot.Spin>1.0?1:0))
            .Select(x=>x.Name).Distinct().ToList()                                                                                                                                     ;
        return names.Count==1?names[0]:""                                                                                                                                              ;
    }

    private static void SetDecayEllipsis(TextMeshProUGUI label) {
        if (label!=null) {
            label.enableWordWrapping = false                                                                                                                                           ;
            label.overflowMode       = TextOverflowModes.Ellipsis                                                                                                                      ;
        }
    }

    private void RebuildDecayView() {
        if (decayRoot == null || calc == null) {
            return                                                                                                                                                                     ;
        }
        for(int i=decayRoot.childCount-1;i>=0;i--) {
            Destroy(decayRoot.GetChild(i).gameObject)                                                                                                                                  ;
        }
        string winding = "" + calc.CurrentStepA + calc.CurrentStepB + calc.CurrentStepC                                                                                                ;
        bool threeHalf = CurrentSpinThreeHalf()                                                                                                                                        ;
        var all        = OmnisyndeticCompletionDecay.Calculate()                                                                                                                       ;
        OmnisyndeticCompletionDecay.Record record=all.Records.Find(x=>x.Winding==winding)                                                                                              ;
        if(record==null) {
            decayTxt.text = "No returned three-step WDV"                                                                                                                               ;
            ruleTxt.text  = "Enter three step depths to inspect the computed daughter paths."                                                                                          ;
            return                                                                                                                                                                     ;
        }
        string key=winding+":"+(threeHalf?"3/2":"1/2")                                                                                                                                 ;
        if(dParentKey!=key) {
            dParentKey = key                                                                                                                                                           ;
            decayPage  = 0                                                                                                                                                             ;
            dProfile   = ""                                                                                                                                                            ;
            dVariant   = 0                                                                                                                                                             ;
        }
        var parentIds=new HashSet<int>(record.Slots.Where(x=>threeHalf?x.Spin>1.0:x.Spin<1.0).Select(x=>x.Id))                                                                         ;
        var links=all.Links.Where(x=>parentIds.Contains(x.Parent.Id))
            .OrderBy(x=>x.Daughter.Profile)
            .ThenBy(x=>x.Daughter.Spin)
            .ThenBy(x=>x.Daughter.Orientation)
            .ToList()                                                                                                                                                                  ;
        var groups=links.GroupBy(x=>x.Daughter.Profile)
            .OrderByDescending(g=>RetainedHeavySteps(winding,g.Key))
            .ThenBy(g=>g.Min(x=>Math.Abs(x.ChargeOut)>=2?1:0))
            .ThenBy(g=>g.Key,StringComparer.Ordinal)
            .ToList()                                                                                                                                                                  ;
        string parentFlavour="" + OmnisyndeticBaryonCalculator.FlavourForStep(calc.CurrentStepA)
            + OmnisyndeticBaryonCalculator.FlavourForStep(calc.CurrentStepB)
            + OmnisyndeticBaryonCalculator.FlavourForStep(calc.CurrentStepC)                                                                                                           ;
        var parentSlot=record.Slots.FirstOrDefault(x=>threeHalf?x.Spin>1.0:x.Spin<1.0)                                                                                                 ;
        string parentName=parentSlot==null?"":ReadOnlyBaryonCaption(parentSlot)                                                                                                        ;
        decayTxt.text=(parentName.Length>0?parentName+"  ·  ":"")+winding+"  ·  "+parentFlavour+
            "  ·  J="+(threeHalf?"3/2":"1/2")+"  ·  Q="+Signed(record.Q)+"\n"+
            groups.Count+" daughter profiles  /  "+links.Count+" structural paths"                                                                                                     ;
        if(groups.Count>0 && !groups.Any(g=>g.Key==dProfile)) {
            dProfile = groups[0].Key                                                                                                                                                   ;
            dVariant = 0                                                                                                                                                               ;
        }

        var table=CreateButton(decayRoot,"PATH TABLE",new Vector2(0.535f,0.916f),new Vector2(0.686f,0.988f),true)                                                                      ;
        table.onClick.AddListener(()=>{
            tMode = FullTableMode.Outgoing                                                                                                                                             ;
            tPage = 0                                                                                                                                                                  ;
            RebuildTableRows()                                                                                                                                                         ;
            SetCentreView(CentreViewMode.Table)                                                                                                                                        ;
        })                                                                                                                                                                             ;
        var export=CreateButton(decayRoot,"EXPORT CSV",new Vector2(0.697f,0.916f),new Vector2(0.846f,0.988f),true)                                                                     ;
        export.onClick.AddListener(OmnisyndeticTableExporter.ExportCompleteDecayTable)                                                                                                 ;
        var print=CreateButton(decayRoot,"PRINT",new Vector2(0.857f,0.916f),new Vector2(0.987f,0.988f),true)                                                                           ;
        print.onClick.AddListener(()=>OmnisyndeticTableExporter.ExportPrintTable("decay"))                                                                                             ;

        AddText(decayRoot,"DAUGHTER PROFILES",11.4f,CYAN2,FontStyles.Bold,
            new Vector2(0.020f,0.915f),new Vector2(0.507f,0.984f),TextAlignmentOptions.Left,0.55f)                                                                                     ;
        if(groups.Count==0) {
            AddText(decayRoot,"No structural daughter in this reading.",14f,GOLD2,FontStyles.Bold,
                new Vector2(0.035f,0.30f),new Vector2(0.965f,0.70f),TextAlignmentOptions.Center)                                                                                       ;
        }

        const int perPage = 4                                                                                                                                                          ;
        int totalPages    = Math.Max(1,(groups.Count+perPage-1)/perPage)                                                                                                               ;
        decayPage         = Mathf.Clamp(decayPage,0,totalPages-1)                                                                                                                      ;
        int first         = decayPage*perPage                                                                                                                                          ;
        int visible       = Math.Min(perPage,groups.Count-first)                                                                                                                       ;
        for(int i=0;i<visible;i++) {
            var group               = groups[first+i]                                                                                                                                  ;
            string profile          = group.Key                                                                                                                                        ;
            var representative      = group.First()                                                                                                                                    ;
            string catalogueCaption = ReadOnlyBaryonCaption(representative.Daughter)                                                                                                   ;
            bool selected=profile==dProfile                                                                                                                                            ;
            float top    = 0.876f - i*0.195f                                                                                                                                           ;
            float bottom = top-0.171f                                                                                                                                                  ;
            var row=CreatePanel(decayRoot,"Daughter "+profile,
                new Vector2(0.012f,bottom),new Vector2(0.497f,top),
                selected?Hex("53344D"):Hex("17141F"))                                                                                                                                  ;
            var rowImage            = row.GetComponent<Image>()                                                                                                                        ;
            rowImage.raycastTarget  = true                                                                                                                                             ;
            var rowButton           = row.gameObject.AddComponent<Button>()                                                                                                            ;
            rowButton.targetGraphic = rowImage                                                                                                                                         ;
            var colors              = rowButton.colors                                                                                                                                 ;
            colors.normalColor      = Color.white                                                                                                                                      ;
            colors.highlightedColor = Hex("D1B4CA")                                                                                                                                    ;
            colors.pressedColor     = Hex("9F8298")                                                                                                                                    ;
            rowButton.colors        = colors                                                                                                                                           ;
            rowButton.onClick.AddListener(()=>{
                dProfile = profile                                                                                                                                                     ;
                dVariant = 0                                                                                                                                                           ;
                RebuildDecayView()                                                                                                                                                     ;
            })                                                                                                                                                                         ;
            var title=AddText(row,profile+"  ·  "+(catalogueCaption.Length>0?catalogueCaption:representative.Daughter.Flavour),
                14.2f,selected?GOLD2:TEXT,FontStyles.Bold,
                new Vector2(0.047f,0.445f),new Vector2(0.82f,0.93f),TextAlignmentOptions.Left)                                                                                         ;
            SetDecayEllipsis(title)                                                                                                                                                    ;
            string pathLabel=group.Count()==1?"1 path":group.Count()+" paths"                                                                                                          ;
            var meta=AddText(row,representative.Daughter.Flavour+"  ·  Q="+Signed(representative.Daughter.Q)+"  ·  "+pathLabel+
                "  ·  J="+string.Join("/",group.Select(x=>DecaySpinLabel(x.Daughter.Spin)).Distinct()),
                10.5f,MUTED,FontStyles.Normal,
                new Vector2(0.047f,0.075f),new Vector2(0.91f,0.50f),TextAlignmentOptions.Left)                                                                                         ;
            SetDecayEllipsis(meta)                                                                                                                                                     ;
            AddText(row,selected?"●":"›",14f,selected?CYAN:GOLD,FontStyles.Bold,
                new Vector2(0.895f,0.26f),new Vector2(0.987f,0.79f),TextAlignmentOptions.Center)                                                                                       ;
        }
        if(totalPages>1) {
            var prev          = CreateButton(decayRoot,"◀",new Vector2(0.025f,0.030f),new Vector2(0.122f,0.108f),true)                                                                 ;
            prev.interactable = decayPage>0                                                                                                                                            ;
            prev.onClick.AddListener(()=>{
                decayPage--                                                                                                                                                            ;
                dProfile = groups[decayPage*perPage].Key                                                                                                                               ;
                dVariant = 0                                                                                                                                                           ;
                RebuildDecayView()                                                                                                                                                     ;
            })                                                                                                                                                                         ;
            AddText(decayRoot,"PAGE "+(decayPage+1)+" / "+totalPages,10.3f,CYAN2,FontStyles.Bold,
                new Vector2(0.134f,0.03f),new Vector2(0.382f,0.108f),TextAlignmentOptions.Center)                                                                                      ;
            var next          = CreateButton(decayRoot,"▶",new Vector2(0.390f,0.030f),new Vector2(0.487f,0.108f),true)                                                                 ;
            next.interactable = decayPage<totalPages-1                                                                                                                                 ;
            next.onClick.AddListener(()=>{
                decayPage++                                                                                                                                                            ;
                dProfile = groups[decayPage*perPage].Key                                                                                                                               ;
                dVariant = 0                                                                                                                                                           ;
                RebuildDecayView()                                                                                                                                                     ;
            })                                                                                                                                                                         ;
        }
        else AddText(decayRoot,groups.Count+" DISTINCT DAUGHTER "+(groups.Count==1?"PROFILE":"PROFILES"),
            9.5f,MUTED,FontStyles.Normal,new Vector2(0.026f,0.019f),
            new Vector2(0.493f,0.116f),TextAlignmentOptions.Left)                                                                                                                      ;

        if(groups.Count>0) {
            var selectedGroup=groups.First(g=>g.Key==dProfile).ToList()                                                                                                                ;
            dVariant = Mathf.Clamp(dVariant,0,selectedGroup.Count-1)                                                                                                                   ;
            var edge = selectedGroup[dVariant]                                                                                                                                         ;
            var d    = edge.Daughter                                                                                                                                                   ;
            var detail=CreatePanel(decayRoot,"Selected daughter path",
                new Vector2(0.517f,0.025f),new Vector2(0.990f,0.891f),CARD2)                                                                                                           ;
            AddText(detail,"SELECTED STRUCTURAL PATH",10.1f,PURPLE,FontStyles.Bold,
                new Vector2(0.048f,0.923f),new Vector2(0.965f,0.989f),TextAlignmentOptions.Left,0.55f)                                                                                 ;
            string daughterCaption=ReadOnlyBaryonCaption(d)                                                                                                                            ;
            AddText(detail,d.Profile+"  ·  "+(daughterCaption.Length>0?daughterCaption:d.Flavour),
                16.6f,CYAN2,FontStyles.Bold,
                new Vector2(0.048f,0.810f),new Vector2(0.95f,0.925f),TextAlignmentOptions.Left)                                                                                        ;
            AddText(detail,"J="+DecaySpinLabel(d.Spin)+"    Q="+Signed(d.Q)+"    "+d.Cell,
                12.0f,TEXT,FontStyles.Bold,new Vector2(0.048f,0.723f),
                new Vector2(0.95f,0.816f),TextAlignmentOptions.Left)                                                                                                                   ;
            AddText(detail,"CHARGE REMAINDER",9.5f,MUTED,FontStyles.Bold,
                new Vector2(0.048f,0.661f),new Vector2(0.95f,0.735f),TextAlignmentOptions.Left)                                                                                        ;
            AddText(detail,"Q parent "+Signed(edge.Parent.Q)+" − Q daughter "+Signed(d.Q)+
                " = "+Signed(edge.ChargeOut),11.5f,GOLD2,FontStyles.Bold,
                new Vector2(0.048f,0.574f),new Vector2(0.95f,0.666f),TextAlignmentOptions.Left)                                                                                        ;
            AddText(detail,"RETURN / COHERENCE",9.5f,MUTED,FontStyles.Bold,
                new Vector2(0.048f,0.503f),new Vector2(0.95f,0.579f),TextAlignmentOptions.Left)                                                                                        ;
            string compareText=(edge.UStatus.StartsWith("SAME",StringComparison.Ordinal)?"Same U":"Lower U")+
                "  ·  "+(edge.CStatus.Contains("GAIN")?"C gain":edge.CStatus.Contains("LOSS")?"C loss":
                             edge.CStatus.Contains("OVERLAP")?"C overlap":edge.CStatus.Contains("EQUAL")?"C equal":"C not compared")                                                   ;
            AddText(detail,compareText,11.3f,CYAN2,FontStyles.Normal,
                new Vector2(0.048f,0.422f),new Vector2(0.95f,0.510f),TextAlignmentOptions.Left)                                                                                        ;
            AddText(detail,DecayOperationCaption(edge.Operation),10.4f,TEXT,FontStyles.Bold,
                new Vector2(0.048f,0.337f),new Vector2(0.95f,0.434f),TextAlignmentOptions.Left)                                                                                        ;
            AddText(detail,"Witness  "+edge.Witness.Replace(">"," → "),10.2f,MUTED,FontStyles.Normal,
                new Vector2(0.048f,0.263f),new Vector2(0.95f,0.344f),TextAlignmentOptions.Left)                                                                                        ;
            if(selectedGroup.Count>1) {
                var back          = CreateButton(detail,"◀",new Vector2(0.050f,0.164f),new Vector2(0.193f,0.245f),true)                                                                ;
                back.interactable = dVariant>0                                                                                                                                         ;
                back.onClick.AddListener(()=>{dVariant--;RebuildDecayView();});
                AddText(detail,"PATH "+(dVariant+1)+" / "+selectedGroup.Count,
                    10.2f,GOLD2,FontStyles.Bold,new Vector2(0.207f,0.164f),
                    new Vector2(0.793f,0.245f),TextAlignmentOptions.Center)                                                                                                            ;
                var forward          = CreateButton(detail,"▶",new Vector2(0.807f,0.164f),new Vector2(0.950f,0.245f),true)                                                             ;
                forward.interactable = dVariant<selectedGroup.Count-1                                                                                                                  ;
                forward.onClick.AddListener(()=>{dVariant++;RebuildDecayView();});
            }
            else AddText(detail,"1 STRUCTURAL PATH",9.6f,MUTED,FontStyles.Normal,
                new Vector2(0.051f,0.159f),new Vector2(0.949f,0.255f),TextAlignmentOptions.Left)                                                                                       ;
            var open=CreateButton(detail,"OPEN DAUGHTER →",
                new Vector2(0.047f,0.031f),new Vector2(0.951f,0.140f))                                                                                                                 ;
            var openLabel=open.GetComponentInChildren<TextMeshProUGUI>()                                                                                                               ;
            if(openLabel!=null){openLabel.fontSize=11.2f;openLabel.color=CYAN2;}
            string daughterInput=d.Orientation=="unordered"?d.Profile:d.Orientation                                                                                                    ;
            double daughterSpin = d.Spin                                                                                                                                               ;
            var namedDaughters  = FindNamedDaughterPresets(d.Flavour,d.Spin,d.Q)                                                                                                       ;
            if(openLabel!=null) {
                openLabel.text=namedDaughters.Count==1 ? "OPEN " + namedDaughters[0] :
                    namedDaughters.Count>1 ? "CHOOSE NAMED DAUGHTER" : "OPEN DAUGHTER VECTOR"                                                                                          ;
                openLabel.enableAutoSizing = true                                                                                                                                      ;
                openLabel.fontSizeMin      = 9.4f                                                                                                                                      ;
                openLabel.fontSizeMax      = 11.2f                                                                                                                                     ;
                openLabel.overflowMode     = TextOverflowModes.Ellipsis                                                                                                                ;
            }
            open.onClick.AddListener(()=>{
                if(namedDaughters.Count==1) {
                    OpenNamedDaughterPreset(namedDaughters[0],daughterInput,daughterSpin)                                                                                              ;
                }
                else if(namedDaughters.Count>1) {
                    ShowDaughterPresetChoices(detail,namedDaughters,daughterInput,daughterSpin)                                                                                        ;
                }
                else LoadComputedDecayDaughter(daughterInput,daughterSpin)                                                                                                             ;
            })                                                                                                                                                                         ;
        }
        string audit=string.IsNullOrEmpty(OmnisyndeticCompletionDecay.RegressionNotice)
            ? "Catalogue audit: 2,319 / 2,319 candidate pairs."
            : "AUDIT NOT PASSED: "+all.Links.Count+" / 2,319 pairs. Full counts in Unity Console."                                                                                     ;
        ruleTxt.text  = "Structural baryon-daughter candidates (not certified channels).  ·  "+audit                                                                                   ;
        ruleTxt.color = string.IsNullOrEmpty(OmnisyndeticCompletionDecay.RegressionNotice)?MUTED:GOLD2                                                                                 ;
    }
    private static List<string> FindNamedDaughterPresets(string flavour,double spin,int charge) {
        string key = SortedFlavour(flavour)                                                                                                                                            ;
        int lift   = spin>1.0?1:0                                                                                                                                                      ;
        return OmnisyndeticBaryonCalculator.GetAtlasDeclaredRecords()
            .Where(x=>x.Q==charge && x.SigmaLift==lift &&
                string.Equals(SortedFlavour(x.Flavour),key,StringComparison.Ordinal))
            .Select(x=>x.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList()                                                                                                                                                                  ;
    }

    private void OpenNamedDaughterPreset(string name,string fallbackWinding,double spin) {
        if(calc==null || baryDD==null) {
            LoadComputedDecayDaughter(fallbackWinding,spin)                                                                                                                            ;
            return                                                                                                                                                                     ;
        }
        int index=-1                                                                                                                                                                   ;
        for(int i=1;i<baryDD.options.Count;i++) {
            string label=baryDD.options[i].text??""                                                                                                                                    ;
            if(string.Equals(label,name,StringComparison.OrdinalIgnoreCase) ||
               label.StartsWith(name+" · ",StringComparison.OrdinalIgnoreCase)) {
                index=i                                                                                                                                                                ;
                break                                                                                                                                                                  ;
            }
        }
        if(index<1) {
            Debug.LogWarning("Named daughter not available in dropdown: "+name)                                                                                                        ;
            LoadComputedDecayDaughter(fallbackWinding,spin)                                                                                                                            ;
            return                                                                                                                                                                     ;
        }
        routeMenuOn=false                                                                                                                                                              ;
        baryDD.SetValueWithoutNotify(index)                                                                                                                                            ;
        baryDD.RefreshShownValue()                                                                                                                                                     ;
        calc.DashboardBaryonPresetChanged(index)                                                                                                                                       ;
        SetCentreView(CentreViewMode.Register)                                                                                                                                         ;
    }

    private void ShowDaughterPresetChoices(RectTransform detail,List<string> names,
        string fallbackWinding,double spin) {
        if(detail==null || names==null || names.Count==0) {
            return                                                                                                                                                                     ;
        }
        var popup=CreatePanel(detail,"Named daughter selection",
            new Vector2(.025f,.155f),new Vector2(.975f,.940f),CARD)                                                                                                                    ;
        var background=popup.GetComponent<Image>()                                                                                                                                     ;
        if(background!=null) {
            background.raycastTarget=true                                                                                                                                              ;
        }
        AddText(popup,"SELECT NAMED DAUGHTER",12.2f,CYAN2,FontStyles.Bold,
            new Vector2(.05f,.894f),new Vector2(.94f,.975f),TextAlignmentOptions.Left)                                                                                                 ;
        AddText(popup,"Several catalogue entries share this flavour, charge and spin.",
            9.7f,MUTED,FontStyles.Normal,new Vector2(.05f,.807f),
            new Vector2(.95f,.900f),TextAlignmentOptions.Left)                                                                                                                         ;
        int n      = Math.Min(names.Count,5)                                                                                                                                           ;
        float yTop = .791f                                                                                                                                                             ;
        float step = Mathf.Min(.150f,.62f/Mathf.Max(n,1))                                                                                                                              ;
        for(int i=0;i<n;i++) {
            string selected = names[i]                                                                                                                                                 ;
            float hi        = yTop-i*step                                                                                                                                              ;
            var choice=CreateButton(popup,selected,
                new Vector2(.065f,hi-step+.018f),new Vector2(.935f,hi-.006f),true)                                                                                                     ;
            choice.onClick.AddListener(()=>OpenNamedDaughterPreset(selected,fallbackWinding,spin))                                                                                     ;
        }
        var cancel=CreateButton(popup,"BACK TO PATH",
            new Vector2(.065f,.025f),new Vector2(.935f,.111f),true)                                                                                                                    ;
        cancel.onClick.AddListener(()=>Destroy(popup.gameObject))                                                                                                                      ;
    }

    private void LoadComputedDecayDaughter(string winding,double spin) {
        if(calc==null || flavIn==null) {
            return                                                                                                                                                                     ;
        }
        routeMenuOn=false                                                                                                                                                              ;
        if(spinDD!=null) {
            int idx=0                                                                                                                                                                  ;
            if(spin>1.0)
                for(int i=0;i<spinDD.options.Count;i++)if(spinDD.options[i].text.Contains("3/2")){idx=i;break;}
            spinDD.SetValueWithoutNotify(idx);spinDD.RefreshShownValue();
        }
        flavIn.SetTextWithoutNotify(winding)                                                                                                                                           ;
        calc.DashboardFlavourEndEdit(winding)                                                                                                                                          ;
        SetCentreView(CentreViewMode.Register)                                                                                                                                         ;
    }

    private bool CurrentSpinThreeHalf() {
        if (null == spinDD || 0 == spinDD.options.Count) {
            return false                                                                                                                                                               ;
        }
        string text = spinDD.options[spinDD.value].text ?? ""                                                                                                                          ;
        return text.Contains("3/2") || text.Contains("1.5")                                                                                                                            ;
    }

    private static string SortedFlavour(string flavour) {
        string source = (flavour ?? "").ToLowerInvariant()                                                                                                                             ;
        int nu        = 0, nd = 0, ns = 0, nc = 0, nb = 0                                                                                                                              ;
        for (int i = 0; i < source.Length; i++) {
            if ('u' == source[i]) {
                nu++                                                                                                                                                                   ;
            }
            else if ('d' == source[i]) {
                nd++                                                                                                                                                                   ;
            }
            else if ('s' == source[i]) {
                ns++                                                                                                                                                                   ;
            }
            else if ('c' == source[i]) {
                nc++                                                                                                                                                                   ;
            }
            else if ('b' == source[i]) {
                nb++                                                                                                                                                                   ;
            }
        }
        return new string('u', nu) + new string('d', nd) + new string('s', ns) + new string('c', nc) + new string('b', nb)                                                             ;
    }

    private void RefreshInteractivityState() {
        if (CentreViewMode.Decay == viewMode) {
            TryRebuildDecayView()                                                                                                                                                      ;
        }
        UpdateDepthRail()                                                                                                                                                              ;
        UpdateModeButtons()                                                                                                                                                            ;
        if (null != modeBadge && null != calc && calc.ManualRouteActive) {
            modeBadge.text  = "MANUAL ROUTE · Q DERIVED"                                                                                                                               ;
            modeBadge.color = GOLD2                                                                                                                                                    ;
        }
        UpdateRouteChoiceButtons()                                                                                                                                                     ;
        RenderChargeClosure()                                                                                                                                                          ;
        RenderIntervalGraph()                                                                                                                                                          ;
        RefreshInteractiveProbe()                                                                                                                                                      ;
        RefreshWorkedExample()                                                                                                                                                         ;
    }

    private void RefreshInteractiveProbe() {
        if (null == calc) {
            return                                                                                                                                                                     ;
        }
        if (null != grSummary && cacheIntv.Ok) {
            grSummary.text = "Band " + F(cacheIntv.EMin,1) + "-" +
                F(cacheIntv.EMax,1) + " MeV   /   Live " + F(calc.CurrentETot,1)                                                                                                       ;
        }
    }


    private void AnimateInteractivity() {
        if (!built || null == calc) {
            return                                                                                                                                                                     ;
        }
        bool visible = viewMode == CentreViewMode.Register || viewMode == CentreViewMode.Dependency                                                                                    ;
        if (visible && null != qHexTex && Time.unscaledTime >= nextQAt) {
            nextQAt = Time.unscaledTime + 0.10f                                                                                                                                        ;
            RenderChargeClosure()                                                                                                                                                      ;
        }

        float age = Time.unscaledTime - depPulse                                                                                                                                       ;
        if (0 <= lastDepIdx && lastDepIdx < depthSegmentImages.Length && null != depthSegmentImages[lastDepIdx]) {
            float pulse = age < 0.55f ? Mathf.Sin(Mathf.Clamp01(age / 0.55f) * Mathf.PI) : 0f                                                                                          ;
            depthSegmentImages[lastDepIdx].rectTransform.localScale = Vector3.one * (1f + 0.06f * pulse)                                                                               ;
        }
    }

}


#endregion

#region Worked derivation
public partial class OmnisyndeticDashboardUI {
    private RectTransform stepView                                                                                                                                                     ; // worked derivation view
    private Texture2D stepHexTex                                                                                                                                                       ; // worked derivation hexagon texture
    private RawImage stepHexImg                                                                                                                                                        ; // worked hex image
    private TextMeshProUGUI stepHdr, stepProgress, stepBln, stepQ                                                                                                                      ; // worked heading / worked progress / worked boolean / worked charge
    private TextMeshProUGUI stepClass, stepNums, stepFinal                                                                                                                             ; // worked class / worked numbers / worked final
    private readonly TextMeshProUGUI[] workedWitness     = new TextMeshProUGUI[3]                                                                                                      ;
    private readonly Button[] workedWitnessButton        = new Button[3]                                                                                                               ;
    private readonly TextMeshProUGUI[] workedReturnBadge = new TextMeshProUGUI[3]                                                                                                      ;
    private readonly Image[] workedProgressBar           = new Image[9]                                                                                                                ;
    private int stepIdx                                  = 8                                                                                                                           ; // worked stage
    private int stepFocus                                = -1                                                                                                                          ; // worked focus
    private bool stepPlay                                                                                                                                                              ; // worked playing
    private float stepNextAt                                                                                                                                                           ; // worked next tick
    private string stepKey = ""                                                                                                                                                        ; // worked visual key

    private const int stepTexW  = 440                                                                                                                                                  ; // worked hex width
    private const int stepTexH  = 310                                                                                                                                                  ; // worked hex height
    private const float stepSec = 1.12f                                                                                                                                                ; // worked stage seconds

    private void BuildWorkedExampleView() {
        stepView = CreatePanel(heroCard, "Worked derivation", new Vector2(0.012f, 0.012f),
            new Vector2(0.988f, 0.865f), CARD)                                                                                                                                         ;
        AddText(stepView, "WORKED DERIVATION", 14f, PURPLE, FontStyles.Bold,
            new Vector2(0.018f, 0.918f), new Vector2(0.40f, 0.988f), TextAlignmentOptions.Left)                                                                                        ;
        stepHdr = AddText(stepView, "--", 10.4f, GOLD2, FontStyles.Bold,
            new Vector2(0.38f, 0.918f), new Vector2(0.82f, 0.988f), TextAlignmentOptions.Right)                                                                                        ;
        stepHdr.enableAutoSizing = true                                                                                                                                                ;
        stepHdr.fontSizeMin      = 8f                                                                                                                                                  ;
        stepHdr.fontSizeMax      = 10.4f                                                                                                                                               ;

        var playButton = CreateButton(stepView, "REPLAY", new Vector2(0.84f, 0.923f),
            new Vector2(0.985f, 0.981f), true)                                                                                                                                         ;
        playButton.onClick.AddListener(StartWorkedReplay)                                                                                                                              ;

        var progress = MakeRect(stepView, "Derivation progress", new Vector2(0.025f, 0.875f), new Vector2(0.985f, 0.917f))                                                             ;
        for (int index = 0; index < workedProgressBar.Length; index++) {
            int step                 = index                                                                                                                                           ;
            float x0                 = index / 9f + 0.002f                                                                                                                             ;
            float x1                 = (index + 1) / 9f - 0.004f                                                                                                                       ;
            var segment              = MakeRect(progress, "Step " + (index + 1), new Vector2(x0, 0.1f), new Vector2(x1, 0.9f))                                                         ;
            workedProgressBar[index] = AddImage(segment, BORDER)                                                                                                                       ;
            var btn                  = segment.gameObject.AddComponent<Button>()                                                                                                       ;
            btn.targetGraphic        = workedProgressBar[index]                                                                                                                        ;
            btn.onClick.AddListener(() => { stepPlay = false; stepIdx = step; RefreshWorkedExample(); });
        }

        var board = CreatePanel(stepView, "Hexagon and witnessed paths", new Vector2(0.020f, 0.220f),
            new Vector2(0.495f, 0.863f), CARD)                                                                                                                                         ;
        AddText(board, "01  HEXAGON / WITNESS", 9.0f, CYAN2, FontStyles.Bold,
            new Vector2(0.035f, 0.908f), new Vector2(0.96f, 0.99f), TextAlignmentOptions.Left)                                                                                         ;
        stepHexImg = MakeRect(board, "Six-site winding diagram", new Vector2(0.02f, 0.075f),
            new Vector2(0.98f, 0.895f)).gameObject.AddComponent<RawImage>()                                                                                                            ;
        stepHexImg.raycastTarget = false                                                                                                                                               ;
        stepHexTex               = new Texture2D(stepTexW, stepTexH, TextureFormat.RGBA32, false, false)                                                                               ;
        stepHexTex.name          = "Worked six-witness winding"                                                                                                                        ;
        stepHexTex.filterMode    = FilterMode.Bilinear                                                                                                                                 ;
        stepHexTex.wrapMode      = TextureWrapMode.Clamp                                                                                                                               ;
        stepHexImg.texture       = stepHexTex                                                                                                                                          ;
        string[] labels = { "dwA", "iwC", "dwB", "iwA", "dwC", "iwB" }                                                                                                                 ;
        float[] x = { .50f, .83f, .83f, .50f, .17f, .17f }                                                                                                                             ;
        float[] y = { .91f, .71f, .32f, .11f, .32f, .71f }                                                                                                                             ;
        for (int i = 0; i < labels.Length; i++) {
            bool direct = i % 2 == 0                                                                                                                                                   ;
            AddText(stepHexImg.rectTransform, labels[i], 11.5f, direct ? GOLD2 : CYAN2,
                FontStyles.Bold, new Vector2(x[i] - .07f, y[i] - .055f),
                new Vector2(x[i] + .07f, y[i] + .055f), TextAlignmentOptions.Center)                                                                                                   ;
        }

        var witnessArea = CreatePanel(stepView, "Three witness questions", new Vector2(0.505f, 0.468f),
            new Vector2(0.984f, 0.863f), CARD)                                                                                                                                         ;
        AddText(witnessArea, "02–04  WITNESS RETURNS", 9.2f, CYAN2,
            FontStyles.Bold, new Vector2(0.026f, 0.872f), new Vector2(0.975f, 0.995f), TextAlignmentOptions.Left)                                                                      ;
        for (int i = 0; i < 3; i++) {
            int anchor  = i                                                                                                                                                            ;
            float upper = 0.862f - i * 0.267f                                                                                                                                          ;
            float lower = upper - 0.245f                                                                                                                                               ;
            workedWitnessButton[i] = CreateButton(witnessArea, "", new Vector2(0.024f, lower),
                new Vector2(0.975f, upper), true)                                                                                                                                      ;
            var card = workedWitnessButton[i].GetComponent<RectTransform>()                                                                                                            ;
            workedWitness[i] = AddText(card, "", 10.0f, TEXT, FontStyles.Bold,
                new Vector2(0.034f, 0.07f), new Vector2(0.81f, 0.93f), TextAlignmentOptions.Left, 0.08f)                                                                               ;
            workedWitness[i].enableAutoSizing = true                                                                                                                                   ;
            workedWitness[i].fontSizeMin = 8.6f                                                                                                                                        ;
            workedWitness[i].fontSizeMax = 10f                                                                                                                                         ;
            workedReturnBadge[i] = AddText(card, "?", 19f, GOLD2, FontStyles.Bold,
                new Vector2(0.83f, 0.18f), new Vector2(0.98f, 0.85f), TextAlignmentOptions.Center)                                                                                     ;
            workedWitnessButton[i].onClick.AddListener(() => SelectWorkedWitness(anchor))                                                                                              ;
            var hover = workedWitnessButton[i].gameObject.AddComponent<EventTrigger>()                                                                                                 ;
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter }                                                                                             ;
            enter.callback.AddListener(_ => { stepFocus = anchor; RefreshWorkedExample(); });
            hover.triggers.Add(enter)                                                                                                                                                  ;
            var leave = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit }                                                                                              ;
            leave.callback.AddListener(_ => { if (!stepPlay) stepFocus = -1; RefreshWorkedExample(); });
            hover.triggers.Add(leave)                                                                                                                                                  ;
        }

        var boolCard = CreatePanel(stepView, "Boolean and count", new Vector2(0.505f, 0.220f),
            new Vector2(0.984f, 0.455f), CARD2)                                                                                                                                        ;
        stepBln = AddText(boolCard, "05  T/F --", 11.8f, CYAN2, FontStyles.Bold,
            new Vector2(0.025f, 0.65f), new Vector2(0.965f, 0.97f), TextAlignmentOptions.Left)                                                                                         ;
        stepQ = AddText(boolCard, "06  Q --", 13f, GOLD2, FontStyles.Bold,
            new Vector2(0.025f, 0.06f), new Vector2(0.965f, 0.67f), TextAlignmentOptions.Left, 0.15f)                                                                                  ;
        stepQ.enableAutoSizing = true                                                                                                                                                  ;
        stepQ.fontSizeMin      = 9f                                                                                                                                                    ;
        stepQ.fontSizeMax      = 13f                                                                                                                                                   ;

        var results = CreatePanel(stepView, "Classification and physical calculation", new Vector2(0.020f, 0.020f),
            new Vector2(0.984f, 0.204f), CARD2)                                                                                                                                        ;
        stepClass = AddText(results, "07  CELL", 9.5f, CYAN2, FontStyles.Bold,
            new Vector2(0.020f, 0.22f), new Vector2(0.37f, 0.94f), TextAlignmentOptions.Left, 0.08f)                                                                                   ;
        stepNums = AddText(results, "08  BRACKET / 09  ENERGY", 9.5f, TEXT, FontStyles.Bold,
            new Vector2(0.38f, 0.21f), new Vector2(0.78f, 0.95f), TextAlignmentOptions.Left, 0.08f)                                                                                    ;
        stepFinal = AddText(results, "", 10.3f, GREEN, FontStyles.Bold,
            new Vector2(0.80f, 0.17f), new Vector2(0.985f, 0.95f), TextAlignmentOptions.Center, 0.08f)                                                                                 ;
        stepProgress = AddText(stepView, "", 8f, MUTED, FontStyles.Bold,
            new Vector2(0.02f, 0.005f), new Vector2(0.98f, 0.02f), TextAlignmentOptions.Center)                                                                                        ;

        stepView.gameObject.SetActive(false)                                                                                                                                           ;
    }

    private void SelectWorkedWitness(int anchor) {
        stepPlay  = false                                                                                                                                                              ;
        stepFocus = anchor                                                                                                                                                             ;
        stepIdx   = Mathf.Max(stepIdx, anchor + 1)                                                                                                                                     ;
        RefreshWorkedExample()                                                                                                                                                         ;
    }

    private void StartWorkedReplay() {
        stepIdx    = 0                                                                                                                                                                 ;
        stepFocus  = -1                                                                                                                                                                ;
        stepPlay   = true                                                                                                                                                              ;
        stepNextAt = Time.unscaledTime + stepSec                                                                                                                                       ;
        SetCentreView(CentreViewMode.Worked)                                                                                                                                           ;
        RefreshWorkedExample()                                                                                                                                                         ;
    }

    private void UpdateWorkedReplay() {
        if (!stepPlay || CentreViewMode.Worked != viewMode) {
            return                                                                                                                                                                     ;
        }
        if (Time.unscaledTime < stepNextAt) {
            return                                                                                                                                                                     ;
        }
        stepIdx    = Mathf.Min(8, stepIdx + 1)                                                                                                                                         ;
        stepFocus  = stepIdx >= 1 && stepIdx <= 3 ? stepIdx - 1 : -1                                                                                                                   ;
        stepNextAt = Time.unscaledTime + stepSec                                                                                                                                       ;
        if (8 == stepIdx) {
            stepPlay = false                                                                                                                                                           ;
        }
        RefreshWorkedExample()                                                                                                                                                         ;
    }

    private static string SignedWorked(int value) => value > 0 ? "+" + value : value.ToString()                                                                                        ;

    private void RefreshWorkedExample() {
        if (null == stepView || null == calc || !stepView.gameObject.activeSelf) {
            return                                                                                                                                                                     ;
        }
        bool valid = !calc.CurrentRadialScanGap && calc.CurrentStepA >= 1 && calc.CurrentStepA <= 5
            && calc.CurrentStepB >= 1 && calc.CurrentStepB <= 5 && calc.CurrentStepC >= 1 && calc.CurrentStepC <= 5                                                                    ;
        if (!valid) {
            stepKey        = ""                                                                                                                                                        ;
            stepHdr.text   = "RADIAL GAP / NO FINITE RETURN"                                                                                                                           ;
            stepBln.text   = "05  T/F  —"                                                                                                                                              ;
            stepQ.text     = "06  Q  —"                                                                                                                                                ;
            stepClass.text = "07  CELL  —"                                                                                                                                             ;
            stepNums.text  = "08–09  NOT RETURNED"                                                                                                                                     ;
            stepFinal.text = "NO FINITE\nCONFIGURATION"                                                                                                                                ;
            for (int i = 0; i < 3; i++) { workedWitness[i].text = "No returned finite witness"; workedReturnBadge[i].text = "—"; }
            RenderWorkedHexagon(false)                                                                                                                                                 ;
            return                                                                                                                                                                     ;
        }
        int[] steps = { calc.CurrentStepA, calc.CurrentStepB, calc.CurrentStepC }                                                                                                      ;
        char[] anchors = { 'A', 'B', 'C' }                                                                                                                                             ;
        string[] names = { "dwA", "dwB", "dwC" }                                                                                                                                       ;
        var charge = OmnisyndeticBaryonCalculator.DeriveBooleanCharge(steps[0], steps[1], steps[2])                                                                                    ;
        stepHdr.text = $"{calc.CurrentFlavour}  ·  ({steps[0]},{steps[1]},{steps[2]})  ·  Q {SignedWorked(charge.QCount)}"                                                             ;
        for (int i = 0; i < 9; i++) {
            workedProgressBar[i].color = i <= stepIdx ? (i == stepIdx ? GOLD : CYAN) : BORDER                                                                                          ;
        }
        for (int i = 0; i < 3; i++) {
            string[] route = OmnisyndeticBaryonCalculator.ReturnPathFor(anchors[i], steps[i])                                                                                          ;
            bool revealed  = stepIdx >= i + 1                                                                                                                                          ;
            string role    = OmnisyndeticBaryonCalculator.ReturnRoleForStep(steps[i])                                                                                                  ;
            bool isF       = OmnisyndeticBaryonCalculator.IsFTerminal(steps[i])                                                                                                        ;
            workedWitness[i].text = $"q{anchors[i]} · {names[i]}  |  step {steps[i]}\n" +
                string.Join(" → ", route) + "\n" +
                $"Target? {route[route.Length - 1]} · {role}"                                                                                                                          ;
            workedReturnBadge[i].text = revealed ? (isF ? "F" : "T") : "?"                                                                                                             ;
            workedReturnBadge[i].color = !revealed ? MUTED : isF ? GOLD2 : GREEN                                                                                                       ;
            if (workedWitnessButton[i].targetGraphic != null) {
                workedWitnessButton[i].targetGraphic.color = stepFocus == i ? Hex("48324F") : Hex("111018")                                                                            ;
            }
        }
        stepBln.text = stepIdx >= 4 ? "05   " + charge.TerminalTF[0] + "  →  " +
            charge.TerminalTF[1] + "  →  " + charge.TerminalTF[2] + "     T/F " + charge.TerminalTF : "05   T/F  · · ·"                                                                ;
        if (stepIdx >= 5) {
            int aF = OmnisyndeticBaryonCalculator.IsFTerminal(steps[0]) ? 1 : 0                                                                                                        ;
            int bF = OmnisyndeticBaryonCalculator.IsFTerminal(steps[1]) ? 1 : 0                                                                                                        ;
            int cF = OmnisyndeticBaryonCalculator.IsFTerminal(steps[2]) ? 1 : 0                                                                                                        ;
            stepQ.text = $"06   N+ = {aF} + {bF} + {cF} = {charge.NPlus}\n" +
                $"Qcnt = N+ − 1 = {charge.NPlus} − 1 = {SignedWorked(charge.QCount)}"                                                                                                  ;
        } else stepQ.text = "06   N+ = ?     Qcnt = ?"                                                                                                                                 ;
        string u = calc.CurrentU.HasValue ? calc.CurrentU.Value.ToString() : "∅"                                                                                                       ;
        stepClass.text = stepIdx >= 6
            ? $"07   {calc.CurrentSector}\nflavour {calc.CurrentFlavour}  ·  J {(null != spinDD && spinDD.value > 0 ? "3/2" : "1/2")}\ncell <{calc.CurrentL},{u}>"
            : "07   CELL / STRATUM  · · ·"                                                                                                                                             ;
        if (stepIdx >= 7) {
            var state = OmnisyndeticBaryonCalculator.Register.State(calc.CurrentLambda,
                OmnisyndeticBaryonCalculator.Register.SolvePhiAt(calc.CurrentLambda, charge.QCount))                                                                                   ;
            string interval = cacheIntv.Ok
                ? $"[{F(cacheIntv.EMin, 2)}, {F(cacheIntv.EMax, 2)}] MeV"
                : "no bounded energy interval"                                                                                                                                         ;
            stepNums.text = $"08   λ = {F(calc.CurrentLambda, 6)}  ·  κ = {F(state.Kappa, 6)}\n" +
                $"C = {F(state.C, 6)}   ·  {interval}" +
                (stepIdx >= 8 ? $"\n09   E_tot = {F(calc.CurrentETot, 3)} MeV" : "")                                                                                                   ;
        } else stepNums.text = "08   λ / κ / C / interval  · · ·\n09   E_tot  · · ·"                                                                                                   ;
        stepFinal.text = stepIdx >= 8 ? "10  FINITE\nRETURN\nVERIFIED" : "10  RETURN\n· · ·"                                                                                           ;
        stepProgress.text = stepPlay ? $"REPLAY  {stepIdx + 1}/9  ·  witness → Boolean → charge → cell → energy"
            : "SELECT WITNESS  ·  REPLAY"                                                                                                                                              ;
        string key = $"{steps[0]}:{steps[1]}:{steps[2]}:{stepFocus}:{stepIdx}"                                                                                                         ;
        if (stepKey != key) { RenderWorkedHexagon(true); stepKey = key; }
    }

    private void RenderWorkedHexagon(bool valid) {
        if (null == stepHexTex) {
            return                                                                                                                                                                     ;
        }
        var pixels   = new Color32[stepTexW * stepTexH]                                                                                                                                ;
        Color32 dark = new Color32(8, 13, 26, 255)                                                                                                                                     ;
        for (int i = 0; i < pixels.Length; i++) {
            pixels[i] = dark                                                                                                                                                           ;
        }
        var vertices   = new Vector2[6]                                                                                                                                                ;
        Vector2 centre = new Vector2(stepTexW * 0.5f, stepTexH * 0.51f)                                                                                                                ;
        for (int i = 0; i < 6; i++) {
            float theta = (90f - i * 60f) * Mathf.Deg2Rad                                                                                                                              ;
            vertices[i] = centre + new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)) * 115f                                                                                              ;
        }
        var boundary = new Vector2[7]                                                                                                                                                  ;
        for (int i = 0; i < 6; i++) {
            boundary[i] = vertices[i]                                                                                                                                                  ;
        }
        boundary[6] = vertices[0]                                                                                                                                                      ;
        DrawPolyGlow(pixels, stepTexW, stepTexH, boundary, ToC32(PURPLE), 2, 5, 28)                                                                                                    ;
        for (int i = 0; i < 6; i++) DrawArrowOnSegment(pixels, stepTexW, stepTexH,
            vertices[i], vertices[(i + 1) % 6], 0.52f, ToC32(CYAN2))                                                                                                                   ;
        string[] sites = { "dwA", "iwC", "dwB", "iwA", "dwC", "iwB" }                                                                                                                  ;
        if (valid) {
            char[] anchor = { 'A', 'B', 'C' }                                                                                                                                          ;
            int[] steps = { calc.CurrentStepA, calc.CurrentStepB, calc.CurrentStepC }                                                                                                  ;
            int[] start = { 0, 2, 4 }                                                                                                                                                  ;
            Color[] colours = { GOLD2, CYAN2, PURPLE }                                                                                                                                 ;
            for (int i = 0; i < 3; i++) {
                if (stepIdx < i + 1 && stepFocus != i) {
                    continue                                                                                                                                                           ;
                }
                string[] route = OmnisyndeticBaryonCalculator.ReturnPathFor(anchor[i], steps[i])                                                                                       ;
                var points     = new Vector2[route.Length]                                                                                                                             ;
                for (int k = 0; k < route.Length; k++) {
                    points[k] = vertices[Array.IndexOf(sites, route[k])]                                                                                                               ;
                }
                bool highlighted = stepFocus == i || (stepFocus < 0 && stepIdx == i + 1)                                                                                               ;
                DrawPolyGlow(pixels, stepTexW, stepTexH, points,
                    ToC32(highlighted ? GOLD2 : colours[i]), highlighted ? 5 : 3,
                    highlighted ? 12 : 6, highlighted ? (byte)90 : (byte)32)                                                                                                           ;
                DrawFilledCircle(pixels, stepTexW, stepTexH, vertices[start[i]], 7, ToC32(GOLD2))                                                                                      ;
                DrawFilledCircle(pixels, stepTexW, stepTexH,
                    vertices[Array.IndexOf(sites, route[route.Length - 1])], 9,
                    ToC32(OmnisyndeticBaryonCalculator.IsFTerminal(steps[i]) ? GOLD : GREEN))                                                                                          ;
            }
        }
        for (int i = 0; i < 6; i++) {
            DrawFilledCircle(pixels, stepTexW, stepTexH, vertices[i], 6,
                ToC32((i & 1) == 0 ? GOLD : CYAN))                                                                                                                                     ;
            DrawFilledCircle(pixels, stepTexW, stepTexH, vertices[i], 2, ToC32(TEXT))                                                                                                  ;
        }
        stepHexTex.SetPixels32(pixels)                                                                                                                                                 ;
        stepHexTex.Apply(false)                                                                                                                                                        ;
    }
}


#endregion

#region Reverse-audit interface
public partial class OmnisyndeticDashboardUI {
    private static readonly float[] auditCols = { 180, 82, 42, 48, 96, 80, 105, 105, 95, 86, 130, 175 }                                                                                ; // audit widths
    private static readonly float[] candCols = { 178, 92, 80, 52, 55, 62, 62, 62, 72, 108, 108, 78, 86, 100, 90 }                                                                      ; // candidate widths

    private void OpenReverseAudit() {
        RebuildReverseRows()                                                                                                                                                           ;
        SetCentreView(CentreViewMode.ReverseAudit)                                                                                                                                     ;
    }

    private void RebuildReverseRows() {
        if (tBody == null) {
            return                                                                                                                                                                     ;
        }
        ClearVirtualTableRows()                                                                                                                                                        ;
        for (int i = tBody.childCount - 1; i >= 0; i--) {
            Destroy(tBody.GetChild(i).gameObject)                                                                                                                                      ;
        }
        tBuilt   = false                                                                                                                                                               ;
        revBuilt = false                                                                                                                                                               ;
        EnsureReverseRows()                                                                                                                                                            ;
        if (ts != null) {
            ts.normalizedPosition = new Vector2(0f, 1f)                                                                                                                                ;
        }
    }

    private void EnsureReverseRows() {
        if (revBuilt || tBody == null) {
            return                                                                                                                                                                     ;
        }
        if (aDtlBtn != null) {
            aDtlBtn.gameObject.SetActive(true)                                                                                                                                         ;
            aDtlBtn.GetComponentInChildren<TextMeshProUGUI>().text = aDtlOn ? "SUMMARY" : "VECTORS"                                                                                    ;
        }
        if (aDtlOn) {
            BuildCandidateRows()                                                                                                                                                       ;
            return                                                                                                                                                                     ;
        }
        if (tTitle != null) {
            tTitle.text = "REVERSE AUDIT · CONJUNCTIVE MATCH"                                                                                                                          ;
        }
        if (tDesc != null) {
            tDesc.text = "Independent forward vectors · joint flavour / charge / spin / energy / inverse test"                                                                         ;
        }
        if (tCsvBtn != null) {
            tCsvBtn.GetComponentInChildren<TextMeshProUGUI>().text = "AUDIT CSV"                                                                                                       ;
        }
        if (tTexBtn != null) {
            tTexBtn.GetComponentInChildren<TextMeshProUGUI>().text = "AUDIT TEX"                                                                                                       ;
        }
        const float height                      = 26f                                                                                                                                  ;
        List<OmnisyndeticReverseAudit.Row> rows = OmnisyndeticReverseAudit.Build()                                                                                                     ;
        float totalWidth                        = 0f                                                                                                                                   ;
        for (int i = 0; i < auditCols.Length; i++) {
            totalWidth += auditCols[i]                                                                                                                                                 ;
        }
        tBody.sizeDelta         = new Vector2(totalWidth, height * (rows.Count + 1))                                                                                                   ;
        var header              = MakeRect(tBody, "Audit header", Vector2.zero, Vector2.zero)                                                                                          ;
        header.anchorMin        = header.anchorMax = new Vector2(0f, 1f)                                                                                                               ;
        header.pivot            = new Vector2(0f, 1f)                                                                                                                                  ;
        header.anchoredPosition = Vector2.zero                                                                                                                                         ;
        header.sizeDelta        = new Vector2(totalWidth, height)                                                                                                                      ;
        AddImage(header, Hex("111018"))                                                                                                                                                ;
        string[] captions = { "BARYON", "FLAVOUR", "Q", "J", "m observed", "VECTORS", "E min", "E max", "lambda*", "MASS", "CELL", "AUDIT RESULT" }                                    ;
        float x = 0f                                                                                                                                                                   ;
        for (int i = 0; i < captions.Length; i++) {
            AddTableCell(header, captions[i], x, auditCols[i], height, PURPLE, true)                                                                                                   ;
            x += auditCols[i]                                                                                                                                                          ;
        }
        for (int i = 0; i < rows.Count; i++) {
            var audit              = rows[i]                                                                                                                                           ;
            var panel              = MakeRect(tBody, "Audit " + audit.Name, Vector2.zero, Vector2.zero)                                                                                ;
            panel.anchorMin        = panel.anchorMax = new Vector2(0f, 1f)                                                                                                             ;
            panel.pivot            = new Vector2(0f, 1f)                                                                                                                               ;
            panel.anchoredPosition = new Vector2(0f, -height * (i + 1))                                                                                                                ;
            panel.sizeDelta        = new Vector2(totalWidth, height)                                                                                                                   ;
            AddImage(panel, Hex(i % 2 == 0 ? "080B16" : "0B0E1A"))                                                                                                                     ;
            string[] values = { audit.Name, audit.Flavour, audit.Charge.ToString(), audit.Spin,
                audit.HasObservation ? audit.ObservedMass.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) : "--",
                audit.CandidateCount.ToString(), Number(audit.ELower), Number(audit.EUpper),
                double.IsFinite(audit.RecoveredLambda) ? audit.RecoveredLambda.ToString("F9", System.Globalization.CultureInfo.InvariantCulture) : "--",
                audit.HasObservation ? (audit.MassMatch ? "PASS" : "FAIL") : "UNTESTED",
                audit.Cell, audit.Status }                                                                                                                                             ;
            x = 0f                                                                                                                                                                     ;
            for (int j = 0; j < values.Length; j++) {
                Color colour = j == 9 || j == 11 ? (audit.MassMatch ? GREEN : audit.HasObservation ? RED : GOLD2) : TEXT                                                               ;
                AddTableCell(panel, values[j], x, auditCols[j], height, colour, false)                                                                                                 ;
                x += auditCols[j]                                                                                                                                                      ;
            }
        }
        revBuilt = true                                                                                                                                                                ;
    }

    private void BuildCandidateRows() {
        if (tTitle != null) {
            tTitle.text = "REVERSE AUDIT · VECTOR TESTS"                                                                                                                               ;
        }
        if (tDesc != null) {
            tDesc.text = "Every structurally compatible ordered candidate; EXPORT CSV contains every gate across all 125 vectors per reference."                                       ;
        }
        if (tCsvBtn != null) {
            tCsvBtn.GetComponentInChildren<TextMeshProUGUI>().text = "FULL MATRIX CSV"                                                                                                 ;
        }
        if (tTexBtn != null) {
            tTexBtn.GetComponentInChildren<TextMeshProUGUI>().text = "AUDIT TEX"                                                                                                       ;
        }
        List<OmnisyndeticReverseAudit.Candidate> all = OmnisyndeticReverseAudit.BuildCandidates()                                                                                      ;
        var rows                                     = new List<OmnisyndeticReverseAudit.Candidate>()                                                                                  ;
        foreach (var candidate in all) if (candidate.StructuralMatch) rows.Add(candidate)                                                                                              ;
        const float height = 27f                                                                                                                                                       ;
        float width        = 0f                                                                                                                                                        ;
        foreach (float column in candCols) {
            width += column                                                                                                                                                            ;
        }
        tBody.sizeDelta         = new Vector2(width, height * (rows.Count + 1))                                                                                                        ;
        var header              = MakeRect(tBody, "Vector audit header", Vector2.zero, Vector2.zero)                                                                                   ;
        header.anchorMin        = header.anchorMax = new Vector2(0f, 1f)                                                                                                               ;
        header.pivot            = new Vector2(0f, 1f)                                                                                                                                  ;
        header.anchoredPosition = Vector2.zero                                                                                                                                         ;
        header.sizeDelta        = new Vector2(width, height)                                                                                                                           ;
        AddImage(header, Hex("111018"))                                                                                                                                                ;
        string[] titles = { "REFERENCE", "VECTOR", "FLAVOUR", "Q", "J", "F", "Q", "J", "INTERVAL", "E MIN", "E MAX", "MASS", "INVERSE", "LAMBDA", "CELL" }                             ;
        float x = 0f                                                                                                                                                                   ;
        for (int col = 0; col < titles.Length; col++) {
            AddTableCell(header, titles[col], x, candCols[col], height, PURPLE, true)                                                                                                  ;
            x += candCols[col]                                                                                                                                                         ;
        }
        for (int i = 0; i < rows.Count; i++) {
            var item               = rows[i]                                                                                                                                           ;
            var panel              = MakeRect(tBody, "Candidate " + item.Name + " " + item.Vector, Vector2.zero, Vector2.zero)                                                         ;
            panel.anchorMin        = panel.anchorMax = new Vector2(0f, 1f)                                                                                                             ;
            panel.pivot            = new Vector2(0f, 1f)                                                                                                                               ;
            panel.anchoredPosition = new Vector2(0f, -height * (i + 1))                                                                                                                ;
            panel.sizeDelta        = new Vector2(width, height)                                                                                                                        ;
            AddImage(panel, Hex(i % 2 == 0 ? "080B16" : "0B0E1A"))                                                                                                                     ;
            string[] values = {
                item.Name, item.Vector, item.Flavour, item.Charge.ToString(), item.Spin.ToString("F1", System.Globalization.CultureInfo.InvariantCulture),
                Gate(item.FlavourMatch), Gate(item.ChargeMatch), Gate(item.SpinMatch), Gate(item.IntervalAvailable),
                Number(item.ELower), Number(item.EUpper), item.HasObservation ? Gate(item.MassWithinInterval) : "N/A",
                item.HasObservation ? Gate(item.InverseSolved) : "N/A",
                double.IsFinite(item.Lambda) ? item.Lambda.ToString("F9", System.Globalization.CultureInfo.InvariantCulture) : "--", item.Cell
                
            }                                                                                                                                                                          ;
            x = 0f                                                                                                                                                                     ;
            for (int col = 0; col < values.Length; col++) {
                Color tint = col == 11 || col == 12 ? (item.MassMatch ? GREEN : item.HasObservation ? RED : GOLD2) :
                    TEXT                                                                                                                                                               ;
                AddTableCell(panel, values[col], x, candCols[col], height, tint, false)                                                                                                ;
                x += candCols[col]                                                                                                                                                     ;
            }
        }
        revBuilt = true                                                                                                                                                                ;
    }

    private static string Gate(bool passed) => passed ? "PASS" : "FAIL"                                                                                                                ;

    private static string Number(double value) => double.IsFinite(value)
        ? value.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) : "--"                                                                                               ;
}


#endregion

#region Visual materials and logo

public partial class OmnisyndeticDashboardUI {
    private Sprite frameSpr                                                                                                                                                            ; // cinematic panel sprite
    private Sprite insetSpr                                                                                                                                                            ; // cinematic inset sprite
    private Sprite stageSpr                                                                                                                                                            ; // cinematic hero sprite
    private Sprite activeSpr                                                                                                                                                           ; // cinematic primary sprite
    private Sprite idleSpr                                                                                                                                                             ; // cinematic secondary sprite
    private Sprite inputSpr                                                                                                                                                            ; // cinematic input sprite
    private Sprite statusSpr                                                                                                                                                           ; // cinematic mint sprite
    private Sprite glowSpr                                                                                                                                                             ; // cinematic glow sprite
    private Texture2D logoTex                                                                                                                                                          ; // logo texture
    private Texture2D frameTrim                                                                                                                                                        ; // cinematic frame trim

    private void InitialiseCinematicAssets() {
        frameSpr = MakeCinematicSprite("Obsidian outer frame",
            Hex("131722"), Hex("070A11"), Hex("79748E"), 8, .49f)                                                                                                                      ;
        insetSpr = MakeCinematicSprite("Quiet inset glass",
            Hex("141824"), Hex("0B0E17"), Hex("64647D"), 8, .37f)                                                                                                                      ;
        stageSpr = MakeCinematicSprite("Black register stage",
            Hex("0B101B"), Hex("050810"), Hex("817CA5"), 8, .48f)                                                                                                                      ;
        activeSpr = MakeCinematicSprite("Active violet",
            Hex("D7B1FF"), Hex("7A4E98"), Hex("F2E7FF"), 8, .72f)                                                                                                                      ;
        idleSpr = MakeCinematicSprite("Unselected charcoal glass",
            Hex("222733"), Hex("0D121B"), Hex("696F8A"), 8, .46f)                                                                                                                      ;
        inputSpr = MakeCinematicSprite("Input black glass",
            Hex("1D2330"), Hex("0A0E18"), Hex("626A84"), 8, .37f)                                                                                                                      ;
        statusSpr = MakeCinematicSprite("Return verification",
            Hex("184159"), Hex("0A1B27"), Hex("78BCE8"), 8, .58f)                                                                                                                      ;
        glowSpr = MakeRadialGlowSprite(128)                                                                                                                                            ;
    }

    private static Sprite MakeCinematicSprite(string name, Color upper, Color lower,
        Color edge, int cornerRadius, float brightness) {
        const int side     = 96                                                                                                                                                        ;
        var texture        = new Texture2D(side, side, TextureFormat.RGBA32, false, false)                                                                                             ;
        texture.name       = "Omnisyndetic · " + name                                                                                                                                  ;
        texture.wrapMode   = TextureWrapMode.Clamp                                                                                                                                     ;
        texture.filterMode = FilterMode.Bilinear                                                                                                                                       ;
        var px             = new Color32[side * side]                                                                                                                                  ;
        float insetOuter   = 4f                                                                                                                                                        ;
        float insetInner   = 6.4f                                                                                                                                                      ;
        float chamferOuter = Mathf.Clamp(cornerRadius * 1.35f, 7f, 16f)                                                                                                                ;
        float chamferInner = Mathf.Max(4f, chamferOuter - 2.2f)                                                                                                                        ;
        for (int y = 0; y < side; y++) for (int x = 0; x < side; x++) {
            float alpha         = 0f                                                                                                                                                   ;
            float samples       = 0f                                                                                                                                                   ;
            float borderSamples = 0f                                                                                                                                                   ;
            float innerSamples  = 0f                                                                                                                                                   ;
            for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++) {
                float fx     = x + 0.25f + 0.5f * sx                                                                                                                                   ;
                float fy     = y + 0.25f + 0.5f * sy                                                                                                                                   ;
                bool inOuter = InsideChamferBox(fx, fy, side, insetOuter, chamferOuter)                                                                                                ;
                bool inInner = InsideChamferBox(fx, fy, side, insetInner, chamferInner)                                                                                                ;
                if (inOuter) {
                    samples += 1f                                                                                                                                                      ;
                }
                if (inOuter && !inInner) {
                    borderSamples += 1f                                                                                                                                                ;
                }
                if (inInner) {
                    innerSamples += 1f                                                                                                                                                 ;
                }
            }
            alpha = samples * 0.25f                                                                                                                                                    ;
            if (alpha <= 0f) {
                px[y * side + x] = new Color32(0, 0, 0, 0)                                                                                                                             ;
                continue                                                                                                                                                               ;
            }
            float border     = borderSamples * 0.25f                                                                                                                                   ;
            float inner      = innerSamples * 0.25f                                                                                                                                    ;
            float t          = y / (float)(side - 1)                                                                                                                                   ;
            Color baseColour = Color.Lerp(lower, upper, Mathf.Pow(t, 0.86f))                                                                                                           ;
            float topSheen   = Mathf.Exp(-Mathf.Pow((t - .90f) / .05f, 2f)) * .05f                                                                                                     ;
            baseColour       = Color.Lerp(baseColour, Color.white, topSheen)                                                                                                           ;
            if (inner > 0f) {
                float innerGlow = Mathf.Exp(-Mathf.Pow((t - .5f) / .38f, 2f)) * 0.04f                                                                                                  ;
                baseColour      = Color.Lerp(baseColour, Color.white, innerGlow)                                                                                                       ;
            }
            if (border > 0f) {
                baseColour = Color.Lerp(baseColour, edge, Mathf.Clamp01(border * (0.72f + brightness * 0.42f)))                                                                        ;
            }
            baseColour.a     = alpha                                                                                                                                                   ;
            px[y * side + x] = baseColour                                                                                                                                              ;
        }
        texture.SetPixels32(px)                                                                                                                                                        ;
        texture.Apply(false, false)                                                                                                                                                    ;
        return Sprite.Create(texture, new Rect(0, 0, side, side), new Vector2(.5f, .5f), 100, 0,
            SpriteMeshType.FullRect, new Vector4(18, 18, 18, 18))                                                                                                                      ;
    }

    private static bool InsideChamferBox(float x, float y, int side, float inset, float chamfer) {
        float min = inset                                                                                                                                                              ;
        float max = side - 1f - inset                                                                                                                                                  ;
        if (x < min || x > max || y < min || y > max) {
            return false                                                                                                                                                               ;
        }
        if (x < min + chamfer && y < min + chamfer && (x - min) + (y - min) < chamfer) {
            return false                                                                                                                                                               ;
        }
        if (x > max - chamfer && y < min + chamfer && (max - x) + (y - min) < chamfer) {
            return false                                                                                                                                                               ;
        }
        if (x < min + chamfer && y > max - chamfer && (x - min) + (max - y) < chamfer) {
            return false                                                                                                                                                               ;
        }
        if (x > max - chamfer && y > max - chamfer && (max - x) + (max - y) < chamfer) {
            return false                                                                                                                                                               ;
        }
        return true                                                                                                                                                                    ;
    }

    private static Sprite MakeRadialGlowSprite(int size) {
        var t        = new Texture2D(size, size, TextureFormat.RGBA32, false, false)                                                                                                   ;
        t.name       = "Omnisyndetic · soft procedural luminous halo"                                                                                                                  ;
        t.filterMode = FilterMode.Bilinear                                                                                                                                             ;
        t.wrapMode   = TextureWrapMode.Clamp                                                                                                                                           ;
        var px       = new Color32[size * size]                                                                                                                                        ;
        float middle = (size - 1) * .5f                                                                                                                                                ;
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) {
            float a       = (x - middle) / middle                                                                                                                                      ;
            float b       = (y - middle) / middle                                                                                                                                      ;
            float squared = a * a + b * b                                                                                                                                              ;
            float glow    = Mathf.Clamp01(Mathf.Exp(-squared * 4.25f) - .013f)                                                                                                         ;
            glow *= Mathf.SmoothStep(1f, 0f, Mathf.Clamp01(squared))                                                                                                                   ;
            px[y * size + x] = new Color32(255, 255, 255, (byte)(glow * 255f))                                                                                                         ;
        }
        t.SetPixels32(px); t.Apply(false, false);
        return Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100)                                                                                                ;
    }

    private void BuildCinematicDecor() {
        var halo=MakeRect(lPanel,"Emblem quiet violet light",
            new Vector2(.018f,.887f),new Vector2(.312f,.995f))                                                                                                                         ;
        var haloImage           = halo.gameObject.AddComponent<Image>()                                                                                                                ;
        haloImage.sprite        = glowSpr                                                                                                                                              ;
        haloImage.color         = new Color(.72f,.54f,1f,.095f)                                                                                                                        ;
        haloImage.raycastTarget = false                                                                                                                                                ;
        var clip = MakeRect(lPanel,"Logo safely clipped in header",
            new Vector2(.038f,.890f),new Vector2(.298f,.988f))                                                                                                                         ;
        clip.gameObject.AddComponent<RectMask2D>()                                                                                                                                     ;
        var logoRect                = MakeRect(clip,"Logo · exact supplied artwork",Vector2.zero,Vector2.one)                                                                          ;
        var logo                    = logoRect.gameObject.AddComponent<RawImage>()                                                                                                     ;
        logo.raycastTarget          = false                                                                                                                                            ;
        logo.color                  = Color.white                                                                                                                                      ;
        Texture2D headerLogoTexture = FindUserLogoTexture() ?? CreateFallbackLogo()                                                                                                    ;
        Rect trimmedLogoUv          = FindVisibleLogoBounds(headerLogoTexture)                                                                                                         ;
        logo.texture                = headerLogoTexture                                                                                                                                ;
        logo.uvRect                 = trimmedLogoUv                                                                                                                                    ;
        FitLogo(logoRect, trimmedLogoUv, headerLogoTexture)                                                                                                                            ;

        AddReferenceFrameFooter(lPanel, Hex("B899F1"))                                                                                                                                 ;
        AddReferenceFrameFooter(cPanel, Hex("BEA9FF"))                                                                                                                                 ;
        AddReferenceFrameFooter(rPanel, Hex("A985DA"))                                                                                                                                 ;

        if(statusCard!=null) {
            var im=statusCard.GetComponent<Image>()                                                                                                                                    ;
            if(im!=null){im.sprite=statusSpr;im.color=Color.white;im.type=Image.Type.Sliced;}
        }
    }

    private static Texture2D FindUserLogoTexture() {
        var t=Resources.Load<Texture2D>("OmnisyndeticLogo")                                                                                                                            ;
        if(t==null) {
            t=Resources.Load<Texture2D>("Logo")                                                                                                                                        ;
        }
#if UNITY_EDITOR
        if(t==null) {
            var candidates=UnityEditor.AssetDatabase.FindAssets("Logo t:Texture2D")                                                                                                    ;
            Array.Sort(candidates, (a,b) => {
                string pa = UnityEditor.AssetDatabase.GUIDToAssetPath(a)                                                                                                               ;
                string pb = UnityEditor.AssetDatabase.GUIDToAssetPath(b)                                                                                                               ;
                int ma    = System.IO.Path.GetFileNameWithoutExtension(pa).Equals("Logo",StringComparison.OrdinalIgnoreCase)?0:1                                                       ;
                int mb    = System.IO.Path.GetFileNameWithoutExtension(pb).Equals("Logo",StringComparison.OrdinalIgnoreCase)?0:1                                                       ;
                return ma==mb?StringComparer.OrdinalIgnoreCase.Compare(pa,pb):ma.CompareTo(mb)                                                                                         ;
            })                                                                                                                                                                         ;
            foreach(string id in candidates){
                string path=UnityEditor.AssetDatabase.GUIDToAssetPath(id)                                                                                                              ;
                if(!System.IO.Path.GetFileNameWithoutExtension(path).Equals("Logo",StringComparison.OrdinalIgnoreCase)) {
                    continue                                                                                                                                                           ;
                }
                t=UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(path)                                                                                                           ;
                if(t!=null) {
                    break                                                                                                                                                              ;
                }
            }
            if (t==null) {
                foreach(string id in UnityEditor.AssetDatabase.FindAssets("Logo t:Sprite")) {
                    string path=UnityEditor.AssetDatabase.GUIDToAssetPath(id)                                                                                                          ;
                    if(!System.IO.Path.GetFileNameWithoutExtension(path).Equals("Logo",StringComparison.OrdinalIgnoreCase)) {
                        continue                                                                                                                                                       ;
                    }
                    var sprite=UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path)                                                                                                 ;
                    if(sprite!=null && sprite.texture!=null){t=sprite.texture;break;}
                }
            }
        }
#endif
        return t                                                                                                                                                                       ;
    }


    private static Rect FindVisibleLogoBounds(Texture2D texture) {
        if (texture == null || !texture.isReadable) {
            return new Rect(0f,0f,1f,1f)                                                                                                                                               ;
        }
        try {
            int w=texture.width,h=texture.height                                                                                                                                       ;
            if (w<8 || h<8) {
                return new Rect(0f,0f,1f,1f)                                                                                                                                           ;
            }
            Color32[] pixels = texture.GetPixels32()                                                                                                                                   ;
            int xmin         = w, ymin=h, xmax=-1, ymax=-1                                                                                                                             ;
            int stride       = Mathf.Max(1,Mathf.Max(w,h)/512)                                                                                                                         ;
            for(int y=0;y<h;y+=stride) for(int x=0;x<w;x+=stride) {
                if(pixels[y*w+x].a<44) {
                    continue                                                                                                                                                           ;
                }
                if(x<xmin) {
                    xmin=x                                                                                                                                                             ;
                }
                if(x>xmax) {
                    xmax=x                                                                                                                                                             ;
                }
                if(y<ymin) {
                    ymin=y                                                                                                                                                             ;
                }
                if(y>ymax) {
                    ymax=y                                                                                                                                                             ;
                }
            }
            if(xmax<xmin || ymax<ymin) {
                return new Rect(0f,0f,1f,1f)                                                                                                                                           ;
            }
            float left   = Mathf.Clamp01((xmin-(xmax-xmin)*.09f)/w)                                                                                                                    ;
            float right  = Mathf.Clamp01((xmax+(xmax-xmin)*.09f+1)/w)                                                                                                                  ;
            float bottom = Mathf.Clamp01((ymin-(ymax-ymin)*.09f)/h)                                                                                                                    ;
            float top    = Mathf.Clamp01((ymax+(ymax-ymin)*.09f+1)/h)                                                                                                                  ;
            if(right-left>.96f && top-bottom>.96f) {
                return new Rect(0f,0f,1f,1f)                                                                                                                                           ;
            }
            return Rect.MinMaxRect(left,bottom,right,top)                                                                                                                              ;
        }
        catch (UnityException) {return new Rect(0f,0f,1f,1f);}
    }

    private static void FitLogo(RectTransform rt, Rect uv, Texture tex) {
        if (rt == null || tex == null) {
            return                                                                                                                                                                     ;
        }
        float w = Mathf.Max(1f, tex.width  * Mathf.Max(.0001f, uv.width))                                                                                                              ;
        float h = Mathf.Max(1f, tex.height * Mathf.Max(.0001f, uv.height))                                                                                                             ;
        var fit = rt.gameObject.GetComponent<AspectRatioFitter>()                                                                                                                      ;
        if (fit == null) {
            fit = rt.gameObject.AddComponent<AspectRatioFitter>()                                                                                                                      ;
        }
        fit.aspectRatio = w / h                                                                                                                                                        ;
        fit.aspectMode  = AspectRatioFitter.AspectMode.FitInParent                                                                                                                     ;
    }

    private void AddReferenceFrameFooter(RectTransform panel, Color c) {
        if (panel==null) {
            return                                                                                                                                                                     ;
        }
        if(frameTrim==null) {
            const int w          = 512, h=54                                                                                                                                           ;
            frameTrim            = new Texture2D(w,h,TextureFormat.RGBA32,false,false)                                                                                                 ;
            frameTrim.name       = "Omnisyndetic · restrained hull bottom seam"                                                                                                        ;
            frameTrim.wrapMode   = TextureWrapMode.Clamp                                                                                                                               ;
            frameTrim.filterMode = FilterMode.Bilinear                                                                                                                                 ;
            var pixels           = new Color32[w*h]                                                                                                                                    ;
            Color edge           = Hex("B8A1F4")                                                                                                                                       ;
            PaintSoftSegment(pixels,w,h,new Vector2(38,12),new Vector2(474,12),
                edge,1.2f,2.6f,.44f)                                                                                                                                                   ;
            PaintSoftSegment(pixels,w,h,new Vector2(9,33),new Vector2(38,12),
                edge,1.4f,2.6f,.62f)                                                                                                                                                   ;
            PaintSoftSegment(pixels,w,h,new Vector2(474,12),new Vector2(503,33),
                edge,1.4f,2.6f,.62f)                                                                                                                                                   ;
            frameTrim.SetPixels32(pixels)                                                                                                                                              ;
            frameTrim.Apply(false,false)                                                                                                                                               ;
        }
        var rt=MakeRect(panel,"Bottom chamfer and seam",
            new Vector2(.030f,.000f),new Vector2(.970f,.018f))                                                                                                                         ;
        var img           = rt.gameObject.AddComponent<RawImage>()                                                                                                                     ;
        img.texture       = frameTrim                                                                                                                                                  ;
        img.color         = new Color(c.r,c.g,c.b,.30f)                                                                                                                                ;
        img.raycastTarget = false                                                                                                                                                      ;
    }
    private Texture2D CreateFallbackLogo() {
        const int side     = 256                                                                                                                                                       ;
        logoTex            = new Texture2D(side,side,TextureFormat.RGBA32,false,false)                                                                                                 ;
        logoTex.wrapMode   = TextureWrapMode.Clamp                                                                                                                                     ;
        logoTex.filterMode = FilterMode.Bilinear                                                                                                                                       ;
        var pixels         = new Color32[side*side]                                                                                                                                    ;
        Vector2 m          = new Vector2(side*.5f,side*.5f)                                                                                                                            ;
        PaintSoftRing(pixels,side,side,m,102,Hex("B9A6F4"),2.5f,.66f)                                                                                                                  ;
        PaintSoftRing(pixels,side,side,m,87,Hex("886CC5"),1.2f,.36f)                                                                                                                   ;
        Vector2 a=new Vector2(128,218),b=new Vector2(57,61),c=new Vector2(201,61)                                                                                                      ;
        PaintSoftSegment(pixels,side,side,a,b,Hex("F5B6DC"),2.6f,6f,.97f)                                                                                                              ;
        PaintSoftSegment(pixels,side,side,b,c,Hex("F5B6DC"),2.6f,6f,.97f)                                                                                                              ;
        PaintSoftSegment(pixels,side,side,c,a,Hex("F5B6DC"),2.6f,6f,.97f)                                                                                                              ;
        PaintSoftRing(pixels,side,side,m,23,Hex("D7BDFF"),2.6f,.90f)                                                                                                                   ;
        foreach(Vector2 q in new []{a,b,c}) {
            PaintSoftDot(pixels,side,side,q,9,Hex("D7BDFF"),.90f)                                                                                                                      ;
        }
        logoTex.SetPixels32(pixels);logoTex.Apply(false,false);
        return logoTex                                                                                                                                                                 ;
    }

    private void ReleaseCinematicAssets() {
        ReleaseCinematicSprite(frameSpr)                                                                                                                                               ;
        ReleaseCinematicSprite(insetSpr)                                                                                                                                               ;
        ReleaseCinematicSprite(stageSpr)                                                                                                                                               ;
        ReleaseCinematicSprite(activeSpr)                                                                                                                                              ;
        ReleaseCinematicSprite(idleSpr)                                                                                                                                                ;
        ReleaseCinematicSprite(inputSpr)                                                                                                                                               ;
        ReleaseCinematicSprite(statusSpr)                                                                                                                                              ;
        ReleaseCinematicSprite(glowSpr)                                                                                                                                                ;
        if (logoTex != null) {
            Destroy(logoTex)                                                                                                                                                           ;
        }
        if (frameTrim != null) {
            Destroy(frameTrim)                                                                                                                                                         ;
        }
    }

    private void ReleaseCinematicSprite(Sprite sprite) {
        if (sprite == null) {
            return                                                                                                                                                                     ;
        }
        Texture texture = sprite.texture                                                                                                                                               ;
        Destroy(sprite)                                                                                                                                                                ;
        if (texture != null) {
            Destroy(texture)                                                                                                                                                           ;
        }
    }

    private static void PaintCinematicOuterArcs(Color32[] px,int w,int h,Vector2 centre,float radius){
        for(int arc=0;arc<2;arc++){
            float start=(arc==0?28f:207f)*Mathf.Deg2Rad                                                                                                                                ;
            float stop=(arc==0?155f:335f)*Mathf.Deg2Rad                                                                                                                                ;
            float outer=radius*1.42f                                                                                                                                                   ;
            for(int i=0;i<84;i++){
                float a = Mathf.Lerp(start,stop,i/84f)                                                                                                                                 ;
                float b = Mathf.Lerp(start,stop,(i+1)/84f)                                                                                                                             ;
                var p   = centre+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*outer                                                                                                          ;
                var q   = centre+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*outer                                                                                                          ;
                PaintSoftSegment(px,w,h,p,q,Hex("BBA0F9"),1.22f,3.5f,.46f)                                                                                                             ;
            }
        }
    }
}

#endregion
