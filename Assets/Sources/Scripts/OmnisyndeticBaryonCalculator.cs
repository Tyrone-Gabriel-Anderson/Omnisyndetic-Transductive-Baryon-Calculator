using System.Collections.Concurrent                                                                                                                                                    ;
using System.Collections.Generic                                                                                                                                                       ;
using System.Globalization                                                                                                                                                             ;
using System.Linq                                                                                                                                                                      ;
using System.Text.RegularExpressions                                                                                                                                                   ;
using System.Threading.Tasks                                                                                                                                                           ;
using System                                                                                                                                                                           ;
using TMPro                                                                                                                                                                            ;
using UnityEngine.Serialization                                                                                                                                                        ;
using UnityEngine.UI                                                                                                                                                                   ;
using UnityEngine                                                                                                                                                                      ;



//This script offeres the main bulk of the work, all the calucations are handled here. To understand this work better, we invite you to read the visual guide to the triad
//and the core volumes of work where this calsifer is fully developed and deteield wiht steps to its rpeorduction, if you have taken that reproduction, then please feel free to compare your 
//results to the methods and imilemetations below.

#region Unity inputs and classifier state
public partial class OmnisyndeticBaryonCalculator : MonoBehaviour {


    public bool autoFindSpinDropdown         = true                                                                                                                                    ;
    public string spinDropdownObjectNameHint = ""                                                                                                                                      ;
    public TMP_InputField flavourOrStepsInput                                                                                                                                          ;

    public TMP_InputField chargeInput                                                                                                                                                  ;
    public TMP_Dropdown spinDropdown                                                                                                                                                   ;
    public bool deriveChargeFromVector = true                                                                                                                                          ;
    public bool lockDerivedChargeField = true                                                                                                                                          ;
    [Tooltip("Optional observed-mass-conditioned inverse probe. OFF by default: the forward result never uses a measured mass.")]
    public bool useObservedMassAsFiniteProbe = true                                                                                                                                   ;
    public TMP_Dropdown baryonDropdown                                                                                                                                                 ;
    public bool autoCreateBaryonDropdown = true                                                                                                                                        ;

    public string baryonDropdownObjectNameHint = "Baryon Dropdown"                                                                                                                     ;
    public Slider lambdaProbeSlider                                                                                                                                                    ;
    public TMP_InputField lambdaProbeInput                                                                                                                                             ;
    public TMP_InputField lambdaTwinReadout                                                                                                                                            ;
    [FormerlySerializedAs("massProbeInput")]
    public TMP_InputField energyProbeInput                                                                                                                                             ;
    [FormerlySerializedAs("massTwinReadout")]
    public TMP_InputField energyTwinReadout                                                                                                                                            ;
    public bool radialProbeDrivesReturnedConfiguration = true                                                                                                                          ;
    public bool exposeRadialGaps                       = true                                                                                                                          ;

    [Header("Output")]
    public TextMeshProUGUI outputText                                                                                                                                                  ;
    [NonSerialized] public int StateRevision                                                                                                                                           ;
    [NonSerialized] public int ProbeRevision                                                                                                                                           ;
    [NonSerialized] public bool IntervalPending                                                                                                                                        ;

    [NonSerialized] public double CurrentLambda                                                                                                                                        ;
    [NonSerialized] public int CurrentQ                                                                                                                                                ;
    [NonSerialized] public double CurrentPhi                                                                                                                                           ;
    [NonSerialized] public double CurrentClosureDeviationMagnitude                                                                                                                     ;
    [NonSerialized] public double CurrentRDev                                                                                                                                          ;
    [NonSerialized] public double CurrentC                                                                                                                                             ;
    [NonSerialized] public double CurrentKappa                                                                                                                                         ;
    [NonSerialized] public double CurrentETot                                                                                                                                          ;
    [NonSerialized] public int CurrentStratum                                                                                                                                          ;
    [NonSerialized] public double CurrentLambdaTwin                                                                                                                                    ;
    [NonSerialized] public double CurrentETotTwin                                                                                                                                      ;
    [NonSerialized] public int CurrentL                                                                                                                                                ;
    [NonSerialized] public int? CurrentU                                                                                                                                               ;
    [NonSerialized] public int CurrentStepA, CurrentStepB, CurrentStepC                                                                                                                ;
    [NonSerialized] public int CurrentN1, CurrentN2, CurrentN3, CurrentN4, CurrentN5                                                                                                   ;
    [NonSerialized] public int CurrentReciprocalChargeH                                                                                                                                ;
    [NonSerialized] public int CurrentDistinctDepths                                                                                                                                   ;
    [NonSerialized] public int CurrentGroundSpinHalf                                                                                                                                   ;
    [NonSerialized] public int CurrentGroundSpinThreeHalf                                                                                                                              ;
    [NonSerialized] public int CurrentP_A, CurrentP_B, CurrentP_C                                                                                                                      ;
    [NonSerialized] public double CurrentChiA, CurrentChiB, CurrentChiC                                                                                                                ;
    [NonSerialized] public string CurrentRouteA, CurrentRouteB, CurrentRouteC                                                                                                          ;
    [NonSerialized] public string CurrentLandingA, CurrentLandingB, CurrentLandingC                                                                                                    ;
    [NonSerialized] public string CurrentRoleA, CurrentRoleB, CurrentRoleC                                                                                                             ;
    [NonSerialized] public string CurrentFlavour                                                                                                                                       ;
    [NonSerialized] public string CurrentSector                                                                                                                                        ;
    [NonSerialized] public string CurrentReturnedPositionLabel                                                                                                                         ;
    [NonSerialized] public string CurrentDirectPositionLabel                                                                                                                           ;
    [NonSerialized] public string CurrentInheritedPositionLabel                                                                                                                        ;
    [NonSerialized] public string CurrentCompatiblePositions                                                                                                                           ;
    [NonSerialized] public string CurrentFiniteLayer                                                                                                                                   ;
    [NonSerialized] public string CurrentRegime                                                                                                                                        ;
    [NonSerialized] public string CurrentBaryonPreset = "Proton"                                                                                                                       ;
    [NonSerialized] public double CurrentPresetObservedMassMeV = OmnisyndeticCatalogueStatus.AuditMass("Proton", 938.272088)                                                                                                            ;
    [NonSerialized] public bool CurrentRadialScanGap                                                                                                                                   ;
    [NonSerialized] public string CurrentRadialScanGapReason = ""                                                                                                                      ;
    [NonSerialized] public string CurrentRadialScanVector = ""                                                                                                                         ;
    [NonSerialized] public string CurrentRadialScanFlavour = ""                                                                                                                        ;
    [NonSerialized] public bool CurrentRadialScanHasMultipleFiniteReturns                                                                                                              ;
    [NonSerialized] public int CurrentRadialScanL                                                                                                                                      ;
    [NonSerialized] public int? CurrentRadialScanU                                                                                                                                     ;
    [NonSerialized] public bool IsRadialScanMode                                                                                                                                       ;
    [NonSerialized] public bool SpinAutoLocked                                                                                                                                         ;
    [NonSerialized] public bool SpinHalfAvailable = true                                                                                                                               ;
    [NonSerialized] public bool SpinThreeHalfAvailable = true                                                                                                                          ;
    [NonSerialized] public string SpinAvailabilityLabel = "1/2 or 3/2"                                                                                                                 ;
    [NonSerialized] public bool ManualRouteActive                                                                                                                                      ;
    [NonSerialized] public char ManualRouteAnchor                                                                                                                                      ;
    [NonSerialized] public int ManualRouteStep                                                                                                                                         ;

    public bool ChargeIsEditable => IsRadialScanMode                                                                                                                                   ;
    public Register.ReturnedEnergyIntervalResult CurrentReturnedEnergyIntervalSnapshot => _intv                                                                                        ;

    [NonSerialized] public bool HasReturnedPosition                                                                                                                                    ;
    [NonSerialized] public bool HasReturnedEnergyInterval                                                                                                                              ;


    private InputParser.ParsedInput _parsed                                                                                                                                            ; // last parsed
    private InputParser.CheckResult _bk                                                                                                                                                ; // last bookkeeping result
    private ReturnedPositionResult _pos                                                                                                                                                ; // last returned position
    private Register.ReturnedEnergyIntervalResult _intv                                                                                                                                ; // last returned energy interval
    private double _lastSpin                                                                                                                                                           ;
    private bool _hasLast                                                                                                                                                              ;
    private bool _hasLamIntv                                                                                                                                                           ; // has lambda interval
    private double _presetMeV  = 938.272088                                                                                                                                            ; // requested preset mass me v
    private string _routeInput = ""                                                                                                                                                    ; // manual route base input
    private int _routePreset   = -1                                                                                                                                                    ; // manual route base preset index
    private int _routeSpin                                                                                                                                                             ; // manual route base spin index
    private int _commitFrame = -1                                                                                                                                                      ; // last finite commit frame

    private bool _scanBusy                                                                                                                                                             ; // applying radial scan
    private bool _routeBusy                                                                                                                                                            ; // applying manual route
    private bool _radBusy                                                                                                                                                              ; // radial transition busy
    private double _queueLam = double.NaN                                                                                                                                              ; // queued radial lambda
    private double _uiLam    = double.NaN                                                                                                                                              ; // pending ui lambda
    private double _uiE      = double.NaN                                                                                                                                              ; // pending ui energy
    private float _probeAt                                                                                                                                                             ; // next queued probe time
    [NonSerialized] public bool LambdaProbeExternallyBound                                                                                                                             ;
    [NonSerialized] public bool DashboardControlsExternallyBound                                                                                                                       ;
    private string _spinKey = ""                                                                                                                                                       ; // spin availability key
    private Task<IntervalCompletion> _intTask                                                                                                                                          ; // pending interval task
    private int _intGen                                                                                                                                                                ; // interval generation

    private readonly struct IntervalCompletion {
        public readonly int Generation                                                                                                                                                 ;
        public readonly Register.ReturnedEnergyIntervalResult Interval                                                                                                                 ;
        public IntervalCompletion(int generation, Register.ReturnedEnergyIntervalResult interval) {
            Generation = generation                                                                                                                                                    ;
            Interval   = interval                                                                                                                                                      ;
        }
    }


    #region Unity lifecycle and input sync
    private void Awake() {
        if (!Register.ValidatePaperProtocol(out string protocolFailure)) {
            throw new InvalidOperationException("Omnisyndetic paper-protocol checksum failed: " + protocolFailure)                                                                     ;
        }

        if (null == spinDropdown && autoFindSpinDropdown) {
            spinDropdown = TryFindSpinDropdown()                                                                                                                                       ;
        }

        if (null == baryonDropdown) {
            baryonDropdown = TryFindBaryonDropdown()                                                                                                                                   ;
        }
        if (null == baryonDropdown && autoCreateBaryonDropdown) {
            baryonDropdown = TryCloneBaryonDropdownFromSpin()                                                                                                                          ;
        }
        if (null != lambdaProbeSlider) {
            lambdaProbeSlider.wholeNumbers = false                                                                                                                                     ;
            lambdaProbeSlider.minValue     = (float)Register.LambdaMin                                                                                                                 ;
            lambdaProbeSlider.maxValue     = (float)Register.LambdaMax                                                                                                                 ;
            lambdaProbeSlider.value        = (float)Register.Lambda0                                                                                                                   ;
        }
        EnsureSpinDropdownOptions()                                                                                                                                                    ;
        EnsureBaryonDropdownOptions()                                                                                                                                                  ;
    }

    private void Start() {
        if (null == spinDropdown && autoFindSpinDropdown) {
            spinDropdown = TryFindSpinDropdown()                                                                                                                                       ;
        }
        EnsureSpinDropdownOptions()                                                                                                                                                    ;

        if (null == baryonDropdown) {
            baryonDropdown = TryFindBaryonDropdown()                                                                                                                                   ;
        }
        if (null == baryonDropdown && autoCreateBaryonDropdown) {
            baryonDropdown = TryCloneBaryonDropdownFromSpin()                                                                                                                          ;
        }
        EnsureBaryonDropdownOptions()                                                                                                                                                  ;

        HookUi()                                                                                                                                                                       ;
        EnsureDefaultInputs()                                                                                                                                                          ;
        RecomputeAll()                                                                                                                                                                 ;
    }

    private void Update() {
        if (Time.unscaledTime >= _probeAt) {
            if (double.IsFinite(_uiE)) {
                double energy = _uiE                                                                                                                                                   ;
                _uiE          = double.NaN                                                                                                                                             ;
                _probeAt      = Time.unscaledTime + 1f / 30f                                                                                                                           ;
                SetProbeEnergyFromUI(energy)                                                                                                                                           ;
            }
            else if (double.IsFinite(_uiLam)) {
                double lambda = _uiLam                                                                                                                                                 ;
                _uiLam        = double.NaN                                                                                                                                             ;
                _probeAt      = Time.unscaledTime + 1f / 30f                                                                                                                           ;
                SetProbeLambdaFromUI(lambda)                                                                                                                                           ;
            }
        }

        if (null == _intTask || !_intTask.IsCompleted) {
            return                                                                                                                                                                     ;
        }

        Task<IntervalCompletion> completed = _intTask                                                                                                                                  ;
        _intTask                           = null                                                                                                                                      ;
        if (completed.IsFaulted || completed.IsCanceled) {
            IntervalPending = false                                                                                                                                                    ;
            StateRevision++                                                                                                                                                            ;
            return                                                                                                                                                                     ;
        }

        IntervalCompletion result = completed.Result                                                                                                                                   ;
        if (result.Generation != _intGen) {
            return                                                                                                                                                                     ;
        }
        ApplyReturnedEnergyIntervalResult(result.Interval)                                                                                                                             ;
    }
    #endregion


    #region Inputs and named baryon presets
    public void PrepareDashboardControls() {
        EnsureSpinDropdownOptions()                                                                                                                                                    ;
        EnsureBaryonDropdownOptions()                                                                                                                                                  ;
        EnsureDefaultInputs()                                                                                                                                                          ;
    }

    private void EnsureDefaultInputs() {
        useObservedMassAsFiniteProbe = true; // measured presets use inverse probes only
        CurrentBaryonPreset          = "Proton"                                                                                                                                        ;
        CurrentPresetObservedMassMeV = OmnisyndeticCatalogueStatus.AuditMass("Proton", 938.272088)                                                                                                                                      ;
        _presetMeV                   = CurrentPresetObservedMassMeV                                                                                                                    ;

        if (null != flavourOrStepsInput) {
            flavourOrStepsInput.SetTextWithoutNotify(FiniteInputDisplay(1, 1, 2))                                                                                                      ;
        }

        if (null != chargeInput) {
            chargeInput.SetTextWithoutNotify("1")                                                                                                                                      ;
        }

        IsRadialScanMode = false                                                                                                                                                       ;
        SpinAutoLocked   = false                                                                                                                                                       ;
        if (null != chargeInput) {
            chargeInput.readOnly = !IsRadialScanMode                                                                                                                                   ;
        }

        if (null != spinDropdown && null != spinDropdown.options && spinDropdown.options.Count > 0) {
            spinDropdown.SetValueWithoutNotify(0)                                                                                                                                      ;
            spinDropdown.RefreshShownValue()                                                                                                                                           ;
        }

        if (null != baryonDropdown && _baryonPresetKeys.Count > 0) {
            int protonIndex = _baryonPresetKeys.FindIndex(x => string.Equals(x, "Proton", StringComparison.OrdinalIgnoreCase))                                                         ;
            baryonDropdown.SetValueWithoutNotify(Mathf.Max(0, protonIndex))                                                                                                            ;
            baryonDropdown.RefreshShownValue()                                                                                                                                         ;
        }
    }

    private void HookUi() {
        if (!DashboardControlsExternallyBound) {
            if (null != flavourOrStepsInput) {
                flavourOrStepsInput.onValueChanged.AddListener(OnFlavourValueChanged)                                                                                                  ;
                flavourOrStepsInput.onSubmit.AddListener(CommitFiniteInputFromUI)                                                                                                      ;
                flavourOrStepsInput.onEndEdit.AddListener(CommitFiniteInputFromUI)                                                                                                     ;
            }

            if (null != chargeInput)
                chargeInput.onEndEdit.AddListener(_ => OnChargeEdited())                                                                                                               ;

            if (null != spinDropdown)
                spinDropdown.onValueChanged.AddListener(_ => OnSpinEdited())                                                                                                           ;

            if (null != baryonDropdown) {
                baryonDropdown.onValueChanged.AddListener(OnBaryonPresetChanged)                                                                                                       ;
            }
        }

        if (null != lambdaProbeSlider && !LambdaProbeExternallyBound)
            lambdaProbeSlider.onValueChanged.AddListener(_ => OnLambdaSliderChanged())                                                                                                 ;

        if (null != lambdaProbeInput)
            lambdaProbeInput.onEndEdit.AddListener(_ => OnLambdaInputEdited())                                                                                                         ;

        if (null != energyProbeInput)
            energyProbeInput.onEndEdit.AddListener(_ => OnEnergyInputEdited())                                                                                                         ;
    }

    private TMP_Dropdown TryFindSpinDropdown() {
        TMP_Dropdown[] all                                                                                                                                                             ;
        try {
            all = FindObjectsOfType<TMP_Dropdown>(true)                                                                                                                                ;
        }
        catch {
            return null                                                                                                                                                                ;
        }

        if (null == all || 0 == all.Length) {
            return null                                                                                                                                                                ;
        }

        string hint = (spinDropdownObjectNameHint ?? "").Trim()                                                                                                                        ;
        if (!string.IsNullOrEmpty(hint)) {
            var byName = all.FirstOrDefault(d => null != d && null != d.gameObject &&
                string.Equals(d.gameObject.name, hint, StringComparison.OrdinalIgnoreCase))                                                                                            ;
            if (null != byName) {
                return byName                                                                                                                                                          ;
            }
        }

        var bySpin = all.FirstOrDefault(d => null != d && null != d.gameObject &&
            null != d.gameObject.name && d.gameObject.name.IndexOf("spin", StringComparison.OrdinalIgnoreCase) >= 0)                                                                   ;
        return null != bySpin ? bySpin : all[0]                                                                                                                                        ;
    }

    private void EnsureSpinDropdownOptions() {
        if (null == spinDropdown) {
            return                                                                                                                                                                     ;
        }

        bool needsInit = null == spinDropdown.options || 0 == spinDropdown.options.Count                                                                                               ;
        if (!needsInit) {
            needsInit = LooksLikeTmpDefaultOptions(spinDropdown.options)                                                                                                               ;
        }

        if (!needsInit) {
            return                                                                                                                                                                     ;
        }

        spinDropdown.options = new List<TMP_Dropdown.OptionData> {
            new TMP_Dropdown.OptionData("1/2"),
            new TMP_Dropdown.OptionData("3/2")
        }                                                                                                                                                                              ;
        spinDropdown.value = 0                                                                                                                                                         ;
        spinDropdown.RefreshShownValue()                                                                                                                                               ;
    }

    private bool _presetBusy                                                                                                                                                           ; // applying preset
    private readonly List<string> _baryonPresetKeys = new List<string>()                                                                                                               ;

    private TMP_Dropdown TryFindBaryonDropdown() {
        TMP_Dropdown[] all                                                                                                                                                             ;
        try { all = FindObjectsOfType<TMP_Dropdown>(true); }
        catch { return null; }
        if (null == all || 0 == all.Length) {
            return null                                                                                                                                                                ;
        }

        string hint = (baryonDropdownObjectNameHint ?? "").Trim()                                                                                                                      ;
        if (!string.IsNullOrEmpty(hint)) {
            var byName = all.FirstOrDefault(d => null != d && null != d.gameObject &&
                string.Equals(d.gameObject.name, hint, StringComparison.OrdinalIgnoreCase))                                                                                            ;
            if (null != byName) {
                return byName                                                                                                                                                          ;
            }
        }

        return all.FirstOrDefault(d => null != d && null != d.gameObject && null != d.gameObject.name &&
            (d.gameObject.name.IndexOf("baryon", StringComparison.OrdinalIgnoreCase) >= 0 ||
             d.gameObject.name.IndexOf("particle", StringComparison.OrdinalIgnoreCase) >= 0))                                                                                          ;
    }

    private TMP_Dropdown TryCloneBaryonDropdownFromSpin() {
        if (null == spinDropdown) {
            return null                                                                                                                                                                ;
        }
        try {
            var clone  = Instantiate(spinDropdown.gameObject, spinDropdown.transform.parent)                                                                                           ;
            clone.name = "Baryon Dropdown"                                                                                                                                             ;
            var dd     = clone.GetComponent<TMP_Dropdown>()                                                                                                                            ;
            if (null == dd) {
                return null                                                                                                                                                            ;
            }

            if (clone.transform is RectTransform rt && spinDropdown.transform is RectTransform src) {
                rt.anchorMin        = src.anchorMin                                                                                                                                    ;
                rt.anchorMax        = src.anchorMax                                                                                                                                    ;
                rt.pivot            = src.pivot                                                                                                                                        ;
                rt.sizeDelta        = src.sizeDelta                                                                                                                                    ;
                rt.anchoredPosition = src.anchoredPosition + new Vector2(0f, -(Mathf.Max(44f, src.rect.height + 8f)))                                                                  ;
            }
            return dd                                                                                                                                                                  ;
        }
        catch {
            return null                                                                                                                                                                ;
        }
    }

    private void EnsureBaryonDropdownOptions() {
        if (null == baryonDropdown) {
            return                                                                                                                                                                     ;
        }

        string selected = string.IsNullOrWhiteSpace(CurrentBaryonPreset) ? "Proton" : CurrentBaryonPreset                                                                              ;
        _baryonPresetKeys.Clear()                                                                                                                                                      ;
        var options = new List<TMP_Dropdown.OptionData>()                                                                                                                              ;
        _baryonPresetKeys.Add("Custom")                                                                                                                                                ;
        options.Add(new TMP_Dropdown.OptionData("Custom / ordered vector"))                                                                                                            ;

        foreach (var p in BaryonPresetCatalogue.OrderBy(x => x.GroupOrder).ThenBy(x => x.Name)) {
            _baryonPresetKeys.Add(p.Name)                                                                                                                                              ;
            options.Add(new TMP_Dropdown.OptionData($"{p.Name} · {p.Group}"))                                                                                                          ;
        }

        // All 125 ordered WDVs are selectable, even without an observed baryon mass.
        // Their calculated E(lambda) is a point evaluation, not an observed mass.
        for (int a = 1; a <= 5; a++)
        for (int b = 1; b <= 5; b++)
        for (int c = 1; c <= 5; c++) {
            string id = "WDV " + a + b + c;
            _baryonPresetKeys.Add(id);
            options.Add(new TMP_Dropdown.OptionData(
                "WDV (" + a + "," + b + "," + c + ") · " + StepsToFlavour(a,b,c)));
        }

        baryonDropdown.ClearOptions()                                                                                                                                                  ;
        baryonDropdown.AddOptions(options)                                                                                                                                             ;
        int selectedIndex = _baryonPresetKeys.FindIndex(x => string.Equals(x, selected, StringComparison.OrdinalIgnoreCase))                                                           ;
        baryonDropdown.SetValueWithoutNotify(Mathf.Max(0, selectedIndex))                                                                                                              ;
        baryonDropdown.RefreshShownValue()                                                                                                                                             ;
    }

    private void OnBaryonPresetChanged(int index) {
        if (_presetBusy || null == baryonDropdown) {
            return                                                                                                                                                                     ;
        }
        ClearManualRouteState()                                                                                                                                                        ;
        EnterFiniteInputMode()                                                                                                                                                         ;
        if (index <= 0 || index >= _baryonPresetKeys.Count) {
            CurrentBaryonPreset          = "Custom"                                                                                                                                    ;
            CurrentPresetObservedMassMeV = double.NaN                                                                                                                                  ;
            _presetMeV                   = double.NaN                                                                                                                                  ;
            RecomputeAll()                                                                                                                                                             ;
            return                                                                                                                                                                     ;
        }

        string key = _baryonPresetKeys[index]                                                                                                                                          ;
        if (key.StartsWith("WDV ", StringComparison.Ordinal) && key.Length == 7) {
            int a = key[4] - '0', b = key[5] - '0', c = key[6] - '0';
            if (a < 1 || a > 5 || b < 1 || b > 5 || c < 1 || c > 5)
                throw new InvalidOperationException("Invalid WDV dropdown selection.");
            _presetBusy = true;
            try {
                CurrentBaryonPreset = key;
                CurrentPresetObservedMassMeV = double.NaN;
                _presetMeV = double.NaN;
                if (flavourOrStepsInput != null)
                    flavourOrStepsInput.SetTextWithoutNotify(FiniteInputDisplay(a,b,c));
                var ground = OmnisyndeticWindingReconstruction.GroundStates(a,b,c);
                if (spinDropdown != null && spinDropdown.options.Count > 0) {
                    spinDropdown.SetValueWithoutNotify(ground.SpinHalf > 0 ? 0 : Math.Min(1,spinDropdown.options.Count-1));
                    spinDropdown.RefreshShownValue();
                }
            }
            finally { _presetBusy = false; }
            RecomputeAll();
            return;
        }
        var preset = BaryonPresetCatalogue.FirstOrDefault(x => string.Equals(x.Name, key, StringComparison.OrdinalIgnoreCase))                                                         ;
        if (null == preset) {
            return                                                                                                                                                                     ;
        }

        _presetBusy = true                                                                                                                                                             ;
        try {
            CurrentBaryonPreset          = preset.Name                                                                                                                                 ;
            CurrentPresetObservedMassMeV = OmnisyndeticCatalogueStatus.AuditMass(preset.Name, preset.ObservedMassMeV)                                                                                                                      ;
            _presetMeV                   = CurrentPresetObservedMassMeV                                                                                                                      ;
            if (null != flavourOrStepsInput) {
                flavourOrStepsInput.SetTextWithoutNotify(FiniteInputDisplay(InputParser.ParseFlavourOrSteps(preset.Flavour)))                                                          ;
            }

            if (null != spinDropdown && null != spinDropdown.options && spinDropdown.options.Count > 0) {
                int spinIndex = preset.SigmaLift > 0 ? 1 : 0                                                                                                                           ;
                spinDropdown.SetValueWithoutNotify(Mathf.Clamp(spinIndex, 0, spinDropdown.options.Count - 1))                                                                          ;
                spinDropdown.RefreshShownValue()                                                                                                                                       ;
            }
        }
        finally {
            _presetBusy = false                                                                                                                                                        ;
        }

        useObservedMassAsFiniteProbe = true; // inverse display only; forward classifier unchanged
        RecomputeAll()                                                                                                                                                                 ;
    }


    public static int BoardPForStep(int step) => IsFTerminal(step) ? 1 : 0                                                                                                             ;
    public static double BoardFractionForStep(int step) => 1 == BoardPForStep(step) ? (2.0 / 3.0) : (-1.0 / 3.0)                                                                       ;

    public static int ChargeFromStepVector(int a, int b, int c) =>
        DeriveBooleanCharge(a, b, c).QCount                                                                                                                                            ;

    private static readonly string[][] RouteA = {
        null,
        new[] { "dwA", "iwC" },
        new[] { "dwA", "iwC", "dwB" },
        new[] { "dwA", "iwC", "dwB", "iwA" },
        new[] { "dwA", "iwC", "dwB", "iwA", "dwC" },
        new[] { "dwA", "iwC", "dwB", "iwA", "dwC", "iwB" }
    }                                                                                                                                                                                  ;

    private static readonly string[][] RouteB = {
        null,
        new[] { "dwB", "iwA" },
        new[] { "dwB", "iwA", "dwC" },
        new[] { "dwB", "iwA", "dwC", "iwB" },
        new[] { "dwB", "iwA", "dwC", "iwB", "dwA" },
        new[] { "dwB", "iwA", "dwC", "iwB", "dwA", "iwC" }
    }                                                                                                                                                                                  ;

    private static readonly string[][] RouteC = {
        null,
        new[] { "dwC", "iwB" },
        new[] { "dwC", "iwB", "dwA" },
        new[] { "dwC", "iwB", "dwA", "iwC" },
        new[] { "dwC", "iwB", "dwA", "iwC", "dwB" },
        new[] { "dwC", "iwB", "dwA", "iwC", "dwB", "iwA" }
    }                                                                                                                                                                                  ;

    private static string[] RouteForAnchor(char anchor, int step) {
        if (step < 1 || step > 5) {
            throw new ArgumentOutOfRangeException(nameof(step), step, "Only active steps 1–5 are allowed.")                                                                            ;
        }
        int k = step                                                                                                                                                                   ;
        switch (char.ToUpperInvariant(anchor)) {
            case 'A': return RouteA[k]                                                                                                                                                 ;
            case 'B': return RouteB[k]                                                                                                                                                 ;
            case 'C': return RouteC[k]                                                                                                                                                 ;
            default: throw new ArgumentOutOfRangeException(nameof(anchor), anchor,
                "An active anchor must be A, B or C.")                                                                                                                                 ;
        }
    }

    public static string[] ReturnPathFor(char anchor, int step) {
        string[] source = RouteForAnchor(anchor, step)                                                                                                                                 ;
        var copy        = new string[source.Length]                                                                                                                                    ;
        Array.Copy(source, copy, source.Length)                                                                                                                                        ;
        return copy                                                                                                                                                                    ;
    }

    public static string ReturnRoleForStep(int step) {
        if (step < 1 || step > 5) {
            throw new ArgumentOutOfRangeException(nameof(step), step, "Only active steps 1–5 are allowed.")                                                                            ;
        }
        switch (step) {
            case 1: return "third relatum · inherited"                                                                                                                                 ;
            case 2: return "directed target · direct"                                                                                                                                  ;
            case 3: return "source · inherited"                                                                                                                                        ;
            case 4: return "third relatum · direct"                                                                                                                                    ;
            case 5: return "directed target · inherited"                                                                                                                               ;
            default: return ""                                                                                                                                                         ;
        }
    }

    private static int CountStep(int a, int b, int c, int value) {
        return (a == value ? 1 : 0) + (b == value ? 1 : 0) + (c == value ? 1 : 0)                                                                                                      ;
    }

    private void PublishFiniteDiagnostics(InputParser.ParsedInput p, ReturnedPositionResult position) {
        CurrentStepA               = p.StepA; CurrentStepB = p.StepB; CurrentStepC = p.StepC                                                                                          ;
        CurrentN1                  = CountStep(p.StepA, p.StepB, p.StepC, 1)                                                                                                           ;
        CurrentN2                  = CountStep(p.StepA, p.StepB, p.StepC, 2)                                                                                                           ;
        CurrentN3                  = CountStep(p.StepA, p.StepB, p.StepC, 3)                                                                                                           ;
        CurrentN4                  = CountStep(p.StepA, p.StepB, p.StepC, 4)                                                                                                           ;
        CurrentN5                  = CountStep(p.StepA, p.StepB, p.StepC, 5)                                                                                                           ;
        CurrentReciprocalChargeH   = OmnisyndeticWindingReconstruction.H(p.StepA, p.StepB, p.StepC)                                                                                    ;
        var ground                 = OmnisyndeticWindingReconstruction.GroundStates(p.StepA, p.StepB, p.StepC)                                                                         ;
        CurrentDistinctDepths      = ground.DistinctDepths                                                                                                                             ;
        CurrentGroundSpinHalf      = ground.SpinHalf                                                                                                                                   ;
        CurrentGroundSpinThreeHalf = ground.SpinThreeHalf                                                                                                                              ;

        CurrentP_A = BoardPForStep(p.StepA); CurrentP_B = BoardPForStep(p.StepB); CurrentP_C = BoardPForStep(p.StepC);
        CurrentChiA = BoardFractionForStep(p.StepA); CurrentChiB = BoardFractionForStep(p.StepB); CurrentChiC = BoardFractionForStep(p.StepC);

        string[] ra     = RouteForAnchor('A', p.StepA)                                                                                                                                 ;
        string[] rb     = RouteForAnchor('B', p.StepB)                                                                                                                                 ;
        string[] rc     = RouteForAnchor('C', p.StepC)                                                                                                                                 ;
        CurrentRouteA   = string.Join(" → ", ra); CurrentRouteB = string.Join(" → ", rb); CurrentRouteC = string.Join(" → ", rc)                                                      ;
        CurrentLandingA = ra[ra.Length - 1]; CurrentLandingB = rb[rb.Length - 1]; CurrentLandingC = rc[rc.Length - 1]                                                                 ;
        CurrentRoleA = ReturnRoleForStep(p.StepA); CurrentRoleB = ReturnRoleForStep(p.StepB); CurrentRoleC = ReturnRoleForStep(p.StepC);

        CurrentFlavour               = StepsToFlavour(p.StepA, p.StepB, p.StepC)                                                                                                       ;
        CurrentSector                = position.Sector ?? ""                                                                                                                           ;
        CurrentReturnedPositionLabel = "none"                                                                                                                                          ;
        if (position.Ok) {
            CurrentReturnedPositionLabel = position.U.HasValue
                ? $"⟨{position.L},{position.U.Value}⟩"
                : $"⟨{position.L},∅⟩"                                                                                                                                                  ;
        }

        int qFromVector                 = ChargeFromStepVector(p.StepA, p.StepB, p.StepC)                                                                                              ;
        List<FinitePosition> compatible = ReturnedPositionRules.DeriveCompatiblePositions(p, qFromVector)                                                                              ;
        string PositionText(FinitePosition x) => x.U.HasValue ? $"⟨{x.L},{x.U.Value}⟩" : $"⟨{x.L},∅⟩"                                                                                  ;

        if (CurrentN5 > 0) {
            CurrentFiniteLayer = "winding-depth-five terminal return"                                                                                                                  ;
            CurrentRegime      = "terminal active return / no further structural upper"                                                                                                ;
        }
        else if (CurrentN4 > 0) {
            CurrentFiniteLayer = "winding-depth-four role-flipped return"                                                                                                              ;
            CurrentRegime      = "first external structural return"                                                                                                                    ;
        }
        else {
            CurrentFiniteLayer = "ordinary winding return"                                                                                                                             ;
            CurrentRegime = p.StepA == p.StepB && p.StepB == p.StepC
                ? "symmetry-aligned ordinary return"
                : "ordinary local / first outward relation"                                                                                                                            ;
        }

        if (0 == compatible.Count) {
            CurrentDirectPositionLabel    = "none"                                                                                                                                     ;
            CurrentInheritedPositionLabel = "none"                                                                                                                                     ;
            CurrentCompatiblePositions    = "none"                                                                                                                                     ;
        }
        else {
            CurrentDirectPositionLabel = PositionText(compatible[0])                                                                                                                   ;
            CurrentInheritedPositionLabel = compatible.Count > 1
                ? PositionText(compatible[1])
                : (compatible[0].U.HasValue ? PositionText(compatible[0]) : "∅ · no further structural upper")                                                                         ;
            var labels = new string[compatible.Count]                                                                                                                                  ;
            for (int i = 0; i < compatible.Count; i++) {
                labels[i] = PositionText(compatible[i])                                                                                                                                ;
            }
            CurrentCompatiblePositions = string.Join(" · ", labels)                                                                                                                    ;
        }
    }


    private sealed class BaryonPreset {
        public string Name, Group, Flavour                                                                                                                                             ;
        public int Q, SigmaLift, GroupOrder                                                                                                                                            ;
        public double ObservedMassMeV                                                                                                                                                  ;

        public BaryonPreset(string name, string group, int order, int q, string flavour, int sigma, double observedMassMeV = double.NaN) {
            Name            = name                                                                                                                                                     ;
            Group           = group                                                                                                                                                    ;
            GroupOrder      = order                                                                                                                                                    ;
            Q               = q                                                                                                                                                        ;
            Flavour         = flavour                                                                                                                                                  ;
            SigmaLift       = sigma                                                                                                                                                    ;
            ObservedMassMeV = observedMassMeV                                                                                                                                          ;
        }
    }

    private static readonly List<BaryonPreset> BaryonPresetCatalogue = new List<BaryonPreset> {
        new BaryonPreset("Lambda0", "Light Octet", 10, 0, "uds", 0, 1115.683000),
        new BaryonPreset("Neutron", "Light Octet", 10, 0, "udd", 0, 939.565000),
        new BaryonPreset("Proton", "Light Octet", 10, +1, "uud", 0, 938.272088),
        new BaryonPreset("Sigma+", "Light Octet", 10, +1, "uus", 0, 1189.370000),
        new BaryonPreset("Sigma-", "Light Octet", 10, -1, "dds", 0, 1197.449000),
        new BaryonPreset("Sigma0", "Light Octet", 10, 0, "uds", 0, 1192.642000),
        new BaryonPreset("Xi-", "Light Octet", 10, -1, "dss", 0, 1321.710000),
        new BaryonPreset("Xi0", "Light Octet", 10, 0, "uss", 0, 1314.860000),
        new BaryonPreset("Delta(1232)+", "Light Decuplet", 20, +1, "uud", 1, 1232.000000),
        new BaryonPreset("Delta(1232)++", "Light Decuplet", 20, +2, "uuu", 1, 1232.000000),
        new BaryonPreset("Delta(1232)-", "Light Decuplet", 20, -1, "ddd", 1, 1232.000000),
        new BaryonPreset("Delta(1232)0", "Light Decuplet", 20, 0, "udd", 1, 1232.000000),
        new BaryonPreset("Omega(1672)-", "Light Decuplet", 20, -1, "sss", 1, 1672.450000),
        new BaryonPreset("Sigma(1385)+", "Light Decuplet", 20, +1, "uus", 1, 1382.830000),
        new BaryonPreset("Sigma(1385)-", "Light Decuplet", 20, -1, "dds", 1, 1387.200000),
        new BaryonPreset("Sigma(1385)0", "Light Decuplet", 20, 0, "uds", 1, 1383.700000),
        new BaryonPreset("Xi(1530)-", "Light Decuplet", 20, -1, "dss", 1, 1535.000000),
        new BaryonPreset("Xi(1530)0", "Light Decuplet", 20, 0, "uss", 1, 1531.800000),
        new BaryonPreset("Lambda_c+", "Charmed", 30, +1, "udc", 0, 2286.460000),
        new BaryonPreset("Omega_c(2770)0", "Charmed", 30, 0, "ssc", 1, 2766.000000),
        new BaryonPreset("Omega_c0", "Charmed", 30, 0, "ssc", 0, 2695.200000),
        new BaryonPreset("Sigma_c(2455)+", "Charmed", 30, +1, "udc", 0, 2452.900000),
        new BaryonPreset("Sigma_c(2455)++", "Charmed", 30, +2, "uuc", 0, 2453.970000),
        new BaryonPreset("Sigma_c(2455)0", "Charmed", 30, 0, "ddc", 0, 2453.750000),
        new BaryonPreset("Sigma_c(2520)+", "Charmed", 30, +1, "udc", 1, 2517.400000),
        new BaryonPreset("Sigma_c(2520)++", "Charmed", 30, +2, "uuc", 1, 2518.410000),
        new BaryonPreset("Sigma_c(2520)0", "Charmed", 30, 0, "ddc", 1, 2518.480000),
        new BaryonPreset("Xi'_c(2575)+", "Charmed", 30, +1, "usc", 0, 2578.200000),
        new BaryonPreset("Xi'_c(2575)0", "Charmed", 30, 0, "dsc", 0, 2578.700000),
        new BaryonPreset("Xi_c(2645)+", "Charmed", 30, +1, "usc", 1, 2645.100000),
        new BaryonPreset("Xi_c(2645)0", "Charmed", 30, 0, "dsc", 1, 2646.160000),
        new BaryonPreset("Xi_c+", "Charmed", 30, +1, "usc", 0, 2467.930000),
        new BaryonPreset("Xi_c0", "Charmed", 30, 0, "dsc", 0, 2470.440000),
        new BaryonPreset("Omega_cc+", "Doubly Charmed", 40, +1, "scc", 0, 3725.900000),
        new BaryonPreset("Xi_cc+", "Doubly Charmed", 40, +1, "dcc", 0, 3619.970000),
        new BaryonPreset("Xi_cc++", "Doubly Charmed", 40, +2, "ccu", 0, 3621.700000),
        new BaryonPreset("Lambda_b0", "Bottom", 50, 0, "udb", 0, 5619.600000),
        new BaryonPreset("Omega_b-", "Bottom", 50, -1, "ssb", 0, 6045.800000),
        new BaryonPreset("Sigma_b*+", "Bottom", 50, +1, "uub", 1, 5830.320000),
        new BaryonPreset("Sigma_b*-", "Bottom", 50, -1, "ddb", 1, 5834.740000),
        new BaryonPreset("Sigma_b+", "Bottom", 50, +1, "uub", 0, 5811.300000),
        new BaryonPreset("Sigma_b-", "Bottom", 50, -1, "ddb", 0, 5815.500000),
        new BaryonPreset("Xi'_b(5935)-", "Bottom", 50, -1, "dsb", 0, 5934.900000),
        new BaryonPreset("Xi_b*(5945)0", "Bottom", 50, 0, "usb", 1, 5952.300000),
        new BaryonPreset("Xi_b*(5955)-", "Bottom", 50, -1, "dsb", 1, 5955.500000),
        new BaryonPreset("Xi_b-", "Bottom", 50, -1, "dsb", 0, 5797.000000),
        new BaryonPreset("Xi_b0", "Bottom", 50, 0, "usb", 0, 5791.900000),
        new BaryonPreset("Omega_b*-", "Predicted bottom partner", 60, -1, "ssb", 1),
        new BaryonPreset("Omega_bb-", "Prediction-only doubly bottom", 60, -1, "sbb", 0),
        new BaryonPreset("Omega_bbb-", "Prediction-only triply bottom", 60, -1, "bbb", 1),
        new BaryonPreset("Omega_ccc++", "Prediction-only triply charmed", 60, +2, "ccc", 1),
        new BaryonPreset("Sigma_b*0", "Predicted bottom partner", 60, 0, "udb", 1),
        new BaryonPreset("Sigma_b0", "Predicted bottom partner", 60, 0, "udb", 0),
        new BaryonPreset("Xi_bb-", "Prediction-only doubly bottom", 60, -1, "dbb", 0),
        new BaryonPreset("Xi_bb0", "Prediction-only doubly bottom", 60, 0, "ubb", 0),
    }                                                                                                                                                                                  ;

    public readonly struct AtlasAuditRecord {
        public readonly string Name                                                                                                                                                    ;
        public readonly int Q                                                                                                                                                          ;
        public readonly string Flavour                                                                                                                                                 ;
        public readonly int SigmaLift                                                                                                                                                  ;
        public readonly double ObservedMassMeV                                                                                                                                         ;
        public AtlasAuditRecord(string name, int q, string flavour, int sigmaLift, double observedMassMeV) {
            Name = name; Q = q; Flavour = flavour; SigmaLift = sigmaLift; ObservedMassMeV = observedMassMeV;
        }
    }

    public static List<AtlasAuditRecord> GetAtlasDeclaredRecords() {
        var rows = new List<AtlasAuditRecord>(BaryonPresetCatalogue.Count)                                                                                                             ;
        foreach (var preset in BaryonPresetCatalogue)
            rows.Add(new AtlasAuditRecord(preset.Name, preset.Q, preset.Flavour,
                preset.SigmaLift, preset.ObservedMassMeV))                                                                                                                             ;
        return rows                                                                                                                                                                    ;
    }

    // Principal 2026 observed-mass audit only: 44 nominal ground-state/spin-partner
    // entries and three observed doubly charmed entries with unmeasured J^P.
    // Prospective named presets remain available through GetAtlasDeclaredRecords(),
    // but neither these nor orbital excitations enter the observational audit.
    public static List<AtlasAuditRecord> GetAtlasAuditRecords() {
        var rows = new List<AtlasAuditRecord>(47);
        foreach (var preset in BaryonPresetCatalogue) {
            double measured = OmnisyndeticCatalogueStatus.AuditMass(preset.Name, preset.ObservedMassMeV);
            if (!double.IsFinite(measured)) continue;
            rows.Add(new AtlasAuditRecord(preset.Name, preset.Q, preset.Flavour,
                preset.SigmaLift, measured));
        }
        int[] cohortCounts = { 8, 10, 15, 3, 11 };
        int[] cohortOrders = { 10, 20, 30, 40, 50 };
        for (int i = 0; i < cohortCounts.Length; i++) {
            int group = cohortOrders[i];
            int count = BaryonPresetCatalogue.Count(p => p.GroupOrder == group &&
                double.IsFinite(OmnisyndeticCatalogueStatus.AuditMass(p.Name, p.ObservedMassMeV)));
            if (count != cohortCounts[i])
                throw new InvalidOperationException("Incorrect principal baryon audit cohort: " + group);
        }
        if (rows.Count != 47 || rows.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != 47)
            throw new InvalidOperationException("The principal observed-mass catalogue must contain exactly 47 unique entries.");
        return rows;
    }

    private static bool LooksLikeTmpDefaultOptions(List<TMP_Dropdown.OptionData> opts) {
        if (null == opts || 3 != opts.Count) {
            return false                                                                                                                                                               ;
        }

        string a = (opts[0]?.text ?? "").Trim()                                                                                                                                        ;
        string b = (opts[1]?.text ?? "").Trim()                                                                                                                                        ;
        string c = (opts[2]?.text ?? "").Trim()                                                                                                                                        ;
        bool optionABC =
            string.Equals(a, "Option A", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(b, "Option B", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(c, "Option C", StringComparison.OrdinalIgnoreCase)                                                                                                           ;

        bool plainABC =
            string.Equals(a, "A", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(b, "B", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(c, "C", StringComparison.OrdinalIgnoreCase)                                                                                                                  ;

        return optionABC || plainABC                                                                                                                                                   ;
    }


    private void OnSpinEdited() {
        if (SpinAutoLocked) {
            return                                                                                                                                                                     ;
        }
        if (IsRadialScanMode) {
            ApplyRadialClassificationAtLambda(CurrentLambda > 0 ? CurrentLambda : Register.Lambda0)                                                                                    ;
            return                                                                                                                                                                     ;
        }
        RecomputeAll()                                                                                                                                                                 ;
    }

    private void OnFlavourValueChanged(string value) {
        if (_scanBusy || _presetBusy) {
            return                                                                                                                                                                     ;
        }
    }

    private static bool LooksLikeCompleteFiniteInput(string raw) {
        if (string.IsNullOrWhiteSpace(raw)) {
            return false                                                                                                                                                               ;
        }
        return InputParser.ParseFlavourOrSteps(raw).IsComplete                                                                                                                         ;
    }

    private static string FiniteInputDisplay(InputParser.ParsedInput parsed) {
        string flavour = StepsToFlavour(parsed.StepA, parsed.StepB, parsed.StepC)                                                                                                      ;
        return $"{flavour} · s=({parsed.StepA},{parsed.StepB},{parsed.StepC})"                                                                                                         ;
    }

    private static string FiniteInputDisplay(int a, int b, int c) {
        return $"{StepsToFlavour(a, b, c)} · s=({a},{b},{c})"                                                                                                                          ;
    }

    private void NormaliseFiniteInputField() {
        if (null == flavourOrStepsInput) {
            return                                                                                                                                                                     ;
        }
        var parsed = InputParser.ParseFlavourOrSteps(flavourOrStepsInput.text)                                                                                                         ;
        if (!parsed.IsComplete) {
            return                                                                                                                                                                     ;
        }
        flavourOrStepsInput.SetTextWithoutNotify(FiniteInputDisplay(parsed))                                                                                                           ;
    }

    private void OnFlavourEdited() {
        CommitFiniteInputFromUI(null != flavourOrStepsInput ? flavourOrStepsInput.text : string.Empty)                                                                                 ;
    }

    private void CommitFiniteInputFromUI(string value) {
        if (_scanBusy || _presetBusy || _routeBusy) {
            return                                                                                                                                                                     ;
        }

        string raw = null == value ? string.Empty : value.Trim()                                                                                                                       ;
        if (Time.frameCount == _commitFrame) {
            return                                                                                                                                                                     ;
        }
        _commitFrame = Time.frameCount                                                                                                                                                 ;

        var parsed = InputParser.ParseFlavourOrSteps(raw)                                                                                                                              ;
        if (!parsed.IsComplete) {
            EnterFiniteInputMode()                                                                                                                                                     ;
            RecomputeAll()                                                                                                                                                             ; // visibly reject; never silently reuse the previous vector
            return                                                                                                                                                                     ;
        }

        ClearManualRouteState()                                                                                                                                                        ;
        EnterFiniteInputMode()                                                                                                                                                         ;
        CurrentBaryonPreset          = "Custom"                                                                                                                                        ;
        CurrentPresetObservedMassMeV = double.NaN                                                                                                                                      ;
        _presetMeV                   = double.NaN                                                                                                                                      ;
        if (null != baryonDropdown) {
            baryonDropdown.SetValueWithoutNotify(0)                                                                                                                                    ;
            baryonDropdown.RefreshShownValue()                                                                                                                                         ;
        }

        if (null != flavourOrStepsInput) {
            flavourOrStepsInput.SetTextWithoutNotify(FiniteInputDisplay(parsed))                                                                                                       ;
        }

        RecomputeAll()                                                                                                                                                                 ;
    }

    private void OnChargeEdited() {
        if (IsRadialScanMode) {
            int q = Math.Max(-1, Math.Min(2, ParseIntOrDefault(null != chargeInput ? chargeInput.text : CurrentQ.ToString(CultureInfo.InvariantCulture), CurrentQ)))                   ;
            CurrentQ = q                                                                                                                                                               ;
            if (null != chargeInput) {
                chargeInput.SetTextWithoutNotify(q.ToString(CultureInfo.InvariantCulture))                                                                                             ;
            }
            ApplyRadialClassificationAtLambda(CurrentLambda > 0 ? CurrentLambda : Register.Lambda0)                                                                                    ;
            return                                                                                                                                                                     ;
        }
        RecomputeAll()                                                                                                                                                                 ;
    }

    private void EnterFiniteInputMode() {
        IsRadialScanMode                          = false                                                                                                                              ;
        CurrentRadialScanGap                      = false                                                                                                                              ;
        CurrentRadialScanGapReason                = ""                                                                                                                                 ;
        CurrentRadialScanVector                   = ""                                                                                                                                 ;
        CurrentRadialScanFlavour                  = ""                                                                                                                                 ;
        CurrentRadialScanHasMultipleFiniteReturns = false                                                                                                                              ;
        CurrentRadialScanL                        = 0                                                                                                                                  ;
        CurrentRadialScanU                        = null                                                                                                                               ;

        _uiLam    = double.NaN                                                                                                                                                         ;
        _uiE      = double.NaN                                                                                                                                                         ;
        _queueLam = double.NaN                                                                                                                                                         ;
        if (null != chargeInput) {
            chargeInput.readOnly = true                                                                                                                                                ;
        }
    }

    public void UseFiniteInputModeFromUI() {
        EnterFiniteInputMode()                                                                                                                                                         ;
    }

    public void DashboardFlavourValueChanged(string value) {
        OnFlavourValueChanged(value)                                                                                                                                                   ;
    }

    public void DashboardFlavourEndEdit(string value) {
        CommitFiniteInputFromUI(value)                                                                                                                                                 ;
    }

    public void DashboardFlavourSubmit(string value) {
        CommitFiniteInputFromUI(value)                                                                                                                                                 ;
    }

    public void DashboardChargeEndEdit(string value) {
        OnChargeEdited()                                                                                                                                                               ;
    }

    public void DashboardSpinChanged(int index) {
        OnSpinEdited()                                                                                                                                                                 ;
    }

    public void DashboardBaryonPresetChanged(int index) {
        OnBaryonPresetChanged(index)                                                                                                                                                   ;
    }

    public void ResetToProtonFromUI() {
        ClearManualRouteState()                                                                                                                                                        ;
        EnsureBaryonDropdownOptions()                                                                                                                                                  ;
        int index = _baryonPresetKeys.FindIndex(x => string.Equals(x, "Proton", StringComparison.OrdinalIgnoreCase))                                                                   ;
        if (index > 0) {
            if (null != baryonDropdown) {
                baryonDropdown.SetValueWithoutNotify(index)                                                                                                                            ;
                baryonDropdown.RefreshShownValue()                                                                                                                                     ;
            }
            OnBaryonPresetChanged(index)                                                                                                                                               ;
            return                                                                                                                                                                     ;
        }

        EnsureDefaultInputs()                                                                                                                                                          ;
        RecomputeAll()                                                                                                                                                                 ;
    }

    public void ApplyManualRouteFromUI(char anchor, int step) {
        if (CurrentRadialScanGap) {
            return                                                                                                                                                                     ;
        }
        step   = Mathf.Clamp(step, 1, 5)                                                                                                                                               ;
        char a = char.ToUpperInvariant(anchor)                                                                                                                                         ;
        if ('A' != a && 'B' != a && 'C' != a) {
            return                                                                                                                                                                     ;
        }

        if (!ManualRouteActive) {
            _routeInput = null != flavourOrStepsInput && !string.IsNullOrWhiteSpace(flavourOrStepsInput.text)
                ? flavourOrStepsInput.text
                : $"{CurrentStepA}{CurrentStepB}{CurrentStepC}"                                                                                                                        ;
            _routePreset = null != baryonDropdown ? baryonDropdown.value : -1                                                                                                          ;
            _routeSpin = null != spinDropdown ? spinDropdown.value : 0                                                                                                                 ;
        }

        int sA = CurrentStepA                                                                                                                                                          ;
        int sB = CurrentStepB                                                                                                                                                          ;
        int sC = CurrentStepC                                                                                                                                                          ;
        if ('A' == a) {
            sA = step                                                                                                                                                                  ;
        }
        else if ('B' == a) {
            sB = step                                                                                                                                                                  ;
        }
        else sC = step                                                                                                                                                                 ;

        ManualRouteActive = true                                                                                                                                                       ;
        ManualRouteAnchor = a                                                                                                                                                          ;
        ManualRouteStep   = step                                                                                                                                                       ;
        _routeBusy        = true                                                                                                                                                       ;
        try {
            EnterFiniteInputMode()                                                                                                                                                     ;
            CurrentBaryonPreset          = "Manual route"                                                                                                                              ;
            CurrentPresetObservedMassMeV = double.NaN                                                                                                                                  ;
            _presetMeV                   = double.NaN                                                                                                                                  ;
            if (null != baryonDropdown) {
                baryonDropdown.SetValueWithoutNotify(0)                                                                                                                                ;
                baryonDropdown.RefreshShownValue()                                                                                                                                     ;
            }
            if (null != flavourOrStepsInput) {
                flavourOrStepsInput.SetTextWithoutNotify(FiniteInputDisplay(sA, sB, sC))                                                                                               ;
            }
            RecomputeAll()                                                                                                                                                             ;
        }
        finally {
            _routeBusy = false                                                                                                                                                         ;
        }
    }

    public void ResetManualRouteFromUI() {
        if (!ManualRouteActive) {
            return                                                                                                                                                                     ;
        }
        string restore = string.IsNullOrWhiteSpace(_routeInput)
            ? $"{CurrentStepA}{CurrentStepB}{CurrentStepC}"
            : _routeInput                                                                                                                                                              ;
        int presetIndex = _routePreset                                                                                                                                                 ;
        int spinIndex   = _routeSpin                                                                                                                                                   ;
        ClearManualRouteState()                                                                                                                                                        ;

        if (0 < presetIndex && null != baryonDropdown && presetIndex < baryonDropdown.options.Count) {
            baryonDropdown.SetValueWithoutNotify(presetIndex)                                                                                                                          ;
            baryonDropdown.RefreshShownValue()                                                                                                                                         ;
            OnBaryonPresetChanged(presetIndex)                                                                                                                                         ;
            return                                                                                                                                                                     ;
        }

        _routeBusy = true                                                                                                                                                              ;
        try {
            EnterFiniteInputMode()                                                                                                                                                     ;
            CurrentBaryonPreset          = "Custom"                                                                                                                                    ;
            CurrentPresetObservedMassMeV = double.NaN                                                                                                                                  ;
            _presetMeV                   = double.NaN                                                                                                                                  ;
            if (null != baryonDropdown) {
                baryonDropdown.SetValueWithoutNotify(0)                                                                                                                                ;
                baryonDropdown.RefreshShownValue()                                                                                                                                     ;
            }
            if (null != spinDropdown && 0 < spinDropdown.options.Count) {
                spinDropdown.SetValueWithoutNotify(Mathf.Clamp(spinIndex, 0, spinDropdown.options.Count - 1))                                                                          ;
                spinDropdown.RefreshShownValue()                                                                                                                                       ;
            }
            if (null != flavourOrStepsInput) {
                flavourOrStepsInput.SetTextWithoutNotify(restore)                                                                                                                      ;
            }
            RecomputeAll()                                                                                                                                                             ;
        }
        finally {
            _routeBusy = false                                                                                                                                                         ;
        }
    }

    private void ClearManualRouteState() {
        ManualRouteActive = false                                                                                                                                                      ;
        ManualRouteAnchor = '\0'                                                                                                                                                       ;
        ManualRouteStep   = 0                                                                                                                                                          ;
        _routeInput       = ""                                                                                                                                                         ;
        _routePreset      = -1                                                                                                                                                         ;
        _routeSpin        = 0                                                                                                                                                          ;
    }

    private void EnterRadialScanMode() {
        ClearManualRouteState()                                                                                                                                                        ;
        bool entering                = !IsRadialScanMode                                                                                                                               ;
        IsRadialScanMode             = true                                                                                                                                            ;
        CurrentBaryonPreset          = "Radial scan"                                                                                                                                   ;
        CurrentPresetObservedMassMeV = double.NaN                                                                                                                                      ;
        _presetMeV                   = double.NaN                                                                                                                                      ;
        if (null != chargeInput) {
            chargeInput.readOnly = false                                                                                                                                               ;
        }
        if (entering) {
            SpinAutoLocked = false                                                                                                                                                     ;
            if (null != spinDropdown) {
                spinDropdown.interactable = true                                                                                                                                       ;
            }
        }
    }

    private bool IsSpinSolution(InputParser.ParsedInput parsed, int q, double spin, bool requireInterval = true) {
        var bookkeeping = InputParser.BookkeepingOK(parsed, q, spin)                                                                                                                   ;
        if (!bookkeeping.Ok) {
            return false                                                                                                                                                               ;
        }
        var position = ReturnedPositionRules.DeriveReturnedPosition(parsed, q, spin)                                                                                                   ;
        if (!position.Ok) {
            return false                                                                                                                                                               ;
        }
        if (!requireInterval) {
            return true                                                                                                                                                                ;
        }
        var interval = Register.ScanReturnedEnergyInterval(position.L, position.U, q, position.Sector)                                                                                 ;
        return interval.Ok                                                                                                                                                             ;
    }

    private void ResolveSpinAvailability(InputParser.ParsedInput parsed, int q, bool applyUnique, bool requireInterval = true) {
        string key = parsed.StepA + "," + parsed.StepB + "," + parsed.StepC + "|" + q + "|" + (requireInterval ? "interval" : "fast")                                                  ;
        if (!string.Equals(key, _spinKey, StringComparison.Ordinal)) {
            SpinHalfAvailable      = IsSpinSolution(parsed, q, 0.5, requireInterval)                                                                                                   ;
            SpinThreeHalfAvailable = IsSpinSolution(parsed, q, 1.5, requireInterval)                                                                                                   ;
            _spinKey               = key                                                                                                                                               ;
        }

        bool half      = SpinHalfAvailable                                                                                                                                             ;
        bool threeHalf = SpinThreeHalfAvailable                                                                                                                                        ;
        if (half && threeHalf) {
            var g                 = OmnisyndeticWindingReconstruction.GroundStates(parsed.StepA, parsed.StepB, parsed.StepC)                                                           ;
            SpinAvailabilityLabel = g.SpinHalf + " × 1/2 and 1 × 3/2 (ground organisations)"                                                                                           ;
        }
        else if (half) {
            SpinAvailabilityLabel = "only 1/2 returns"                                                                                                                                 ;
        }
        else if (threeHalf) {
            SpinAvailabilityLabel = "only 3/2 returns"                                                                                                                                 ;
        }
        else SpinAvailabilityLabel = "no spin return"                                                                                                                                  ;

        SpinAutoLocked = applyUnique && (half ^ threeHalf)                                                                                                                             ;
        if (null != spinDropdown) {
            if (SpinAutoLocked) {
                int idx = threeHalf ? 1 : 0                                                                                                                                            ;
                spinDropdown.SetValueWithoutNotify(Mathf.Clamp(idx, 0, Math.Max(0, spinDropdown.options.Count - 1)))                                                                   ;
                spinDropdown.RefreshShownValue()                                                                                                                                       ;
            }
            spinDropdown.interactable = !SpinAutoLocked                                                                                                                                ;
        }
    }

    private static bool TryComputeIntegerChargeFromContent(InputParser.ParsedInput p, out int Q) {
        int num = 2 * (p.NU + p.NC) - (p.ND + p.NS + p.NB)                                                                                                                             ;
        if (0 == num % 3) {
            Q = num / 3                                                                                                                                                                ;
            return true                                                                                                                                                                ;
        }
        Q = 0                                                                                                                                                                          ;
        return false                                                                                                                                                                   ;
    }

    private static bool TryRebuildFlavourWithFixedHeavy(InputParser.ParsedInput p, int Q, out string flavour) {
        int nS  = p.NS, nC = p.NC, nB = p.NB                                                                                                                                           ;
        int rem = 3 - (nS + nC + nB)                                                                                                                                                   ;
        if (rem < 0) {
            flavour = ""                                                                                                                                                               ;
            return false                                                                                                                                                               ;
        }
        int rhs = 3 * Q + rem + nS + nB - 2 * nC                                                                                                                                       ;
        if (0 != rhs % 3) {
            flavour = ""                                                                                                                                                               ;
            return false                                                                                                                                                               ;
        }
        int nU = rhs / 3                                                                                                                                                               ;
        int nD = rem - nU                                                                                                                                                              ;
        if (nU < 0 || nD < 0) {
            flavour = ""                                                                                                                                                               ;
            return false                                                                                                                                                               ;
        }

        flavour = new string('u', nU) + new string('d', nD) + new string('s', nS) + new string('c', nC) + new string('b', nB)                                                          ;
        return 3 == flavour.Length                                                                                                                                                     ;
    }


    #endregion

    #region Forward classification and radial states
    public void RecomputeAll() {
        var raw = (null != flavourOrStepsInput) ? flavourOrStepsInput.text : "uud"                                                                                                     ;
        var parsed = InputParser.ParseFlavourOrSteps(raw)                                                                                                                              ;

        if (!parsed.IsComplete) {
            HasReturnedPosition       = false                                                                                                                                          ;
            HasReturnedEnergyInterval = false                                                                                                                                          ;
            _hasLamIntv               = false                                                                                                                                          ;
            _hasLast                  = false                                                                                                                                          ;
            CancelIntervalRequest()                                                                                                                                                    ;
            SpinAutoLocked               = false                                                                                                                                       ;
            SpinHalfAvailable            = SpinThreeHalfAvailable = false                                                                                                              ;
            SpinAvailabilityLabel        = "invalid or incomplete finite winding input"                                                                                                ;
            CurrentCompatiblePositions   = "none"                                                                                                                                      ;
            CurrentReturnedPositionLabel = "none"                                                                                                                                      ;
            CurrentDirectPositionLabel   = CurrentInheritedPositionLabel = "none"                                                                                                      ;
            CurrentL                     = 0                                                                                                                                           ;
            CurrentU                     = null                                                                                                                                        ;
            CurrentSector                = CurrentFiniteLayer = CurrentRegime = "invalid input"                                                                                        ;
            CurrentFlavour               = ""                                                                                                                                          ;
            CurrentStepA                 = CurrentStepB = CurrentStepC = 0                                                                                                             ;
            CurrentN1                    = CurrentN2 = CurrentN3 = CurrentN4 = CurrentN5 = 0                                                                                           ;
            CurrentReciprocalChargeH     = CurrentDistinctDepths = CurrentGroundSpinHalf = CurrentGroundSpinThreeHalf = 0                                                              ;
            if (null != outputText) {
                outputText.text = "Invalid finite input: " + parsed.ParseError                                                                                                         ;
            }
            StateRevision++                                                                                                                                                            ;
            return                                                                                                                                                                     ;
        }
        bool deriveQNow = !IsRadialScanMode                                                                                                                                            ;
        int Q                                                                                                                                                                          ;
        if (deriveQNow) {
            Q = ChargeFromStepVector(parsed.StepA, parsed.StepB, parsed.StepC)                                                                                                         ;
            if (null != chargeInput) {
                chargeInput.readOnly = true                                                                                                                                            ;
                chargeInput.SetTextWithoutNotify(Q.ToString(CultureInfo.InvariantCulture))                                                                                             ;
            }
            ResolveSpinAvailability(parsed, Q, true, false)                                                                                                                            ;
        }
        else {
            var qStr = (null != chargeInput) ? chargeInput.text : CurrentQ.ToString(CultureInfo.InvariantCulture)                                                                      ;
            Q = Math.Max(-1, Math.Min(2, ParseIntOrDefault(qStr, CurrentQ)))                                                                                                           ;
            if (null != chargeInput) {
                chargeInput.readOnly = false                                                                                                                                           ;
            }
        }
        CurrentQ                        = Q                                                                                                                                            ;
        double spin                     = ReadSpinFromDropdownOrDefault()                                                                                                              ;
        var bookkeeping                 = InputParser.BookkeepingOK(parsed, Q, spin)                                                                                                   ;
        ReturnedPositionResult position = ReturnedPositionRules.DeriveReturnedPosition(parsed, Q, spin)                                                                                ;
        PublishFiniteDiagnostics(parsed, position)                                                                                                                                     ;

        HasReturnedPosition       = bookkeeping.Ok && position.Ok                                                                                                                      ;
        CurrentL                  = position.L                                                                                                                                         ;
        CurrentU                  = position.U                                                                                                                                         ;
        _parsed                   = parsed                                                                                                                                             ;
        _bk                       = bookkeeping                                                                                                                                        ;
        _pos                      = position                                                                                                                                           ;
        _intv                     = default                                                                                                                                            ;
        _lastSpin                 = spin                                                                                                                                               ;
        _hasLast                  = true                                                                                                                                               ;
        HasReturnedEnergyInterval = false                                                                                                                                              ;
        _hasLamIntv               = false                                                                                                                                              ;

        UpdateProbeDiagnosticsOnly()                                                                                                                                                   ;
        SyncProbeUiFields()                                                                                                                                                            ;
        StateRevision++                                                                                                                                                                ;

        if (HasReturnedPosition) {
            SnapFiniteProbeBeforeInterval(position.L, position.U, Q)                                                                                                                   ;
            RequestInterval(position.L, position.U, Q, position.Sector)                                                                                                                ;
        }
        else CancelIntervalRequest()                                                                                                                                                   ;

        if (null != outputText) {
            outputText.text = RenderWithLiveProbe(parsed, Q, spin, bookkeeping, position, _intv)                                                                                       ;
        }
    }


    public void UpdateProbeDiagnosticsOnly() {
        double lam = CurrentLambda                                                                                                                                                     ;
        if (!double.IsFinite(lam) || lam < Register.LambdaMin || lam > Register.LambdaMax) {
            lam = null != lambdaProbeSlider ? lambdaProbeSlider.value : Register.Lambda0                                                                                               ;
        }

        CurrentLambda = lam                                                                                                                                                            ;
        CurrentPhi    = Register.SolvePhiAt(lam, CurrentQ)                                                                                                                             ;

        var s                            = Register.State(lam, CurrentPhi)                                                                                                             ;
        CurrentClosureDeviationMagnitude = s.ClosureDeviationMagnitude                                                                                                                 ;
        CurrentRDev                      = s.RDev                                                                                                                                      ;
        CurrentC                         = s.C                                                                                                                                         ;
        CurrentKappa                     = s.Kappa                                                                                                                                     ;
        CurrentStratum                   = Register.StratumFromKappa(CurrentKappa)                                                                                                     ;

        var e               = Register.Energies(lam, s.ClosureDeviationMagnitude, s.C)                                                                                                 ;
        CurrentETot         = e.ETot                                                                                                                                                   ;
        double previousTwin = CurrentLambdaTwin                                                                                                                                        ;
        CurrentLambdaTwin   = double.NaN                                                                                                                                               ;
        CurrentETotTwin     = double.NaN                                                                                                                                               ;
        if (HasReturnedPosition) {
            double lamTwin = Register.TwinLambdaForSameTotalEnergy(lam, CurrentQ, previousTwin)                                                                                        ;
            if (double.IsFinite(lamTwin) && lamTwin > Register.LambdaMin && lamTwin < Register.LambdaMax) {
                CurrentLambdaTwin = lamTwin                                                                                                                                            ;
                var s2            = Register.State(lamTwin, Register.SolvePhiAt(lamTwin, CurrentQ))                                                                                    ;
                CurrentETotTwin   = Register.Energies(lamTwin, s2.ClosureDeviationMagnitude, s2.C).ETot                                                                                ;
            }
        }
        ProbeRevision++                                                                                                                                                                ;
    }

    private void OnLambdaSliderChanged() {
        EnterRadialScanMode()                                                                                                                                                          ;
        if (null == lambdaProbeSlider) {
            return                                                                                                                                                                     ;
        }
        double v = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, lambdaProbeSlider.value))                                                                                 ;
        lambdaProbeSlider.SetValueWithoutNotify((float)v)                                                                                                                              ;

        if (radialProbeDrivesReturnedConfiguration && !_scanBusy) {
            ApplyRadialClassificationAtLambda(v)                                                                                                                                       ;
        }
        else
            SetProbeLambdaDirect(v)                                                                                                                                                    ;
    }
    public void QueueProbeLambdaFromUI(double requestedLambda) {
        EnterRadialScanMode()                                                                                                                                                          ;
        _uiE   = double.NaN                                                                                                                                                            ;
        _uiLam = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, requestedLambda))                                                                                           ;
    }

    public void QueueProbeEnergyFromUI(double targetMeV) {
        _uiLam = double.NaN                                                                                                                                                            ;
        _uiE   = targetMeV                                                                                                                                                             ;
    }

    public void SetProbeLambdaFromUI(double requestedLambda) {
        EnterRadialScanMode()                                                                                                                                                          ;
        double lam = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, requestedLambda))                                                                                       ;

        if (radialProbeDrivesReturnedConfiguration && !_scanBusy) {
            ApplyRadialClassificationAtLambda(lam)                                                                                                                                     ;
            return                                                                                                                                                                     ;
        }

        SetProbeLambdaDirect(lam)                                                                                                                                                      ;
    }

    private void SetProbeLambdaDirect(double lam) {
        lam = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, lam))                                                                                                          ;
        if (null != lambdaProbeSlider) {
            lambdaProbeSlider.SetValueWithoutNotify((float)lam)                                                                                                                        ;
        }
        CurrentLambda = lam                                                                                                                                                            ;
        UpdateProbeDiagnosticsOnly()                                                                                                                                                   ;
        SyncProbeUiFields()                                                                                                                                                            ;
        UpdateOutputFromCache()                                                                                                                                                        ;
    }

    private void ApplyRadialClassificationAtLambda(double lam) {
        lam = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, lam))                                                                                                          ;
        if (_radBusy) {
            _queueLam = lam                                                                                                                                                            ;
            return                                                                                                                                                                     ;
        }

        _radBusy = true                                                                                                                                                                ;
        try {
            ApplyRadialClassificationCore(lam)                                                                                                                                         ;
        }
        catch (Exception ex) {
            Debug.LogException(ex)                                                                                                                                                     ;
        }
        finally {
            _radBusy = false                                                                                                                                                           ;
            if (double.IsFinite(_queueLam)) {
                double next = _queueLam                                                                                                                                                ;
                _queueLam   = double.NaN                                                                                                                                               ;
                if (Math.Abs(next - CurrentLambda) > 1e-8) {
                    ApplyRadialClassificationAtLambda(next)                                                                                                                            ;
                }
            }
        }
    }

    private void ApplyRadialClassificationCore(double lam) {
        int q       = CurrentQ                                                                                                                                                         ;
        double spin = ReadSpinFromDropdownOrDefault()                                                                                                                                  ;
        var phi     = Register.SolvePhiAt(lam, q)                                                                                                                                      ;
        var state   = Register.State(lam, phi)                                                                                                                                         ;
        var energy  = Register.Energies(lam, state.ClosureDeviationMagnitude, state.C)                                                                                                 ;
        var pair    = Register.ComputeReturnedPositionPair(lam, q, CurrentLambdaTwin)                                                                                                  ;

        CurrentRadialScanL                        = pair.Lower.HasValue ? pair.Lower.Value.Stratum : 0                                                                                 ;
        CurrentRadialScanU                        = pair.Upper.HasValue ? pair.Upper.Value.Stratum : (int?)null                                                                        ;
        CurrentRadialScanVector                   = ""                                                                                                                                 ;
        CurrentRadialScanFlavour                  = ""                                                                                                                                 ;
        CurrentRadialScanHasMultipleFiniteReturns = false                                                                                                                              ;

        string gapReason           = ""                                                                                                                                                ;
        bool continuousReturn      = double.IsFinite(phi) && double.IsFinite(state.Kappa) && double.IsFinite(state.C)                                                                  ;
        int[] steps                = null                                                                                                                                              ;
        string displayFlavour      = ""                                                                                                                                                ;
        bool multipleFiniteReturns = false                                                                                                                                             ;
        bool mapped = continuousReturn && TryVectorFromReturnedPositions(pair, q, spin,
            out steps, out displayFlavour, out multipleFiniteReturns, out gapReason)                                                                                                   ;

        if (!mapped) {
            SpinAutoLocked        = false                                                                                                                                              ;
            SpinHalfAvailable     = SpinThreeHalfAvailable = true                                                                                                                      ;
            _spinKey              = ""                                                                                                                                                 ;
            SpinAvailabilityLabel = "scan selector — no finite vector at this λ"                                                                                                       ;
            if (null != spinDropdown) {
                spinDropdown.interactable = true                                                                                                                                       ;
            }
            if (IsRadialScanMode && null != flavourOrStepsInput) {
                flavourOrStepsInput.SetTextWithoutNotify("—")                                                                                                                          ;
            }
            CurrentRadialScanGap       = exposeRadialGaps                                                                                                                              ;
            CurrentRadialScanGapReason = gapReason                                                                                                                                     ;
            if (string.IsNullOrWhiteSpace(CurrentRadialScanGapReason)) {
                CurrentRadialScanGapReason = continuousReturn
                    ? "continuous row has no compatible finite configuration"
                    : "no continuous return in the radial domain"                                                                                                                      ;
            }

            CancelIntervalRequest()                                                                                                                                                    ;
            if (exposeRadialGaps) {
                PublishRadialGapDiagnostics(q, lam, state, energy, pair)                                                                                                               ;
            }

            if (null != lambdaProbeSlider) {
                lambdaProbeSlider.SetValueWithoutNotify((float)lam)                                                                                                                    ;
            }
            CurrentLambda                    = lam                                                                                                                                     ;
            CurrentPhi                       = phi                                                                                                                                     ;
            CurrentClosureDeviationMagnitude = state.ClosureDeviationMagnitude                                                                                                         ;
            CurrentRDev                      = state.RDev                                                                                                                              ;
            CurrentC                         = state.C                                                                                                                                 ;
            CurrentKappa                     = state.Kappa                                                                                                                             ;
            CurrentStratum                   = Register.StratumFromKappa(state.Kappa)                                                                                                  ;
            CurrentETot                      = energy.ETot                                                                                                                             ;
            CurrentLambdaTwin                = pair.TwinResolved ? pair.TwinLambda : double.NaN                                                                                        ;
            CurrentETotTwin                  = double.NaN                                                                                                                              ;
            if (double.IsFinite(CurrentLambdaTwin)) {
                var ts          = Register.State(CurrentLambdaTwin, Register.SolvePhiAt(CurrentLambdaTwin, q))                                                                         ;
                CurrentETotTwin = Register.Energies(CurrentLambdaTwin, ts.ClosureDeviationMagnitude, ts.C).ETot                                                                        ;
            }
            SyncProbeUiFields()                                                                                                                                                        ;
            UpdateOutputFromCache()                                                                                                                                                    ;
            StateRevision++                                                                                                                                                            ;
            ProbeRevision++                                                                                                                                                            ;
            return                                                                                                                                                                     ;
        }
        var returnedParsedForSpin = InputParser.ParseFlavourOrSteps(StepsToFlavour(steps[0], steps[1], steps[2]))                                                                      ;
        double spinBeforeAuto     = spin                                                                                                                                               ;
        ResolveSpinAvailability(returnedParsedForSpin, q, true, false)                                                                                                                 ;
        spin = ReadSpinFromDropdownOrDefault()                                                                                                                                         ;
        if (Math.Abs(spin - spinBeforeAuto) > 1e-9) {
            string remapReason = ""                                                                                                                                                    ;
            int[] remapped                                                                                                                                                             ;
            string remappedFlavour                                                                                                                                                     ;
            bool remappedMultiple                                                                                                                                                      ;
            if (TryVectorFromReturnedPositions(pair, q, spin,
                out remapped, out remappedFlavour, out remappedMultiple, out remapReason)) {
                steps                 = remapped                                                                                                                                       ;
                displayFlavour        = remappedFlavour                                                                                                                                ;
                multipleFiniteReturns = remappedMultiple                                                                                                                               ;
            }
        }

        bool sameFiniteReturn = !CurrentRadialScanGap &&
            CurrentStepA == steps[0] && CurrentStepB == steps[1] && CurrentStepC == steps[2] &&
            CurrentQ == q && Math.Abs(_lastSpin - spin) < 1e-9 &&
            string.Equals(CurrentBaryonPreset, "Radial scan", StringComparison.Ordinal)                                                                                                ;

        CurrentRadialScanGap                      = false                                                                                                                              ;
        CurrentRadialScanGapReason                = ""                                                                                                                                 ;
        CurrentRadialScanHasMultipleFiniteReturns = multipleFiniteReturns                                                                                                              ;
        CurrentRadialScanVector = $"({steps[0]},{steps[1]},{steps[2]})"                                                                                                                ;
        CurrentRadialScanFlavour = displayFlavour                                                                                                                                      ;
        if (sameFiniteReturn) {
            SetProbeLambdaDirect(lam)                                                                                                                                                  ;
            return                                                                                                                                                                     ;
        }
        CommitRadialFiniteReturn(lam, q, spin, steps, displayFlavour, multipleFiniteReturns, pair, phi, state, energy)                                                                 ;
    }

    private void CommitRadialFiniteReturn(double lam, int q, double spin, int[] steps, string displayFlavour, bool multipleFiniteReturns,
        Register.ReturnedPositionPairResult pair, double phi, Register.StateResult state, Register.EnergyResult energy) {
        if (null == steps || 3 != steps.Length) {
            return                                                                                                                                                                     ;
        }

        _scanBusy = true                                                                                                                                                               ;
        try {
            string concreteFlavour = StepsToFlavour(steps[0], steps[1], steps[2])                                                                                                      ;
            var parsed             = InputParser.ParseFlavourOrSteps(concreteFlavour)                                                                                                  ;
            var bookkeeping        = InputParser.BookkeepingOK(parsed, q, spin)                                                                                                        ;
            var returnedPosition   = ReturnedPositionRules.DeriveReturnedPosition(parsed, q, spin)                                                                                     ;
            int liveL              = pair.Lower.HasValue ? pair.Lower.Value.Stratum : returnedPosition.L                                                                               ;
            int? liveU             = pair.Upper.HasValue ? pair.Upper.Value.Stratum : (int?)null                                                                                       ;
            returnedPosition.L     = liveL                                                                                                                                             ;
            returnedPosition.U     = liveU                                                                                                                                             ;

            PublishFiniteDiagnostics(parsed, returnedPosition)                                                                                                                         ;
            CurrentL                                  = liveL                                                                                                                          ;
            CurrentU                                  = liveU                                                                                                                          ;
            CurrentQ                                  = q                                                                                                                              ;
            CurrentRadialScanGap                      = false                                                                                                                          ;
            CurrentRadialScanGapReason                = ""                                                                                                                             ;
            CurrentRadialScanHasMultipleFiniteReturns = multipleFiniteReturns                                                                                                          ;
            CurrentRadialScanVector = $"({steps[0]},{steps[1]},{steps[2]})"                                                                                                            ;
            CurrentRadialScanFlavour = displayFlavour                                                                                                                                  ;
            CurrentBaryonPreset      = "Radial scan"                                                                                                                                   ;
            CurrentFlavour           = multipleFiniteReturns && !string.IsNullOrWhiteSpace(displayFlavour) ? displayFlavour : concreteFlavour                                          ;

            if (null != flavourOrStepsInput) {
                flavourOrStepsInput.SetTextWithoutNotify(string.IsNullOrWhiteSpace(displayFlavour) ? concreteFlavour : displayFlavour)                                                 ;
            }
            if (null != chargeInput) {
                chargeInput.SetTextWithoutNotify(q.ToString(CultureInfo.InvariantCulture))                                                                                             ;
            }
            if (null != baryonDropdown) {
                baryonDropdown.SetValueWithoutNotify(0)                                                                                                                                ;
                baryonDropdown.RefreshShownValue()                                                                                                                                     ;
            }

            HasReturnedPosition       = bookkeeping.Ok && returnedPosition.Ok                                                                                                          ;
            HasReturnedEnergyInterval = false                                                                                                                                          ;
            _parsed                   = parsed                                                                                                                                         ;
            _bk                       = bookkeeping                                                                                                                                    ;
            _pos                      = returnedPosition                                                                                                                               ;
            _intv                     = default                                                                                                                                        ;
            _lastSpin                 = spin                                                                                                                                           ;
            _hasLast                  = true                                                                                                                                           ;
            _hasLamIntv               = false                                                                                                                                          ;

            if (null != lambdaProbeSlider) {
                lambdaProbeSlider.SetValueWithoutNotify((float)lam)                                                                                                                    ;
            }
            CurrentLambda                    = lam                                                                                                                                     ;
            CurrentPhi                       = phi                                                                                                                                     ;
            CurrentClosureDeviationMagnitude = state.ClosureDeviationMagnitude                                                                                                         ;
            CurrentRDev                      = state.RDev                                                                                                                              ;
            CurrentC                         = state.C                                                                                                                                 ;
            CurrentKappa                     = state.Kappa                                                                                                                             ;
            CurrentStratum                   = Register.StratumFromKappa(state.Kappa)                                                                                                  ;
            CurrentETot                      = energy.ETot                                                                                                                             ;
            CurrentLambdaTwin                = pair.TwinResolved ? pair.TwinLambda : double.NaN                                                                                        ;
            CurrentETotTwin                  = double.NaN                                                                                                                              ;
            if (double.IsFinite(CurrentLambdaTwin)) {
                var ts          = Register.State(CurrentLambdaTwin, Register.SolvePhiAt(CurrentLambdaTwin, q))                                                                         ;
                CurrentETotTwin = Register.Energies(CurrentLambdaTwin, ts.ClosureDeviationMagnitude, ts.C).ETot                                                                        ;
            }

            SyncProbeUiFields()                                                                                                                                                        ;
            StateRevision++                                                                                                                                                            ;
            ProbeRevision++                                                                                                                                                            ;
            if (HasReturnedPosition) {
                RequestInterval(CurrentL, CurrentU, q, returnedPosition.Sector)                                                                                                        ;
            }
            else CancelIntervalRequest()                                                                                                                                               ;
            if (null != outputText) {
                outputText.text = RenderWithLiveProbe(parsed, q, spin, bookkeeping, returnedPosition, _intv)                                                                           ;
            }
        }
        finally {
            _scanBusy = false                                                                                                                                                          ;
        }
    }


    private void CancelIntervalRequest() {
        _intGen++                                                                                                                                                                      ;
        _intTask                  = null                                                                                                                                               ;
        IntervalPending           = false                                                                                                                                              ;
        HasReturnedEnergyInterval = false                                                                                                                                              ;
        _intv                     = default                                                                                                                                            ;
        _hasLamIntv               = false                                                                                                                                              ;
    }

    private void RequestInterval(int L, int? U, int q, string sector) {
        _intGen++                                                                                                                                                                      ;
        int generation  = _intGen                                                                                                                                                      ;
        IntervalPending = true                                                                                                                                                         ;

        if (Register.TryGetCachedReturnedEnergyInterval(L, U, q, sector, out Register.ReturnedEnergyIntervalResult cached)) {
            IntervalPending = false                                                                                                                                                    ;
            ApplyReturnedEnergyIntervalResult(cached)                                                                                                                                  ;
            return                                                                                                                                                                     ;
        }

        _intTask = Register.ScanReturnedEnergyIntervalAsync(L, U, q, sector)
            .ContinueWith(t => new IntervalCompletion(generation, t.Result))                                                                                                           ;
    }

    private void ApplyReturnedEnergyIntervalResult(Register.ReturnedEnergyIntervalResult interval) {
        _intv                     = interval                                                                                                                                           ;
        HasReturnedEnergyInterval = interval.Ok                                                                                                                                        ;
        IntervalPending           = false                                                                                                                                              ;

        if (interval.Ok) {
            _hasLamIntv = true                                                                                                                                                         ;
        }
        else {
            _hasLamIntv = false                                                                                                                                                        ;
        }

        if (interval.Ok && !IsRadialScanMode) {
            ApplyFiniteIntervalProbe(interval)                                                                                                                                         ;
        }

        if (null != outputText && _hasLast) {
            outputText.text = RenderWithLiveProbe(_parsed, CurrentQ, _lastSpin, _bk, _pos, _intv)                                                                                      ;
        }
        StateRevision++                                                                                                                                                                ;
    }

    private void SnapFiniteProbeBeforeInterval(int L, int? U, int q) {
        if (IsRadialScanMode) {
            return                                                                                                                                                                     ;
        }
        if (!Register.TryGetExactInterval(L, U, q, out Register.ExactIntervalInfo row)) {
            return                                                                                                                                                                     ;
        }

        double targetEnergy = useObservedMassAsFiniteProbe && double.IsFinite(_presetMeV)
            ? _presetMeV
            : 0.5 * (row.EMin + row.EMax)                                                                                                                                              ;

        if (!Register.TrySolveLambdaForTotalEnergy(L, U, q, targetEnergy, out double lambda, out _)) {
            targetEnergy = 0.5 * (row.EMin + row.EMax)                                                                                                                                 ;
            if (!Register.TrySolveLambdaForTotalEnergy(L, U, q, targetEnergy, out lambda, out _)) {
                return                                                                                                                                                                 ;
            }
        }

        SetFiniteProbeLambda(lambda)                                                                                                                                                   ;
    }

    private void ApplyFiniteIntervalProbe(Register.ReturnedEnergyIntervalResult interval) {
        double lambda = double.NaN                                                                                                                                                     ;

        if (useObservedMassAsFiniteProbe && double.IsFinite(_presetMeV)) {
            Register.TrySolveLambdaForTotalEnergy(
                CurrentL,
                CurrentU,
                CurrentQ,
                _presetMeV,
                out lambda,
                out _)                                                                                                                                                                 ;
        }

        if (!double.IsFinite(lambda)) {
            double midpointEnergy = 0.5 * (interval.EMin + interval.EMax)                                                                                                              ;
            Register.TrySolveLambdaForTotalEnergy(
                CurrentL,
                CurrentU,
                CurrentQ,
                midpointEnergy,
                out lambda,
                out _)                                                                                                                                                                 ;
        }

        if (!double.IsFinite(lambda)) {
            lambda = interval.ProbeLambda                                                                                                                                              ;
        }

        SetFiniteProbeLambda(lambda)                                                                                                                                                   ;
    }

    private void SetFiniteProbeLambda(double lambda) {
        if (!double.IsFinite(lambda)) {
            return                                                                                                                                                                     ;
        }
        double lam    = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, lambda))                                                                                             ;
        CurrentLambda = lam                                                                                                                                                            ;
        if (null != lambdaProbeSlider) {
            lambdaProbeSlider.SetValueWithoutNotify((float)lam)                                                                                                                        ;
        }
        UpdateProbeDiagnosticsOnly()                                                                                                                                                   ;
        SyncProbeUiFields()                                                                                                                                                            ;
    }


    private void PublishRadialGapDiagnostics(int q, double lam, Register.StateResult state, Register.EnergyResult energy, Register.ReturnedPositionPairResult pair) {
        CurrentStepA                  = CurrentStepB = CurrentStepC = 0                                                                                                                ;
        CurrentN1                     = CurrentN2 = CurrentN3 = CurrentN4 = CurrentN5 = 0                                                                                              ;
        CurrentP_A                    = CurrentP_B = CurrentP_C = 0                                                                                                                    ;
        CurrentChiA                   = CurrentChiB = CurrentChiC = 0.0                                                                                                                ;
        CurrentRouteA                 = CurrentRouteB = CurrentRouteC = "—"                                                                                                            ;
        CurrentLandingA               = CurrentLandingB = CurrentLandingC = "—"                                                                                                        ;
        CurrentRoleA                  = CurrentRoleB = CurrentRoleC = "unavailable"                                                                                                    ;
        CurrentFlavour                = "—"                                                                                                                                            ;
        CurrentSector                 = "radial gap"                                                                                                                                   ;
        CurrentFiniteLayer            = "unavailable radial interval"                                                                                                                  ;
        CurrentRegime                 = CurrentRadialScanGapReason                                                                                                                     ;
        CurrentCompatiblePositions    = "none"                                                                                                                                         ;
        CurrentReturnedPositionLabel  = "none"                                                                                                                                         ;
        CurrentDirectPositionLabel    = "none"                                                                                                                                         ;
        CurrentInheritedPositionLabel = "∅ · empty upper recovery"                                                                                                                     ;
        CurrentL                      = pair.Lower.HasValue ? pair.Lower.Value.Stratum : 0                                                                                             ;
        CurrentU                      = pair.Upper.HasValue ? pair.Upper.Value.Stratum : (int?)null                                                                                    ;
        HasReturnedPosition           = false                                                                                                                                          ;
        HasReturnedEnergyInterval     = false                                                                                                                                          ;
        _hasLamIntv                   = false                                                                                                                                          ;
        _intv                         = default                                                                                                                                        ;
    }

    private static bool TryVectorFromReturnedPositions(Register.ReturnedPositionPairResult pair, int q, double spin,
        out int[] steps, out string displayFlavour, out bool multipleFiniteReturns, out string reason) {
        steps                 = null                                                                                                                                                   ;
        displayFlavour        = ""                                                                                                                                                     ;
        multipleFiniteReturns = false                                                                                                                                                  ;
        reason                = ""                                                                                                                                                     ;

        int? targetL = pair.Lower.HasValue ? pair.Lower.Value.Stratum : (int?)null                                                                                                     ;
        int? targetU = pair.Upper.HasValue ? pair.Upper.Value.Stratum : (int?)null                                                                                                     ;
        if (!targetL.HasValue) {
            reason = "no lower-branch return"                                                                                                                                          ;
            return false                                                                                                                                                               ;
        }

        var grouped = new SortedDictionary<string, int[]>(StringComparer.Ordinal)                                                                                                      ;
        for (int a = 1; a <= 5; a++)
        for (int b = 1; b <= 5; b++)
        for (int c = 1; c <= 5; c++) {
            if (ChargeFromStepVector(a, b, c) != q) {
                continue                                                                                                                                                               ;
            }

            var parsed = new InputParser.ParsedInput {
                HasStepVector = true,
                StepA = a,
                StepB = b,
                StepC = c,
                StepCount = 3
            }                                                                                                                                                                          ;
            if (!InputParser.BookkeepingOK(parsed, q, spin).Ok) {
                continue                                                                                                                                                               ;
            }

            ReturnedPositionResult position = ReturnedPositionRules.DeriveReturnedPosition(parsed, q, spin)                                                                            ;
            if (!position.Ok || position.L != targetL.Value || position.U != targetU) {
                continue                                                                                                                                                               ;
            }

            int[] canonical = { a, b, c }                                                                                                                                              ;
            Array.Sort(canonical)                                                                                                                                                      ;
            string key = $"{canonical[0]},{canonical[1]},{canonical[2]}"                                                                                                               ;
            if (!grouped.ContainsKey(key)) {
                grouped.Add(key, canonical)                                                                                                                                            ;
            }
        }

        if (0 == grouped.Count) {
            reason = "continuous row has no compatible finite configuration"                                                                                                           ;
            return false                                                                                                                                                               ;
        }

        steps     = grouped.First().Value                                                                                                                                              ;
        var names = new List<string>(grouped.Count)                                                                                                                                    ;
        foreach (int[] candidate in grouped.Values) {
            names.Add(StepsToFlavour(candidate[0], candidate[1], candidate[2]))                                                                                                        ;
        }

        displayFlavour        = string.Join(" / ", names)                                                                                                                              ;
        multipleFiniteReturns = grouped.Count > 1                                                                                                                                      ;
        return true                                                                                                                                                                    ;
    }

    public readonly struct RadialReturnSnapshot {
        public readonly bool Available                                                                                                                                                 ;
        public readonly bool ContinuousReturn                                                                                                                                          ;
        public readonly string Vector                                                                                                                                                  ;
        public readonly string Flavour                                                                                                                                                 ;
        public readonly string Reason                                                                                                                                                  ;
        public readonly int? LowerPosition                                                                                                                                             ;
        public readonly int? UpperPosition                                                                                                                                             ;
        public readonly int CurrentStratum                                                                                                                                             ;
        public readonly double Coherence                                                                                                                                               ;
        public readonly double ETot                                                                                                                                                    ;
        public readonly bool MultipleFiniteReturns                                                                                                                                     ;

        public RadialReturnSnapshot(bool available, bool continuousReturn, string vector, string flavour, string reason,
            int? lowerPosition, int? upperPosition, int currentStratum, double coherence, double eTot, bool multipleFiniteReturns) {
            Available = available; ContinuousReturn = continuousReturn; Vector = vector ?? ""; Flavour = flavour ?? ""; Reason = reason ?? "";
            LowerPosition = lowerPosition; UpperPosition = upperPosition; CurrentStratum = currentStratum; Coherence = coherence; ETot = eTot; MultipleFiniteReturns = multipleFiniteReturns;
        }
    }
    public RadialReturnSnapshot EvaluateRadialReturn(double requestedLambda) {
        double lam                 = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, requestedLambda))                                                                       ;
        int q                      = CurrentQ                                                                                                                                          ;
        double spin                = ReadSpinFromDropdownOrDefault()                                                                                                                   ;
        var phi                    = Register.SolvePhiAt(lam, q)                                                                                                                       ;
        var state                  = Register.State(lam, phi)                                                                                                                          ;
        var energy                 = Register.Energies(lam, state.ClosureDeviationMagnitude, state.C)                                                                                  ;
        var pair                   = Register.ComputeReturnedPositionPair(lam, q)                                                                                                      ;
        bool continuousReturn      = double.IsFinite(phi) && double.IsFinite(state.Kappa) && double.IsFinite(state.C)                                                                  ;
        string reason              = continuousReturn ? "" : "no continuous return in the radial domain"                                                                               ;
        int[] steps                = null                                                                                                                                              ;
        string displayFlavour      = ""                                                                                                                                                ;
        bool multipleFiniteReturns = false                                                                                                                                             ;
        bool ok = continuousReturn && TryVectorFromReturnedPositions(pair, q, spin,
            out steps, out displayFlavour, out multipleFiniteReturns, out reason)                                                                                                      ;
        string vector = ok ? $"({steps[0]},{steps[1]},{steps[2]})" : ""                                                                                                                ;
        return new RadialReturnSnapshot(ok, continuousReturn, vector, ok ? displayFlavour : "", reason,
            pair.Lower.HasValue ? pair.Lower.Value.Stratum : (int?)null,
            pair.Upper.HasValue ? pair.Upper.Value.Stratum : (int?)null,
            Register.StratumFromKappa(state.Kappa), state.C, energy.ETot, ok && multipleFiniteReturns)                                                                                 ;
    }


    public void SetProbeEnergyFromUI(double targetMeV) {
        if (!_hasLamIntv || !HasReturnedPosition) {
            return                                                                                                                                                                     ;
        }
        if (!Register.TrySolveLambdaForTotalEnergy(CurrentL, CurrentU, CurrentQ, targetMeV, out double lambda, out _)) {
            return                                                                                                                                                                     ;
        }

        SetFiniteProbeLambda(lambda)                                                                                                                                                   ;
        UpdateOutputFromCache()                                                                                                                                                        ;
    }

    private void OnLambdaInputEdited() {
        if (null == lambdaProbeInput) {
            return                                                                                                                                                                     ;
        }
        if (!double.TryParse(lambdaProbeInput.text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lam)) {
            return                                                                                                                                                                     ;
        }

        lam = Math.Max(Register.LambdaMin, Math.Min(Register.LambdaMax, lam))                                                                                                          ;

        if (null != lambdaProbeSlider) {
            lambdaProbeSlider.SetValueWithoutNotify((float)lam)                                                                                                                        ;
        }

        SetProbeLambdaFromUI(lam)                                                                                                                                                      ;
    }

    private void OnEnergyInputEdited() {
        if (null == energyProbeInput) {
            return                                                                                                                                                                     ;
        }
        if (!_hasLamIntv) {
            return                                                                                                                                                                     ;
        }

        if (!double.TryParse(energyProbeInput.text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var targetMeV)) {
            return                                                                                                                                                                     ;
        }

        SetProbeEnergyFromUI(targetMeV)                                                                                                                                                ;
    }

    private void SyncProbeUiFields() {
        if (null != lambdaProbeInput) {
            lambdaProbeInput.SetTextWithoutNotify(CurrentLambda.ToString("F6", CultureInfo.InvariantCulture))                                                                          ;
        }

        if (null != lambdaTwinReadout) {
            string t = double.IsFinite(CurrentLambdaTwin)
                ? CurrentLambdaTwin.ToString("F6", CultureInfo.InvariantCulture)
                : ""                                                                                                                                                                   ;
            lambdaTwinReadout.SetTextWithoutNotify(t)                                                                                                                                  ;
        }

        if (null != energyProbeInput) {
            energyProbeInput.SetTextWithoutNotify(CurrentETot.ToString("F6", CultureInfo.InvariantCulture))                                                                            ;
        }

        if (null != energyTwinReadout) {
            string t = double.IsFinite(CurrentETotTwin)
                ? CurrentETotTwin.ToString("F6", CultureInfo.InvariantCulture)
                : ""                                                                                                                                                                   ;
            energyTwinReadout.SetTextWithoutNotify(t)                                                                                                                                  ;
        }
    }

    #endregion

    #region Scientific readouts and diagnostics
    private void UpdateOutputFromCache() {
        if (!_hasLast) {
            return                                                                                                                                                                     ;
        }
        if (null == outputText) {
            return                                                                                                                                                                     ;
        }
        outputText.text = RenderWithLiveProbe(_parsed, CurrentQ, _lastSpin, _bk, _pos, _intv)                                                                                          ;
    }


    private string RenderWithLiveProbe(
        InputParser.ParsedInput parsed,
        int Q,
        double spin,
        InputParser.CheckResult bookkeeping,
        ReturnedPositionResult position,
        Register.ReturnedEnergyIntervalResult interval) {
        const bool useRichText = true                                                                                                                                                  ;

        string C(string hex, string s) => useRichText ? $"<color={hex}>{s}</color>" : s                                                                                                ;
        string B(string s) => useRichText ? $"<b>{s}</b>" : s                                                                                                                          ;
        string I(string s) => useRichText ? $"<i>{s}</i>" : s                                                                                                                          ;

        string Title(string s) => C("#C9A7FF", B(s))                                                                                                                                   ;
        string Sub(string s) => C("#BFA0FF", s)                                                                                                                                        ;
        string Dim(string s) => C("#9AA3B2", s)                                                                                                                                        ;
        string Body(string s) => C("#E7EAF0", s)                                                                                                                                       ;
        string Bad(string s) => C("#FF6B6B", s)                                                                                                                                        ;

        string Label(string s) => C("#5EDDD1", s.PadRight(12))                                                                                                                         ;
        string FractionText(double x) => x > 0 ? "+2/3" : "-1/3"                                                                                                                       ;

        string F9(double x) => double.IsFinite(x) ? x.ToString("F9") : "--"                                                                                                            ;
        string F6(double x) => double.IsFinite(x) ? x.ToString("F6") : "--"                                                                                                            ;
        string F4(double x) => double.IsFinite(x) ? x.ToString("F4") : "--"                                                                                                            ;

        var sb = new System.Text.StringBuilder(1700)                                                                                                                                   ;
        sb.AppendLine(Title("Inputs"))                                                                                                                                                 ;
        sb.AppendLine($"{Label("Raw")}{Body(parsed.Raw)}")                                                                                                                             ;

        string derivedFromSteps = StepsToFlavour(parsed.StepA, parsed.StepB, parsed.StepC)                                                                                             ;
        if (parsed.HasFlavourLetters) {
            sb.AppendLine($"{Label("Flavour")}{Body(parsed.FlavourSanitised)}   " +
                          Dim($"(u:{parsed.NU} d:{parsed.ND} s:{parsed.NS} c:{parsed.NC} b:{parsed.NB})"))                                                                             ;
        }
        else {
            sb.AppendLine($"{Label("Flavour")}{Body(derivedFromSteps)}   " + Dim("derived from steps"))                                                                                ;
        }

        sb.AppendLine($"{Label("Steps")}{Body($"({parsed.StepA},{parsed.StepB},{parsed.StepC})")}   " + Dim("digits 1–5"))                                                             ;
        string chargeMode = "external charge tier"                                                                                                                                     ;
        if (IsRadialScanMode) {
            chargeMode = "radial scan constraint"                                                                                                                                      ;
        }
        else {
            chargeMode = "returned by Q=n1+n4−1"                                                                                                                                       ;
        }
        sb.AppendLine($"{Label("Charge")}{Body($"Q = {Q}")}   " + Dim(chargeMode))                                                                                                     ;
        sb.AppendLine($"{Label("Spin")}{Body(System.Math.Abs(spin - 1.5) < 1e-9 ? "3/2" : "1/2")}   " + Dim("closure tier selector"))                                                  ;
        sb.AppendLine($"{Label("Preset")}{Body(CurrentBaryonPreset)}   " + Dim("catalogue overlay only"))                                                                              ;
        sb.AppendLine()                                                                                                                                                                ;

        sb.AppendLine(Title("Finite return"))                                                                                                                                          ;
        sb.AppendLine($"{Label("A route")}{Body(CurrentRouteA)}   " + Dim($"{CurrentRoleA}; chi={CurrentChiA:+0.###;-0.###}"))                                                         ;
        sb.AppendLine($"{Label("B route")}{Body(CurrentRouteB)}   " + Dim($"{CurrentRoleB}; chi={CurrentChiB:+0.###;-0.###}"))                                                         ;
        sb.AppendLine($"{Label("C route")}{Body(CurrentRouteC)}   " + Dim($"{CurrentRoleC}; chi={CurrentChiC:+0.###;-0.###}"))                                                         ;
        sb.AppendLine($"{Label("p")}{Body($"({CurrentP_A},{CurrentP_B},{CurrentP_C})")}   " +
                      Dim($"chi=({FractionText(CurrentChiA)},{FractionText(CurrentChiB)},{FractionText(CurrentChiC)})"))                                                               ;
        sb.AppendLine($"{Label("n1..n5")}{Body($"({CurrentN1},{CurrentN2},{CurrentN3},{CurrentN4},{CurrentN5})")}   " + Dim($"Q=n1+n4-1={Q}"))                                         ;
        sb.AppendLine($"{Label("H")}{Body(CurrentReciprocalChargeH.ToString())}   " + Dim("exact reciprocal–charge integer, Theorem 9.20; unordered content only"))                    ;
        sb.AppendLine($"{Label("Ndisp")}{Body(CurrentDistinctDepths.ToString())}   " + Dim($"ground-state correspondence: {CurrentGroundSpinHalf} × J=1/2, {CurrentGroundSpinThreeHalf} × J=3/2"));
        sb.AppendLine($"{Label("Layer")}{Body(CurrentFiniteLayer)}   " + Dim(CurrentRegime))                                                                                           ;
        sb.AppendLine($"{Label("Compatible")}{Body(CurrentCompatiblePositions)}   " + Dim("compatible classifier cells"))                                                              ;
        sb.AppendLine()                                                                                                                                                                ;
        if (!bookkeeping.Ok) {
            sb.AppendLine(Title("Status"))                                                                                                                                             ;
            sb.AppendLine(Bad("Input fails bookkeeping."))                                                                                                                             ;
            sb.AppendLine(Body(bookkeeping.Reason))                                                                                                                                    ;
            return sb.ToString()                                                                                                                                                       ;
        }

        if (!position.Ok) {
            sb.AppendLine(Title("Status"))                                                                                                                                             ;
            sb.AppendLine(Bad("No returned classifier cell is available."))                                                                                                            ;
            sb.AppendLine(Body(position.Reason))                                                                                                                                       ;
            return sb.ToString()                                                                                                                                                       ;
        }
        sb.AppendLine(Title("Returned cell"))                                                                                                                                          ;
        sb.AppendLine($"{Label("Sector")}{Body(position.Sector)}")                                                                                                                     ;

        if (position.U.HasValue)
            sb.AppendLine($"{Label("Returned")}{Body($"⟨L,U⟩ = ⟨{position.L},{position.U.Value}⟩")}")                                                                                  ;
        else
            sb.AppendLine($"{Label("Returned")}{Body($"⟨L,U⟩ = ⟨{position.L},∅⟩")}   " + Dim("empty upper recovery: no bounded opposite-side root"))                                   ;

        if (!string.IsNullOrWhiteSpace(position.Comment))
            sb.AppendLine($"{Label("Rule note")}{Body(position.Comment)}")                                                                                                             ;

        sb.AppendLine()                                                                                                                                                                ;
        if (!interval.Ok) {
            sb.AppendLine(Title("Status"))                                                                                                                                             ;
            sb.AppendLine(Bad("No returned energy interval in the admitted radial domain."))                                                                                           ;
            sb.AppendLine(Body("No returned branch satisfies the cell and admitted radial-domain conditions simultaneously."))                                                         ;
            return sb.ToString()                                                                                                                                                       ;
        }

        sb.AppendLine(Title("Returned energy interval"))                                                                                                                               ;
        sb.AppendLine($"{Label("λ interval")}{Body($"[{F9(interval.LambdaMin)}, {F9(interval.LambdaMax)}]")}   " +
                      Dim("returned radial support for this cell"))                                                                                                                    ;
        sb.AppendLine($"{Label("I_E")}{Body($"[{F6(interval.EMin)}, {F6(interval.EMax)}] MeV")}   " +
                      Dim("returned cell energy support"))                                                                                                                             ;
        sb.AppendLine()                                                                                                                                                                ;
        sb.AppendLine(Title("Live probe"))                                                                                                                                             ;
        sb.AppendLine(Dim(useObservedMassAsFiniteProbe && double.IsFinite(_presetMeV)
            ? "OBSERVATION-CONDITIONED INVERSE PROBE: the catalogue mass selects λ here; it did not determine the forward cell or band."
            : "CALCULATED BAND PROBE: initially its midpoint, or the selected user probe; no observed mass used for the forward result."))                                             ;
        sb.AppendLine(Dim("Point evaluation at the current (λ, φ): closure deviation, radial deviation, total asymmetric departure, coherence, and E_tot."))                           ;
        sb.AppendLine()                                                                                                                                                                ;

        sb.AppendLine($"{Label("λ_probe")}{Body($"{F9(CurrentLambda)}")}")                                                                                                             ;

        if (double.IsFinite(CurrentLambdaTwin))
            sb.AppendLine($"{Label("λ_twin")}{Body($"{F9(CurrentLambdaTwin)}")}   " + Dim("same E_tot on opposite side of λ0"))                                                        ;

        sb.AppendLine($"{Label("φ")}{Body($"{F9(CurrentPhi)} rad")}   " + Dim("closure reference is 2π"))                                                                              ;
        double cDev = (CurrentPhi - Register.TAU) / Register.TAU                                                                                                                       ;

        double closureDeviationMagnitude = System.Math.Abs(cDev)                                                                                                                       ;
        double epsilonMin                = Register.EPSILON_MIN                                                                                                                        ;

        sb.AppendLine($"{Label("c_dev")}{Body(F9(cDev))}   " + Dim("signed closure deviation share (φ−2π)/2π"))                                                                        ;
        sb.AppendLine($"{Label("|c_dev|")}{Body(F9(closureDeviationMagnitude))}   " + Dim("local magnitude of closure deviation"))                                                     ;
        if (double.IsFinite(CurrentClosureDeviationMagnitude) && System.Math.Abs(CurrentClosureDeviationMagnitude - closureDeviationMagnitude) > 1e-8)
            sb.AppendLine($"{Label("|c_dev| chk")}{Dim("probe mismatch: stored closure-deviation magnitude differs from |c_dev| (check State(...) definition).")}")                    ;

        sb.AppendLine($"{Label("ε_min")}{Body(F9(epsilonMin))}   " + Dim("minimum non-zero closure departure 1/6"))                                                                    ;

        sb.AppendLine($"{Label("r_dev")}{Body(F9(CurrentRDev))}   " + Dim("centred radial deviation share (lambda-λ0)/λ0"))                                                            ;

        sb.AppendLine($"{Label("C")}{Body(F9(CurrentC))}   " + Dim("coherence retention C = exp(−κ)"))                                                                                 ;
        sb.AppendLine($"{Label("kappa")}{Body(F9(CurrentKappa))}   " + Dim("total asymmetric departure κ = c_dev² + r_dev²"))                                                          ;

        sb.AppendLine($"{Label("Stratum")}{Body(CurrentStratum.ToString())}   " + Dim("nearest returned stratum centre from κ"))                                                       ;

        sb.AppendLine($"{Label("E_tot")}{Body($"{F4(CurrentETot)} MeV")}   " + Dim("rest-energy output at the probe point"))                                                           ;

        if (double.IsFinite(CurrentETotTwin))
            sb.AppendLine($"{Label("E_tot twin")}{Body($"{F4(CurrentETotTwin)} MeV")}   " + Dim("opposite-side companion output"))                                                     ;

        return sb.ToString()                                                                                                                                                           ;
    }


    private static int ParseIntOrDefault(string s, int dflt) {
        if (int.TryParse((s ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v)) {
            return v                                                                                                                                                                   ;
        }
        return dflt                                                                                                                                                                    ;
    }

    private static string StepsToFlavour(int a, int b, int c) {
        char Map(int v) {
            if (v < 1 || v > 5) {
                throw new ArgumentOutOfRangeException(nameof(v))                                                                                                                       ;
            }
            switch (v) {
                case 1: return 'u'                                                                                                                                                     ;
                case 2: return 'd'                                                                                                                                                     ;
                case 3: return 's'                                                                                                                                                     ;
                case 4: return 'c'                                                                                                                                                     ;
                case 5: return 'b'                                                                                                                                                     ;
                default: return 'u'                                                                                                                                                    ;
            }
        }
        return new string(new[] { Map(a), Map(b), Map(c) })                                                                                                                            ;
    }

    private double ReadSpinFromDropdownOrDefault() {
        if (null == spinDropdown || null == spinDropdown.options || 0 == spinDropdown.options.Count) {
            return 0.5                                                                                                                                                                 ;
        }

        string t = (spinDropdown.options[spinDropdown.value].text ?? "").Trim()                                                                                                        ;
        if (t.Contains("/")) {
            var parts = t.Split('/')                                                                                                                                                   ;
            if (2 == parts.Length &&
                double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var a) &&
                double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var b) &&
                Math.Abs(b) > 1e-12) {
                t = (a / b).ToString(CultureInfo.InvariantCulture)                                                                                                                     ;
            }
        }

        if (double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var n)) {
            if (Math.Abs(n - 0.5) < 1e-9 || Math.Abs(n - 1.0) < 1e-9) {
                return 0.5                                                                                                                                                             ;
            }
            if (Math.Abs(n - 1.5) < 1e-9 || Math.Abs(n - 3.0) < 1e-9) {
                return 1.5                                                                                                                                                             ;
            }
        }
        return 0.5                                                                                                                                                                     ;
    }

    #endregion
}


#endregion

#region Stratum calculations and returned intervals
public partial class OmnisyndeticBaryonCalculator
{


    public static class Register
    {

        public const double PI                    = Math.PI                                                                                                                            ;
        public const double TAU                   = 2.0 * Math.PI                                                                                                                      ;
        public static readonly double LambdaMin   = Math.Sqrt(2.0) - 1.0                                                                                                               ;
        public static readonly double LambdaMax   = 1.0                                                                                                                                ;
        public static readonly double Lambda0     = 1.0 / Math.Sqrt(2.0)                                                                                                               ;
        public static readonly double EPSILON_MIN = 1.0 / 6.0                                                                                                                          ;
        public static readonly double KAPPA_MIN   = EPSILON_MIN * EPSILON_MIN                                                                                                          ;
        public static readonly double S_DEP       = 5.0 * Math.PI / 3.0                                                                                                                ;
        public static readonly double THETA_DEP   = 5.0 * Math.PI / 3.0                                                                                                                ;
        public static readonly double NDM         = S_DEP * THETA_DEP                                                                                                                  ;
        public static readonly double NDS         = 20.0 * PI * PI                                                                                                                     ;
        public static readonly double M0G         = PI * NDS * NDS / Lambda0                                                                                                           ;

        public static readonly double L_STAR          = 1.0                                                                                                                            ;
        public static readonly double U0              = 1.0                                                                                                                            ;
        public static readonly double UE              = U0 / L_STAR                                                                                                                    ;
        public const int VisualIntervalSamplesDefault = 181                                                                                                                            ;
        private const double ROOT_TOL                 = 2e-14                                                                                                                          ;
        private const double UNIQUE_TOL               = 2e-13                                                                                                                          ;
        private const int ROOT_MAX_IT                 = 120                                                                                                                            ;

        private static readonly double[] RETURNED_STRATUM_MEASURES = {
            1.0,
            2.0 * PI / 3.0,
            PI,
            4.0 * PI / 3.0,
            3.0 * PI / 2.0,
            2.0 * PI,
            2.0 * PI * (1.0 + 1.0 / Math.E)
        }                                                                                                                                                                              ;

        private static readonly double[] STRATUM_CENTRES = BuildStratumCentres()                                                                                                       ;

        public static double GetStratumMeasure(int stratum)
        {
            if (stratum < 1 || stratum > RETURNED_STRATUM_MEASURES.Length) {
                throw new ArgumentOutOfRangeException(nameof(stratum))                                                                                                                 ;
            }
            return RETURNED_STRATUM_MEASURES[stratum - 1]                                                                                                                              ;
        }

        public static double GetStratumCentre(int stratum)
        {
            if (stratum < 1 || stratum > STRATUM_CENTRES.Length) {
                throw new ArgumentOutOfRangeException(nameof(stratum))                                                                                                                 ;
            }
            return STRATUM_CENTRES[stratum - 1]                                                                                                                                        ;
        }

        private static readonly double[] STRATUM_BOUNDARIES = BuildStratumBoundaries()                                                                                                 ;

        private static double[] BuildStratumCentres()
        {
            var centres = new double[RETURNED_STRATUM_MEASURES.Length]                                                                                                                 ;
            for (int i = 0; i < centres.Length; i++) {
                centres[i] = Math.Sqrt(RETURNED_STRATUM_MEASURES[i]) / NDM                                                                                                             ;
            }
            return centres                                                                                                                                                             ;
        }

        private static double[] BuildStratumBoundaries()
        {
            var boundaries = new double[STRATUM_CENTRES.Length - 1]                                                                                                                    ;
            for (int i = 0; i < boundaries.Length; i++) {
                boundaries[i] = 0.5 * (STRATUM_CENTRES[i] + STRATUM_CENTRES[i + 1])                                                                                                    ;
            }
            return boundaries                                                                                                                                                          ;
        }


        private readonly struct LambdaKey : IEquatable<LambdaKey>
        {
            public readonly long Bits                                                                                                                                                  ;
            public readonly int Q                                                                                                                                                      ;
            public LambdaKey(double lambda, int q) { Bits = BitConverter.DoubleToInt64Bits(lambda); Q = q; }
            public bool Equals(LambdaKey other) => Bits == other.Bits && Q == other.Q                                                                                                  ;
            public override bool Equals(object obj) => obj is LambdaKey other && Equals(other)                                                                                         ;
            public override int GetHashCode() => unchecked(((int)Bits * 397) ^ (int)(Bits >> 32) ^ Q)                                                                                  ;
        }

        private readonly struct IntervalKey : IEquatable<IntervalKey>
        {
            public readonly int L, U, Q                                                                                                                                                ;
            public readonly string Sector                                                                                                                                              ;
            public IntervalKey(int l, int? u, int q, string sector) { L = l; U = u ?? int.MinValue; Q = q; Sector = sector ?? string.Empty; }
            public bool Equals(IntervalKey other) => L == other.L && U == other.U && Q == other.Q && string.Equals(Sector, other.Sector, StringComparison.Ordinal)                     ;
            public override bool Equals(object obj) => obj is IntervalKey other && Equals(other)                                                                                       ;
            public override int GetHashCode() => unchecked((((L * 397) ^ U) * 397 ^ Q) * 397 ^ Sector.GetHashCode())                                                                   ;
        }

        private static readonly ConcurrentDictionary<LambdaKey, double> PhiCache = new ConcurrentDictionary<LambdaKey, double>()                                                       ;
        private static readonly ConcurrentDictionary<LambdaKey, double> TwinCache = new ConcurrentDictionary<LambdaKey, double>()                                                      ;
        private static readonly ConcurrentDictionary<LambdaKey, ReturnedPositionPairResult> ReturnedPairCache = new ConcurrentDictionary<LambdaKey, ReturnedPositionPairResult>()      ;
        private static readonly ConcurrentDictionary<IntervalKey, ReturnedEnergyIntervalResult> IntervalCache = new ConcurrentDictionary<IntervalKey, ReturnedEnergyIntervalResult>()  ;
        private static readonly ConcurrentDictionary<IntervalKey, Task<ReturnedEnergyIntervalResult>> IntervalTasks = new ConcurrentDictionary<IntervalKey, Task<ReturnedEnergyIntervalResult>>();
        private static readonly ConcurrentDictionary<int, ExactIntervalInfo[]> ExactRowsCache = new ConcurrentDictionary<int, ExactIntervalInfo[]>()                                   ;


        public readonly struct StateResult
        {
            public readonly double ClosureDeviationMagnitude                                                                                                                           ;
            public readonly double RDev                                                                                                                                                ;
            public readonly double C                                                                                                                                                   ;
            public readonly double Kappa                                                                                                                                               ;
            public readonly double Phi                                                                                                                                                 ;
            public StateResult(double closureDeviationMagnitude, double rdev, double c, double kappa, double phi)
            { ClosureDeviationMagnitude = closureDeviationMagnitude; RDev = rdev; C = c; Kappa = kappa; Phi = phi; }
        }

        public readonly struct EnergyResult
        {
            public readonly double EIn                                                                                                                                                 ;
            public readonly double EOut                                                                                                                                                ;
            public readonly double ETot                                                                                                                                                ;
            public EnergyResult(double eIn, double eOut, double eTot)
            { EIn = eIn; EOut = eOut; ETot = eTot; }
        }

        public readonly struct StratumPoint
        {
            public readonly int Stratum                                                                                                                                                ;
            public readonly double Kappa                                                                                                                                               ;
            public readonly double Lambda                                                                                                                                              ;
            public StratumPoint(int stratum, double kappa, double lambda)
            { Stratum = stratum; Kappa = kappa; Lambda = lambda; }
        }

        public readonly struct ReturnedPositionPairResult
        {
            public readonly StratumPoint? Upper                                                                                                                                        ;
            public readonly StratumPoint? Lower                                                                                                                                        ;
            public readonly bool TwinResolved                                                                                                                                          ;
            public readonly double TwinLambda                                                                                                                                          ;
            public readonly int CurrentStratum                                                                                                                                         ;
            public readonly double CurrentKappa                                                                                                                                        ;
            public ReturnedPositionPairResult(StratumPoint? upper, StratumPoint? lower, bool resolved, double twinLambda, int currentStratum, double currentKappa)
            { Upper = upper; Lower = lower; TwinResolved = resolved; TwinLambda = twinLambda; CurrentStratum = currentStratum; CurrentKappa = currentKappa; }
        }

        public readonly struct ExactIntervalInfo
        {
            public readonly int AbsQ                                                                                                                                                   ;
            public readonly int L                                                                                                                                                      ;
            public readonly int? U                                                                                                                                                     ;
            public readonly double KappaMin, KappaMax                                                                                                                                  ;
            public readonly double CMin, CMax                                                                                                                                          ;
            public readonly double LambdaLMin, LambdaLMax                                                                                                                              ;
            public readonly double LambdaUMin, LambdaUMax                                                                                                                              ;
            public readonly double EInMin, EInMax                                                                                                                                      ;
            public readonly double EOutMin, EOutMax                                                                                                                                    ;
            public readonly double EMin, EMax                                                                                                                                          ;

            public ExactIntervalInfo(int absQ, int l, int? u, double kMin, double kMax,
                double cMin, double cMax, double lamLMin, double lamLMax, double lamUMin, double lamUMax,
                double eInMin, double eInMax, double eOutMin, double eOutMax, double eMin, double eMax)
            {
                AbsQ       = absQ; L = l; U = u; KappaMin = kMin; KappaMax = kMax                                                                                                     ;
                CMin       = cMin; CMax = cMax; LambdaLMin = lamLMin; LambdaLMax = lamLMax                                                                                            ;
                LambdaUMin = lamUMin; LambdaUMax = lamUMax                                                                                                                            ;
                EInMin     = eInMin; EInMax = eInMax; EOutMin = eOutMin; EOutMax = eOutMax                                                                                            ;
                EMin       = eMin; EMax = eMax                                                                                                                                        ;
            }
        }

        public readonly struct ReturnedEnergyIntervalResult
        {
            public readonly bool Ok                                                                                                                                                    ;
            public readonly double EMin                                                                                                                                                ;
            public readonly double EMax                                                                                                                                                ;
            public readonly double LambdaMin                                                                                                                                           ;
            public readonly double LambdaMax                                                                                                                                           ;
            public readonly int SampleCount                                                                                                                                            ;
            public readonly double[] SampleLams                                                                                                                                        ;
            public readonly double[] SampleEnergies                                                                                                                                    ;
            public readonly double ProbeLambda                                                                                                                                         ;
            public readonly double ProbePhi                                                                                                                                            ;
            public readonly double ProbeClosureDeviationMagnitude                                                                                                                      ;
            public readonly double ProbeRDev                                                                                                                                           ;
            public readonly double ProbeC                                                                                                                                              ;
            public readonly double ProbeKappa                                                                                                                                          ;
            public readonly int ProbeStratum                                                                                                                                           ;
            public readonly double ProbeETot                                                                                                                                           ;

            public ReturnedEnergyIntervalResult(bool ok, double eMin, double eMax, double lamMin, double lamMax, int sampleCount,
                double[] sampleLams, double[] sampleEnergies, double probeLambda, double probePhi, double probeClosureDeviationMagnitude,
                double probeRDev, double probeC, double probeKappa, int probeStratum, double probeETot)
            {
                Ok          = ok; EMin = eMin; EMax = eMax; LambdaMin = lamMin; LambdaMax = lamMax                                                                                    ;
                SampleCount = sampleCount; SampleLams = sampleLams; SampleEnergies = sampleEnergies                                                                                   ;
                ProbeLambda = probeLambda; ProbePhi = probePhi; ProbeClosureDeviationMagnitude = probeClosureDeviationMagnitude; ProbeRDev = probeRDev;
                ProbeC = probeC; ProbeKappa = probeKappa; ProbeStratum = probeStratum; ProbeETot = probeETot;
            }
        }

        private readonly struct BranchEnergy
        {
            public readonly double Lambda, ClosureDeviationMagnitude, C, EIn, EOut, ETot                                                                                               ;
            public BranchEnergy(double lambda, double closureDeviationMagnitude, double c, double eIn, double eOut, double eTot)
            { Lambda = lambda; ClosureDeviationMagnitude = closureDeviationMagnitude; C = c; EIn = eIn; EOut = eOut; ETot = eTot; }
        }


        private static double Bisect(Func<double, double> f, double a, double b)
        {
            double fa = f(a), fb = f(b)                                                                                                                                                ;
            if (!double.IsFinite(fa) || !double.IsFinite(fb)) {
                return double.NaN                                                                                                                                                      ;
            }
            if (Math.Abs(fa) <= ROOT_TOL) {
                return a                                                                                                                                                               ;
            }
            if (Math.Abs(fb) <= ROOT_TOL) {
                return b                                                                                                                                                               ;
            }
            if (fa * fb > 0.0) {
                return double.NaN                                                                                                                                                      ;
            }

            double lo = a, hi = b, flo = fa                                                                                                                                            ;
            for (int i = 0; i < ROOT_MAX_IT; i++)
            {
                double mid = 0.5 * (lo + hi)                                                                                                                                           ;
                double fm  = f(mid)                                                                                                                                                    ;
                if (!double.IsFinite(fm)) {
                    return double.NaN                                                                                                                                                  ;
                }
                if (Math.Abs(fm) <= ROOT_TOL || Math.Abs(hi - lo) <= ROOT_TOL * Math.Max(1.0, Math.Abs(mid))) {
                    return mid                                                                                                                                                         ;
                }
                if (flo * fm <= 0.0) {
                    hi = mid                                                                                                                                                           ;
                }
                else { lo = mid; flo = fm; }
            }
            return 0.5 * (lo + hi)                                                                                                                                                     ;
        }

        private static double ClosureDeviationMagnitudeFromKappa(double kappa, int absQ)
        {
            absQ = Math.Abs(absQ)                                                                                                                                                      ;
            if (0 == absQ) {
                return 0.0                                                                                                                                                             ;
            }
            if (!(kappa > 0.0) || !double.IsFinite(kappa)) {
                return double.NaN                                                                                                                                                      ;
            }
            return absQ * KAPPA_MIN * Math.Exp(kappa - 1.0) / kappa                                                                                                                    ;
        }

        private static double RadialDepSquaredFromKappa(double kappa, int absQ)
        {
            double closureDeviationMagnitude = ClosureDeviationMagnitudeFromKappa(kappa, absQ)                                                                                         ;
            return double.IsFinite(closureDeviationMagnitude) ? kappa - closureDeviationMagnitude * closureDeviationMagnitude : double.NaN                                             ;
        }

        private static double LambdaFromKappa(double kappa, int absQ, bool lower)
        {
            double u = RadialDepSquaredFromKappa(kappa, absQ)                                                                                                                          ;
            if (!double.IsFinite(u) || u < -2e-14) {
                return double.NaN                                                                                                                                                      ;
            }
            double r = Math.Sqrt(Math.Max(0.0, u))                                                                                                                                     ;
            return Lambda0 * (lower ? 1.0 - r : 1.0 + r)                                                                                                                               ;
        }

        private static double KappaAtLambdaCharge(double lam, int absQ)
        {
            absQ        = Math.Abs(absQ)                                                                                                                                               ;
            double rDev = (lam - Lambda0) / Lambda0                                                                                                                                    ;
            double r2   = rDev * rDev                                                                                                                                                  ;
            if (0 == absQ) {
                return r2                                                                                                                                                              ;
            }

            double G(double k)
            {
                double closureDeviationMagnitude = ClosureDeviationMagnitudeFromKappa(k, absQ)                                                                                         ;
                return k - closureDeviationMagnitude * closureDeviationMagnitude - r2                                                                                                  ;
            }
            return Bisect(G, 1e-14, 1.0 - 1e-13)                                                                                                                                       ;
        }

        public static double ChargeAt(double lam, double phi)
        {
            double cDev  = (phi - TAU) / TAU                                                                                                                                           ;
            double rDev  = (lam - Lambda0) / Lambda0                                                                                                                                   ;
            double kappa = cDev * cDev + rDev * rDev                                                                                                                                   ;
            return cDev * (kappa / KAPPA_MIN) * Math.Exp(1.0 - kappa)                                                                                                                  ;
        }

        public static double SolvePhiAt(double lam, int Q)
        {
            if (0 == Q) {
                return TAU                                                                                                                                                             ;
            }
            var key = new LambdaKey(lam, Q)                                                                                                                                            ;
            if (PhiCache.TryGetValue(key, out double cached)) {
                return cached                                                                                                                                                          ;
            }

            int absQ     = Math.Abs(Q)                                                                                                                                                 ;
            double kappa = KappaAtLambdaCharge(lam, absQ)                                                                                                                              ;
            if (!double.IsFinite(kappa)) {
                return double.NaN                                                                                                                                                      ;
            }
            double closureDeviationMagnitude = ClosureDeviationMagnitudeFromKappa(kappa, absQ)                                                                                         ;
            double phi                       = TAU * (1.0 + (Q > 0 ? closureDeviationMagnitude : -closureDeviationMagnitude))                                                          ;
            PhiCache[key]                    = phi                                                                                                                                     ;
            return phi                                                                                                                                                                 ;
        }

        public static StateResult State(double lam, double phi)
        {
            double cDev                      = (phi - TAU) / TAU                                                                                                                       ;
            double closureDeviationMagnitude = Math.Abs(cDev)                                                                                                                          ;
            double rDev                      = (lam - Lambda0) / Lambda0                                                                                                               ;
            double kappa                     = cDev * cDev + rDev * rDev                                                                                                               ;
            double c                         = Math.Exp(-kappa)                                                                                                                        ;
            return new StateResult(closureDeviationMagnitude, rDev, c, kappa, phi)                                                                                                     ;
        }

        public static EnergyResult Energies(double lam, double closureDeviationMagnitude, double C)
        {
            double c2       = closureDeviationMagnitude * closureDeviationMagnitude                                                                                                    ;
            double D        = Math.Sqrt(Math.Max(0.0, 1.0 - C))                                                                                                                        ;
            double lamTilde = lam / LambdaMax                                                                                                                                          ;
            double alpha    = (c2 + D * D) / (c2 + D * D + lamTilde * lamTilde)                                                                                                        ;
            double deltaDiv = lam / Lambda0 + Lambda0 / lam - 2.0                                                                                                                      ;
            double eInG     = 6.0 * NDM / lam * C                                                                                                                                      ;
            double eOutG    = deltaDiv * alpha * (1.0 + D) * M0G                                                                                                                       ;
            double eIn      = UE * eInG                                                                                                                                                ;
            double eOut     = UE * eOutG                                                                                                                                               ;
            return new EnergyResult(eIn, eOut, eIn + eOut)                                                                                                                             ;
        }

        private static BranchEnergy EnergyAtKappa(double kappa, int absQ, bool lower)
        {
            double lam = LambdaFromKappa(kappa, absQ, lower)                                                                                                                           ;
            if (!double.IsFinite(lam)) {
                return new BranchEnergy(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN)                                                                        ;
            }
            double closureDeviationMagnitude = ClosureDeviationMagnitudeFromKappa(kappa, absQ)                                                                                         ;
            double c                         = Math.Exp(-kappa)                                                                                                                        ;
            var e                            = Energies(lam, closureDeviationMagnitude, c)                                                                                             ;
            return new BranchEnergy(lam, closureDeviationMagnitude, c, e.EIn, e.EOut, e.ETot)                                                                                          ;
        }


        public static int StratumFromKappa(double kappa)
        {
            int best     = 1                                                                                                                                                           ;
            double bestD = double.PositiveInfinity                                                                                                                                     ;
            for (int i = 0; i < STRATUM_CENTRES.Length; i++)
            {
                double d = Math.Abs(kappa - STRATUM_CENTRES[i])                                                                                                                        ;
                if (d < bestD) { bestD = d; best = i + 1; }
            }
            return best                                                                                                                                                                ;
        }

        private static bool StratumAllowedByCharge(int absQ, int strtm) // stratum
        {
            absQ = Math.Abs(absQ)                                                                                                                                                      ;
            if (0 == absQ) {
                return strtm >= 1 && strtm <= 7                                                                                                                                        ;
            }
            if (1 == absQ) {
                return strtm >= 2 && strtm <= 7                                                                                                                                        ;
            }
            if (2 == absQ) {
                return strtm >= 5 && strtm <= 7                                                                                                                                        ;
            }
            return false                                                                                                                                                               ;
        }

        private static int LowestAllowedStratum(int absQ)
        {
            int q = Math.Abs(absQ)                                                                                                                                                     ;
            if (0 == q)
            {
                return 1                                                                                                                                                               ;
            }

            if (1 == q)
            {
                return 2                                                                                                                                                               ;
            }

            return 5                                                                                                                                                                   ;
        }

        private static void BranchKappaBounds(int absQ, bool lower, out double anchor, out double edge)
        {
            anchor = KappaAtLambdaCharge(Lambda0, absQ)                                                                                                                                ;
            edge   = KappaAtLambdaCharge(lower ? LambdaMin : LambdaMax, absQ)                                                                                                          ;
        }

        private static double SolveKappaForBranchEnergy(int absQ, double target, bool lower)
        {
            BranchKappaBounds(absQ, lower, out double ka, out double kb)                                                                                                               ;
            return Bisect(k => EnergyAtKappa(k, absQ, lower).ETot - target, ka, kb)                                                                                                    ;
        }

        private static double[] SortedUnique(List<double> values)
        {
            values.RemoveAll(x => !double.IsFinite(x))                                                                                                                                 ;
            values.Sort()                                                                                                                                                              ;
            var output = new List<double>(values.Count)                                                                                                                                ;
            foreach (double x in values)
            {
                if (0 == output.Count || Math.Abs(x - output[output.Count - 1]) > UNIQUE_TOL * Math.Max(1.0, Math.Abs(x))) {
                    output.Add(x)                                                                                                                                                      ;
                }
            }
            return output.ToArray()                                                                                                                                                    ;
        }

        private static double EnergyDerivativeAtKappa(double kappa, int absQ, bool lower, double branchA, double branchB)
        {
            double span = Math.Abs(branchB - branchA)                                                                                                                                  ;
            double h    = Math.Max(1e-9, span * 1e-6)                                                                                                                                  ;
            double lo   = Math.Max(Math.Min(branchA, branchB), kappa - h)                                                                                                              ;
            double hi   = Math.Min(Math.Max(branchA, branchB), kappa + h)                                                                                                              ;
            if (!(hi > lo)) {
                return double.NaN                                                                                                                                                      ;
            }
            double eLo = EnergyAtKappa(lo, absQ, lower).ETot                                                                                                                           ;
            double eHi = EnergyAtKappa(hi, absQ, lower).ETot                                                                                                                           ;
            return double.IsFinite(eLo) && double.IsFinite(eHi) ? (eHi - eLo) / (hi - lo) : double.NaN                                                                                 ;
        }

        private static void AddDerivativeZeroEvents(List<double> events, int absQ, bool lower)
        {
            BranchKappaBounds(absQ, lower, out double a, out double b)                                                                                                                 ;
            double lo      = Math.Min(a, b), hi = Math.Max(a, b)                                                                                                                       ;
            const int scan = 512                                                                                                                                                       ;
            double prevK   = lo + (hi - lo) / scan                                                                                                                                     ;
            double prevD   = EnergyDerivativeAtKappa(prevK, absQ, lower, lo, hi)                                                                                                       ;

            for (int i = 2; i < scan; i++)
            {
                double k = lo + (hi - lo) * i / scan                                                                                                                                   ;
                double d = EnergyDerivativeAtKappa(k, absQ, lower, lo, hi)                                                                                                             ;
                if (double.IsFinite(prevD) && double.IsFinite(d) && prevD * d < 0.0)
                {
                    double root = Bisect(x => EnergyDerivativeAtKappa(x, absQ, lower, lo, hi), prevK, k)                                                                               ;
                    if (double.IsFinite(root) && root > lo + ROOT_TOL && root < hi - ROOT_TOL) {
                        events.Add(root)                                                                                                                                               ;
                    }
                }
                prevK = k                                                                                                                                                              ;
                prevD = d                                                                                                                                                              ;
            }
        }

        private static double[] ExactUpperEventSet(int absQ)
        {
            BranchKappaBounds(absQ, false, out double anchor, out double upperEdge)                                                                                                    ;
            var events = new List<double> { anchor, upperEdge }                                                                                                                        ;
            AddDerivativeZeroEvents(events, absQ, false)                                                                                                                               ;
            foreach (double b in STRATUM_BOUNDARIES)
            {
                double lamU = LambdaFromKappa(b, absQ, false)                                                                                                                          ;
                if (double.IsFinite(lamU) && b > anchor + ROOT_TOL && b < upperEdge - ROOT_TOL) {
                    events.Add(b)                                                                                                                                                      ;
                }
            }
            return SortedUnique(events)                                                                                                                                                ;
        }

        private static double[] ExactForwardEventSet(int absQ)
        {
            BranchKappaBounds(absQ, true, out double anchor, out double lowerEdge)                                                                                                     ;
            BranchKappaBounds(absQ, false, out _, out double upperEdge)                                                                                                                ;
            var events = new List<double> { anchor, lowerEdge }                                                                                                                        ;
            AddDerivativeZeroEvents(events, absQ, true)                                                                                                                                ;

            foreach (double b in STRATUM_BOUNDARIES)
            {
                double lamL = LambdaFromKappa(b, absQ, true)                                                                                                                           ;
                if (double.IsFinite(lamL) && b > anchor + ROOT_TOL && b < lowerEdge - ROOT_TOL) {
                    events.Add(b)                                                                                                                                                      ;
                }
            }

            foreach (double b in STRATUM_BOUNDARIES)
            {
                double lamU = LambdaFromKappa(b, absQ, false)                                                                                                                          ;
                if (!double.IsFinite(lamU) || lamU < Lambda0 - ROOT_TOL || lamU > LambdaMax + ROOT_TOL) {
                    continue                                                                                                                                                           ;
                }
                if (b < anchor - ROOT_TOL || b > upperEdge + ROOT_TOL) {
                    continue                                                                                                                                                           ;
                }
                double target = EnergyAtKappa(b, absQ, false).ETot                                                                                                                     ;
                double kLower = SolveKappaForBranchEnergy(absQ, target, true)                                                                                                          ;
                if (double.IsFinite(kLower) && kLower > anchor + ROOT_TOL && kLower < lowerEdge - ROOT_TOL) {
                    events.Add(kLower)                                                                                                                                                 ;
                }
            }

            double upperCapEnergy = EnergyAtKappa(upperEdge, absQ, false).ETot                                                                                                         ;
            double kCap           = SolveKappaForBranchEnergy(absQ, upperCapEnergy, true)                                                                                              ;
            if (double.IsFinite(kCap) && kCap > anchor + ROOT_TOL && kCap < lowerEdge - ROOT_TOL) {
                events.Add(kCap)                                                                                                                                                       ;
            }

            return SortedUnique(events)                                                                                                                                                ;
        }

        private static bool TryEnergyBracket(int absQ, double target, bool lower, double[] events, out double a, out double b)
        {
            for (int i = 0; i < events.Length - 1; i++)
            {
                double x0 = events[i], x1 = events[i + 1]                                                                                                                              ;
                if (!(x1 > x0)) {
                    continue                                                                                                                                                           ;
                }
                double e0 = EnergyAtKappa(x0, absQ, lower).ETot                                                                                                                        ;
                double e1 = EnergyAtKappa(x1, absQ, lower).ETot                                                                                                                        ;
                if (!double.IsFinite(e0) || !double.IsFinite(e1)) {
                    continue                                                                                                                                                           ;
                }
                double lo  = Math.Min(e0, e1), hi = Math.Max(e0, e1)                                                                                                                   ;
                double tol = UNIQUE_TOL * Math.Max(1.0, Math.Max(Math.Abs(target), Math.Max(Math.Abs(e0), Math.Abs(e1))))                                                              ;
                if (target >= lo - tol && target <= hi + tol) { a = x0; b = x1; return true; }
            }
            a = b = double.NaN                                                                                                                                                         ;
            return false                                                                                                                                                               ;
        }

        private static double SolveKappaForReturnedBranchEnergy(int absQ, double target, bool lower)
        {
            double[] events = lower ? ExactForwardEventSet(absQ) : ExactUpperEventSet(absQ)                                                                                            ;
            if (!TryEnergyBracket(absQ, target, lower, events, out double a, out double b)) {
                return double.NaN                                                                                                                                                      ;
            }

            double ea  = EnergyAtKappa(a, absQ, lower).ETot                                                                                                                            ;
            double eb  = EnergyAtKappa(b, absQ, lower).ETot                                                                                                                            ;
            double tol = UNIQUE_TOL * Math.Max(1.0, Math.Max(Math.Abs(target), Math.Max(Math.Abs(ea), Math.Abs(eb))))                                                                  ;
            if (Math.Abs(ea - target) <= tol) {
                return a                                                                                                                                                               ;
            }
            if (Math.Abs(eb - target) <= tol) {
                return b                                                                                                                                                               ;
            }

            return Bisect(k => EnergyAtKappa(k, absQ, lower).ETot - target, a, b)                                                                                                      ;
        }

        private static ExactIntervalInfo[] BuildExactIntervalRows(int absQ)
        {
            absQ       = Math.Abs(absQ)                                                                                                                                                ;
            var events = ExactForwardEventSet(absQ)                                                                                                                                    ;
            var rows   = new List<ExactIntervalInfo>()                                                                                                                                 ;
            int lowest = LowestAllowedStratum(absQ)                                                                                                                                    ;

            for (int j = 0; j < events.Length - 1; j++)
            {
                double kA = events[j], kB = events[j + 1]                                                                                                                              ;
                if (!(kB > kA + ROOT_TOL)) {
                    continue                                                                                                                                                           ;
                }

                double kInterior      = 0.5 * (kA + kB)                                                                                                                                ;
                int L                 = StratumFromKappa(kInterior)                                                                                                                    ;
                double eInterior      = EnergyAtKappa(kInterior, absQ, true).ETot                                                                                                      ;
                double kUpperInterior = SolveKappaForReturnedBranchEnergy(absQ, eInterior, false)                                                                                      ;
                int upperSentinel     = double.IsFinite(kUpperInterior) ? StratumFromKappa(kUpperInterior) : 8                                                                         ;

                if (L == lowest && upperSentinel == lowest) {
                    continue                                                                                                                                                           ;
                }
                if (!StratumAllowedByCharge(absQ, L)) {
                    continue                                                                                                                                                           ;
                }
                if (8 != upperSentinel && !StratumAllowedByCharge(absQ, upperSentinel)) {
                    continue                                                                                                                                                           ;
                }
                if (8 != upperSentinel && upperSentinel < L) {
                    continue                                                                                                                                                           ;
                }

                BranchEnergy EA = EnergyAtKappa(kA, absQ, true)                                                                                                                        ;
                BranchEnergy EB = EnergyAtKappa(kB, absQ, true)                                                                                                                        ;
                double lamLMin  = Math.Min(EA.Lambda, EB.Lambda)                                                                                                                       ;
                double lamLMax  = Math.Max(EA.Lambda, EB.Lambda)                                                                                                                       ;
                double lamUMin  = double.NaN, lamUMax = double.NaN                                                                                                                     ;

                if (8 != upperSentinel)
                {
                    double kUA   = SolveKappaForReturnedBranchEnergy(absQ, EA.ETot, false)                                                                                             ;
                    double kUB   = SolveKappaForReturnedBranchEnergy(absQ, EB.ETot, false)                                                                                             ;
                    double lamUA = double.IsFinite(kUA) ? LambdaFromKappa(kUA, absQ, false) : double.NaN                                                                               ;
                    double lamUB = double.IsFinite(kUB) ? LambdaFromKappa(kUB, absQ, false) : double.NaN                                                                               ;
                    if (double.IsFinite(lamUA) && double.IsFinite(lamUB))
                    { lamUMin = Math.Min(lamUA, lamUB); lamUMax = Math.Max(lamUA, lamUB); }
                }

                rows.Add(new ExactIntervalInfo(absQ, L, 8 == upperSentinel ? (int?)null : upperSentinel,
                    kA, kB, Math.Exp(-kB), Math.Exp(-kA), lamLMin, lamLMax, lamUMin, lamUMax,
                    Math.Min(EA.EIn, EB.EIn), Math.Max(EA.EIn, EB.EIn),
                    Math.Min(EA.EOut, EB.EOut), Math.Max(EA.EOut, EB.EOut),
                    Math.Min(EA.ETot, EB.ETot), Math.Max(EA.ETot, EB.ETot)))                                                                                                           ;
            }

            rows.Sort((x, y) => {
                int c = x.L.CompareTo(y.L); if (0 != c) return c;
                int ux = x.U ?? 8, uy = y.U ?? 8; return ux.CompareTo(uy);
            })                                                                                                                                                                         ;
            return rows.ToArray()                                                                                                                                                      ;
        }

        public static ExactIntervalInfo[] GetExactIntervalRows(int absQ)
        {
            absQ     = Math.Abs(absQ)                                                                                                                                                  ;
            var rows = ExactRowsCache.GetOrAdd(absQ, BuildExactIntervalRows)                                                                                                           ;
            var copy = new ExactIntervalInfo[rows.Length]                                                                                                                              ;
            Array.Copy(rows, copy, rows.Length)                                                                                                                                        ;
            return copy                                                                                                                                                                ;
        }

        public static bool TryGetExactInterval(int L, int? U, int Q, out ExactIntervalInfo info)
        {
            int absQ = Math.Abs(Q)                                                                                                                                                     ;
            foreach (var row in ExactRowsCache.GetOrAdd(absQ, BuildExactIntervalRows))
            {
                if (row.L == L && row.U == U) { info = row; return true; }
            }
            info = default                                                                                                                                                             ;
            return false                                                                                                                                                               ;
        }

        public static bool TryGetReturnedMidpointCoherence(int L, int? U, int Q,
            out double lowerC, out double upperC)
        {
            lowerC = double.NaN                                                                                                                                                        ;
            upperC = double.NaN                                                                                                                                                        ;
            if(!TryGetExactInterval(L,U,Q,out var row)) {
                return false                                                                                                                                                           ;
            }
            double kMid = 0.5*(row.KappaMin+row.KappaMax)                                                                                                                              ;
            lowerC      = Math.Exp(-kMid)                                                                                                                                              ;
            if(!U.HasValue) {
                return true                                                                                                                                                            ;
            }
            double energy = EnergyAtKappa(kMid,Math.Abs(Q),true).ETot                                                                                                                  ;
            double kUpper = SolveKappaForReturnedBranchEnergy(Math.Abs(Q),energy,false)                                                                                                ;
            if(!double.IsFinite(kUpper)) {
                return false                                                                                                                                                           ;
            }
            upperC=Math.Exp(-kUpper)                                                                                                                                                   ;
            return true                                                                                                                                                                ;
        }

        public static bool ValidatePaperProtocol(out string reason)
        {
            if (Math.Abs(RETURNED_STRATUM_MEASURES[1] - 2.0 * PI / 3.0) > 1e-14)
            {
                reason = "stratum checksum failed: F2 must be 2π/3"                                                                                                                    ;
                return false                                                                                                                                                           ;
            }

            string[][] expected = {
                new[] { "1,2", "1,3", "1,4", "1,5", "1,6", "2,6", "2,7", "3,7", "3,0", "4,0", "5,0", "6,0", "7,0" },
                new[] { "2,3", "2,4", "2,5", "2,6", "3,6", "3,7", "4,7", "5,7", "5,0", "6,0", "7,0" },
                new[] { "5,6", "6,6", "6,7", "7,7", "7,0" }
            }                                                                                                                                                                          ;

            for (int z = 0; z <= 2; z++)
            {
                ExactIntervalInfo[] rows = GetExactIntervalRows(z)                                                                                                                     ;
                if (rows.Length != expected[z].Length)
                {
                    reason = $"continuous checksum failed for |Q|={z}: {rows.Length} rows"                                                                                             ;
                    return false                                                                                                                                                       ;
                }
                for (int i = 0; i < rows.Length; i++)
                {
                    string actual = rows[i].L + "," + (rows[i].U.HasValue ? rows[i].U.Value.ToString() : "0")                                                                          ;
                    if (!string.Equals(actual, expected[z][i], StringComparison.Ordinal))
                    {
                        reason = $"continuous checksum failed for |Q|={z} at row {i + 1}: {actual}"                                                                                    ;
                        return false                                                                                                                                                   ;
                    }
                }
            }

            var occupied        = new HashSet<string>(StringComparer.Ordinal)                                                                                                          ; // |Q| and cell
            var signedOccupied  = new HashSet<string>(StringComparer.Ordinal)                                                                                                          ; // signed Q and cell
            var labels          = new HashSet<string>(StringComparer.Ordinal)                                                                                                          ;
            var cyclic          = new HashSet<string>(StringComparer.Ordinal)                                                                                                          ;
            var unordered       = new HashSet<string>(StringComparer.Ordinal)                                                                                                          ;
            var echoCodes       = new HashSet<int>()                                                                                                                                   ;
            int finiteCount     = 0, ordinary = 0, fourthOnly = 0, fifthTerminal = 0                                                                                                   ;
            int alignedOrdinary = 0, pairedOrdinary = 0, singleton = 0, occurrences = 0                                                                                                ;
            int neutralFive     = 0, neutralSix = 0                                                                                                                                    ;
            int distinctOne     = 0, distinctTwo = 0, distinctThree = 0                                                                                                                ;
            int spinHalfTotal   = 0, spinThreeHalfTotal = 0                                                                                                                            ;
            for (int a = 1; a <= 5; a++)
                for (int b = 1; b <= 5; b++)
                    for (int c = 1; c <= 5; c++)
                    {
                        finiteCount++                                                                                                                                                  ;
                        int n4 = (a == 4 ? 1 : 0) + (b == 4 ? 1 : 0) + (c == 4 ? 1 : 0)                                                                                                ;
                        int n5 = (a == 5 ? 1 : 0) + (b == 5 ? 1 : 0) + (c == 5 ? 1 : 0)                                                                                                ;
                        if (n5 > 0) {
                            fifthTerminal++                                                                                                                                            ;
                        }
                        else if (n4 > 0) {
                            fourthOnly++                                                                                                                                               ;
                        }
                        else { ordinary++; if (a == b && b == c) alignedOrdinary++; else pairedOrdinary++; }
                        string key1      = a.ToString() + b.ToString() + c.ToString()                                                                                                  ;
                        string key2      = b.ToString() + c.ToString() + a.ToString()                                                                                                  ;
                        string key3      = c.ToString() + a.ToString() + b.ToString()                                                                                                  ;
                        string cyclicKey = string.CompareOrdinal(key1, key2) < 0 ? key1 : key2                                                                                         ;
                        if (string.CompareOrdinal(key3, cyclicKey) < 0) {
                            cyclicKey = key3                                                                                                                                           ;
                        }
                        cyclic.Add(cyclicKey)                                                                                                                                          ;
                        int[] ordered = { a, b, c }                                                                                                                                    ;
                        Array.Sort(ordered)                                                                                                                                            ;
                        unordered.Add(ordered[0].ToString() + ordered[1].ToString() + ordered[2].ToString())                                                                           ;
                        int h = OmnisyndeticWindingReconstruction.H(a, b, c)                                                                                                           ;
                        if (Math.Abs(60.0 * OmnisyndeticWindingReconstruction.ReciprocalChargeSum(a, b, c) - h) > 1e-9)
                        {
                            reason = $"reciprocal–charge arithmetic failed at ({a},{b},{c})"                                                                                           ;
                            return false                                                                                                                                               ;
                        }
                        if (!OmnisyndeticWindingReconstruction.TryInvertH(h, out var recovered))
                        {
                            reason = $"reciprocal–charge inverse failed at ({a},{b},{c}), H={h}"                                                                                       ;
                            return false                                                                                                                                               ;
                        }
                        var direct = OmnisyndeticWindingReconstruction.DirectContent(a, b, c)                                                                                          ;
                        if (direct.UnorderedKey != recovered.UnorderedKey)
                        {
                            reason = $"reciprocal–charge content mismatch at ({a},{b},{c}), H={h}"                                                                                     ;
                            return false                                                                                                                                               ;
                        }
                        echoCodes.Add(h)                                                                                                                                               ;
                        int distinct = direct.DistinctDepths                                                                                                                           ;
                        if (a == ordered[0] && b == ordered[1] && c == ordered[2])
                        {
                            if (distinct == 1) {
                                distinctOne++                                                                                                                                          ;
                            }
                            else if (distinct == 2) {
                                distinctTwo++                                                                                                                                          ;
                            }
                            else if (distinct == 3) {
                                distinctThree++                                                                                                                                        ;
                            }
                            spinHalfTotal += distinct - 1                                                                                                                              ;
                            spinThreeHalfTotal++                                                                                                                                       ;
                        }
                        int q = ((1 == a || 4 == a) ? 1 : 0) + ((1 == b || 4 == b) ? 1 : 0) + ((1 == c || 4 == c) ? 1 : 0) - 1                                                         ;
                        var parsed = new InputParser.ParsedInput { HasStepVector = true, StepA = a, StepB = b, StepC = c, StepCount = 3 }                                              ;
                        List<FinitePosition> positions = ReturnedPositionRules.DeriveCompatiblePositions(parsed, q)                                                                    ;
                        if (0 == positions.Count)
                        {
                            reason = $"finite checksum failed: ({a},{b},{c}) has no returned position"                                                                                 ;
                            return false                                                                                                                                               ;
                        }
                        if (positions.Count == 1) {
                            singleton++                                                                                                                                                ;
                        }
                        occurrences += positions.Count                                                                                                                                 ;
                        if (n4 == 1 && n5 == 1 && q == 0 &&
                            (positions.Count != 1 || positions[0].L != 6 || positions[0].U.HasValue))
                        {
                            reason = $"neutral fourth/fifth joint-role failed: ({a},{b},{c})"                                                                                          ;
                            return false                                                                                                                                               ;
                        }
                        foreach (FinitePosition position in positions)
                        {
                            if (q == 0 && n5 == 1 && position.L == 5) {
                                neutralFive++                                                                                                                                          ;
                            }
                            if (q == 0 && n5 == 1 && position.L == 6) {
                                neutralSix++                                                                                                                                           ;
                            }
                            if (!TryGetExactInterval(position.L, position.U, q, out _))
                            {
                                reason = $"join checksum failed: ({a},{b},{c}) -> [{position.L},{(position.U.HasValue ? position.U.Value.ToString() : "0")}]"                          ;
                                return false                                                                                                                                           ;
                            }
                            string label = position.L + "," + (position.U.HasValue ? position.U.Value.ToString() : "0")                                                                ;
                            occupied.Add(Math.Abs(q) + ":" + label)                                                                                                                    ;
                            signedOccupied.Add(q + ":" + label)                                                                                                                        ;
                            labels.Add(label)                                                                                                                                          ;
                        }
                    }

            if (125 != finiteCount || 27 != ordinary || 37 != fourthOnly || 61 != fifthTerminal ||
                3 != alignedOrdinary || 24 != pairedOrdinary || 101 != singleton || 149 != occurrences ||
                18 != labels.Count || 20 != occupied.Count || 23 != signedOccupied.Count ||
                45 != cyclic.Count || 35 != unordered.Count || 35 != echoCodes.Count ||
                12 != neutralFive || 12 != neutralSix ||
                5 != distinctOne || 20 != distinctTwo || 10 != distinctThree ||
                40 != spinHalfTotal || 35 != spinThreeHalfTotal)
            {
                reason = $"finite/join checksum failed: vectors={finiteCount}; regimes={ordinary}/{fourthOnly}/{fifthTerminal}; " +
                    $"aligned/paired={alignedOrdinary}/{pairedOrdinary}; singleton/occurrences={singleton}/{occurrences}; " +
                    $"cells={labels.Count}, |Q|-cells={occupied.Count}, signed-cells={signedOccupied.Count}; " +
                    $"cyclic/unordered/H={cyclic.Count}/{unordered.Count}/{echoCodes.Count}; " +
                    $"neutral fifth L5/L6={neutralFive}/{neutralSix}; spin profiles={distinctOne}/{distinctTwo}/{distinctThree}; " +
                    $"spin 1/2 + 3/2 totals={spinHalfTotal}/{spinThreeHalfTotal}"                                                                                                      ;
                return false                                                                                                                                                           ;
            }

            (int q, int l, int? u, double eLo, double eHi)[] referenceBands = {
                (-1,2,4,1078.667,1276.947), (-1,2,5,1276.947,1500.751),
                (-1,2,6,1500.751,1540.365), (-1,3,6,1540.365,1878.387),
                (-1,6,null,5759.852,8612.039),(-1,7,null,8612.039,35339.703),
                (0,1,3,874.113,1105.069),(0,1,4,1105.069,1271.902),
                (0,1,5,1271.902,1476.618),(0,1,6,1476.618,1739.384),
                (0,2,7,1840.974,3044.225),(0,5,null,5475.540,6901.570),
                (0,6,null,6901.570,9708.384),(0,7,null,9708.384,34255.650),
                (1,2,3,737.059,1078.667),(1,2,4,1078.667,1276.947),
                (1,2,5,1276.947,1500.751),(1,3,7,1878.387,3115.390),
                (1,4,7,3115.390,4275.292),(1,6,null,5759.852,8612.039),
                (2,5,6,832.130,1500.717),(2,6,7,1624.047,4703.298),
                (2,7,7,4703.298,4860.273)
            }                                                                                                                                                                          ;
            foreach (var band in referenceBands)
            {
                if (!TryGetExactInterval(band.l, band.u, band.q, out var calculated) ||
                    Math.Abs(calculated.EMin - band.eLo) > 0.005 ||
                    Math.Abs(calculated.EMax - band.eHi) > 0.005)
                {
                    reason = $"printed energy endpoint check failed at Q={band.q}, cell=({band.l},{band.u})"                                                                           ;
                    return false                                                                                                                                                       ;
                }
            }

            if (!TryGetExactInterval(7, 7, 2, out ExactIntervalInfo ccc) ||
                !double.IsFinite(ccc.EMin) || !double.IsFinite(ccc.EMax) || !(ccc.EMax > ccc.EMin))
            {
                reason = "terminal [7,7] structural checksum failed"                                                                                                                   ;
                return false                                                                                                                                                           ;
            }

            reason = string.Empty                                                                                                                                                      ;
            return true                                                                                                                                                                ;
        }

        public static bool TrySolveLambdaForTotalEnergy(int L, int? U, int Q, double targetMeV, out double lambda, out double twin)
        {
            lambda = double.NaN                                                                                                                                                        ;
            twin   = double.NaN                                                                                                                                                        ;
            if (!double.IsFinite(targetMeV)) {
                return false                                                                                                                                                           ;
            }
            if (!TryGetExactInterval(L, U, Q, out ExactIntervalInfo row)) {
                return false                                                                                                                                                           ;
            }
            if (targetMeV < row.EMin - 1e-8 || targetMeV > row.EMax + 1e-8) {
                return false                                                                                                                                                           ;
            }

            double kLower = Bisect(
                k => EnergyAtKappa(k, row.AbsQ, true).ETot - targetMeV,
                row.KappaMin,
                row.KappaMax)                                                                                                                                                          ;

            if (!double.IsFinite(kLower)) {
                return false                                                                                                                                                           ;
            }
            double lowerLambda = LambdaFromKappa(kLower, row.AbsQ, true)                                                                                                               ;
            if (!double.IsFinite(lowerLambda)) {
                return false                                                                                                                                                           ;
            }

            if (!U.HasValue)
            {
                lambda = lowerLambda                                                                                                                                                   ;
                return true                                                                                                                                                            ;
            }

            double kUpper      = SolveKappaForReturnedBranchEnergy(row.AbsQ, targetMeV, false)                                                                                         ;
            double upperLambda = double.IsFinite(kUpper) ? LambdaFromKappa(kUpper, row.AbsQ, false) : double.NaN                                                                       ;
            if (!double.IsFinite(upperLambda)) {
                return false                                                                                                                                                           ;
            }

            lambda = upperLambda                                                                                                                                                       ;
            twin   = lowerLambda                                                                                                                                                       ;
            return true                                                                                                                                                                ;
        }

        public static double TwinLambdaForSameTotalEnergy(double currentLam, int Q, double guess = double.NaN)
        {
            var key = new LambdaKey(currentLam, Q)                                                                                                                                     ;
            if (TwinCache.TryGetValue(key, out double cached)) {
                return cached                                                                                                                                                          ;
            }
            if (Math.Abs(currentLam - Lambda0) <= ROOT_TOL) { TwinCache[key] = Lambda0; return Lambda0; }

            int absQ   = Math.Abs(Q)                                                                                                                                                   ;
            double phi = SolvePhiAt(currentLam, Q)                                                                                                                                     ;
            if (!double.IsFinite(phi)) {
                return double.NaN                                                                                                                                                      ;
            }
            var s              = State(currentLam, phi)                                                                                                                                ;
            double target      = Energies(currentLam, s.ClosureDeviationMagnitude, s.C).ETot                                                                                           ;
            bool oppositeLower = currentLam >= Lambda0                                                                                                                                 ;
            double kOpp        = SolveKappaForReturnedBranchEnergy(absQ, target, oppositeLower)                                                                                        ;
            double lamOpp      = double.IsFinite(kOpp) ? LambdaFromKappa(kOpp, absQ, oppositeLower) : double.NaN                                                                       ;
            bool valid = double.IsFinite(lamOpp) && lamOpp >= LambdaMin - ROOT_TOL && lamOpp <= LambdaMax + ROOT_TOL &&
                         ((currentLam < Lambda0 && lamOpp >= Lambda0 - ROOT_TOL) || (currentLam > Lambda0 && lamOpp <= Lambda0 + ROOT_TOL))                                            ;
            double result  = valid ? Math.Min(LambdaMax, Math.Max(LambdaMin, lamOpp)) : double.NaN                                                                                     ;
            TwinCache[key] = result                                                                                                                                                    ;
            return result                                                                                                                                                              ;
        }

        public static ReturnedPositionPairResult ComputeReturnedPositionPair(double lam, int Q, double twinGuess = double.NaN)
        {
            var key = new LambdaKey(lam, Q)                                                                                                                                            ;
            if (ReturnedPairCache.TryGetValue(key, out ReturnedPositionPairResult cached)) {
                return cached                                                                                                                                                          ;
            }

            double phi = SolvePhiAt(lam, Q)                                                                                                                                            ;
            if (!double.IsFinite(phi)) {
                return new ReturnedPositionPairResult(null, null, false, double.NaN, 0, double.NaN)                                                                                    ;
            }
            var cur            = State(lam, phi)                                                                                                                                       ;
            int currentStratum = StratumFromKappa(cur.Kappa)                                                                                                                           ;
            var currentPoint   = new StratumPoint(currentStratum, cur.Kappa, lam)                                                                                                      ;

            double twin       = TwinLambdaForSameTotalEnergy(lam, Q, twinGuess)                                                                                                        ;
            bool resolved     = double.IsFinite(twin)                                                                                                                                  ;
            StratumPoint? opp = null                                                                                                                                                   ;
            if (resolved)
            {
                double p2 = SolvePhiAt(twin, Q)                                                                                                                                        ;
                var s2    = State(twin, p2)                                                                                                                                            ;
                opp       = new StratumPoint(StratumFromKappa(s2.Kappa), s2.Kappa, twin)                                                                                               ;
            }

            StratumPoint? upper, lower                                                                                                                                                 ;
            if (lam >= Lambda0) { upper = currentPoint; lower = opp; }
            else { lower = currentPoint; upper = opp; }

            var result = new ReturnedPositionPairResult(upper, lower, resolved, resolved ? twin : double.NaN, currentStratum, cur.Kappa)                                               ;
            ReturnedPairCache[key] = result                                                                                                                                            ;
            return result                                                                                                                                                              ;
        }


        public static bool TryGetCachedReturnedEnergyInterval(int L, int? U, int Q, string sector, out ReturnedEnergyIntervalResult interval)
            => IntervalCache.TryGetValue(new IntervalKey(L, U, Q, sector), out interval)                                                                                               ;

        public static Task<ReturnedEnergyIntervalResult> ScanReturnedEnergyIntervalAsync(int L, int? U, int Q, string sector)
        {
            var key = new IntervalKey(L, U, Q, sector)                                                                                                                                 ;
            if (IntervalCache.TryGetValue(key, out ReturnedEnergyIntervalResult cached)) {
                return Task.FromResult(cached)                                                                                                                                         ;
            }
            return IntervalTasks.GetOrAdd(key, k => Task.Run(() => {
                try { return ScanReturnedEnergyInterval(L, U, Q, sector); }
                finally { IntervalTasks.TryRemove(k, out _); }
            }))                                                                                                                                                                        ;
        }

        public static void WarmReturnedEnergyInterval(int L, int? U, int Q, string sector) => ScanReturnedEnergyIntervalAsync(L, U, Q, sector)                                         ;


        public static ReturnedEnergyIntervalResult ScanReturnedEnergyInterval(int L, int? U, int Q, string sector)
        {
            var key = new IntervalKey(L, U, Q, sector)                                                                                                                                 ;
            if (IntervalCache.TryGetValue(key, out ReturnedEnergyIntervalResult cached)) {
                return cached                                                                                                                                                          ;
            }
            if (!TryGetExactInterval(L, U, Q, out ExactIntervalInfo row))
            {
                var missing = new ReturnedEnergyIntervalResult(false, double.NaN, double.NaN, double.NaN, double.NaN, 0, null, null,
                    double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, 0, double.NaN)                                                                             ;
                IntervalCache[key] = missing                                                                                                                                           ;
                return missing                                                                                                                                                         ;
            }

            int samples  = VisualIntervalSamplesDefault                                                                                                                                ;
            var lams     = new double[samples]                                                                                                                                         ;
            var energies = new double[samples]                                                                                                                                         ;
            for (int i = 0; i < samples; i++)
            {
                double t = 1 == samples ? 0.5 : i / (double)(samples - 1)                                                                                                              ;
                double k    = row.KappaMax + (row.KappaMin - row.KappaMax) * t                                                                                                         ;
                var e       = EnergyAtKappa(k, row.AbsQ, true)                                                                                                                         ;
                lams[i]     = e.Lambda                                                                                                                                                 ;
                energies[i] = e.ETot                                                                                                                                                   ;
            }

            double kMid       = 0.5 * (row.KappaMin + row.KappaMax)                                                                                                                    ;
            var probeE        = EnergyAtKappa(kMid, row.AbsQ, true)                                                                                                                    ;
            double signedCDev = Q < 0 ? -probeE.ClosureDeviationMagnitude : probeE.ClosureDeviationMagnitude                                                                           ;
            double probePhi   = TAU * (1.0 + signedCDev)                                                                                                                               ;
            var probeS        = State(probeE.Lambda, probePhi)                                                                                                                         ;

            var result = new ReturnedEnergyIntervalResult(true, row.EMin, row.EMax, row.LambdaLMin, row.LambdaLMax, samples,
                lams, energies, probeE.Lambda, probePhi, probeS.ClosureDeviationMagnitude, probeS.RDev, probeS.C, probeS.Kappa,
                row.L, probeE.ETot)                                                                                                                                                    ;
            IntervalCache[key] = result                                                                                                                                                ;
            return result                                                                                                                                                              ;
        }

    }
}


#endregion

#region Radial return and compatible configurations
public partial class OmnisyndeticBaryonCalculator {

    public static class InputParser {
        public struct ParsedInput {
            public string Raw                                                                                                                                                          ;
            public bool HasFlavourLetters                                                                                                                                              ;
            public bool HasStepVector                                                                                                                                                  ;
            public string FlavourSanitised                                                                                                                                             ;
            public int NU, ND, NS, NC, NB                                                                                                                                              ;
            public int StepA, StepB, StepC                                                                                                                                             ;
            public int FlavourCount                                                                                                                                                    ;
            public int StepCount                                                                                                                                                       ;
            public string ParseError                                                                                                                                                   ;

            public int TotalQuarks => NU + ND + NS + NC + NB                                                                                                                           ;
            public bool IsComplete => string.IsNullOrEmpty(ParseError) &&
                ((HasStepVector && 3 == StepCount) || (HasFlavourLetters && 3 == FlavourCount))                                                                                        ;
        }

        public struct CheckResult {
            public bool Ok                                                                                                                                                             ;
            public string Reason                                                                                                                                                       ;
        }

        private static readonly Regex FlavourPattern = new Regex(@"^[udscb]{3}$", RegexOptions.CultureInvariant)                                                                       ;
        private static readonly Regex VectorPattern = new Regex(
            @"^(?:s\s*=\s*)?(?:\(\s*([1-5])\s*(?:,\s*|\s+)?([1-5])\s*(?:,\s*|\s+)?([1-5])\s*\)|([1-5])\s*(?:,\s*|\s+)?([1-5])\s*(?:,\s*|\s+)?([1-5]))$",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)                                                                                                                   ;
        private static readonly Regex DisplayPattern = new Regex(
            @"^([udscb]{3})\s*·\s*s\s*=\s*\(\s*([1-5])\s*,\s*([1-5])\s*,\s*([1-5])\s*\)$",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)                                                                                                                   ;

        public static ParsedInput ParseFlavourOrSteps(string raw) {
            string s = (raw ?? string.Empty).Trim().ToLowerInvariant()                                                                                                                 ;
            var p = new ParsedInput { Raw = raw ?? string.Empty, ParseError = "" }                                                                                                     ;
            Match display = DisplayPattern.Match(s)                                                                                                                                    ;
            if (display.Success) {
                int a = int.Parse(display.Groups[2].Value)                                                                                                                             ;
                int b = int.Parse(display.Groups[3].Value)                                                                                                                             ;
                int c = int.Parse(display.Groups[4].Value)                                                                                                                             ;
                string expected = new string(new[] { FlavourForStep(a), FlavourForStep(b), FlavourForStep(c) })                                                                        ;
                if (expected != display.Groups[1].Value) {
                    p.ParseError = "Flavour letters and winding depths disagree."                                                                                                      ;
                    return p                                                                                                                                                           ;
                }
                SetVector(ref p, a, b, c)                                                                                                                                              ;
                return p                                                                                                                                                               ;
            }
            if (FlavourPattern.IsMatch(s)) {
                SetVector(ref p, StepForFlavour(s[0]), StepForFlavour(s[1]), StepForFlavour(s[2]))                                                                                     ;
                p.HasStepVector     = false                                                                                                                                            ;
                p.StepCount         = 0                                                                                                                                                ;
                p.HasFlavourLetters = true                                                                                                                                             ;
                p.FlavourCount      = 3                                                                                                                                                ;
                p.FlavourSanitised  = s                                                                                                                                                ;
                foreach (char ch in s) {
                    switch (ch) {
                        case 'u': p.NU++; break;
                        case 'd': p.ND++; break;
                        case 's': p.NS++; break;
                        case 'c': p.NC++; break;
                        case 'b': p.NB++; break;
                    }
                }
                return p                                                                                                                                                               ;
            }
            Match vector = VectorPattern.Match(s)                                                                                                                                      ;
            if (vector.Success) {
                int offset = vector.Groups[1].Success ? 1 : 4                                                                                                                          ;
                SetVector(ref p, int.Parse(vector.Groups[offset].Value),
                    int.Parse(vector.Groups[offset + 1].Value), int.Parse(vector.Groups[offset + 2].Value))                                                                            ;
                return p                                                                                                                                                               ;
            }
            p.ParseError = "Enter exactly three flavours (uud), three steps (1,1,2), " +
                "or s=(1,1,2). Only winding depths 1–5 are active."                                                                                                                    ;
            return p                                                                                                                                                                   ;
        }

        private static void SetVector(ref ParsedInput p, int a, int b, int c) {
            p.StepA         = a; p.StepB = b; p.StepC = c                                                                                                                             ;
            p.StepCount     = 3                                                                                                                                                        ;
            p.HasStepVector = true                                                                                                                                                     ;
        }

        public static CheckResult BookkeepingOK(ParsedInput p, int Q, double spin) {
            if (!p.IsComplete) return new CheckResult {
                Ok = false,
                Reason = string.IsNullOrEmpty(p.ParseError) ? "The winding record is incomplete." : p.ParseError
            }                                                                                                                                                                          ;
            if (Math.Abs(spin - 0.5) > 1e-9 && Math.Abs(spin - 1.5) > 1e-9)
                return new CheckResult { Ok = false, Reason = "Only the 1/2 and 3/2 ground-state correspondence is defined." }                                                         ;

            int returnedQ = DeriveBooleanCharge(p.StepA, p.StepB, p.StepC).QCount                                                                                                      ;
            if (returnedQ != Q) return new CheckResult {
                Ok = false,
                Reason = $"Charge mismatch: the Boolean winding returns Qcnt={returnedQ}, not {Q}."
            }                                                                                                                                                                          ;
            bool aligned = p.StepA == p.StepB && p.StepB == p.StepC                                                                                                                    ;
            if (aligned && Math.Abs(spin - 0.5) < 1e-9) return new CheckResult {
                Ok = false,
                Reason = "The aligned 111, 222, 333, 444 and 555 ground-state records return spin 3/2."
            }                                                                                                                                                                          ;
            return new CheckResult { Ok = true, Reason = string.Empty }                                                                                                                ;
        }

        private static int StepForFlavour(char ch) {
            switch (ch) {
                case 'u': return 1                                                                                                                                                     ;
                case 'd': return 2                                                                                                                                                     ;
                case 's': return 3                                                                                                                                                     ;
                case 'c': return 4                                                                                                                                                     ;
                case 'b': return 5                                                                                                                                                     ;
                default: return 0                                                                                                                                                      ;
            }
        }
    }


    public readonly struct BooleanChargeReturn {
        public readonly string TerminalTF                                                                                                                                              ;
        public readonly int NPlus                                                                                                                                                      ;
        public readonly int QCount                                                                                                                                                     ;
        public readonly int Insertion                                                                                                                                                  ;

        public BooleanChargeReturn(int stepA, int stepB, int stepC) {
            TerminalTF = TerminalForStep(stepA) + TerminalForStep(stepB) + TerminalForStep(stepC)                                                                                      ;
            NPlus = (IsFTerminal(stepA) ? 1 : 0)
                + (IsFTerminal(stepB) ? 1 : 0)
                + (IsFTerminal(stepC) ? 1 : 0)                                                                                                                                         ;
            QCount    = NPlus - 1                                                                                                                                                      ;
            Insertion = -QCount                                                                                                                                                        ;
        }
    }

    public static bool IsFTerminal(int step) {
        switch (step) {
            case 1:
            case 4:
                return true                                                                                                                                                            ;
            case 2:
            case 3:
            case 5:
                return false                                                                                                                                                           ;
            default:
                throw new ArgumentOutOfRangeException(nameof(step), step,
                    "A witness displacement must be in the range 1 to 5.")                                                                                                             ;
        }
    }

    public static string TerminalForStep(int step) => IsFTerminal(step) ? "F" : "T"                                                                                                    ;

    public static BooleanChargeReturn DeriveBooleanCharge(int stepA, int stepB, int stepC) =>
        new BooleanChargeReturn(stepA, stepB, stepC)                                                                                                                                   ;

    public static char FlavourForStep(int step) {
        switch (step) {
            case 1: return 'u'                                                                                                                                                         ;
            case 2: return 'd'                                                                                                                                                         ;
            case 3: return 's'                                                                                                                                                         ;
            case 4: return 'c'                                                                                                                                                         ;
            case 5: return 'b'                                                                                                                                                         ;
            default: throw new ArgumentOutOfRangeException(nameof(step), step,
                "A witness displacement must be in the range 1 to 5.")                                                                                                                 ;
        }
    }

    public readonly struct FinitePosition {
        public readonly int L                                                                                                                                                          ;
        public readonly int? U                                                                                                                                                         ;

        public FinitePosition(int l, int? u) {
            L = l                                                                                                                                                                      ;
            U = u                                                                                                                                                                      ;
        }
    }

    public struct ReturnedPositionResult {
        public bool Ok                                                                                                                                                                 ;
        public string Reason                                                                                                                                                           ;
        public string Sector                                                                                                                                                           ;
        public int L                                                                                                                                                                   ;
        public int? U                                                                                                                                                                  ;
        public int StrangeDepth                                                                                                                                                        ;
        public int CharmDepth                                                                                                                                                          ;
        public int BottomDepth                                                                                                                                                         ;
        public string Comment                                                                                                                                                          ;
    }

    public static class ReturnedPositionRules {
        public static List<FinitePosition> DeriveCompatiblePositions(InputParser.ParsedInput p, int Q) {
            var positions = new List<FinitePosition>(2)                                                                                                                                ;
            if (!p.IsComplete || DeriveBooleanCharge(p.StepA, p.StepB, p.StepC).QCount != Q) {
                return positions                                                                                                                                                       ;
            }
            int n3 = CountStep(p, 3)                                                                                                                                                   ;
            int n4 = CountStep(p, 4)                                                                                                                                                   ;
            int n5 = CountStep(p, 5)                                                                                                                                                   ;
            int m  = Math.Abs(Q)                                                                                                                                                       ;
            bool aligned = p.StepA == p.StepB && p.StepB == p.StepC                                                                                                                    ;

            if (n5 > 0) {
                if (2 == m) {
                    return positions                                                                                                                                                   ;
                }
                int L = n5 >= 2 ? 7 : (0 == m && 0 == n4 ? 5 : 6)                                                                                                                      ;
                positions.Add(new FinitePosition(L, null))                                                                                                                             ;
                return positions                                                                                                                                                       ;
            }

            if (n4 > 0) {
                int L                                                                                                                                                                  ;
                if (0 == m) {
                    L = 1 + n4                                                                                                                                                         ;
                }
                else if (1 == m) {
                    L = 2 + n4                                                                                                                                                         ;
                }
                else if (2 == m && (1 == n4 || 2 == n4)) {
                    L = 6                                                                                                                                                              ;
                }
                else if (2 == m && 3 == n4) {
                    L = 7                                                                                                                                                              ;
                }
                else return positions                                                                                                                                                  ;
                positions.Add(new FinitePosition(L, 7))                                                                                                                                ;
                return positions                                                                                                                                                       ;
            }

            if (aligned) {
                if (1 == p.StepA) {
                    positions.Add(new FinitePosition(5, 6))                                                                                                                            ;
                }
                else if (2 == p.StepA) {
                    positions.Add(new FinitePosition(2, 4))                                                                                                                            ;
                }
                else if (3 == p.StepA) {
                    positions.Add(new FinitePosition(3, 6))                                                                                                                            ;
                }
                return positions                                                                                                                                                       ;
            }

            if (0 != m && 1 != m) {
                return positions                                                                                                                                                       ;
            }
            int ordinaryL = 0 == m ? 1 : 2                                                                                                                                             ;
            int Uloc = 3 + n3                                                                                                                                                          ;
            int Uout = Uloc + 1                                                                                                                                                        ;
            positions.Add(new FinitePosition(ordinaryL, Uloc))                                                                                                                         ;
            positions.Add(new FinitePosition(ordinaryL, Uout))                                                                                                                         ;
            return positions                                                                                                                                                           ;
        }

        public static ReturnedPositionResult DeriveReturnedPosition(InputParser.ParsedInput p, int Q, double spin) {
            if (!p.IsComplete) return Fail(
                string.IsNullOrEmpty(p.ParseError) ? "Incomplete WDV." : p.ParseError,
                "invalid input", 0, 0, 0)                                                                                                                                              ;
            int derivedQ = DeriveBooleanCharge(p.StepA, p.StepB, p.StepC).QCount                                                                                                       ;
            if (Q != derivedQ) return Fail($"Winding charge is {derivedQ}, not {Q}.", "invalid charge", 0, 0, 0)                                                                       ;
            if (Math.Abs(spin - 0.5) > 1e-9 && Math.Abs(spin - 1.5) > 1e-9) {
                return Fail("Only spin 1/2 and 3/2 are defined in the ground-state correspondence.", "invalid spin", 0, 0, 0)                                                          ;
            }
            if (p.StepA == p.StepB && p.StepB == p.StepC && Math.Abs(spin - 0.5) < 1e-9) {
                return Fail("Aligned winding returns only spin 3/2.", "invalid spin", 0, 0, 0)                                                                                         ;
            }
            int n3                         = CountStep(p, 3)                                                                                                                           ;
            int n4                         = CountStep(p, 4)                                                                                                                           ;
            int n5                         = CountStep(p, 5)                                                                                                                           ;
            int z                          = Math.Abs(Q)                                                                                                                               ;
            bool isSpin32                  = Math.Abs(spin - 1.5) < 1e-9                                                                                                               ;
            List<FinitePosition> positions = DeriveCompatiblePositions(p, Q)                                                                                                           ;

            string sector = n5 > 0 ? "bottom" : n4 > 0 ? "charm" : "light/strange"                                                                                                     ;
            if (0 == positions.Count) {
                string reason = n5 > 0
                    ? "Class 5 returns only |Q| = 0 or 1."
                    : n4 > 0
                        ? "Class 4 returns only the charge-conditioned positions."
                        : "No compatible inner finite position is returned."                                                                                                           ;
                return Fail(reason, sector, n3, n4, n5)                                                                                                                                ;
            }

            int selectedIndex       = positions.Count > 1 && isSpin32 ? positions.Count - 1 : 0                                                                                        ;
            FinitePosition selected = positions[selectedIndex]                                                                                                                         ;
            bool aligned = p.StepA == p.StepB && p.StepB == p.StepC                                                                                                                    ;
            string text                                                                                                                                                                ;
            if (n5 > 0) text = $"Winding depth five: U=∅; L={selected.L}."                                                                                                             ;
            else if (n4 > 0) text = $"Winding depth four: U=7; n4={n4}; |Q|={z}; L={selected.L}."                                                                                      ;
            else if (aligned) text = $"Symmetry-aligned ordinary return: L={selected.L}; U={selected.U}."                                                                              ;

            else text = $"Ordinary local/outward relation {FormatPositions(positions)}; selected [{selected.L},{selected.U}]."                                                         ;

            return new ReturnedPositionResult {
                Ok = true,
                Sector = sector,
                L = selected.L,
                U = selected.U,
                StrangeDepth = n3,
                CharmDepth = n4,
                BottomDepth = n5,
                Comment = text
            }                                                                                                                                                                          ;
        }

        private static string FormatPositions(List<FinitePosition> positions) {
            var values = new string[positions.Count]                                                                                                                                   ;
            for (int i = 0; i < positions.Count; i++)
                values[i] = $"[{positions[i].L},{(positions[i].U.HasValue ? positions[i].U.Value.ToString() : "∅")}]"                                                                  ;
            return string.Join(" · ", values)                                                                                                                                          ;
        }

        private static int CountStep(InputParser.ParsedInput p, int value) {
            int count = 0                                                                                                                                                              ;
            if (p.StepA == value) {
                count++                                                                                                                                                                ;
            }
            if (p.StepB == value) {
                count++                                                                                                                                                                ;
            }
            if (p.StepC == value) {
                count++                                                                                                                                                                ;
            }
            return count                                                                                                                                                               ;
        }

        private static ReturnedPositionResult Fail(string reason, string sector, int nS, int nC, int nB) {
            return new ReturnedPositionResult {
                Ok = false,
                Reason = reason,
                Sector = sector,
                L = 0,
                U = null,
                StrangeDepth = nS,
                CharmDepth = nC,
                BottomDepth = nB
            }                                                                                                                                                                          ;
        }
    }

}

#endregion
