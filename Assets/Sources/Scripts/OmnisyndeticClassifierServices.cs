// OmnisyndeticClassifierServices: Exports the valriables needed for the full audit of the goemetry and tables
using System.Collections.Generic                                                                                                                                                       ;
using System.Globalization                                                                                                                                                             ;
using System.IO.Compression                                                                                                                                                            ;
using System.IO                                                                                                                                                                        ;
using System.Linq                                                                                                                                                                      ;
using System.Runtime.InteropServices                                                                                                                                                   ;
using System.Text.RegularExpressions                                                                                                                                                   ;
using System.Text                                                                                                                                                                      ;
using System                                                                                                                                                                           ;
using UnityEngine                                                                                                                                                                      ;
#if UNITY_EDITOR
using UnityEditor                                                                                                                                                                      ;
#endif


#region Reference catalogue
public static class OmnisyndeticCatalogueStatus {
    private sealed class Reference {
        public readonly string Status                                                                                                                                                  ;
        public readonly double Mass                                                                                                                                                    ;
        public Reference(string status, double mass) { Status = status; Mass = mass; }
    }
    private static readonly Dictionary<string, Reference> Records = new Dictionary<string, Reference>(StringComparer.Ordinal) {
        { "Proton", new Reference("****", 938.272088160000) },
        { "Sigma+", new Reference("****", 1189.370000000000) },
        { "Neutron", new Reference("****", 939.565420520000) },
        { "Lambda0", new Reference("****", 1115.683000000000) },
        { "Sigma0", new Reference("****", 1192.642000000000) },
        { "Xi0", new Reference("****", 1314.860000000000) },
        { "Sigma-", new Reference("****", 1197.449000000000) },
        { "Xi-", new Reference("****", 1321.710000000000) },
        { "Delta(1232)++", new Reference("****", 1232.000000000000) },
        { "Delta(1232)+", new Reference("****", 1232.000000000000) },
        { "Sigma(1385)+", new Reference("****", 1382.830000000000) },
        { "Delta(1232)0", new Reference("****", 1232.000000000000) },
        { "Sigma(1385)0", new Reference("****", 1383.700000000000) },
        { "Xi(1530)0", new Reference("****", 1531.800000000000) },
        { "Delta(1232)-", new Reference("****", 1232.000000000000) },
        { "Sigma(1385)-", new Reference("****", 1387.200000000000) },
        { "Xi(1530)-", new Reference("****", 1535.000000000000) },
        { "Omega(1672)-", new Reference("****", 1672.450000000000) },
        { "Sigma_c(2455)++", new Reference("****", 2453.970000000000) },
        { "Sigma_c(2520)++", new Reference("****", 2518.410000000000) },
        { "Lambda_c+", new Reference("****", 2286.460000000000) },
        { "Sigma_c(2455)+", new Reference("****", 2452.900000000000) },
        { "Sigma_c(2520)+", new Reference("****", 2517.400000000000) },
        { "Xi_c+", new Reference("****", 2467.930000000000) },
        { "Xi'_c(2575)+", new Reference("****", 2578.200000000000) },
        { "Xi_c(2645)+", new Reference("****", 2645.100000000000) },
        { "Sigma_c(2455)0", new Reference("****", 2453.750000000000) },
        { "Sigma_c(2520)0", new Reference("****", 2518.480000000000) },
        { "Xi_c0", new Reference("****", 2470.440000000000) },
        { "Xi'_c(2575)0", new Reference("****", 2578.700000000000) },
        { "Xi_c(2645)0", new Reference("****", 2646.160000000000) },
        { "Omega_c0", new Reference("****", 2695.200000000000) },
        { "Omega_c(2770)0", new Reference("****", 2766.000000000000) },
        { "Xi_cc++", new Reference("****", 3621.700000000000) },
        { "Xi_cc+", new Reference("LHCb 2026", 3619.970000000000) },
        { "Omega_cc+", new Reference("LHCb 2026", 3725.900000000000) },
        { "Omega_ccc++", new Reference("unmeasured", double.NaN) },
        { "Sigma_b+", new Reference("****", 5811.300000000000) },
        { "Sigma_b*+", new Reference("****", 5830.320000000000) },
        { "Lambda_b0", new Reference("****", 5619.600000000000) },
        { "Sigma_b0", new Reference("unmeasured", double.NaN) },
        { "Sigma_b*0", new Reference("unmeasured", double.NaN) },
        { "Xi_b0", new Reference("****", 5791.900000000000) },
        { "Xi_b*(5945)0", new Reference("****", 5952.300000000000) },
        { "Sigma_b-", new Reference("****", 5815.500000000000) },
        { "Sigma_b*-", new Reference("****", 5834.740000000000) },
        { "Xi_b-", new Reference("****", 5797.000000000000) },
        { "Xi'_b(5935)-", new Reference("***", 5934.900000000000) },
        { "Xi_b*(5955)-", new Reference("****", 5955.500000000000) },
        { "Omega_b-", new Reference("****", 6045.800000000000) },
        { "Omega_b*-", new Reference("unmeasured", double.NaN) },
        { "Xi_bb0", new Reference("unmeasured", double.NaN) },
        { "Xi_bb-", new Reference("unmeasured", double.NaN) },
        { "Omega_bb-", new Reference("unmeasured", double.NaN) },
        { "Omega_bbb-", new Reference("unmeasured", double.NaN) },
    }                                                                                                                                                                                  ;
    public static string Get(string name) {
        return Records.TryGetValue(name ?? "", out Reference record) ? record.Status : "not listed"                                                                                    ;
    }
    public static double AuditMass(string name, double originalMass) {
        if (!Records.TryGetValue(name ?? "", out Reference record)) {
            return double.NaN                                                                                                                                                          ;
        }
        if (record.Status == "unmeasured") {
            return double.NaN                                                                                                                                                          ;
        }
        if (!double.IsFinite(originalMass)) {
            return double.NaN                                                                                                                                                          ;
        }
        return record.Mass                                                                                                                                                             ;
    }
}


#endregion

#region Structural daughter candidates
public static class OmnisyndeticCompletionDecay
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture                                                                                                             ;

    public sealed class Slot
    {
        public int Id                                                                                                                                                                  ;
        public string Profile, Orientation, Flavour                                                                                                                                    ;
        public int A, B, C, Q, L                                                                                                                                                       ;
        public int? U                                                                                                                                                                  ;
        public double Spin                                                                                                                                                             ;
        public double EMin, EMax, KMin, KMax, CMin, CMax                                                                                                                               ;
        public double LambdaLMin, LambdaLMax, LambdaUMin, LambdaUMax                                                                                                                   ;
        public bool HasInterval                                                                                                                                                        ;
        public double CL, CU                                                                                                                                                           ; // Branch coherence at the returned κ midpoint; CU is NaN at U=∅.
        public int UOrdinal => U ?? 8                                                                                                                                                  ; // Comparison order only; 8 is not a radial root.
        public int Rcnt => new HashSet<char>(Profile).Count                                                                                                                            ; // R: indexed depth diversity (§14.9.2)
        public double EchoSum => Profile.Sum(k => 1.0/(6-(k-'0')))                                                                                                                     ;
        public string LgtBln => new string(Profile.Select(k => k=='4'?'1':k=='5'?'2':k).ToArray())                                                                                     ; // Boolean light counterpart s(k): 4→1, 5→2 (§14.9.1)
        public string Truth => new string(Profile.Select(k => k=='1'||k=='4'?'F':'T').ToArray())                                                                                       ;
        public string AntipodalRoles => new string(Profile.Select(k => k>='4'?'1':'0').ToArray())                                                                                      ;
        public string Cell => "⟨" + L + "," + (U.HasValue ? U.Value.ToString(Inv) : "∅") + "⟩"                                                                                         ;
        public string IdText => Profile + " · J=" + (Spin > 1.0 ? "3/2" : "1/2") + (Orientation == "unordered" ? "" : " · cyc " + Orientation)                                         ;
        public string CellPos => OmnisyndeticCompletionDecay.CellPos(L, U)                                                                                                             ; // returned cell positions on seven strata
        public int Width => U.HasValue ? U.Value - L : -1                                                                                                                              ;
    }

    public sealed class Link
    {
        public Slot Parent, Daughter                                                                                                                                                   ;
        public string Operation, UStatus, CStatus, Witness, SignedDifference                                                                                                           ;
        public int ChargeOut, FGain, FLoss, RoleChanges, WidthChange, DDistance                                                                                                        ;
        public bool WidthComparable                                                                                                                                                    ;
        public bool UpperCertified => Parent.U.HasValue && Daughter.U.HasValue                                                                                                         ;
        public string DaughterLabel => Daughter.IdText + " " + Daughter.Cell                                                                                                           ;
    }

    public sealed class Record
    {
        public int A, B, C, Q                                                                                                                                                          ;
        public string Profile, Cyclic, Terminal                                                                                                                                        ;
        public List<Slot> Slots = new List<Slot>()                                                                                                                                     ;
        public List<Link> Links = new List<Link>()                                                                                                                                     ;
        public string Winding => "" + A + B + C                                                                                                                                        ;
    }

    public sealed class Result
    {
        public readonly List<Slot> Slots     = new List<Slot>()                                                                                                                        ;
        public readonly List<Link> Links     = new List<Link>()                                                                                                                        ;
        public readonly List<Record> Records = new List<Record>()                                                                                                                      ;
    }

    private static Result cached                                                                                                                                                       ;
    public static string RegressionNotice { get; private set; } = "";
    private const double CohTol  = 1e-9                                                                                                                                                ; // coherence tolerance
    private const double EchoTol = 1e-12                                                                                                                                               ; // echo tolerance

    public static Result Calculate()
    {
        if (cached != null) {
            return cached                                                                                                                                                              ;
        }
        var all           = new Result()                                                                                                                                               ;
        var slotByProfile = new Dictionary<string, List<Slot>>(StringComparer.Ordinal)                                                                                                 ;
        for (int a=1;a<=5;a++) for (int b=a;b<=5;b++) for (int c=b;c<=5;c++)
        {
            string profile=""+a+b+c                                                                                                                                                    ;
            int count=new HashSet<int>{a,b,c}.Count                                                                                                                                    ;
            var group=new List<Slot>()                                                                                                                                                 ;
            if(count>1)
            {
                AddSlot(all,group,a,b,c,profile,profile,0.5)                                                                                                                           ;
                if(count==3) {
                    AddSlot(all,group,a,b,c,profile,""+a+c+b,0.5)                                                                                                                      ;
                }
            }
            AddSlot(all,group,a,b,c,profile,"unordered",1.5)                                                                                                                           ;
            slotByProfile.Add(profile,group)                                                                                                                                           ;
        }
        if (all.Slots.Count!=75) {
            throw new InvalidOperationException("Expected 75 classifier organisations.")                                                                                               ;
        }

        var strictReach   = BuildReachability(false)                                                                                                                                   ;
        var mixedReach    = BuildReachability(true)                                                                                                                                    ;
        int baselineLinks = 0, terminalLinks=0, lowerOnlyLinks=0                                                                                                                       ;
        foreach(Slot parent in all.Slots) foreach(Slot daughter in all.Slots)
        {
            if(parent.Id==daughter.Id) {
                continue                                                                                                                                                               ;
            }
            string original=OriginalReason(parent,daughter,strictReach,mixedReach)                                                                                                     ;
            bool baseline=original!=null && AlignedAlternatives(parent,daughter)                                                                                                       ;
            bool terminal = baseline && AlignedTerminal(parent,daughter)                                                                                                               ;
            bool lower    = ConditionalLowerArc(parent,daughter,strictReach,mixedReach)                                                                                                ;
            if(baseline) {
                baselineLinks++                                                                                                                                                        ;
            }
            if(terminal) {
                terminalLinks++                                                                                                                                                        ;
            }
            if(lower && !terminal) {
                lowerOnlyLinks++                                                                                                                                                       ;
            }
            string reason=terminal?original:lower?"PROPOSED_SAME_UPPER_LOWER_ARC_COMPLETION":null                                                                                      ;
            if(reason==null) {
                continue                                                                                                                                                               ;
            }

            string witness = BestCompletedWitness(parent,daughter)                                                                                                                     ;
            string before  = witness.Substring(0,3), after=witness.Substring(4,3)                                                                                                      ;
            int gain       = 0,loss=0,flips=0                                                                                                                                          ;
            for(int i=0;i<3;i++)
            {
                bool wasF=IsF(before[i]), nowF=IsF(after[i])                                                                                                                           ;
                if(!wasF && nowF) {
                    gain++                                                                                                                                                             ;
                }
                if(wasF && !nowF) {
                    loss++                                                                                                                                                             ;
                }
                if((before[i]-'0')%2!=(after[i]-'0')%2) {
                    flips++                                                                                                                                                            ;
                }
            }
            bool comparable = parent.U.HasValue && daughter.U.HasValue                                                                                                                 ;
            int pWidth      = parent.Width,dWidth=daughter.Width                                                                                                                       ;
            var link=new Link {
                Parent=parent,Daughter=daughter,Witness=witness,
                ChargeOut=parent.Q-daughter.Q,FGain=gain,FLoss=loss,RoleChanges=flips,
                Operation=reason,
                UStatus=(parent.UOrdinal==daughter.UOrdinal?"SAME U":"LOWER U")+
                    (comparable?" / NUMERIC":" / ORDINAL ∅"),
                WidthComparable=comparable,
                WidthChange=comparable?dWidth-pWidth:0,
                DDistance=comparable?Math.Abs(dWidth-pWidth):-1,
                CStatus=CompareCoh(parent,daughter,reason),
                SignedDifference=SignedChange(witness)
            }                                                                                                                                                                          ;
            all.Links.Add(link)                                                                                                                                                        ;
        }
        for(int a=1;a<=5;a++) for(int b=1;b<=5;b++) for(int c=1;c<=5;c++)
        {
            string w=""+a+b+c, profile=Sorted(w)                                                                                                                                       ;
            var record=new Record {
                A=a,B=b,C=c,Q=Q(w),Profile=profile,
                Cyclic=CyclicRepresentative(w),
                Terminal=string.Concat(w.Select(x=>IsF(x)?"F":"T"))
            }                                                                                                                                                                          ;
            foreach(Slot slot in slotByProfile[profile])
                if(slot.Orientation=="unordered" || Orbit(slot).Contains(w)) {
                    record.Slots.Add(slot)                                                                                                                                             ;
                }
            var ids=new HashSet<int>(record.Slots.Select(x=>x.Id))                                                                                                                     ;
            record.Links.AddRange(all.Links.Where(x=>ids.Contains(x.Parent.Id)))                                                                                                       ;
            all.Records.Add(record)                                                                                                                                                    ;
        }
        if(all.Records.Count!=125) {
            throw new InvalidOperationException("Expected 125 original ordered WDVs; got "+all.Records.Count)                                                                          ;
        }
        if(baselineLinks!=2346 || terminalLinks!=2316 || lowerOnlyLinks!=3 || all.Links.Count!=2319)
        {
            RegressionNotice="Candidate audit differs: baseline "+baselineLinks+
                "/2346, terminal "+terminalLinks+"/2316, lower-only "+lowerOnlyLinks+
                "/3, total "+all.Links.Count+"/2319. Parent links remain visible; audit NOT passed."                                                                                   ;
            Debug.LogWarning("Omnisyndetic DECAY: "+RegressionNotice)                                                                                                                  ;
        }
        else RegressionNotice = ""                                                                                                                                                     ;
        cached                = all                                                                                                                                                    ;
        return all                                                                                                                                                                     ;
    }

    private static bool AlignedAlternatives(Slot parent,Slot daughter)
    {
        if(parent.Rcnt!=1) {
            return true                                                                                                                                                                ;
        }
        char original=parent.Profile[0]                                                                                                                                                ;
        string added=new string(daughter.Profile.Where(x=>x!=original).ToArray())                                                                                                      ;
        return added.Length>0 && daughter.Profile.Contains(original) &&
            added.Distinct().Count()==added.Length                                                                                                                                     ;
    }
    private static bool AlignedTerminal(Slot parent,Slot daughter)
    {
        if(parent.Rcnt!=1) {
            return true                                                                                                                                                                ;
        }
        return daughter.Spin==0.5 && (daughter.Rcnt!=3 || CyclicClass(daughter.Orientation)=="A")                                                                                      ;
    }
    private static bool SameUpperPath(Slot parent,Slot daughter,
        Dictionary<string,HashSet<string>> strictReach,
        Dictionary<string,HashSet<string>> mixedReach)
    {
        bool mixed=daughter.Rcnt>parent.Rcnt || (parent.Spin==1.5 && daughter.Spin==0.5)                                                                                               ;
        var reach=mixed?mixedReach:strictReach                                                                                                                                         ;
        foreach(string before in ComparisonOrientations(parent))
            foreach(string after in ComparisonOrientations(daughter))
                if(before==after || reach[before].Contains(after)) {
                    return true                                                                                                                                                        ;
                }
        return false                                                                                                                                                                   ;
    }
    private static IEnumerable<string> ComparisonOrientations(Slot slot)
    {
        if(slot.Spin==0.5) return new [] { slot.Orientation }                                                                                                                          ;
        return Orbit(slot)                                                                                                                                                             ; // Unordered J=3/2 class: all distinct permutations.
    }

    private static string OriginalReason(Slot parent,Slot daughter,
        Dictionary<string,HashSet<string>> strictReach,
        Dictionary<string,HashSet<string>> mixedReach)
    {
        if(parent.Id==daughter.Id || daughter.UOrdinal>parent.UOrdinal) {
            return null                                                                                                                                                                ;
        }
        if(daughter.UOrdinal<parent.UOrdinal)
        {
            if(parent.UOrdinal<=6 && daughter.CU<parent.CU-CohTol) {
                return null                                                                                                                                                            ;
            }
            if(parent.UOrdinal<=6 && daughter.Profile.Max(x=>x) > parent.Profile.Max(x=>x)+1) {
                return null                                                                                                                                                            ;
            }
            return "CROSS_UPPER_COMPLETED_DESCENT"                                                                                                                                     ;
        }
        string reason                                                                                                                                                                  ;
        if(parent.UOrdinal<=6)
        {
            if(daughter.Rcnt<parent.Rcnt || (parent.Spin==0.5 && daughter.Spin==1.5)) {
                return null                                                                                                                                                            ;
            }
            if(daughter.CU>parent.CU+CohTol) {
                reason="LIGHT_UPPER_C_GAIN"                                                                                                                                            ;
            }
            else if(Math.Abs(daughter.CU-parent.CU)<=CohTol)
            {
                if(parent.Spin==1.5 && daughter.Spin==0.5) {
                    reason="LIGHT_SPIN_RESOLUTION"                                                                                                                                     ;
                }
                else if(CyclicClass(parent.Orientation)=="B" && CyclicClass(daughter.Orientation)=="A") {
                    reason="LIGHT_CYCLIC_RESOLUTION"                                                                                                                                   ;
                }
                else return null                                                                                                                                                       ;
            }
            else return null                                                                                                                                                           ;
        }
        else
        {
            if(daughter.Rcnt<parent.Rcnt || (parent.Spin==0.5 && daughter.Spin==1.5)) {
                return null                                                                                                                                                            ;
            }
            if(daughter.Rcnt>parent.Rcnt) {
                reason="SAT_DIVERSIFICATION"                                                                                                                                           ;
            }
            else if(parent.Spin==1.5 && daughter.Spin==0.5) {
                reason="SAT_SPIN_RESOLUTION"                                                                                                                                           ;
            }
            else if(CyclicClass(parent.Orientation)=="B" && CyclicClass(daughter.Orientation)=="A") {
                reason="SAT_CYCLIC_RESOLUTION"                                                                                                                                         ;
            }
            else if(daughter.Rcnt>=2 && CyclicClass(parent.Orientation)==CyclicClass(daughter.Orientation)
                 && daughter.L<=parent.L && daughter.EchoSum<parent.EchoSum-EchoTol)
                reason="SAT_LOWER_ARC_ECHO_DESCENT"                                                                                                                                    ;
            else return null                                                                                                                                                           ;
        }
        return SameUpperPath(parent,daughter,strictReach,mixedReach)?reason:null                                                                                                       ;
    }
    private static bool ConditionalLowerArc(Slot parent,Slot daughter,
        Dictionary<string,HashSet<string>> strictReach,
        Dictionary<string,HashSet<string>> mixedReach)
    {
        if(parent.Id==daughter.Id || parent.UOrdinal!=daughter.UOrdinal || parent.UOrdinal>6) {
            return false                                                                                                                                                               ;
        }
        if(daughter.L>=parent.L || daughter.CL<=parent.CL+CohTol) {
            return false                                                                                                                                                               ;
        }
        if(Math.Abs(daughter.Q)>=Math.Abs(parent.Q) || daughter.Rcnt<parent.Rcnt) {
            return false                                                                                                                                                               ;
        }
        if(daughter.Spin!=0.5) {
            return false                                                                                                                                                               ;
        }
        if(daughter.Rcnt==3 && CyclicClass(daughter.Orientation)!="A") {
            return false                                                                                                                                                               ;
        }
        if(!AlignedAlternatives(parent,daughter)) {
            return false                                                                                                                                                               ;
        }
        return SameUpperPath(parent,daughter,strictReach,mixedReach)                                                                                                                   ;
    }
    private static string CombinedReason(Slot parent,Slot daughter,
        Dictionary<string,HashSet<string>> strictReach,
        Dictionary<string,HashSet<string>> mixedReach)
    {
        string baseline=OriginalReason(parent,daughter,strictReach,mixedReach)                                                                                                         ;
        if(baseline!=null && AlignedAlternatives(parent,daughter) && AlignedTerminal(parent,daughter)) {
            return baseline                                                                                                                                                            ;
        }
        return ConditionalLowerArc(parent,daughter,strictReach,mixedReach)
            ? "PROPOSED_SAME_UPPER_LOWER_ARC_COMPLETION" : null                                                                                                                        ;
    }
    private static string CyclicClass(string w)
    {
        if(w==null || w.Length!=3 || new HashSet<char>(w).Count!=3) {
            return "-"                                                                                                                                                                 ;
        }
        string sorted=Sorted(w)                                                                                                                                                        ;
        return CyclicRotations(sorted).Contains(w)?"A":"B"                                                                                                                             ;
    }
    private static Dictionary<string,HashSet<string>> BuildReachability(bool allowMixed)
    {
        var windings=new List<string>()                                                                                                                                                ;
        for(int a=1;a<=5;a++)for(int b=1;b<=5;b++)for(int c=1;c<=5;c++)windings.Add(""+a+b+c);
        var edge=new Dictionary<string,HashSet<string>>(StringComparer.Ordinal)                                                                                                        ;
        foreach(string w in windings)
        {
            var next=new HashSet<string>(StringComparer.Ordinal)                                                                                                                       ;
            for(int i=0;i<3;i++)
            {
                char k=w[i]                                                                                                                                                            ;
                if(k>'1') {
                    next.Add(w.Substring(0,i)+(char)(k-1)+w.Substring(i+1))                                                                                                            ;
                }
                else if(allowMixed) {
                    next.Add(w.Substring(0,i)+'2'+w.Substring(i+1))                                                                                                                    ;
                }
            }
            if(CyclicClass(w)=="B")
                foreach(string t in windings)
                    if(Sorted(w)==Sorted(t) && CyclicClass(t)=="A") {
                        next.Add(t)                                                                                                                                                    ;
                    }
            edge[w]=next                                                                                                                                                               ;
        }
        var reach=new Dictionary<string,HashSet<string>>(StringComparer.Ordinal)                                                                                                       ;
        foreach(string w in windings)
        {
            var seen    = new HashSet<string>(StringComparer.Ordinal)                                                                                                                  ;
            var pending = new Stack<string>(edge[w])                                                                                                                                   ;
            while(pending.Count>0)
            {
                string v=pending.Pop()                                                                                                                                                 ;
                if(!seen.Add(v)) {
                    continue                                                                                                                                                           ;
                }
                foreach(string v2 in edge[v])if(!seen.Contains(v2))pending.Push(v2)                                                                                                    ;
            }
            reach[w]=seen                                                                                                                                                              ;
        }
        return reach                                                                                                                                                                   ;
    }
    private static string BestCompletedWitness(Slot parent,Slot daughter)
    {
        string best=null;int score=int.MaxValue;
        foreach(string a in Orbit(parent))foreach(string b in Orbit(daughter))
        {
            int distance=0;for(int i=0;i<3;i++)distance+=Math.Abs(a[i]-b[i]);
            if(distance<score || (distance==score &&
                (best==null || string.CompareOrdinal(a+">"+b,best)<0)))
            { best=a+">"+b;score=distance; }
        }
        return best                                                                                                                                                                    ;
    }
    private static bool IsF(char c) => c == '1' || c == '4'                                                                                                                            ;
    private static int Q(string w) => w.Count(IsF) - 1                                                                                                                                 ;
    private static string Sorted(string w) => new string(w.OrderBy(x => x).ToArray())                                                                                                  ;
    private static string CyclicRepresentative(string w)
    {
        var orbit = CyclicRotations(w)                                                                                                                                                 ;
        orbit.Sort(StringComparer.Ordinal)                                                                                                                                             ;
        return orbit[0]                                                                                                                                                                ;
    }
    private static List<string> CyclicRotations(string w) => new List<string> { w, w.Substring(1, 2) + w[0], "" + w[2] + w[0] + w[1] }                                                 ;
    private static List<string> Orbit(Slot slot)
    {
        if (slot.Spin == 0.5) {
            return CyclicRotations(slot.Orientation).Distinct().ToList()                                                                                                               ;
        }
        string w   = slot.Profile                                                                                                                                                      ;
        var result = new HashSet<string>(StringComparer.Ordinal)                                                                                                                       ;
        foreach (string p in CyclicRotations(w)) { result.Add(p); result.Add("" + p[0] + p[2] + p[1]); }
        return result.OrderBy(x => x).ToList()                                                                                                                                         ;
    }
    private static string SignedChange(string witness)
    {
        string a = witness.Substring(0,3), b = witness.Substring(4,3)                                                                                                                  ;
        var sb   = new StringBuilder()                                                                                                                                                 ;
        for (int i=0;i<3;i++)
        {
            if (i>0) {
                sb.Append('/')                                                                                                                                                         ;
            }
            int v = (IsF(b[i])?1:0) - (IsF(a[i])?1:0)                                                                                                                                  ;
            sb.Append(v>0?"+":""); sb.Append(v.ToString(Inv));
        }
        return sb.ToString()                                                                                                                                                           ;
    }
    private static string CompareCoh(Slot parent,Slot daughter,string reason)
    {
        if(reason=="PROPOSED_SAME_UPPER_LOWER_ARC_COMPLETION") {
            return "LOWER C GAIN"                                                                                                                                                      ;
        }
        if(parent.UOrdinal>6) {
            return "SATURATED U; NO U-COHERENCE GATE"                                                                                                                                  ;
        }
        if(!double.IsFinite(parent.CU) || !double.IsFinite(daughter.CU)) {
            return "UPPER C UNAVAILABLE"                                                                                                                                               ;
        }
        if(daughter.CU>parent.CU+CohTol) {
            return "UPPER C GAIN"                                                                                                                                                      ;
        }
        if(daughter.CU<parent.CU-CohTol) {
            return "UPPER C LOSS"                                                                                                                                                      ;
        }
        return "UPPER C EQUAL"                                                                                                                                                         ;
    }
    private static void AddSlot(Result result, List<Slot> group, int a,int b,int c,string profile,string orientation,double spin)
    {
        var p    = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(profile)                                                                                               ;
        int q    = OmnisyndeticBaryonCalculator.ChargeFromStepVector(a,b,c)                                                                                                            ;
        var cell = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(p,q,spin)                                                                                 ;
        if (!cell.Ok) {
            throw new InvalidOperationException("No classified cell for " + profile + " spin " + spin + ": " + cell.Reason)                                                            ;
        }
        var slot = new Slot {
            Id = result.Slots.Count, A=a,B=b,C=c, Profile=profile, Orientation=orientation, Spin=spin,Q=q,L=cell.L,U=cell.U,
            Flavour = "" + OmnisyndeticBaryonCalculator.FlavourForStep(a) + OmnisyndeticBaryonCalculator.FlavourForStep(b) + OmnisyndeticBaryonCalculator.FlavourForStep(c)
        }                                                                                                                                                                              ;
        if (OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(slot.L,slot.U,q,out var exact))
        {
            slot.HasInterval = true                                                                                                                                                    ;
            slot.EMin        = exact.EMin; slot.EMax=exact.EMax; slot.KMin=exact.KappaMin; slot.KMax=exact.KappaMax                                                                   ;
            slot.CMin        = exact.CMin; slot.CMax=exact.CMax                                                                                                                       ;
            slot.LambdaLMin  = exact.LambdaLMin; slot.LambdaLMax=exact.LambdaLMax                                                                                                     ;
            slot.LambdaUMin  = exact.LambdaUMin; slot.LambdaUMax=exact.LambdaUMax                                                                                                     ;
            if(!OmnisyndeticBaryonCalculator.Register.TryGetReturnedMidpointCoherence(
                slot.L,slot.U,q,out slot.CL,out slot.CU))
                throw new InvalidOperationException("Midpoint C not returned for "+slot.Cell)                                                                                          ;
        }
        else throw new InvalidOperationException("No original returned interval for "+slot.Cell)                                                                                       ;
        group.Add(slot); result.Slots.Add(slot);
    }

    public static string CellPos(int lower,int? upper) // cell position display on the seven-stratum line
    {
        var sb    = new StringBuilder()                                                                                                                                                ;
        int strtm = 1                                                                                                                                                                  ; // stratum
        for (;strtm<=7;strtm++)
        {
            if (strtm>1) {
                sb.Append(' ')                                                                                                                                                         ;
            }
            bool inside = upper.HasValue && strtm>=lower && strtm<=upper.Value                                                                                                         ;
            sb.Append(strtm); sb.Append(strtm==lower?'◆':upper.HasValue && strtm==upper.Value?'◆':inside?'●':'·');
        }
        if (!upper.HasValue) {
            sb.Append("  U=∅")                                                                                                                                                         ;
        }
        return sb.ToString()                                                                                                                                                           ;
    }
    public static string CellP(int lower,int? upper) // stratum measures P_L and P_U for the returned cell
    {
        string a = OmnisyndeticBaryonCalculator.Register.GetStratumMeasure(lower).ToString("F6",Inv)                                                                                   ;
        string b = upper.HasValue ? OmnisyndeticBaryonCalculator.Register.GetStratumMeasure(upper.Value).ToString("F6",Inv) : "∅"                                                      ;
        return a + " → " + b + " rad"                                                                                                                                                  ;
    }
    public static double CurvatureK(int k)
    {
        if (k<2 || k>4) {
            return double.NaN                                                                                                                                                          ;
        }
        double a   = OmnisyndeticBaryonCalculator.Register.GetStratumCentre(k+1)                                                                                                       ;
        double den = OmnisyndeticBaryonCalculator.Register.GetStratumCentre(6)                                                                                                         ;
        return (a/den)*(a/den)                                                                                                                                                         ;
    }
    public static string Num(double v,int places=9) => double.IsFinite(v)?v.ToString("F"+places,Inv):""                                                                                ;
}


#endregion

#region Decay comparisons
public static class OmnisyndeticDecayRules
{
    public readonly struct PositionComparison
    {
        public readonly bool Comparable                                                                                                                                                ;
        public readonly int ParentSpan                                                                                                                                                 ;
        public readonly int DaughterSpan                                                                                                                                               ;
        public readonly int Distance                                                                                                                                                   ;
        public readonly string ClassifierRule                                                                                                                                          ;
        public readonly string Scope                                                                                                                                                   ;
        public PositionComparison(bool comparable, int parent, int daughter, int distance, string rule, string scope)
        { Comparable = comparable; ParentSpan = parent; DaughterSpan = daughter; Distance = distance;
          ClassifierRule = rule; Scope = scope; }
    }

    public static PositionComparison Compare(int parentL, int? parentU, int daughterL, int? daughterU)
    {
        if (parentL < 1 || daughterL < 1 || !parentU.HasValue || !daughterU.HasValue)
            return new PositionComparison(false,0,0,-1,"UNRESOLVED U=∅",
                "No numerical upper comparison is determined for U=∅.")                                                                                                                ;
        int p = parentU.Value-parentL, d = daughterU.Value-daughterL                                                                                                                   ;
        if(p<0 || d<0) {
            return new PositionComparison(false,p,d,-1,"INVALID","Inconsistent returned cell.")                                                                                        ;
        }
        int distance = Math.Abs(d-p)                                                                                                                                                   ;
        return new PositionComparison(true,p,d,distance,
            distance==0?"D1":distance<=2?"D2":"OUTSIDE LIGHT LOCAL PATTERN",
            "Position comparison only; does not choose an emitted particle.")                                                                                                          ;
    }
    public static IReadOnlyList<OmnisyndeticCompletionDecay.Link> GeneratedCandidates()
        => OmnisyndeticCompletionDecay.Calculate().Links                                                                                                                               ;
}


#endregion

#region Post-individuation tests
public static class OmnisyndeticPostIndividuation
{
    public readonly struct PairResult
    {
        public readonly bool Admissible                                                                                                                                                ;
        public readonly string Reason                                                                                                                                                  ;
        public readonly double PairCoherence                                                                                                                                           ;
        public readonly double Attraction                                                                                                                                              ;
        public readonly double Repulsion                                                                                                                                               ;
        public readonly double EffectivePotential                                                                                                                                      ;
        public readonly double OutwardRepulsiveForce                                                                                                                                   ;
        public readonly double EquilibriumDistance                                                                                                                                     ;
        public readonly double ContactDistance                                                                                                                                         ;
        public PairResult(bool admitted, string reason, double c, double att, double rep,
            double effective, double force, double equilibrium, double contact)
        {
            Admissible            = admitted; Reason = reason; PairCoherence = c                                                                                                      ;
            Attraction            = att; Repulsion = rep; EffectivePotential = effective                                                                                              ;
            OutwardRepulsiveForce = force; EquilibriumDistance = equilibrium; ContactDistance = contact                                                                               ;
        }
    }

    public static bool SharedEnergySupport(double aMin, double aMax,
        double bMin, double bMax, out double min, out double max)
    {
        min = Math.Max(aMin, bMin)                                                                                                                                                     ;
        max = Math.Min(aMax, bMax)                                                                                                                                                     ;
        return double.IsFinite(min) && double.IsFinite(max) &&
            aMin <= aMax && bMin <= bMax && min <= max                                                                                                                                 ;
    }

    public static PairResult Evaluate(double r, double LStar, double U0)
    {
        double invalid = double.NaN                                                                                                                                                    ;
        if (!(LStar > 0) || !(U0 > 0) || !double.IsFinite(LStar) ||
            !double.IsFinite(U0) || !double.IsFinite(r))
            return new PairResult(false, "Invalid length or energy-length scale.", invalid,
                invalid, invalid, invalid, invalid, invalid, invalid)                                                                                                                  ;

        double req = LStar / Math.Sqrt(2.0)                                                                                                                                            ;
        double ron = LStar                                                                                                                                                             ;
        if (r <= req)
            return new PairResult(false, "The two-triad pair reading is unavailable at or below equivalence r=L*/sqrt(2).",
                invalid, invalid, invalid, invalid, invalid, req, ron)                                                                                                                 ;

        double coherence  = Math.Exp(-r / (Math.Sqrt(2.0) * LStar))                                                                                                                    ;
        double amplitude  = 5.0 * Math.PI * U0                                                                                                                                         ;
        double attraction = -amplitude * coherence / r                                                                                                                                 ;
        double repulsion  = 0.0, outwardForce = 0.0                                                                                                                                    ;
        if (r < ron)
        {
            double distinction = r - req                                                                                                                                               ;
            double span        = ron - req                                                                                                                                             ;
            repulsion          = amplitude * (ron - r) / (span * distinction)                                                                                                          ;
            outwardForce       = amplitude / (distinction * distinction)                                                                                                               ;
        }
        return new PairResult(true, "Pair law only; no interaction rate or bound state is inferred.",
            coherence, attraction, repulsion, attraction + repulsion, outwardForce, req, ron)                                                                                          ;
    }
}


#endregion

#region Protocol validation
public static class OmnisyndeticProtocolSelfTest
{
    public static bool Run(out string report)
    {
        var result = new StringBuilder()                                                                                                                                               ;
        if (!OmnisyndeticBaryonCalculator.Register.ValidatePaperProtocol(out string failure))
        {
            report = "Volume II protocol FAILED: " + failure                                                                                                                           ;
            return false                                                                                                                                                               ;
        }
        result.AppendLine("PASS: active domain, H reconstruction, spin counts, 23 published bands.")                                                                                   ;
        var valid        = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps("uud · s=(1,1,2)")                                                                             ;
        var invalid      = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps("uud · s=(1,2,2)")                                                                             ;
        var shortInput   = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps("1,2")                                                                                         ;
        var sourceReturn = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps("(2,4,5)")                                                                                     ;
        var joint        = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(sourceReturn, 0)                                                               ;
        if (!valid.IsComplete || invalid.IsComplete || shortInput.IsComplete ||
            OmnisyndeticBaryonCalculator.InputParser.BookkeepingOK(valid, 0, 0.5).Ok ||
            joint.Count != 1 || joint[0].L != 6 || joint[0].U.HasValue)
        {
            report = result.ToString() + "FAIL: strict-input or neutral fourth/fifth mixed regression."                                                                                ;
            return false                                                                                                                                                               ;
        }
        var d1        = OmnisyndeticDecayRules.Compare(5, 6, 2, 3)                                                                                                                     ;
        var d2        = OmnisyndeticDecayRules.Compare(2, 4, 2, 3)                                                                                                                     ;
        var outside   = OmnisyndeticDecayRules.Compare(1, 6, 2, 3)                                                                                                                     ;
        var unbounded = OmnisyndeticDecayRules.Compare(5, null, 2, 3)                                                                                                                  ;
        if (d1.ClassifierRule != "D1" || d2.ClassifierRule != "D2" ||
            outside.ClassifierRule != "OUTSIDE LIGHT LOCAL PATTERN" || unbounded.Comparable)
        {
            report = result.ToString() + "FAIL: D1/D2 positional comparison."                                                                                                          ;
            return false                                                                                                                                                               ;
        }

        var structural = OmnisyndeticCompletionDecay.Calculate()                                                                                                                       ;
        if (structural.Records.Count != 125 || structural.Slots.Count != 75 || structural.Links.Count != 2319) {
            report = result.ToString() + "FAIL: 125/75/2319 candidate comparison regression."                                                                                          ;
            return false                                                                                                                                                               ;
        }
        bool NtoP = structural.Links.Exists(x => x.Parent.Profile == "122" && x.Daughter.Profile == "112" &&
            x.Parent.Spin == 0.5 && x.Daughter.Spin == 0.5)                                                                                                                            ;
        bool PtoN = structural.Links.Exists(x => x.Parent.Profile == "112" && x.Daughter.Profile == "122" &&
            x.Parent.Spin == 0.5 && x.Daughter.Spin == 0.5)                                                                                                                            ;
        var omegaProfiles = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)                                                                              ;
        foreach(var e in structural.Links)
            if(e.Parent.Profile == "333" && e.UpperCertified) {
                omegaProfiles.Add(e.Daughter.Profile)                                                                                                                                  ;
            }
        if(!NtoP || PtoN || omegaProfiles.Count != 3 ||
            !omegaProfiles.Contains("123") || !omegaProfiles.Contains("133") || !omegaProfiles.Contains("233")) {
            report = result.ToString() + "FAIL: neutron/proton or certified Omega daughter-profile regression."                                                                        ;
            return false                                                                                                                                                               ;
        }
        var sigmaC = structural.Slots.Find(x => x.Profile=="113" && x.Spin==0.5)                                                                                                       ;
        var lambdaC = structural.Slots.Find(x => x.Profile=="123" && x.Spin==0.5 && x.Orientation=="123")                                                                              ;
        if(sigmaC==null || lambdaC==null ||
           Math.Abs(sigmaC.CL-0.945495424)>5e-7 ||
           Math.Abs(sigmaC.CU-0.929375272)>5e-7 ||
           Math.Abs(lambdaC.CL-0.964255919)>5e-7 ||
           Math.Abs(lambdaC.CU-0.929285087)>5e-7) {
            report=result.ToString()+"FAIL: original returned midpoint branch C values."                                                                                               ;
            return false                                                                                                                                                               ;
        }
        bool sigmaPlus = structural.Links.Exists(x => x.Parent.Profile == "113" &&
            x.Parent.Spin==0.5 && x.Daughter.Profile=="123" && x.Daughter.Spin==0.5 &&
            x.Operation=="PROPOSED_SAME_UPPER_LOWER_ARC_COMPLETION")                                                                                                                   ;
        bool sigmaMinus = structural.Links.Exists(x => x.Parent.Profile == "223" &&
            x.Parent.Spin==0.5 && x.Daughter.Profile=="123" && x.Daughter.Spin==0.5 &&
            x.Operation=="PROPOSED_SAME_UPPER_LOWER_ARC_COMPLETION")                                                                                                                   ;
        var edges = new System.Collections.Generic.HashSet<string>()                                                                                                                   ;
        foreach(var e in structural.Links) {
            edges.Add(e.Parent.Id+":"+e.Daughter.Id)                                                                                                                                   ;
        }
        foreach(var e in structural.Links)
            if(edges.Contains(e.Daughter.Id+":"+e.Parent.Id)) {
                report=result.ToString()+"FAIL: reciprocal proposed daughter candidates."                                                                                              ;
                return false                                                                                                                                                           ;
            }
        if(!sigmaPlus || !sigmaMinus) {
            report=result.ToString()+"FAIL: required lower-arc Sigma-to-Lambda holdouts."                                                                                              ;
            return false                                                                                                                                                               ;
        }
        var sectorCounts = new System.Collections.Generic.Dictionary<string,int>()                                                                                                     ;
        foreach(var e in structural.Links) {
            string sector=e.Parent.Profile.Contains("5")?(e.Parent.Profile.Contains("4")?"mixed":"bottom")
                :(e.Parent.Profile.Contains("4")?"charm":"light")                                                                                                                      ;
            if(!sectorCounts.ContainsKey(sector)) {
                sectorCounts[sector]=0                                                                                                                                                 ;
            }
            sectorCounts[sector]++                                                                                                                                                     ;
        }
        if(sectorCounts["light"]!=96 || sectorCounts["charm"]!=508 ||
           sectorCounts["bottom"]!=1027 || sectorCounts["mixed"]!=688) {
            report=result.ToString()+"FAIL: 96/508/1027/688 sector regression."                                                                                                        ;
            return false                                                                                                                                                               ;
        }
        int cellRows = OmnisyndeticTableExporter.BuildCompleteCellCsv().Split('\n').Length - 2                                                                                         ;
        if(cellRows != 149) {
            report = result.ToString() + "FAIL: all returned cell rows must total 149; saw " + cellRows                                                                                ;
            return false                                                                                                                                                               ;
        }
        result.AppendLine("PASS: 125 WDV, 75 state slots, 149 returned cell rows, 2319 structural candidate comparisons; neutron and Omega controls.")                                 ;

        var contact  = OmnisyndeticPostIndividuation.Evaluate(1, 1, 1)                                                                                                                 ;
        var overlap  = OmnisyndeticPostIndividuation.Evaluate(0.9, 1, 1)                                                                                                               ;
        var excluded = OmnisyndeticPostIndividuation.Evaluate(1 / Math.Sqrt(2), 1, 1)                                                                                                  ;
        if (!contact.Admissible || contact.Repulsion != 0 || !overlap.Admissible ||
            !(overlap.Repulsion > 0) || excluded.Admissible)
        {
            report = result.ToString() + "FAIL: post-individuation pair-law domain."                                                                                                   ;
            return false                                                                                                                                                               ;
        }
        result.AppendLine("PASS: strict parser, joint 4/5 cell, decay distances and pair-law boundary.")                                                                               ;

        try
        {
            var declared       = OmnisyndeticBaryonCalculator.GetAtlasDeclaredRecords()                                                                                                ;
            int sourceNumbered = 0, sourceContained = 0, unmeasuredNumbered = 0                                                                                                        ;
            foreach (var item in declared)
            {
                if (!double.IsFinite(item.ObservedMassMeV)) {
                    continue                                                                                                                                                           ;
                }
                sourceNumbered++                                                                                                                                                       ;
                if (OmnisyndeticCatalogueStatus.Get(item.Name) == "unmeasured") {
                    unmeasuredNumbered++                                                                                                                                               ;
                }
                var p       = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(item.Flavour)                                                                               ;
                double spin = item.SigmaLift > 0 ? 1.5 : 0.5                                                                                                                           ;
                var check   = OmnisyndeticBaryonCalculator.InputParser.BookkeepingOK(p, item.Q, spin)                                                                                  ;
                var cell    = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(p, item.Q, spin)                                                               ;
                if (check.Ok && cell.Ok &&
                    OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(cell.L, cell.U, item.Q, out var band) &&
                    item.ObservedMassMeV >= band.EMin - 1e-6 && item.ObservedMassMeV <= band.EMax + 1e-6)
                    sourceContained++                                                                                                                                                  ;
            }
            result.AppendLine("Measured source-numbered entries: " +
                sourceContained + "/" + sourceNumbered + ", erroneously unmeasured: " + unmeasuredNumbered + ".")                                                                      ;
            if (sourceNumbered != 47 || sourceContained != 47 || unmeasuredNumbered != 0)
            {
                report = result.ToString() + "FAIL: source-numbered atlas does not match the declared 47-row observational ledger."                                                                  ;
                return false                                                                                                                                                           ;
            }

            var reverse  = OmnisyndeticReverseAudit.Build()                                                                                                                            ;
            int measured = 0, matches = 0                                                                                                                                              ;
            foreach (var row in reverse)
                if (row.HasObservation) { measured++; if (row.MassMatch) matches++; }
            result.AppendLine("Measured observational correspondence: " + matches + "/" + measured + ".")                                                                              ;
            if (measured != 47 || matches != 47)
            {
                report = result.ToString() + "FAIL: the supplied observed-status register does not reproduce 47/47."                                                                   ;
                return false                                                                                                                                                           ;
            }
        }
        catch (Exception ex)
        {
            report = result.ToString() + "Unable to complete the catalogue correspondence: " + ex                                                                                      ;
            return false                                                                                                                                                               ;
        }
        report = result.ToString() + "PASS: Volume II structural regression and 47 observed mass correspondences."                                                                     ;
        return true                                                                                                                                                                    ;
    }

}


#endregion

#region Reconstruction export
public static class OmnisyndeticReconstructionExporter
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture                                                                                                             ;
    private static readonly Regex Token     = new Regex(@"\[\[OS:([A-Z0-9_]+)(?::([0-9]+))?\]\]", RegexOptions.Compiled)                                                               ;


    private sealed class Datum
    {
        public string Name, Flavour                                                                                                                                                    ;
        public int A, B, C, Q, L, Row                                                                                                                                                  ;
        public int? U                                                                                                                                                                  ;
        public bool HasAuditTwin                                                                                                                                                      ;
        public double AuditTwin                                                                                                                                                        ;
        public double Spin, Lambda, ObservedMass                                                                                                                                                     ;
        public List<OmnisyndeticBaryonCalculator.FinitePosition> Compatible                                                                                                            ;
    }

    private readonly struct Probe
    {
        public readonly double Lambda, Phi, CDev, RDev, R2, Kappa, C, Delta, D, Alpha, Divergence, In, Out, Total                                                                      ;
        public readonly int Stratum                                                                                                                                                    ;
        public Probe(double lambda, int q)
        {
            Lambda = lambda                                                                                                                                                            ;
            Phi    = OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lambda, q)                                                                                                       ;
            var s  = OmnisyndeticBaryonCalculator.Register.State(lambda, Phi)                                                                                                          ;
            CDev   = (Phi - OmnisyndeticBaryonCalculator.Register.TAU) / OmnisyndeticBaryonCalculator.Register.TAU                                                                     ;
            RDev   = s.RDev; R2 = RDev * RDev                                                                                                                                         ;
            Kappa  = s.Kappa; C = s.C; Delta = 1.0 - C; D = Math.Sqrt(Math.Max(0, Delta))                                                                                             ;
            Divergence = lambda / OmnisyndeticBaryonCalculator.Register.Lambda0 + OmnisyndeticBaryonCalculator.Register.Lambda0 / lambda - 2.0                                         ;
            Alpha      = (CDev * CDev + Delta) / (CDev * CDev + Delta + lambda * lambda)                                                                                               ;
            var energy = OmnisyndeticBaryonCalculator.Register.Energies(lambda, s.ClosureDeviationMagnitude, C)                                                                        ;
            In         = energy.EIn; Out = energy.EOut; Total = energy.ETot                                                                                                           ;
            Stratum    = OmnisyndeticBaryonCalculator.Register.StratumFromKappa(Kappa)                                                                                                 ;
        }
    }

    private static string TexName(string name)
    {
        if (string.Equals(name, "Lambda0", StringComparison.OrdinalIgnoreCase)) return "Lambda$^{0}$"                                                                                  ;
        return LatexEscape(name)                                                                                                                                                       ;
    }
    private static string LatexEscape(string s)
    {
        return (s ?? "").Replace("\\", "\\textbackslash{}")
            .Replace("_", "\\_").Replace("%", "\\%").Replace("&", "\\&")
            .Replace("#", "\\#").Replace("{", "\\{").Replace("}", "\\}")
            .Replace("$", "\\$").Replace("^", "\\textasciicircum{}")                                                                                                                   ;
    }
    private static string FileName(string s)
    {
        var b = new StringBuilder()                                                                                                                                                    ;
        foreach (char c in s ?? "")
            if (char.IsLetterOrDigit(c)) {
                b.Append(c)                                                                                                                                                            ;
            }
            else if (c == '+' || c == '-') {
                b.Append(c == '+' ? "_plus" : "_minus")                                                                                                                                ;
            }
            else if (b.Length > 0 && b[b.Length - 1] != '_') {
                b.Append('_')                                                                                                                                                          ;
            }
        return b.ToString().Trim('_')                                                                                                                                                  ;
    }
    private static string F(double x, int decimals) => double.IsFinite(x) ? x.ToString("F" + Math.Min(17, Math.Max(0, decimals)), Inv) : "\\mathrm{undefined}"                         ;
    private static string Plain(double x) => x.ToString("G17", Inv)                                                                                                                    ;
    private static string Cell(int l, int? u) => "\\langle " + l + "," + (u.HasValue ? u.Value.ToString(Inv) : "\\varnothing") + "\\rangle"                                            ;
    private static string Count(int step, Datum d) => ((d.A == step ? 1 : 0) + (d.B == step ? 1 : 0) + (d.C == step ? 1 : 0)).ToString(Inv)                                            ;

    public static void ExportCurrent(OmnisyndeticBaryonCalculator calculator)
    {
        try
        {
            Datum d         = FromCalculator(calculator)                                                                                                                               ;
            string document = NormaliseDisplayedRadialTerminology(Generate(d))                                                                                                 ;
            string name = "Omnisyndetic_Reconstruction_" + FileName(d.Name) + "_" + FileName(d.Flavour) +
                "_Q" + FileName(d.Q.ToString(Inv)) + "_J" + (d.Spin > 1.0 ? "3_2" : "1_2") + ".tex"                                                                                    ;
            OmnisyndeticTableExporter.SaveReconstructionText(name, document)                                                                                                           ;
        }
        catch (Exception e) { Debug.LogError("Reconstruction export: " + e); }
    }

    #region Original-document live export
    // Export mathematics uses the calculator's register, never a saved mass table.
    // These fragments use only the diagrams and styling present in the original document.

    // The 47 principal baryon introductions use the two native TikZ boards.
    // Both drawings receive the current OSSetRecord values (the common-height geometry
    // itself is invariant; the directed/inherited path diagram changes with the WDV).
    private static readonly string BaryonDividerMacro = @"% Part V: one vector-native divider before every baryon.
\newcommand{\OSBaryonPartPage}[2]{%
\clearpage\thispagestyle{empty}\null\vfill
\noindent\begin{minipage}[c]{.37\textwidth}\raggedright
{\sffamily\bfseries\color{PalettePink}\fontsize{15}{18}\selectfont PART V\quad /\quad #1 OF 47}\par\vspace{5mm}
{\color{PaletteBlue}\rule{\linewidth}{.65pt}}\par\vspace{6mm}
{\bfseries\color{PaletteDarkNeutral}\fontsize{27}{32}\selectfont Step-by-step}\par\vspace{1mm}
{\bfseries\color{PaletteDarkNeutral}\fontsize{27}{32}\selectfont calculation of}\par\vspace{4mm}
{\bfseries\color{PaletteDarkNeutral}\fontsize{30}{35}\selectfont #2}\par\vspace{7mm}
{\color{PaletteTeal}\fontsize{12}{16}\selectfont
Winding Depth Vector $\vec w=(\OSRecordA,\OSRecordB,\OSRecordC)$\par\medskip
Returned charge $Q/\ech=\OSRecordCharge$\par}
\end{minipage}\hfill
\begin{minipage}[c]{.60\textwidth}\centering
{\color{PalettePink!65}\rule{\linewidth}{.5pt}}\par\vspace{5mm}
\begin{minipage}[c]{.49\linewidth}\centering
{\bfseries\color{PaletteBlue}\fontsize{11}{13}\selectfont Ordered $\mathrm{dw}/\mathrm{iw}$ structure}\par\vspace{4mm}
\resizebox{.96\linewidth}{!}{\OSWindingDiagram}
\end{minipage}\hfill
\begin{minipage}[c]{.49\linewidth}\centering
{\bfseries\color{PaletteBlue}\fontsize{11}{13}\selectfont Common-height $q$-triangle}\par\vspace{4mm}
\resizebox{.96\linewidth}{!}{\OSNativeChargeBoard}
\end{minipage}\par\vspace{4mm}
{\color{PalettePink!65}\rule{\linewidth}{.5pt}}
\end{minipage}
\par\vfill
\noindent{\color{PalettePink!65}\rule{\linewidth}{.55pt}}\par
{\sffamily\small\color{PaletteBlue}OMNISYNDETIC FRAMEWORK\hfill COMPLETE CALCULATION}\clearpage
}
"                                                                                                                                                                                ;

    private static readonly string AdditionalDerivation = @"% Each non-proton calculation uses only TikZ drawings, figures, page architecture
% and mathematical nomenclature already present in the original manuscript.
% All token entries are substituted by the live Unity calculator.
% %%OS_RECORD_BEGIN%%
\clearpage
\OSSetRecord{vector=[[OS:A]][[OS:B]][[OS:C]],wdvA=[[OS:A]],wdvB=[[OS:B]],wdvC=[[OS:C]],name=calculation,lower=[[OS:L_RAW]],upper=[[OS:UPPER_RAW]],charge=[[OS:Q]],emin=[[OS:EMIN:8]],emid=[[OS:MID:8]],emax=[[OS:EMAX:8]],mass=[[OS:OBS_MASS:8]],probe=[[OS:LAM:12]],opposite=[[OS:TWIN_LAM:12]],truthA=[[OS:BOOL_A]],truthB=[[OS:BOOL_B]],truthC=[[OS:BOOL_C]]}
\OSBaryonPartPage{[[OS:DIVIDER_INDEX]]}{[[OS:NAME]]}
\section*{Calculate [[OS:NAME]] \hfill {\small\color{PaletteTeal}$\vec w=([[OS:A]],[[OS:B]],[[OS:C]])$}}
\begin{minipage}[t]{.318\linewidth}\vspace{0pt}
\CalcPanel{01 / Ordered vector}{$\vec w=([[OS:A]],[[OS:B]],[[OS:C]])$\\$n_1=[[OS:N1]],\;n_2=[[OS:N2]],\;n_3=[[OS:N3]],\;n_4=[[OS:N4]],\;n_5=[[OS:N5]]$}
\CalcPanel{04 / Charge and cell}{$N_+=[[OS:CURRENT_F_COUNT]],\quad Q_{\mathrm{cnt}}=[[OS:Q]]$\\$\langle L,U\rangle=[[OS:CELL]]$}
\CalcPanel{07 / Strata}{$P_i\in\{1,\tfrac{2\pi}{3},\pi,\tfrac{4\pi}{3},\tfrac{3\pi}{2},2\pi,2\pi(1+e^{-1})\}$\\$\kappa_i=\sqrt{P_i}/\NDM$}
\end{minipage}\hfill
\begin{minipage}[t]{.318\linewidth}\vspace{0pt}
\CalcPanel{02 / Returned truth}{$([[OS:A]],[[OS:B]],[[OS:C]])\mapsto ([[OS:BOOL_A]],[[OS:BOOL_B]],[[OS:BOOL_C]])$}
\CalcPanel{05 / Radial interval}{$\lambda_{\min}=\sqrt2-1$\\$\lambda_0=1/\sqrt2,\quad\lambda_{\max}=1$}
\CalcPanel{08 / Radial returns}{$\lambda_{-}=[[OS:LOWER_LAMBDA_TEXT]]$\\$\lambda_{+}=[[OS:UPPER_LAMBDA_TEXT]]$}
\end{minipage}\hfill
\begin{minipage}[t]{.318\linewidth}\vspace{0pt}
\CalcPanel{03 / Charge fractions}{$h_q=3R/2$\\$\chi_+=+2/3,\quad\chi_-=-1/3$\\$[[OS:CHARGE_SUM]]$}
\CalcPanel{06 / Rest-energy band}{$[E_{\min},E_{\max}]$\\$=[[OS:EMIN:8]],\;[[OS:EMAX:8]]\;\mathrm{MeV}$}
\CalcPanel{09 / Reverse audit}{$E_{\mathrm{in}}=[[OS:LAM_EIN:9]]\;\mathrm{MeV}$\\$E_{\mathrm{out}}=[[OS:LAM_EOUT:9]]\;\mathrm{MeV}$\\$E_{\mathrm{tot}}=[[OS:LAM_ENERGY:9]]\;\mathrm{MeV}$}
\end{minipage}
\CalcRule
\begin{minipage}[t]{.32\linewidth}\vspace{0pt}\footnotesize
\textbf{03--04 / Witness question and terminal}\par\smallskip
\begin{tabularx}{\linewidth}{@{}l X c c@{}}\toprule
Witness & Route & T/F & $p$\\\midrule
[[OS:WITNESS_ROWS]]
\bottomrule\end{tabularx}
\[S_6=(\dwA,\iwC,\dwB,\iwA,\dwC,\iwB)\]
\end{minipage}\hfill
\begin{minipage}[t]{.32\linewidth}\vspace{0pt}\centering\footnotesize
\textbf{05--06 / Returned truth and charge}\par\smallskip
\OSTruthChain
\[[[OS:BOOLEAN_SUM]]\]
\end{minipage}\hfill
\begin{minipage}[t]{.32\linewidth}\vspace{0pt}\centering\footnotesize
\textbf{07--08 / Returned cell and band}\par\smallskip
\[\langle L,U\rangle=[[OS:CELL]],\quad J^P=[[OS:SPIN]]\]
\[\ell_{L,\min}=[[OS:LLMIN:10]],\quad\ell_{L,\max}=[[OS:LLMAX:10]]\]
\[[[OS:UPPER_SUPPORT]]\]
\[E_{\min}=[[OS:EMIN:6]],\quad E_{\max}=[[OS:EMAX:6]]\;\mathrm{MeV}\]
\OSCellScale
\end{minipage}
\par\medskip\noindent\centering\OSBandRuler\par

\clearpage
\section*{Follow [[OS:NAME]] [[OS:A]][[OS:B]][[OS:C]]}
\begin{multicols}{2}\raggedcolumns\normalsize\setlength{\jot}{6pt}
\subsection*{1. Cell returned configuration}
\[\vec{w}=([[OS:A]],[[OS:B]],[[OS:C]]),\qquad (n_1,n_2,n_3,n_4,n_5)=([[OS:N1]],[[OS:N2]],[[OS:N3]],[[OS:N4]],[[OS:N5]])\]
\[\begin{aligned}\frac{Q(\vec w)}{\ech}&=\frac23(n_1+n_4)-\frac13(n_2+n_3+n_5)\\&=\frac23([[OS:N1]]+[[OS:N4]])-\frac13([[OS:N2]]+[[OS:N3]]+[[OS:N5]])\\&=[[OS:Q]].\end{aligned}\]
\[z=\left|Q/\ech\right|=[[OS:ABSQ]],\qquad \langle L,U\rangle=[[OS:CELL]],\quad J^P=[[OS:SPIN]]\]
\subsection*{2. Bounded dependency plane}
\[\begin{aligned}\lambda_{\min}&=\sqrt2-1=[[OS:LAMBDA_MIN:12]]\\\lambda_0&=1/\sqrt2=[[OS:LAMBDA0:12]]\\\lambda_{\max}&=1\\\NDM&=(5\pi/3)^2=[[OS:NDM:12]]\\\NDS&=20\pi^2=[[OS:NDS:12]]\\\kappa_{\min}&=(1/6)^2=[[OS:KAPPA_MIN:12]].\end{aligned}\]
\par\medskip
\subsection*{3. Continuous charge and inversion}
\[\frac{Q_{\rm ret}}{\ech}=c_{\rm dev}\frac{\kappa}{\kappa_{\min}}e^{1-\kappa}\]
\[c_z(\kappa)=\begin{cases}0,&z=0,\\\displaystyle\frac{z\kappa_{\min}e^{\kappa-1}}{\kappa},&z>0\end{cases}\]
\[u_z(\kappa)=\kappa-c_z(\kappa)^2,\qquad \lambda_{z,\pm}(\kappa)=\lambda_0(1\pm\sqrt{u_z(\kappa)})\]
\columnbreak
\subsection*{4. Energy contributions}
\[\begin{aligned}\Delta_{\rm div}&=\lambda/\lambda_0+\lambda_0/\lambda-2\\\alpha&=\frac{c_{\rm dev}^2+D^2}{c_{\rm dev}^2+D^2+\lambda^2}\\M_0^{(G)}&=\pi\NDS^2/\lambda_0\\E_{\rm in}^{(G)}&=6\NDM C/\lambda\\E_{\rm out}^{(G)}&=\Delta_{\rm div}\alpha(1+D)M_0^{(G)}\\E_{\rm tot}&=E_{\rm in}+E_{\rm out}.\end{aligned}\]
\par\medskip
\subsection*{5. Exact returned cell row}
\[\begin{aligned}\relax[\kappa_{\min},\kappa_{\max}]&=[[OS:KMIN:12]],\;[[OS:KMAX:12]]\\{}[C_{\min},C_{\max}]&=[[OS:CMIN:12]],\;[[OS:CMAX:12]]\\{}[\ell_{L,\min},\ell_{L,\max}]&=[[OS:LLMIN:12]],\;[[OS:LLMAX:12]]\\{}[\ell_{U,\min},\ell_{U,\max}]&=[[OS:UPPER_INTERVAL]]\\{}[E_{{\rm in},\min},E_{{\rm in},\max}]&=[[OS:EINMIN:8]],\;[[OS:EINMAX:8]]\\{}[E_{{\rm out},\min},E_{{\rm out},\max}]&=[[OS:EOUTMIN:8]],\;[[OS:EOUTMAX:8]]\\{}[E_{\min},E_{\max}]&=[[OS:EMIN:8]],\;[[OS:EMAX:8]]\end{aligned}\]
\[\bar E=\frac{E_{\min}+E_{\max}}2=[[OS:MID:9]]\;\mathrm{MeV}\]
\[M_{\rm obs}=[[OS:OBS_MASS:9]]\;\mathrm{MeV}\]
\subsection*{6. Radius resolved at observed energy}
\[E_{\rm tot}(\lambda,[[OS:Q]])=M_{\rm obs}\]
\[\lambda_{-}=[[OS:LOWER_LAMBDA_TEXT]],\quad \lambda_{+}=[[OS:UPPER_LAMBDA_TEXT]]\]
\[\ell(\lambda)=\lambda (1\,\mathrm{fm}),\qquad E_{\rm tot}\in[[OS:EMIN:6]],\;[[OS:EMAX:6]]\]
\end{multicols}
\clearpage
\section*{Full [[OS:NAME]] calculation \hfill {\small\color{PaletteTeal}[[OS:PRIMARY_BRANCH_TITLE]] radial return}}
\begin{multicols}{2}\raggedcolumns\small\setlength{\jot}{5pt}
\subsection*{1. State and fixed values}
\[\begin{aligned}Q/\ech&=[[OS:Q]],\quad z=[[OS:ABSQ]]\\\langle L,U\rangle&=[[OS:CELL]]\\\lambda_0&=[[OS:LAMBDA0:12]]\\\lambda_{\min}&=[[OS:LAMBDA_MIN:12]]\\\lambda_{\max}&=1\\\NDM&=[[OS:NDM:12]]\\\NDS&=[[OS:NDS:12]]\\\kappa_{\min}&=[[OS:KAPPA_MIN:12]]\end{aligned}\]
\subsection*{2. Radial deviation}
\[\begin{aligned}r_{\mathrm{dev}}&=\frac{\lambda-\lambda_0}{\lambda_0}\\&=\frac{[[OS:LAM:12]]-[[OS:LAMBDA0:12]]}{[[OS:LAMBDA0:12]]}\\&=[[OS:PROBE_SIGNED_R]],\\r_{\mathrm{dev}}^2&=[[OS:LAM_R2:12]].\end{aligned}\]
\subsection*{3. Exact charge inversion}
\[\begin{aligned}u_z(\kappa)&=\kappa-c_z(\kappa)^2=r_{\rm dev}^2\\\kappa&=[[OS:LAM_K:12]]\\c_{\rm dev}&=[[OS:PROBE_CDEV:12]]\\\phi&=[[OS:PROBE_PHI:12]].\end{aligned}\]
\par\medskip
\subsection*{4. Displacement and closure}
\[\begin{aligned}\kappa&=c_{\rm dev}^2+r_{\rm dev}^2=[[OS:LAM_K:12]]\\C&=e^{-\kappa}=[[OS:LAM_C:12]]\\\delta&=1-C=[[OS:LAM_DELTA:12]]\\D&=\sqrt\delta=[[OS:LAM_D:12]].\end{aligned}\]
\columnbreak
\subsection*{5. Periodic stratum}
\[\begin{aligned}P_i&=[[OS:P_CONST:12]]\\\kappa_i&=\frac{\sqrt{P_i}}{\NDM}=[[OS:P_CENTRE:12]]\\|\kappa-\kappa_i|&=[[OS:P_DIFF:12]]\\\operatorname{Str}(\kappa)&=[[OS:PROBE_STR]].\end{aligned}\]
\subsection*{6. Projection and divergence}
\[\begin{aligned}\Delta_{\rm div}&=\lambda/\lambda_0+\lambda_0/\lambda-2\\&=[[OS:LAM_DIV:12]]\\\alpha&=\frac{c_{\rm dev}^2+\delta}{c_{\rm dev}^2+\delta+\lambda^2}\\&=[[OS:LAM_ALPHA:12]].\end{aligned}\]
\par\medskip
\subsection*{7. Inward potential}
\[\begin{aligned}E_{\rm in}^{(G)}&=6\NDM C/\lambda\\&=6\frac{[[OS:NDM:9]]}{[[OS:LAM:9]]}([[OS:LAM_C:9]])\\&=[[OS:LAM_EIN:9]].\end{aligned}\]
\subsection*{8. Outward potential}
\[\begin{aligned}M_0^{(G)}&=\pi\NDS^2/\lambda_0=[[OS:M0G:9]]\\E_{\rm out}^{(G)}&=\Delta_{\rm div}\alpha(1+D)M_0^{(G)}\\&=[[OS:LAM_DIV:8]]\cdot[[OS:LAM_ALPHA:8]]\\&\quad\times (1+[[OS:LAM_D:8]])\cdot [[OS:M0G:8]]\\&=[[OS:LAM_EOUT:9]].\end{aligned}\]
\subsection*{9. Total and charge check}
\[\begin{aligned}E_{\rm tot}&=E_{\rm in}+E_{\rm out}\\&=[[OS:LAM_EIN:9]]+[[OS:LAM_EOUT:9]]\\&=[[OS:LAM_ENERGY:9]]\;\mathrm{MeV}\\M_{\rm obs}&=[[OS:OBS_MASS:9]]\;\mathrm{MeV}.\end{aligned}\]
\[\frac{Q_{\rm ret}}{\ech}=c_{\rm dev}\frac{\kappa}{\kappa_{\min}}e^{1-\kappa}=[[OS:CHARGE_RESULT:9]]\]
\end{multicols}

\clearpage
\section*{[[OS:SECONDARY_BRANCH_TITLE]] radial return for [[OS:NAME]]}
[[OS:OPPOSITE_PAGE]]

\clearpage
\section*{Finish [[OS:NAME]] calculation}
\begin{minipage}[t]{.35\linewidth}\vspace{0pt}\small
\textbf{Charge from the board}\par\smallskip
\centering\scalebox{1.25}{\OSWindingDiagram}\par\smallskip
\[\vec w=([[OS:A]],[[OS:B]],[[OS:C]]),\qquad \frac{Q}{\ech}=[[OS:Q]]\]
\[ [[OS:ACTIVE_FRACTIONS]] \]
\[\chi_A+\chi_B+\chi_C=[[OS:CHARGE_SUM]]\]
\OSTruthChain\par\smallskip
\scalebox{1.16}{\OSCellScale}\par\medskip
{\color{PaletteTeal}\bfseries Later flavour reading}\par\smallskip
\[1\mapsto u,\quad 2\mapsto d,\quad 3\mapsto s,\quad 4\mapsto c,\quad 5\mapsto b\]
\[([[OS:A]],[[OS:B]],[[OS:C]])\longmapsto\mathrm{[[OS:FLAVOUR]]}\]
\[E_{\min}=[[OS:EMIN:7]],\quad E_{\max}=[[OS:EMAX:7]]\]
\[E_{\rm tot}(\lambda)=[[OS:LAM_ENERGY:7]]\;\mathrm{MeV}\]
\[\langle L,U\rangle=[[OS:CELL]]\]
\end{minipage}\hfill
\begin{minipage}[t]{.62\linewidth}\vspace{0pt}\small
[[OS:ORIGINAL_ENERGY_GRAPH]]
\end{minipage}
% %%OS_RECORD_END%%
"                                                                 ;
    private static readonly string OppositeDerivation   = @"\begin{multicols}{3}\raggedcolumns\small\setlength{\jot}{5pt}
\subsection*{1. [[OS:SECONDARY_BRANCH_TITLE]] radial return}
\[\begin{aligned}\lambda_{\rm opp}&=[[OS:TWIN_LAM:12]]\\\lambda_0&=[[OS:LAMBDA0:12]]\\r_{\rm dev}&=\frac{\lambda_{\rm opp}-\lambda_0}{\lambda_0}\\&=[[OS:TWIN_SIGNED_R]]\\r_{\rm dev}^2&=[[OS:TWIN_R2:12]].\end{aligned}\]
\subsection*{2. Charge inversion}
\[\begin{aligned}c_z(\kappa)&=\begin{cases}0,&z=0,\\\frac{z\kappa_{\min}e^{\kappa-1}}\kappa,&z>0\end{cases}\\u_z(\kappa)&=\kappa-c_z(\kappa)^2\\&=r_{\rm dev}^2\\\kappa&=[[OS:TWIN_K:12]]\\c_{\rm dev}&=[[OS:TWIN_CDEV:12]]\\\phi&=[[OS:TWIN_PHI:12]].\end{aligned}\]
\columnbreak
\subsection*{3. Coherence and displacement}
\[\begin{aligned}\kappa&=c_{\rm dev}^2+r_{\rm dev}^2\\C&=e^{-\kappa}=[[OS:TWIN_C:12]]\\\delta&=1-C=[[OS:TWIN_DELTA:12]]\\D&=\sqrt\delta=[[OS:TWIN_D:12]].\end{aligned}\]
\subsection*{4. Stratum selection}
\[\begin{aligned}P_i&=[[OS:T_CONST:12]]\\\kappa_i&=\frac{\sqrt{P_i}}\NDM=[[OS:T_CENTRE:12]]\\|\kappa-\kappa_i|&=[[OS:T_DIFF:12]]\\\operatorname{Str}(\kappa)&=[[OS:TWIN_STR]].\end{aligned}\]
\subsection*{5. Projection}
\[\begin{aligned}\Delta_{\rm div}&=\lambda/\lambda_0+\lambda_0/\lambda-2\\&=[[OS:TWIN_DIV:12]]\\\alpha&=\frac{c_{\rm dev}^2+\delta}{c_{\rm dev}^2+\delta+\lambda^2}\\&=[[OS:TWIN_ALPHA:12]].\end{aligned}\]
\columnbreak
\subsection*{6. Inward and outward terms}
\[\begin{aligned}E_{\rm in}&=6\NDM C/\lambda\\&=[[OS:TWIN_EIN:9]]\;\mathrm{MeV}\\E_{\rm out}&=\Delta_{\rm div}\alpha(1+D)M_0^{(G)}\\&=[[OS:TWIN_EOUT:9]]\;\mathrm{MeV}.\end{aligned}\]
\subsection*{7. Equal-energy check}
\[\begin{aligned}E_{\rm tot}(\lambda_{\rm current})&=[[OS:LAM_ENERGY:9]]\\E_{\rm tot}(\lambda_{\rm opp})&=[[OS:TWIN_ENERGY:9]]\\M_{\rm obs}&=[[OS:OBS_MASS:9]]\;\mathrm{MeV}.\end{aligned}\]
\end{multicols}
\CalcRule
\noindent\begin{minipage}[t]{.55\linewidth}\vspace{0pt}
\textbf{\textcolor{indigo}{8. [[OS:SECONDARY_BRANCH_TITLE]] radial solver}}\par\smallskip
\begingroup\footnotesize\setlength{\tabcolsep}{5pt}\renewcommand{\arraystretch}{1.10}
\begin{tabular}{@{}r r r r r@{}}\toprule
$i$ & $\kappa$ & $\lambda_{[[OS:SECONDARY_SYMBOL]]}$ & $F$ & $\Delta\kappa$\\\midrule
[[OS:SOLVER_ROWS]]
\bottomrule\end{tabular}\endgroup
\end{minipage}\hfill
\begin{minipage}[t]{.42\linewidth}\vspace{0pt}\footnotesize
\textbf{\textcolor{indigo}{Branch comparison}}
\[\begin{array}{c|cc}&\mathrm{[[OS:PRIMARY_BRANCH]]}&\mathrm{[[OS:RECOVERY_BRANCH]]}\\\hline
\lambda&[[OS:LAM:10]]&[[OS:TWIN_LAM:10]]\\
\kappa&[[OS:LAM_K:10]]&[[OS:TWIN_K:10]]\\
C&[[OS:LAM_C:10]]&[[OS:TWIN_C:10]]\\
E_{\rm in}&[[OS:LAM_EIN:7]]&[[OS:TWIN_EIN:7]]\\
E_{\rm out}&[[OS:LAM_EOUT:7]]&[[OS:TWIN_EOUT:7]]\\
E_{\rm tot}&[[OS:LAM_ENERGY:7]]&[[OS:TWIN_ENERGY:7]]
\end{array}\]
\textbf{\textcolor{PaletteTeal}{Returned cell}}
\[\begin{aligned}\operatorname{Str}(\kappa_{[[OS:PRIMARY_SYMBOL]]})&=[[OS:PROBE_STR]]\\\operatorname{Str}(\kappa_{[[OS:SECONDARY_SYMBOL]]})&=[[OS:TWIN_STR]]\\\langle L,U\rangle&=[[OS:CELL]]\\E_{\rm tot}&=[[OS:OBS_MASS:9]]\;\mathrm{MeV}.\end{aligned}\]
\end{minipage}
"                                                                 ;
    #endregion

    // Reuses the author's PGFPlots definition without drawing an opposite return
    // for cells whose upper branch is absent. No new plot geometry is introduced.
    // Both markers are sorted by the returned lambda, not by whichever branch
    // the inverse-energy solver happened to select as its first root.
    private static string DualSidePlotFromOriginal(string original)
    {
        const string source = @"\newcommand{\OSRadialEnergyPlot}[1]{%"                                                                                         ;
        int a = original.IndexOf(source, StringComparison.Ordinal)                                                                                             ;
        int b = a >= 0 ? original.IndexOf(@"\end{tikzpicture}}", a, StringComparison.Ordinal) : -1                                                       ;
        if (a < 0 || b < 0) {
            throw new InvalidOperationException("The original radial-energy TikZ macro is missing. Nothing saved.")                                      ;
        }
        string plot = original.Substring(a, b + @"\end{tikzpicture}}".Length - a)                                                                         ;
        const string low = @"\addplot[only marks,mark=*,mark size=2.8pt,PalettePink!90!black] coordinates {(\OSRecordProbe,\OSRecordMass)};"               ;
        const string high = @"\addplot[only marks,mark=square*,mark size=2.7pt,PaletteTeal!90!black] coordinates {(\OSRecordOpposite,\OSRecordMass)};"     ;
        if (!plot.Contains(low) || !plot.Contains(high) || !plot.Contains("{probe};") || !plot.Contains("{opposite};")) {
            throw new InvalidOperationException("The original radial plot's expected markers have changed. Nothing saved.")                              ;
        }
        plot = plot.Replace(source, @"\renewcommand{\OSRadialEnergyPlot}[1]{%")                                                                                ;
        plot = plot.Replace(@"\addplot[draw=none,fill=PalettePurple!12]", @"\addplot[forget plot,draw=none,fill=PalettePurple!12]")                            ;
        plot = plot.Replace(low, @"\pgfmathsetmacro{\osLowerLam}{min(\OSRecordProbe,\OSRecordOpposite)}" + "\n" +
            @"\pgfmathsetmacro{\osUpperLam}{max(\OSRecordProbe,\OSRecordOpposite)}" + "\n" +
            @"\addplot[only marks,mark=*,mark size=2.8pt,PalettePink!90!black] coordinates {(\osLowerLam,\OSRecordMass)};")                       ;
        plot = plot.Replace(high, @"\addplot[only marks,mark=square*,mark size=2.7pt,PaletteTeal!90!black] coordinates {(\osUpperLam,\OSRecordMass)};") ;
        plot = plot.Replace(@"\addlegendentry{selected probe}", @"\addlegendentry{lower radial return}")                                                    ;
        plot = plot.Replace(@"\addlegendentry{opposite recovery}", @"\addlegendentry{upper radial return}")                                                 ;
        plot = plot.Replace(@"(axis cs:\OSRecordProbe,\OSRecordMass) {probe};", @"(axis cs:\osLowerLam,\OSRecordMass) {lower radius};")            ;
        plot = plot.Replace(@"(axis cs:\OSRecordOpposite,\OSRecordMass) {opposite};", @"(axis cs:\osUpperLam,\OSRecordMass) {upper radius};")      ;
        return plot                                                                                                                                                   ;
    }

    // For cells without an upper equal-energy return, draw only the lower root.
    // A visible note distinguishes U=empty from a missing upper root in a paired cell.
    private static string SingleSidePlotFromOriginal(string original)
    {
        const string source = @"\newcommand{\OSRadialEnergyPlot}[1]{%"                                                                                         ;
        int a = original.IndexOf(source, StringComparison.Ordinal)                                                                                             ;
        int b = a >= 0 ? original.IndexOf(@"\end{tikzpicture}}", a, StringComparison.Ordinal) : -1                                                       ;
        if (a < 0 || b < 0) {
            throw new InvalidOperationException("The original radial-energy TikZ macro is missing. Nothing saved.")                                      ;
        }
        string plot = original.Substring(a, b + @"\end{tikzpicture}}".Length - a)                                                                         ;
        plot = plot.Replace(source, @"\newcommand{\OSRadialEnergyPlotSingle}[1]{%")                                                                            ;
        plot = plot.Replace(@"\addplot[draw=none,fill=PalettePurple!12]", @"\addplot[forget plot,draw=none,fill=PalettePurple!12]")                            ;
        string[] lines = plot.Split(new[] { '\n' }, StringSplitOptions.None)                                                                                   ;
        int skipped = 0                                                                                                                                               ;
        var copy = new StringBuilder()                                                                                                                                 ;
        foreach (string line in lines)
        {
            string trim = line.TrimStart()                                                                                                                             ;
            if (trim.StartsWith(@"\addplot[only marks,mark=square*", StringComparison.Ordinal) ||
                trim.StartsWith(@"\addlegendentry{opposite recovery}", StringComparison.Ordinal) ||
                (trim.StartsWith(@"\node[", StringComparison.Ordinal) && trim.Contains("{opposite};"))) {
                skipped++                                                                                                                                              ;
                continue                                                                                                                                               ;
            }
            copy.AppendLine(line)                                                                                                                                      ;
        }
        if (skipped != 3 || copy.ToString().Contains(@"\OSRecordOpposite")) {
            throw new InvalidOperationException("Could not safely derive the single-radial plot from the original TikZ definition.")                         ;
        }
        string single = copy.ToString().Replace(@"\addlegendentry{selected probe}", @"\addlegendentry{lower radial return}")
            .Replace(@"(axis cs:\OSRecordProbe,\OSRecordMass) {probe};", @"(axis cs:\OSRecordProbe,\OSRecordMass) {lower radius};")               ;
        const string closure = @"\end{axis}"                                                                                                                 ;
        string marker = @"\ifdefstring{\OSRecordUpper}{empty}{" + "\n" +
            @"\node[font=\scriptsize,anchor=north east,align=right,text=PaletteTeal!90!black] at (rel axis cs:.98,.95) {$U=\varnothing$\\no upper radial return};" + "\n" +
            @"}{\node[font=\scriptsize,anchor=north east,align=right,text=PaletteTeal!90!black] at (rel axis cs:.98,.95) {no upper equal-energy return};}" + "\n" ;
        if (single.Split(new[] { closure }, StringSplitOptions.None).Length != 2) {
            throw new InvalidOperationException("The original radial plot axis could not be located. Nothing saved.")                                     ;
        }
        return single.Replace(closure, marker + closure)                                                                                                    ;
    }

    // Rename only displayed text; retain the author's macro names and the
    // original /osrecord key `probe`, which are required by existing TikZ code.
    private static string NormaliseDisplayedRadialTerminology(string tex)
    {
        tex = tex.Replace("radial-probe", "radial").Replace("radial probe", "radial input")
            .Replace("selected probe", "upper radial return").Replace("Selected probe", "Upper radial return")
            .Replace("current probe", "upper radial return").Replace("Current probe", "Upper radial return")
            .Replace("Probe stratum", "Upper radial stratum").Replace("probe stratum", "upper radial stratum")
            .Replace("probe lies", "reconstructed mass lies").Replace("probe $", "radius $")
            .Replace(@"{probe \OSRecordMass\ MeV}", @"{observed \OSRecordMass\ MeV}")
            .Replace("Probe &", "Upper radius &")
            .Replace(@"\mathrm{probe}", @"\mathrm{upper}")
            .Replace("probe branch", "radial branch")                                                                                                           ;
        tex = Regex.Replace(tex, @"(?<![A-Za-z\\])\bprobe\b(?!\s*/\.store|\s*=)", "radius", RegexOptions.IgnoreCase)                                   ;
        return tex                                                                                                                                                       ;
    }

    // The single TextAsset is the author's complete, original 55-baryon manuscript.
    // No authored pages are removed, appended, reordered, or reconstructed.
    // All replaced decimal fields come from the current calculator run.
    private static readonly Regex LiveDecimalToken = new Regex(@"(?<![\d.])[-+]?\d+\.\d+(?:[Ee][+-]?\d+)?(?![\d.])",RegexOptions.Compiled);

    private static string OverlayOnlyNumbers(string original, string calculated, string name) {
        var a=LiveDecimalToken.Matches(original);
        var b=LiveDecimalToken.Matches(calculated);
        if(a.Count!=b.Count)
            throw new InvalidOperationException("Record "+name+" changed its calculation-field count ("+a.Count+" vs "+b.Count+"). Exact manuscript not changed.");
        var oldSkeleton=LiveDecimalToken.Replace(original,"<CALCULATED>");
        var newSkeleton=LiveDecimalToken.Replace(calculated,"<CALCULATED>");
        if(!string.Equals(oldSkeleton,newSkeleton,StringComparison.Ordinal))
            throw new InvalidOperationException("Author text, figure commands, or number positions differ in "+name+". Exact manuscript not changed.");
        var output=new StringBuilder(original.Length+2048);
        int at=0;
        for(int i=0;i<a.Count;i++) {
            output.Append(original,at,a[i].Index-at);
            output.Append(b[i].Value);
            at=a[i].Index+a[i].Length;
        }
        output.Append(original,at,original.Length-at);
        return output.ToString();
    }

    // The frozen resource is an OLD 55-record layout source; it is never an audit population.
    // Its 125 WDV calculations, geometry, proton derivation and TikZ layout are retained.
    // Only 47 certified source entries are ever present in the exported document.
    private static string Rebuild47IndividualCalculations(
        string source, List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> catalogue)
    {
        const string firstMarker = "% OS_LIVE_RECORD 2/55 ";
        const string finalMarker = "\\clearpage\n\\section*{Closing note}";
        int from = source.IndexOf(firstMarker, StringComparison.Ordinal);
        int end = source.IndexOf(finalMarker, from + firstMarker.Length, StringComparison.Ordinal);
        if (from < 0 || end < from)
            throw new InvalidOperationException("Cannot locate historical source records.");
        string body = source.Substring(from, end - from);
        var matches = Regex.Matches(body, @"(?m)^% OS_LIVE_RECORD (\d+)/55 ([^\s]+) ");
        if (matches.Count != 54)
            throw new InvalidOperationException("Historical master must contain exactly 54 non-proton source blocks.");
        var approved = catalogue.Where(x => x.Name != "Proton").ToDictionary(
            x => FileName(x.Name), x => x, StringComparer.Ordinal);
        if (approved.Count != 46)
            throw new InvalidOperationException("Principal 47 must comprise the proton plus 46 records.");
        var used = new HashSet<string>(StringComparer.Ordinal);
        var rebuilt = new StringBuilder(body.Length);
        int ordinal = 2;
        int excluded = 0;
        for (int i = 0; i < matches.Count; i++) {
            Match marker = matches[i];
            int oldNumber = int.Parse(marker.Groups[1].Value, Inv);
            if (oldNumber != i + 2)
                throw new InvalidOperationException("Historical source records are not consecutively numbered.");
            int blockEnd = i + 1 < matches.Count ? matches[i + 1].Index : body.Length;
            string original = body.Substring(marker.Index, blockEnd - marker.Index);
            string sourceKey = marker.Groups[2].Value;
            if (!approved.TryGetValue(sourceKey, out var audit)) {
                excluded++;
                continue;
            }
            if (!used.Add(sourceKey))
                throw new InvalidOperationException("Repeated approved source record: " + sourceKey);
            if (!TryFromRecord(audit, out Datum d))
                throw new InvalidOperationException("Missing numerical reverse solution: " + audit.Name);
            var probe = new Probe(d.Lambda, d.Q);
            if (!double.IsFinite(probe.Total) ||
                Math.Abs(probe.Total - audit.ObservedMassMeV) > 0.00005)
                throw new InvalidOperationException("Live mass residual exceeds tolerance for " + audit.Name);
            if (!OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(d.L, d.U, d.Q, out var band) ||
                probe.Total < band.EMin - 0.00005 || probe.Total > band.EMax + 0.00005)
                throw new InvalidOperationException("Observed mass outside returned interval: " + audit.Name);

            string tex = AdditionalDerivation.Replace("[[OS:DIVIDER_INDEX]]", oldNumber.ToString("D2", Inv));
            bool hasUpper = d.U.HasValue && double.IsFinite(d.AuditTwin);
            if (hasUpper) {
                if (Math.Abs(new Probe(d.AuditTwin, d.Q).Total - probe.Total) > 0.00005)
                    throw new InvalidOperationException("Twin mass residual: " + audit.Name);
                tex = tex.Replace("[[OS:OPPOSITE_PAGE]]", OppositeDerivation);
            } else {
                tex = tex.Replace("\\clearpage\n\\section*{[[OS:SECONDARY_BRANCH_TITLE]] radial return for [[OS:NAME]]}\n[[OS:OPPOSITE_PAGE]]\n", "")
                         .Replace("\\ell_{\\rm opp}=[[OS:TWIN_LAMBDA_TEXT]]\\,\\mathrm{fm}", "\\ell_{\\rm opp}=\\varnothing");
            }
            string plot = hasUpper ? "OSRadialEnergyPlot" : "OSRadialEnergyPlotSingle";
            tex = tex.Replace("[[OS:ORIGINAL_ENERGY_GRAPH]]",
                "\\expandafter\\def\\csname OSCurveLive\\endcsname{" + BuildCurve(d.Q) + "}\\" + plot + "{OSCurveLive}");
            var header = new StringBuilder();
            header.Append("% OS_LIVE_RECORD ").Append(oldNumber).Append("/55 ")
                  .Append(FileName(d.Name)).Append(" WDV=").Append(d.A).Append(d.B).Append(d.C)
                  .Append(" Q=").Append(d.Q).Append(" L=").Append(d.L)
                  .Append(" U=").Append(d.U.HasValue ? d.U.Value.ToString(Inv) : "empty")
                  .Append(" M=").Append(Plain(audit.ObservedMassMeV))
                  .Append(" lambda=").Append(Plain(d.Lambda))
                  .Append(" Etot=").Append(Plain(probe.Total)).AppendLine();
            header.Append(Generate(d, tex)).AppendLine();
            string calculated = NormaliseDisplayedRadialTerminology(header.ToString()).Replace("\r\n", "\n");
            string updated = OverlayOnlyNumbers(original, calculated, audit.Name);
            string oldHeader = "% OS_LIVE_RECORD " + oldNumber + "/55 ";
            string newHeader = "% OS_LIVE_RECORD " + ordinal + "/47 ";
            if (!updated.StartsWith(oldHeader, StringComparison.Ordinal))
                throw new InvalidOperationException("Source record heading changed for " + audit.Name);
            updated = newHeader + updated.Substring(oldHeader.Length);
            string originalDivider = "\\OSBaryonPartPage{" + oldNumber.ToString("D2", Inv) + "}";
            string revisedDivider  = "\\OSBaryonPartPage{" + ordinal.ToString("D2", Inv) + "}";
            if (!updated.Contains(originalDivider))
                throw new InvalidOperationException("Missing native divider index for " + audit.Name);
            updated = updated.Replace(originalDivider, revisedDivider);
            rebuilt.Append(updated);
            ordinal++;
        }
        if (ordinal != 48 || excluded != 8 || used.Count != 46)
            throw new InvalidOperationException("Principal record conversion did not yield 46 + proton and eight exclusions.");
        return source.Substring(0, from) + rebuilt + source.Substring(end);
    }

    private static string Finalise47AuditDocument(string source) {
        // This editing is restricted to the original historical audit labels.
        // Never globally replace the digits 55 in calculated geometry or energies.
        source = source.Replace("\\section*{Calculate the 55 reverse audits}",
                                "\\section*{Calculate the 47 reverse audits}");
        source = source.Replace("OF 55", "OF 47").Replace("55/55", "47/47");
        source = Regex.Replace(source,
            @"(?<!\d)55([ -](?:baryon|mass|measur|observ|source|reverse|record|audit|named|calculation|entry|entries|numbered|correspondence|reconstruction|comparison|reconstruct)[A-Za-z-]*)",
            m => "47" + m.Groups[1].Value, RegexOptions.IgnoreCase);
        source = Regex.Replace(source,
            @"(?<!\d)(?:of|for|across|all|total|the) 55(?=[\s.;,:)]|$)",
            m => m.Value.Substring(0, m.Value.Length - 2) + "47", RegexOptions.IgnoreCase);
        source = source.Replace("53 earlier reference entries", "45 earlier reference entries")
                       .Replace("53 earlier source entries", "45 earlier source entries");
        const string auditNote = @"\par\smallskip\noindent\textbf{Observational scope.} The 47 measured source entries comprise 44 nominal positive-parity ground-state or spin-partner entries and three observed doubly charmed baryons with unmeasured $J^P$. Their masses are external checks, not inputs to the geometric derivation. The 125 Winding Depth Vectors remain the full structural register.\par\medskip";
        int section = source.IndexOf("\\OSPartPage{IV}", StringComparison.Ordinal);
        if (section < 0) throw new InvalidOperationException("Cannot locate the observational-audit section.");
        source = source.Insert(section + "\\OSPartPage{IV}".Length, "\n" + auditNote + "\n");
        if (Regex.Matches(source, @"(?m)^% OS_LIVE_RECORD \d+/47 ").Count != 46 ||
            Regex.Matches(source, @"%%OS_RECORD_BEGIN%%").Count != 46 ||
            Regex.Matches(source, @"%%OS_RECORD_END%%").Count != 46 ||
            Regex.Matches(source, @"\\cardhead\{\d{3}\}").Count != 125)
            throw new InvalidOperationException("The 47-record output lost source sections or structural vectors.");
        if (Regex.IsMatch(source, @"(?m)^% OS_LIVE_RECORD \d+/55 ") ||
            Regex.IsMatch(source, @"(?i)55/55|Calculate the 55 reverse audits|OF 55"))
            throw new InvalidOperationException("A historical 55-entry audit label remains in the output.");
        return source;
    }

    public static void ExportCompleteDocument()
    {
        try {
            var master = Resources.Load<TextAsset>("OmnisyndeticOriginalMaster");
            if (master == null) throw new InvalidOperationException("Missing the original complete OmnisyndeticOriginalMaster.txt resource.");
            string original = master.text.Replace("\r\n", "\n");
            // This SHA-256 protects the immutable historical INPUT, not the final 47-state publication.
            using (var sha = System.Security.Cryptography.SHA256.Create()) {
                byte[] bytes = Encoding.UTF8.GetBytes(original);
                string fingerprint = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
                if (fingerprint != "4553b5cfb3ccae75334d3d50ca1d6a0656f18dd5bd93314fd100b6a8ab5b6959")
                    throw new InvalidOperationException("The historical master differs from the validated (11).tex input.");
            }
            if (Regex.Matches(original, @"(?m)^% OS_LIVE_RECORD \d+/55 ").Count != 54 ||
                Regex.Matches(original, @"%%OS_RECORD_BEGIN%%").Count != 54 ||
                Regex.Matches(original, @"%%OS_RECORD_END%%").Count != 54 ||
                Regex.Matches(original, @"\\cardhead\{\d{3}\}").Count != 125 ||
                Regex.Matches(original, @"\\section\*\{Calculate the proton\}").Count != 1 ||
                Regex.Matches(original, @"\\section\*\{Closing note\}").Count != 1)
                throw new InvalidOperationException("Historical manuscript input signature mismatch.");
            var catalogue = OmnisyndeticBaryonCalculator.GetAtlasAuditRecords();
            if (catalogue.Count != 47 || catalogue.Count(x => x.Name == "Proton") != 1 ||
                catalogue.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != 47)
                throw new InvalidOperationException("The live observational audit must contain exactly 47 baryons.");

            string result = OmnisyndeticLivePrintout.Refresh(original, catalogue);
            var proton = catalogue.Single(x => x.Name == "Proton");
            if (!TryFromRecord(proton, out Datum testedProton) || testedProton.L != 2 ||
                testedProton.U != 3 || testedProton.Q != 1 ||
                Math.Abs(new Probe(testedProton.Lambda, testedProton.Q).Total - proton.ObservedMassMeV) > 0.00005)
                throw new InvalidOperationException("The proton reverse reconstruction failed.");

            result = Rebuild47IndividualCalculations(result, catalogue);
            string[] curveNames = { "OSCurveMinus", "OSCurveZero", "OSCurvePlus", "OSCurvePlusTwo" };
            int[] charges = { -1, 0, 1, 2 };
            for (int i = 0; i < curveNames.Length; i++) {
                string name = curveNames[i];
                var pattern = @"(?m)^\\expandafter\\def\\csname " + name +
                              @"\\endcsname\{\\addplot\[PaletteBlue!90!black,thick\] coordinates \{.*?\};\}$";
                int replaced = 0;
                result = Regex.Replace(result, pattern, match => {
                    replaced++;
                    return "\\expandafter\\def\\csname " + name + "\\endcsname{" + BuildCurve(charges[i]) + "}";
                });
                if (replaced != 1)
                    throw new InvalidOperationException("Missing the original curve definition for " + name);
            }
            result = Finalise47AuditDocument(result);
            if (result.Contains("[[OSP:") || result.Contains("[[OS:") || result.Contains("%%OS_APPEND_54%%"))
                throw new InvalidOperationException("A numerical field was left unresolved.");
            OmnisyndeticTableExporter.SaveReconstructionText(
                "Omnisyndetic_Complete_125_47_Calculator_Export.tex", result);
            Debug.Log("FULL DERIVATION: 125 WDVs, 29 intervals, 32 boundary events, 47 audited baryons; eight historical orbital records removed from the output.");
        }
        catch (Exception ex) { Debug.LogError("FULL DERIVATION export failed; no document written: " + ex); }
    }

    // Backwards-compatible route: all existing ALL .ZIP call sites now produce the full TeX.
    public static void ExportAll() => ExportCompleteDocument()                                                                                                                   ;

    public static void ExportSeparateReconstructionZip()
    {
        try
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Debug.LogError("ZIP export is not supported by this WebGL save bridge. Use the native desktop or Editor export.")                                                          ;
#else
            var template = LoadTemplate()                                                                                                                                              ;
            var rows     = OmnisyndeticBaryonCalculator.GetAtlasAuditRecords()                                                                                                         ;
            var used     = new HashSet<string>(StringComparer.OrdinalIgnoreCase)                                                                                                       ;
            using (var bytes = new MemoryStream())
            {
                using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, true))
                {
                    int accepted = 0                                                                                                                                                   ;
                    var rejected = new List<string>()                                                                                                                                  ;
                    foreach (var record in rows)
                    {
                        try
                        {
                            Datum d                                                                                                                                                    ;
                            if (!TryFromRecord(record, out d)) {
                                throw new InvalidOperationException("No admissible, computed classifier/radius return for this catalogue entry.")                                      ;
                            }
                            var stem    = FileName(record.Name) + "_" + FileName(record.Flavour) + "_J" + (record.SigmaLift > 0 ? "3_2" : "1_2")                                       ;
                            string file = stem + ".tex"                                                                                                                                ;
                            int suffix  = 2                                                                                                                                            ;
                            while (!used.Add(file)) {
                                file = stem + "_" + suffix++ + ".tex"                                                                                                                  ;
                            }
                            string document = Generate(d, template)                                                                                                                    ;
                            var entry       = zip.CreateEntry(file, System.IO.Compression.CompressionLevel.Optimal)                                                                    ;
                            using (var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false))) writer.Write(document)                                                        ;
                            accepted++                                                                                                                                                 ;
                        }
                        catch (Exception ex)
                        {
                            rejected.Add(record.Name + " [" + record.Flavour + "]: " + ex.Message)                                                                                     ;
                        }
                    }
                    var report = zip.CreateEntry("RECONSTRUCTION_EXPORT_REPORT.txt")                                                                                                   ;
                    using (var writer = new StreamWriter(report.Open(), new UTF8Encoding(false)))
                    {
                        writer.WriteLine("Computed LaTeX reconstructions: " + accepted.ToString(Inv))                                                                                  ;
                        writer.WriteLine("Entries not reconstructed: " + rejected.Count.ToString(Inv))                                                                                 ;
                        foreach (string issue in rejected) {
                            writer.WriteLine(issue)                                                                                                                                    ;
                        }
                    }
                    if (accepted == 0) {
                        throw new InvalidOperationException("No admissible classifier returns to export.")                                                                             ;
                    }
                }
                OmnisyndeticTableExporter.SaveReconstructionArchive("Omnisyndetic_All_Reconstructions.zip", bytes.ToArray())                                                           ;
            }
#endif
        }
        catch (Exception e) { Debug.LogError("Batch reconstruction export: " + e); }
    }

    private static Datum FromCalculator(OmnisyndeticBaryonCalculator c)
    {
        if (c == null || !c.HasReturnedPosition || !double.IsFinite(c.CurrentLambda)) {
            throw new InvalidOperationException("A valid computed position and radial probe are required before export.")                                                              ;
        }
        var p = new OmnisyndeticBaryonCalculator.InputParser.ParsedInput { HasStepVector=true, StepCount=3,
            StepA=c.CurrentStepA, StepB=c.CurrentStepB, StepC=c.CurrentStepC }                                                                                                         ;
        double spin = c.spinDropdown != null && c.spinDropdown.value > 0 ? 1.5 : 0.5                                                                                                   ;
        return Prepare(new Datum { Name=c.CurrentBaryonPreset, Flavour=c.CurrentFlavour,
            A=c.CurrentStepA, B=c.CurrentStepB, C=c.CurrentStepC, Q=c.CurrentQ,
            L=c.CurrentL, U=c.CurrentU, Lambda=c.CurrentLambda, Spin=spin,
            Compatible=OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(p,c.CurrentQ) })                                                                   ;
    }

    private static bool TryFromRecord(OmnisyndeticBaryonCalculator.AtlasAuditRecord record, out Datum d)
    {
        d            = null                                                                                                                                                            ;
        var p        = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(record.Flavour)                                                                                    ;
        double spin  = record.SigmaLift > 0 ? 1.5 : 0.5                                                                                                                                ;
        var position = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(p,record.Q,spin)                                                                      ;
        if (!position.Ok) {
            return false                                                                                                                                                               ;
        }
        if (!OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(position.L,position.U,record.Q,out var row)) {
            return false                                                                                                                                                               ;
        }
        double centre=record.ObservedMassMeV                                                                                                                                          ;
        if (!OmnisyndeticBaryonCalculator.Register.TrySolveLambdaForTotalEnergy(position.L,position.U,record.Q,centre,out double probe,out double twin)) {
            return false                                                                                                                                                               ;
        }
        d=Prepare(new Datum { Name=record.Name, Flavour=record.Flavour, A=p.StepA,B=p.StepB,C=p.StepC,
            Q=OmnisyndeticBaryonCalculator.ChargeFromStepVector(p.StepA,p.StepB,p.StepC),L=position.L,U=position.U,Lambda=probe,Spin=spin,HasAuditTwin=true,AuditTwin=twin,ObservedMass=record.ObservedMassMeV,
            Compatible=OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(p,record.Q) })                                                                     ;
        return true                                                                                                                                                                    ;
    }

    private static Datum Prepare(Datum d)
    {
        if (d.A < 1 || d.A > 5 || d.B < 1 || d.B > 5 || d.C < 1 || d.C > 5) {
            throw new InvalidOperationException("Invalid active winding depth vector.")                                                                                                ;
        }
        int computedQ = OmnisyndeticBaryonCalculator.ChargeFromStepVector(d.A, d.B, d.C)                                                                                               ;
        if (d.Q != computedQ) {
            throw new InvalidOperationException("Charge disagrees with winding-depth calculation. Refusing inconsistent export.")                                                      ;
        }
        var p = new OmnisyndeticBaryonCalculator.InputParser.ParsedInput {
            HasStepVector=true, StepCount=3, StepA=d.A, StepB=d.B, StepC=d.C
        }                                                                                                                                                                              ;
        var bookkeeping=OmnisyndeticBaryonCalculator.InputParser.BookkeepingOK(p,computedQ,d.Spin)                                                                                     ;
        if (!bookkeeping.Ok) {
            throw new InvalidOperationException("Spin/charge bookkeeping did not return an admissible placement.")                                                                     ;
        }
        var position = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(p,computedQ,d.Spin)                                                                   ;
        if (!position.Ok || position.L != d.L || position.U != d.U) {
            throw new InvalidOperationException("Selected classifier cell disagrees with the live returned-position rules.")                                                           ;
        }
        if (!double.IsFinite(d.Lambda) || d.Lambda < OmnisyndeticBaryonCalculator.Register.LambdaMin ||
            d.Lambda > OmnisyndeticBaryonCalculator.Register.LambdaMax)
            throw new InvalidOperationException("The radial probe is outside the admissible bounded plane.")                                                                           ;
        var rows = OmnisyndeticBaryonCalculator.Register.GetExactIntervalRows(Math.Abs(computedQ))                                                                                     ;
        d.Row = Array.FindIndex(rows,r => r.L == d.L && r.U == d.U) + 1                                                                                                                ;
        if (d.Row <= 0) {
            throw new InvalidOperationException("Selected cell has no exact interval row.")                                                                                            ;
        }
        return d                                                                                                                                                                       ;
    }

    private static readonly string EmbeddedTechnicalTemplate = @"% SUPPLEMENTAL TECHNICAL TEMPLATE, written for the corrected script archive.
% This is NOT a reconstruction of the author's absent original export template.
% Replace this file with that original template if available; the script
% still supports every original tagged numeric or text token.
\documentclass[11pt,a4paper]{article}
\usepackage[T1]{fontenc}
\usepackage[utf8]{inputenc}
\usepackage{amsmath,amssymb,geometry,booktabs,longtable}
\geometry{margin=20mm}
\title{Omnisyndetic Framework\\Computed Winding Reconstruction}
\author{Technical calculation export from Volume II rules}
\date{}
\begin{document}
\maketitle
\noindent\textbf{Status:} This report is a calculation trace from the supplied
Volume II protocol, not a substitute for the proofs in the manuscript.
A selected baryon name or measured probe is a correspondence after the
structural classification. No observed masses enter the returned cell or interval.

\section*{1. Indexed winding record}
\begin{align*}
\vec w &= ([[OS:A]],[[OS:B]],[[OS:C]]),\\
(n_1,n_2,n_3,n_4,n_5)&=([[OS:N1]],[[OS:N2]],[[OS:N3]],[[OS:N4]],[[OS:N5]]),\\
\text{terminal sequence}&=\texttt{[[OS:CURRENT_TERMINAL]]},\\
Q_{\rm cnt}&=n_1+n_4-1=[[OS:Q]],\\
H&=160n_1+130n_2+180n_3+295n_4+292n_5=[[OS:H]].
\end{align*}
The integer $H$ is the reciprocal--charge reading of the unordered
winding content (Theorem 9.20). It cannot recover the order of the three
indexed routes. The indexed input above remains the primary record.

\section*{2. Returned ground-state organisations}
\begin{align*}
N_{\mathrm{disp}}&=[[OS:NDISP]],\\
N_{1/2^+}&=N_{\mathrm{disp}}-1=[[OS:GROUND_HALF]],\\
N_{3/2^+}&=1=[[OS:GROUND_THREE_HALF]].
\end{align*}
These multiplicities belong to the physical correspondence of Chapter 14                                                                                                ;
they do not determine the number of returned cells.

\section*{3. Returned structural position and interval}
\begin{align*}
\text{cell}&=[[OS:CELL]],\\
\text{selected spin correspondence}&=[[OS:SPIN]],\\
\kappa_{\min}&=[[OS:KMIN:12]],\\
\kappa_{\max}&=[[OS:KMAX:12]],\\
\lambda_{L,\min}&=[[OS:LLMIN:12]],\\
\lambda_{L,\max}&=[[OS:LLMAX:12]],\\
E^-_{Q,c}&=[[OS:EMIN:6]]\;\mathrm{MeV},\\
E^+_{Q,c}&=[[OS:EMAX:6]]\;\mathrm{MeV}.
\end{align*}
The energy bounds are returned by the continuous register for this cell                                                                                                 ;
no point-valued physical mass is inferred.

\section*{4. Geometric reference and continuous point}
\begin{align*}
\lambda_{\min}&=\sqrt2-1=[[OS:LAMBDA_MIN:12]],\\
\lambda_0&=1/\sqrt2=[[OS:LAMBDA0:12]],\\
\lambda_{\max}&=1,\\
N_{\mathrm{DM}}&=\left(\frac{5\pi}{3}\right)^2=[[OS:NDM:12]],\\
\lambda_{\mathrm{probe}}&=[[OS:LAM:12]],\\
\phi_{\mathrm{probe}}&=[[OS:PROBE_PHI:12]],\\
\kappa&=c_{\mathrm{dev}}^2+r_{\mathrm{dev}}^2=[[OS:LAM_K:12]],\\
C&=e^{-\kappa}=[[OS:LAM_C:12]],\\
E_{\mathrm{in}}&=[[OS:LAM_EIN:6]],\\
E_{\mathrm{out}}&=[[OS:LAM_EOUT:6]],\\
E_{\mathrm{tot}}&=[[OS:LAM_ENERGY:6]]\;\mathrm{MeV}.
\end{align*}
The probe is a point evaluation on an already-classified interval. An
observation-conditioned inverse probe, if deliberately enabled, does not
change the forward-calculated classification.

\section*{5. Provenance and limitations}
The geometry, charge, strata, continuous energy interval and ground-state
organisation follow the source rules. Physical flavour is a later reading:
\texttt{[[OS:FLAVOUR]]}. Catalogue identifier: [[OS:NAME]].
This output does not establish a physical decay channel, force dynamics,
point-valued mass, or interacting Yang--Mills mass gap.
\end{document}
";

    // No second manuscript TextAsset is required. The sole full-document
    // resource is OmnisyndeticOriginalMaster.txt; legacy per-record output
    // uses the technical template already embedded in the calculator source.
    private static string LoadTemplate() => EmbeddedTechnicalTemplate;

    private static string Generate(Datum d) => Generate(d,LoadTemplate())                                                                                                              ;
    private static string Generate(Datum d, string template)
    {
        var reg        = OmnisyndeticBaryonCalculator.Register.GetExactIntervalRows(Math.Abs(d.Q))                                                                                     ;
        var row        = reg[d.Row-1]                                                                                                                                                  ;
        var pr         = new Probe(d.Lambda,d.Q)                                                                                                                                       ;
        var twinLambda = d.U.HasValue ? (d.HasAuditTwin ? d.AuditTwin : OmnisyndeticBaryonCalculator.Register.TwinLambdaForSameTotalEnergy(d.Lambda,d.Q)) : double.NaN                                                                              ;
        Probe tw       = double.IsFinite(twinLambda) ? new Probe(twinLambda,d.Q) : default                                                                                             ;
        double lambda0 = OmnisyndeticBaryonCalculator.Register.Lambda0                                                                                                                  ;
        bool currentLower = d.Lambda < lambda0                                                                                                                                         ;
        bool twinExists = double.IsFinite(twinLambda)                                                                                                                                  ;
        if (twinExists && (tw.Lambda < lambda0) == currentLower) {
            throw new InvalidOperationException("Both returned radii lie on the same side of lambda0 for " + d.Name)                                                               ;
        }
        if (!currentLower && !twinExists) {
            throw new InvalidOperationException("Only an upper radial result was supplied, with no lower return, for " + d.Name)                                                 ;
        }
        Probe lower = currentLower ? pr : tw                                                                                                                                           ;
        Probe upper = currentLower ? tw : pr                                                                                                                                           ;
        bool hasUpper = currentLower ? twinExists : true                                                                                                                              ;
        var lookup=new Dictionary<string,double> {
            {"LAMBDA0",OmnisyndeticBaryonCalculator.Register.Lambda0},
            {"LAMBDA_MIN",OmnisyndeticBaryonCalculator.Register.LambdaMin},
            {"LAMBDA_MAX",OmnisyndeticBaryonCalculator.Register.LambdaMax},
            {"NDM",OmnisyndeticBaryonCalculator.Register.NDM},
            {"NDS",OmnisyndeticBaryonCalculator.Register.NDS},
            {"M0G",OmnisyndeticBaryonCalculator.Register.M0G},
            {"KAPPA_MIN",OmnisyndeticBaryonCalculator.Register.KAPPA_MIN},
            {"LAMBDA_PROBE_X",11*(d.Lambda-OmnisyndeticBaryonCalculator.Register.LambdaMin)/
                (OmnisyndeticBaryonCalculator.Register.LambdaMax-OmnisyndeticBaryonCalculator.Register.LambdaMin)},
            {"LAMBDA0_X",11*(OmnisyndeticBaryonCalculator.Register.Lambda0-OmnisyndeticBaryonCalculator.Register.LambdaMin)/
                (OmnisyndeticBaryonCalculator.Register.LambdaMax-OmnisyndeticBaryonCalculator.Register.LambdaMin)},
            {"EMIN",row.EMin},{"EMAX",row.EMax},{"WIDTH",row.EMax-row.EMin},{"MID",(row.EMin+row.EMax)/2},
            {"KMIN",row.KappaMin},{"KMAX",row.KappaMax},{"CMIN",row.CMin},{"CMAX",row.CMax},
            {"LLMIN",row.LambdaLMin},{"LLMAX",row.LambdaLMax},{"LUMIN",row.LambdaUMin},{"LUMAX",row.LambdaUMax},
            {"EINMIN",row.EInMin},{"EINMAX",row.EInMax},{"EOUTMIN",row.EOutMin},{"EOUTMAX",row.EOutMax},
            {"LAM",pr.Lambda},{"TWIN_LAM",tw.Lambda},{"LAM_R",pr.RDev},{"TWIN_R",tw.RDev},
            {"LAM_R2",pr.R2},{"TWIN_R2",tw.R2},{"LAM_K",pr.Kappa},{"TWIN_K",tw.Kappa},
            {"LAM_C",pr.C},{"TWIN_C",tw.C},{"LAM_DELTA",pr.Delta},{"TWIN_DELTA",tw.Delta},
            {"LAM_D",pr.D},{"TWIN_D",tw.D},{"LAM_ALPHA",pr.Alpha},{"TWIN_ALPHA",tw.Alpha},
            {"LAM_DIV",pr.Divergence},{"TWIN_DIV",tw.Divergence},
            {"LAM_EIN",pr.In},{"TWIN_EIN",tw.In},{"LAM_EOUT",pr.Out},{"TWIN_EOUT",tw.Out},
            {"LAM_ENERGY",pr.Total},{"TWIN_ENERGY",tw.Total},
            {"OBS_MASS",d.HasAuditTwin ? d.ObservedMass : pr.Total},
            {"P_CONST",StratumMeasure(pr.Stratum)},{"P_CENTRE",StratumCentre(pr.Stratum)},
            {"P_DIFF",Math.Abs(StratumCentre(pr.Stratum)-pr.Kappa)},
            {"PROBE_CDEV",pr.CDev},{"PROBE_CDEV_ABS",Math.Abs(pr.CDev)},{"PROBE_PHI",pr.Phi},
            {"TWIN_CDEV",tw.CDev},{"TWIN_CDEV_ABS",Math.Abs(tw.CDev)},{"TWIN_PHI",tw.Phi},
            {"CHARGE_RESULT",d.Q},
            {"PROBE_BAND_X",10*(pr.Total-row.EMin)/(row.EMax-row.EMin)},
            {"LABEL_Y",Math.Min(row.EMax*0.975, (row.EMin+row.EMax)/2)},
            {"LL_X1",10*(row.LambdaLMin-OmnisyndeticBaryonCalculator.Register.LambdaMin)/(1-OmnisyndeticBaryonCalculator.Register.LambdaMin)},
            {"LL_X2",10*(row.LambdaLMax-OmnisyndeticBaryonCalculator.Register.LambdaMin)/(1-OmnisyndeticBaryonCalculator.Register.LambdaMin)},
            {"LL_XC",5*(row.LambdaLMin+row.LambdaLMax-2*OmnisyndeticBaryonCalculator.Register.LambdaMin)/(1-OmnisyndeticBaryonCalculator.Register.LambdaMin)},
            {"LU_X1",double.IsFinite(row.LambdaUMin)?10*(row.LambdaUMin-OmnisyndeticBaryonCalculator.Register.LambdaMin)/(1-OmnisyndeticBaryonCalculator.Register.LambdaMin):double.NaN},
            {"LU_X2",double.IsFinite(row.LambdaUMax)?10*(row.LambdaUMax-OmnisyndeticBaryonCalculator.Register.LambdaMin)/(1-OmnisyndeticBaryonCalculator.Register.LambdaMin):double.NaN},
            {"LU_XC",double.IsFinite(row.LambdaUMin)?5*(row.LambdaUMin+row.LambdaUMax-2*OmnisyndeticBaryonCalculator.Register.LambdaMin)/(1-OmnisyndeticBaryonCalculator.Register.LambdaMin):double.NaN},
            {"T_CONST",double.IsFinite(twinLambda)?StratumMeasure(tw.Stratum):double.NaN},
            {"T_CENTRE",double.IsFinite(twinLambda)?StratumCentre(tw.Stratum):double.NaN},
            {"T_DIFF",double.IsFinite(twinLambda)?Math.Abs(StratumCentre(tw.Stratum)-tw.Kappa):double.NaN}
        }                                                                                                                                                                              ;
        string partner = d.Compatible != null && d.Compatible.Count > 1
            ? Cell(d.Compatible.FirstOrDefault(p=>p.L!=d.L||p.U!=d.U).L,
                d.Compatible.FirstOrDefault(p=>p.L!=d.L||p.U!=d.U).U) : "\\varnothing"                                                                                                 ;
        string decay           = ""                                                                                                                                                    ; // No stored baryon-specific mathematical result.
        string currentTerminal = Terminal(d.A).ToString()+Terminal(d.B)+Terminal(d.C)                                                                                                  ;
        var str=new Dictionary<string,string> {
            {"CURRENT_TERMINAL",currentTerminal},
            {"CURRENT_F_COUNT",(OmnisyndeticBaryonCalculator.BoardPForStep(d.A)+
                OmnisyndeticBaryonCalculator.BoardPForStep(d.B)+
                OmnisyndeticBaryonCalculator.BoardPForStep(d.C)).ToString(Inv)},
            {"CHARGE_PATTERNS",template.Contains("[[OS:CHARGE_PATTERNS]]") ? BuildChargePatterns() : ""},
            {"WITNESS_ROWS",BuildWitnessRows(d)},
            {"CHARGE_STRIP",BuildChargeStrip(d)},
            {"BOOLEAN_SUM",BuildBooleanSum(d)},
            {"FRACTION_SUM",BuildChargeSum(d)},
            {"KAPPA_SOLVER_ROWS",BuildKappaSolverRows(d.Lambda,Math.Abs(d.Q))},
            {"PRIMARY_BRANCH",currentLower?"lower":"upper"},
            {"RECOVERY_BRANCH",currentLower?"upper":"lower"},
            {"PRIMARY_BRANCH_TITLE",currentLower?"Lower":"Upper"},
            {"SECONDARY_BRANCH_TITLE",currentLower?"Upper":"Lower"},
            {"PRIMARY_SYMBOL",currentLower?"-":"+"},
            {"SECONDARY_SYMBOL",currentLower?"+":"-"},
            {"LOWER_LAMBDA_TEXT",F(lower.Lambda,12)},
            {"UPPER_LAMBDA_TEXT",hasUpper?F(upper.Lambda,12):"\\varnothing"},
            {"SPIN_SHORT",d.Spin>1.0?"\\tfrac{3}{2}":"\\tfrac{1}{2}"},
            {"CELL_SEPARATION",d.U.HasValue ? (d.U.Value-d.L).ToString(Inv):"\\mathrm{undefined}\\;(U=\\varnothing)"},
            {"UPPER_SUPPORT",d.U.HasValue
                ? "\\ell_U\\in["+F(row.LambdaUMin,12)+","+F(row.LambdaUMax,12)+"]"
                : "U=\\varnothing\\;(\\text{no upper radial support})"},
            {"OPPOSITE_TEXT",double.IsFinite(twinLambda)?"opposite-side equal-energy recovery":"no bounded opposite-side recovery"},
            {"UPPER_INTERVAL",d.U.HasValue
                ? "["+F(row.LambdaUMin,12)+",\\;"+F(row.LambdaUMax,12)+"]"
                : "\\varnothing"},
            {"TWIN_LAMBDA_TEXT",double.IsFinite(twinLambda) ? F(twinLambda,12 ):"\\text{not returned}"},
            {"TWIN_STR_TEXT",double.IsFinite(twinLambda) ? tw.Stratum.ToString(Inv ):"\\text{not returned}"},
            {"SPIN_BANDS",BuildSpinBandRows(d)},

            {"H",OmnisyndeticWindingReconstruction.H(d.A,d.B,d.C).ToString(Inv)},
            {"NDISP",OmnisyndeticWindingReconstruction.GroundStates(d.A,d.B,d.C).DistinctDepths.ToString(Inv)},
            {"GROUND_HALF",OmnisyndeticWindingReconstruction.GroundStates(d.A,d.B,d.C).SpinHalf.ToString(Inv)},
            {"GROUND_THREE_HALF",OmnisyndeticWindingReconstruction.GroundStates(d.A,d.B,d.C).SpinThreeHalf.ToString(Inv)},
            {"NAME",TexName(d.Name)},{"FLAVOUR",LatexEscape(d.Flavour)},
            {"A",d.A.ToString(Inv)},{"B",d.B.ToString(Inv)},{"C",d.C.ToString(Inv)},
            {"N1",Count(1,d)},{"N2",Count(2,d)},{"N3",Count(3,d)},{"N4",Count(4,d)},{"N5",Count(5,d)},
            {"Q",d.Q.ToString(Inv)},{"ABSQ",Math.Abs(d.Q).ToString(Inv)},
            {"ROW",d.Row.ToString(Inv)},{"CELL",Cell(d.L,d.U)},
            {"PARTNER",partner},{"SPIN",d.Spin>1.0?"\\frac32^+":"\\frac12^+"},
            {"PROBE_STR",pr.Stratum.ToString(Inv)},{"TWIN_STR",tw.Stratum.ToString(Inv)},
            {"ORIENTATION",d.Q<0?"-1":"1"},{"LIVE_CURVE",template.Contains("[[OS:LIVE_CURVE]]") ? BuildCurve(d.Q) : ""},
            {"FULL_ATLAS",template.Contains("[[OS:FULL_ATLAS]]") ? BuildAtlas(d,reg) : ""},{"DECAY_EXAMPLE",decay},
            {"SOLVER_ROWS",BuildSolverTrace(d,pr,row)},
            {"CONTAINMENT",pr.Total>=row.EMin&&pr.Total<=row.EMax?"\\textbf{PASS: probe lies inside the returned energy interval}":"\\textbf{FAIL: probe lies outside the returned energy interval}"},
            {"L_RAW",d.L.ToString(Inv)}, {"UPPER_RAW",d.U.HasValue ? d.U.Value.ToString(Inv) : "empty"},
            {"BOOL_A",Terminal(d.A).ToString()}, {"BOOL_B",Terminal(d.B).ToString()}, {"BOOL_C",Terminal(d.C).ToString()},
            {"PROBE_SIGNED_R",(pr.RDev>=0?"+":"")+F(pr.RDev,12)},
            {"TWIN_SIGNED_R",(tw.RDev>=0?"+":"")+F(tw.RDev,12)},
            {"ACTIVE_FRACTIONS",BuildActiveFractions(d)},
            {"CHARGE_SUM",BuildChargeSum(d)},
            {"STEP_FRACTIONS",BuildStepFractions(d)},
            {"ARC_DRAW",BuildArc(d)},
        }                                                                                                                                                                              ;
        string result=Token.Replace(template,m=> {
            string key=m.Groups[1].Value                                                                                                                                               ;
            if(lookup.TryGetValue(key,out var number)) {
                return F(number, m.Groups[2].Success ? int.Parse(m.Groups[2].Value,Inv) : 12)                                                                                          ;
            }
            if(str.TryGetValue(key,out var value)) {
                return value                                                                                                                                                           ;
            }
            throw new InvalidOperationException("Unknown LaTeX placeholder: "+key)                                                                                                     ;
        })                                                                                                                                                                             ;
        if (result.Contains("[[OS:")) {
            throw new InvalidOperationException("Unresolved LaTeX placeholder.")                                                                                                       ;
        }
        if (!row.U.HasValue) {
            result=Regex.Replace(result,@"(?m)^\s*\\draw\[PalettePurple!72!black,line width=5\.2pt,line cap=round\].*\r?\n", "")                                                       ;
            result=Regex.Replace(result,@"(?m)^\s*\\node\[above=5pt,text=PalettePurple!90!black,font=\\tiny\].*upper support.*\r?\n", "")                                              ;
            result=Regex.Replace(result,@"(?m)^Upper radial support & .*?$", @"Upper radial support & $\\varnothing$\\", RegexOptions.Multiline)                                       ;
        }
        if (!double.IsFinite(twinLambda)) {
            string begin = "\\subsection*{Side-by-side derivation}"                                                                                                                    ;
            string end = "\\section*{1. Cell returned configuration}"                                                                                                                  ;
            int a = result.IndexOf(begin, StringComparison.Ordinal)                                                                                                                    ;
            int b = result.IndexOf(end, StringComparison.Ordinal)                                                                                                                      ;
            if(a >= 0 && b>a)
                result = result.Substring(0,a) + "\\begin{resultbox}No bounded opposite-side equal-energy recovery is returned for this configuration.\\end{resultbox}\n" + result.Substring(b);
            result=Regex.Replace(result,@"(?m)^\\addplot\[only marks,mark=square\*.*\r?\n", "")                                                                                        ;
            result=Regex.Replace(result,@"(?m)^\\addlegendentry\{opposite recovery\}.*\r?\n", "")                                                                                      ;
            result=Regex.Replace(result,@"(?m)^\\node\[font=\\scriptsize,anchor=north east.*\{opposite\};.*\r?\n", "")                                                                 ;
            result=Regex.Replace(result,@"(?m)^Opposite recovery & .*?$", @"Opposite recovery & not returned\\", RegexOptions.Multiline)                                               ;
            result=Regex.Replace(result,@"(?m)^Opposite stratum & .*?$", @"Opposite stratum & not returned\\", RegexOptions.Multiline)                                                 ;
            result=result.Replace("The two marked points are the selected radial probe and its bounded opposite-side equal-energy recovery.",
                "The marked point is the selected radial probe; no bounded opposite-side recovery is returned.")                                                                       ;
            result=Regex.Replace(result,@"(?m)^The bounded opposite-side equal-energy recovery is .*?$",
                "No bounded opposite-side equal-energy recovery is returned.", RegexOptions.Multiline)                                                                                 ;
        }

        return result                                                                                                                                                                  ;
    }

    private static char Terminal(int step) => OmnisyndeticBaryonCalculator.BoardPForStep(step)==1?'F':'T'                                                                              ;

    private static string BuildSpinBandRows(Datum d)
    {
        var parsed=new OmnisyndeticBaryonCalculator.InputParser.ParsedInput {
            HasStepVector=true, StepCount=3, StepA=d.A, StepB=d.B, StepC=d.C
        }                                                                                                                                                                              ;
        var sb=new StringBuilder()                                                                                                                                                     ;
        foreach(double spin in new[]{0.5,1.5})
        {
            var bookkeeping=OmnisyndeticBaryonCalculator.InputParser.BookkeepingOK(parsed,d.Q,spin)                                                                                    ;
            if(!bookkeeping.Ok) {
                continue                                                                                                                                                               ;
            }
            var position=OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(parsed,d.Q,spin)                                                                    ;
            if(!position.Ok) {
                continue                                                                                                                                                               ;
            }
            if(!OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(position.L,position.U,d.Q,out var interval)) {
                continue                                                                                                                                                               ;
            }
            sb.Append(spin>1.0?"$\\tfrac{3}{2}$":"$\\tfrac{1}{2}$")
                .Append(" & ").Append(F(interval.EMin,3)).Append(" & ").Append(F(interval.EMax,3))
                .Append(" \\\\").AppendLine()                                                                                                                                          ;
        }
        return sb.ToString()                                                                                                                                                           ;
    }

    private static string BuildChargePatterns()
    {
        int fStep=Enumerable.Range(1,5).First(i=>Terminal(i)=='F')                                                                                                                     ;
        int tStep=Enumerable.Range(1,5).First(i=>Terminal(i)=='T')                                                                                                                     ;
        string[] patterns={"TTT","FFF","TFF","FTT"}                                                                                                                                    ; // Structural types, not result values.
        var sb=new StringBuilder()                                                                                                                                                     ;
        foreach(string pattern in patterns)
        {
            int[] steps=pattern.Select(c=>c=='F'?fStep:tStep).ToArray()                                                                                                                ;
            int[] p    = steps.Select(OmnisyndeticBaryonCalculator.BoardPForStep).ToArray()                                                                                            ;
            int count  = p.Sum()                                                                                                                                                       ;
            int charge = OmnisyndeticBaryonCalculator.ChargeFromStepVector(steps[0],steps[1],steps[2])                                                                                 ;
            if(charge!=count-1) {
                throw new InvalidOperationException("Inconsistent terminal charge rule.")                                                                                              ;
            }
            sb.Append("\\begin{tabular}{@{}c@{}}\\scalebox{.67}{\\OSTriadSteps{")
                .Append(steps[0]).Append("}{").Append(steps[1]).Append("}{").Append(steps[2])
                .Append("}{1}}\\\\[-.45em]{\\scriptsize $\\SV{").Append(steps[0]).Append("}{")
                .Append(steps[1]).Append("}{").Append(steps[2]).Append("}$}\\end{tabular} & ")                                                                                         ;
            foreach(char t in pattern) sb.Append("\\textcolor{").Append(t=='F'?"PalettePink":"PaletteTeal")
                .Append("}{\\Large\\bfseries ").Append(t).Append("}\\;")                                                                                                               ;
            sb.Append("\\newline\\scriptsize $p=(").Append(string.Join(",",p)).Append(")$ & ")                                                                                         ;
            sb.Append("$N_+=").Append(string.Join("+",p)).Append("=").Append(count).Append("$ & $ ")                                                                                   ;
            foreach(int step in steps) {
                sb.Append(Fraction(step)).Append("\\;")                                                                                                                                ;
            }
            sb.Append("=\\boxed{").Append(charge>=0?"+":"").Append(charge).Append("}$ \\\\").AppendLine()                                                                              ;
        }
        return sb.ToString()                                                                                                                                                           ;
    }

    private static string BuildWitnessRows(Datum d)
    {
        int[] steps={d.A,d.B,d.C}                                                                                                                                                      ;
        string[] names={"A","B","C"}                                                                                                                                                   ;
        var sb=new StringBuilder()                                                                                                                                                     ;
        for(int i=0;i<steps.Length;i++)
        {
            string[] sites={"dwA","iwC","dwB","iwA","dwC","iwB"}                                                                                                                       ;
            int initial = 2*i                                                                                                                                                          ;
            var route   = new StringBuilder()                                                                                                                                          ;
            for(int j=0;j<=steps[i];j++)
            {
                if(j>0) {
                    route.Append(" $\\to$ ")                                                                                                                                           ;
                }
                route.Append("\\texttt{").Append(sites[(initial+j)%6]).Append('}')                                                                                                     ;
            }
            int p  = OmnisyndeticBaryonCalculator.BoardPForStep(steps[i])                                                                                                              ;
            char t = Terminal(steps[i])                                                                                                                                                ;
            sb.Append("$q_").Append(names[i]).Append("$ & ").Append(route)
                .Append(" ($s=").Append(steps[i]).Append("$)  & \\textbf{\\textcolor{")
                .Append(t=='F'?"PalettePink":"PaletteTeal").Append("}{").Append(t).Append("}} & ")
                .Append(p).Append(" \\\\").AppendLine()                                                                                                                                ;
        }
        return sb.ToString()                                                                                                                                                           ;
    }

    private static string BuildChargeStrip(Datum d)
    {
        var sb=new StringBuilder("\\begin{center}\\begin{tikzpicture}[x=1cm,y=1cm]")                                                                                                   ;
        int[] steps={d.A,d.B,d.C}                                                                                                                                                      ;
        for(int i=0;i<3;i++)
        {
            char t=Terminal(steps[i])                                                                                                                                                  ;
            string colour=t=='F'?"PalettePink":"PaletteTeal"                                                                                                                           ;
            string fill=t=='F'?"peach":"mint"                                                                                                                                          ;
            sb.Append("\\node[draw=").Append(colour).Append(",fill=").Append(fill)
                .Append(",rounded corners=2pt,minimum width=2.5cm,minimum height=.76cm,font=\\Large\\bfseries]")
                .Append(" at (").Append(F(2.85*i,2)).Append(",0) {").Append(t).Append("};")                                                                                            ;
            if(i<2) sb.Append("\\draw[-{Latex},line width=.8pt,volplum] (")
                .Append(F(1.30+2.85*i,2)).Append(",0) -- (")
                .Append(F(1.55+2.85*i,2)).Append(",0);")                                                                                                                               ;
        }
        return sb.Append("\\end{tikzpicture}\\end{center}").ToString()                                                                                                                 ;
    }

    private static string BuildBooleanSum(Datum d)
    {
        int[] p={OmnisyndeticBaryonCalculator.BoardPForStep(d.A),
            OmnisyndeticBaryonCalculator.BoardPForStep(d.B),
            OmnisyndeticBaryonCalculator.BoardPForStep(d.C)}                                                                                                                           ;
        int sum=p.Sum(),q=OmnisyndeticBaryonCalculator.ChargeFromStepVector(d.A,d.B,d.C)                                                                                               ;
        return "N_+="+string.Join("+",p)+"="+sum+",\\quad Q_{\\mathrm{cnt}}=N_+-1="+sum+"-1="+(q>=0?"+":"")+q                                                                          ;
    }

    private static string BuildKappaSolverRows(double lambda,int absQ)
    {
        var sb   = new StringBuilder()                                                                                                                                                 ;
        double r = (lambda-OmnisyndeticBaryonCalculator.Register.Lambda0)/OmnisyndeticBaryonCalculator.Register.Lambda0                                                                ;
        if(absQ==0) {
            sb.Append("0 & ").Append(F(r*r,10)).Append(" & 0 & 0 & 0 \\\\").AppendLine()                                                                                               ;
            return sb.ToString()                                                                                                                                                       ;
        }
        double low   = 1e-14,high=1.0-1e-13                                                                                                                                            ;
        double gLow  = ChargeResidual(low,absQ,r*r)                                                                                                                                    ;
        double gHigh = ChargeResidual(high,absQ,r*r)                                                                                                                                   ;
        if (!double.IsFinite(gLow)||!double.IsFinite(gHigh)||gLow*gHigh>0)
            return "\\multicolumn{5}{c}{No bounded charge-inversion sign bracket}\\\\"                                                                                                 ;
        for(int i=0;i<5;i++) {
            double mid = (low+high)/2.0                                                                                                                                                ;
            double c   = absQ*OmnisyndeticBaryonCalculator.Register.KAPPA_MIN*Math.Exp(mid-1)/mid                                                                                      ;
            double f   = ChargeResidual(mid,absQ,r*r)                                                                                                                                  ;
            sb.Append(i+1).Append(" & ").Append(F(mid,10)).Append(" & ").Append(F(c,10))
                .Append(" & ").Append(F(f,10)).Append(" & ").Append(F(high-low,10)).Append(" \\\\").AppendLine()                                                                       ;
            if(gLow*f<=0){high=mid;gHigh=f;}else{low=mid;gLow=f;}
        }
        return sb.ToString()                                                                                                                                                           ;
    }
    private static double ChargeResidual(double k,int absQ,double r2)
    {
        double c=absQ*OmnisyndeticBaryonCalculator.Register.KAPPA_MIN*Math.Exp(k-1.0)/k                                                                                                ;
        return k-c*c-r2                                                                                                                                                                ;
    }

    private static string Fraction(int step) => OmnisyndeticBaryonCalculator.BoardPForStep(step)==1 ? "+\\frac23" : "-\\frac13"                                                        ;
    private static string BuildActiveFractions(Datum d) =>
        "("+d.A+","+d.B+","+d.C+")\\;\\longmapsto\\;(\\,"+Fraction(d.A)+",\\;"+Fraction(d.B)+",\\;"+Fraction(d.C)+"\\,)"                                                               ;
    private static string BuildChargeSum(Datum d) => Fraction(d.A)+"\\,"+Fraction(d.B)+"\\,"+Fraction(d.C)+"="+d.Q.ToString(Inv)                                                       ;
    private static string BuildStepFractions(Datum d) =>
        d.A+"\\mapsto"+Fraction(d.A)+",\\;"+d.B+"\\mapsto"+Fraction(d.B)+",\\;"+d.C+"\\mapsto"+Fraction(d.C)                                                                           ;
    private static string BuildArc(Datum d)
    {
        var sb=new StringBuilder()                                                                                                                                                     ;
        sb.Append("\\fill[PalettePurple!90!black] (").Append(d.L).Append(",.36) circle (2pt);")                                                                                        ;
        if(d.U.HasValue) {
            sb.Append("\\fill[PalettePurple!90!black] (").Append(d.U.Value).Append(",.36) circle (2pt);")                                                                              ;
            sb.Append("\\draw[PalettePurple!88!black,line width=1pt] (").Append(d.L).Append(",.36) to[bend left=36] (").Append(d.U.Value).Append(",.36);")                             ;
            sb.Append("\\node[above,font=\\tiny,text=PalettePurple!90!black] at (").Append((d.L+d.U.Value)/2.0).Append(",.72) {$").Append(Cell(d.L,d.U)).Append("$};")                 ;
        } else {
            sb.Append("\\node[above,font=\\tiny,text=PalettePurple!90!black] at (").Append(d.L).Append(",.72) {$").Append(Cell(d.L,d.U)).Append("$};")                                 ;
        }
        return sb.ToString()                                                                                                                                                           ;
    }

    private static double StratumMeasure(int s) => OmnisyndeticBaryonCalculator.Register.GetStratumMeasure(s)                                                                          ;
    private static double StratumCentre(int s) => OmnisyndeticBaryonCalculator.Register.GetStratumCentre(s)                                                                            ;
    private static double KappaLambda(int absQ,double k,bool upper)
    {
        double cd=absQ==0?0:absQ*OmnisyndeticBaryonCalculator.Register.KAPPA_MIN*Math.Exp(k-1)/k                                                                                       ;
        double u=k-cd*cd                                                                                                                                                               ;
        if(u < 0) {
            return double.NaN                                                                                                                                                          ;
        }
        return OmnisyndeticBaryonCalculator.Register.Lambda0*(1+(upper?1:-1)*Math.Sqrt(u))                                                                                             ;
    }
    private static double Energy(double lam,int q)
    {
        var s=OmnisyndeticBaryonCalculator.Register.State(lam,OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lam,q))                                                                 ;
        return OmnisyndeticBaryonCalculator.Register.Energies(lam,s.ClosureDeviationMagnitude,s.C).ETot                                                                                ;
    }
    private static string BuildCurve(int q)
    {
        var coords = new StringBuilder()                                                                                                                                               ;
        double min = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                                   ;
        for(int i=0;i<=240;i++) {
            double l = min+(1.0-min)*i/240.0                                                                                                                                           ;
            double e = Energy(l,q)                                                                                                                                                     ;
            if(double.IsFinite(e)&&e>0) {
                coords.Append('(').Append(F(l,12)).Append(',').Append(F(e,9)).Append(") ")                                                                                             ;
            }
        }
        return "\\addplot[PaletteBlue!90!black,thick] coordinates {" + coords + "};"                                                                                                   ;
    }
    private static string BuildSolverTrace(Datum d,Probe pr,OmnisyndeticBaryonCalculator.Register.ExactIntervalInfo row)
    {
        var sb=new StringBuilder()                                                                                                                                                     ;
        if(!double.IsFinite(pr.Total)) return "\\multicolumn{5}{c}{No finite probe energy} \\\\"                                                                                       ;
        double low   = row.KappaMin,high=row.KappaMax                                                                                                                                  ;
        bool upper   = d.Lambda < OmnisyndeticBaryonCalculator.Register.Lambda0                                                                                                        ;
        double fLow  = Energy(KappaLambda(Math.Abs(d.Q),low,upper),d.Q)-pr.Total                                                                                                       ;
        double fHigh = Energy(KappaLambda(Math.Abs(d.Q),high,upper),d.Q)-pr.Total                                                                                                      ;
        if(!double.IsFinite(fLow)||!double.IsFinite(fHigh)||fLow*fHigh>0)
            return "\\multicolumn{5}{c}{No bounded opposite-side sign bracket for this probe} \\\\"                                                                                    ;
        for(int i=0;i<120;i++) {
            double mid = (low+high)/2.0, lam=KappaLambda(Math.Abs(d.Q),mid,upper)                                                                                                      ;
            double f   = Energy(lam,d.Q)-pr.Total                                                                                                                                      ;
            if(i<10 || Math.Abs(f)<1e-9 || i==119)
                sb.Append(i).Append(" & ").Append(F(mid,14)).Append(" & ").Append(F(lam,13)).Append(" & ")
                    .Append(F(f,9)).Append(" & ").Append(F(high-low,12)).Append(" \\\\ ").AppendLine()                                                                                 ;
            if(!double.IsFinite(f)||Math.Abs(f)<2e-14 || high-low<2e-14*Math.Max(1,Math.Abs(mid))) {
                break                                                                                                                                                                  ;
            }
            if(fLow*f<=0){high=mid;fHigh=f;}else{low=mid;fLow=f;}
        }
        return sb.ToString()                                                                                                                                                           ;
    }
    private static string BuildAtlas(Datum d,OmnisyndeticBaryonCalculator.Register.ExactIntervalInfo[] selectedRows)
    {
        var sb=new StringBuilder()                                                                                                                                                     ;
        sb.AppendLine("\\clearpage\\begin{landscape}")                                                                                                                                 ;
        sb.AppendLine("\\section*{Complete charge-tier classifier atlas}")                                                                                                             ;
        sb.AppendLine("\\begin{center}")                                                                                                                                               ;
        foreach(int q in new[]{-1,0,1,2}) {
            var rows=OmnisyndeticBaryonCalculator.Register.GetExactIntervalRows(Math.Abs(q))                                                                                           ;
            sb.AppendLine("\\begin{minipage}[t]{.48\\linewidth}\\centering\\scriptsize")                                                                                               ;
            sb.AppendLine("$Q="+(q>0?"+":"")+q+"$\\par")                                                                                                                               ;
            string lmin  = Plain(OmnisyndeticBaryonCalculator.Register.LambdaMin)                                                                                                      ;
            string lzero = Plain(OmnisyndeticBaryonCalculator.Register.Lambda0)                                                                                                        ;
            string lmax  = Plain(OmnisyndeticBaryonCalculator.Register.LambdaMax)                                                                                                      ;
            sb.AppendLine("\\begin{tikzpicture}\\begin{semilogyaxis}[width=\\linewidth,height=8.0cm,xmin=" + lmin + ",xmax=" + lmax + ",ymin=200,ymax=40000,xtick={" + lmin + "," + lzero + "," + lmax + "},xticklabels={$\\lambda_{\\min}$,$\\lambda_0$,$\\lambda_{\\max}$},grid=major,grid style={draw=black!8},xlabel={$\\lambda$},ylabel={$E_{\\mathrm{tot}}$ [MeV]},tick label style={font=\\tiny}]");
            foreach(var r in rows) {
                bool selected=(q==d.Q&&r.L==d.L&&r.U==d.U)                                                                                                                             ;
                string shade=selected?"PalettePink!38":"PaletteTeal!8"                                                                                                                 ;
                sb.AppendLine("\\path[draw="+(selected?"PalettePink!95!black":"PaletteBlue!16")+",fill="+shade+",line width="+(selected?"1.3pt":".22pt")+"] (axis cs:"+lmin+","+Plain(r.EMin)+") rectangle (axis cs:"+lmax+","+Plain(r.EMax)+");");
                if(selected) sb.AppendLine("\\node[font=\\tiny\\bfseries,anchor=east,fill=white,text=PalettePink!90!black] at (axis cs:0.99,"+Plain((r.EMin+r.EMax)/2)+") {$"+Cell(r.L,r.U)+"$};");
            }
            sb.AppendLine(BuildCurve(q))                                                                                                                                               ;
            if(q==d.Q) {
                double e=Energy(d.Lambda,q)                                                                                                                                            ;
                sb.AppendLine("\\addplot[only marks,mark=*,mark size=2.8pt,PalettePink!95!black] coordinates {("+Plain(d.Lambda)+","+Plain(e)+")};")                                   ;
            }
            sb.AppendLine("\\end{semilogyaxis}\\end{tikzpicture}\\end{minipage}\\hfill")                                                                                               ;
            if(q==0) {
                sb.AppendLine("\\par\\medskip")                                                                                                                                        ;
            }
        }
        sb.AppendLine("\\end{center}\\end{landscape}")                                                                                                                                 ;
        return sb.ToString()                                                                                                                                                           ;
    }
}


#endregion

#region Reverse audit
public static class OmnisyndeticReverseAudit {
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture                                                                                                             ;
    private static List<Row> rowsCache                                                                                                                                                 ; // cached classifier rows
    private static List<Candidate> candCache                                                                                                                                           ; // cached daughter candidates

    public sealed class Candidate {
        public string Name, Vector, Flavour, Cell                                                                                                                                      ;
        public int Charge                                                                                                                                                              ;
        public double Spin, ObservedMass, ELower, EUpper, Lambda                                                                                                                       ;
        public bool FlavourMatch, ChargeMatch, SpinMatch, IntervalAvailable                                                                                                            ;
        public bool HasObservation, MassWithinInterval, InverseSolved                                                                                                                  ;
        public bool StructuralMatch => FlavourMatch && ChargeMatch && SpinMatch && IntervalAvailable                                                                                   ;
        public bool MassMatch => StructuralMatch && HasObservation && MassWithinInterval && InverseSolved                                                                              ;
        public string GateStatus => !FlavourMatch ? "FLAVOUR" : !ChargeMatch ? "CHARGE" :
            !SpinMatch ? "SPIN" : !IntervalAvailable ? "NO INTERVAL" :
            !HasObservation ? "UNMEASURED" : !MassWithinInterval ? "OUTSIDE INTERVAL" :
            !InverseSolved ? "INVERSE FAILED" : "MASS MATCH"                                                                                                                           ;
    }

    public sealed class Row {
        public string Name, Flavour, Spin, CandidateVectors, Cell, Status, CatalogueStatus                                                                                             ;
        public int Charge, CandidateCount, MassMatches                                                                                                                                 ;
        public double ObservedMass, ELower, EUpper, RecoveredLambda                                                                                                                    ;
        public bool HasObservation, FlavourChargeSpinMatch, MassMatch                                                                                                                  ;
    }

    public static List<Candidate> BuildCandidates() {
        if (candCache != null) {
            return candCache                                                                                                                                                           ;
        }
        List<OmnisyndeticTableExporter.DisplayRow> forward = OmnisyndeticTableExporter.BuildDisplayRows()                                                                              ;
        var candidates                                     = new List<Candidate>()                                                                                                     ;
        foreach (var observed in OmnisyndeticBaryonCalculator.GetAtlasAuditRecords()) {
            double spin        = observed.SigmaLift > 0 ? 1.5 : 0.5                                                                                                                    ;
            bool measured      = double.IsFinite(observed.ObservedMassMeV)                                                                                                             ;
            foreach (var vector in forward) {
                var result = new Candidate {
                    Name = observed.Name,
                    Vector = vector.StepVector,
                    Flavour = vector.GroupedFlavour,
                    Charge = vector.Q,
                    Spin = spin,
                    ObservedMass = observed.ObservedMassMeV,
                    HasObservation = measured,
                    Cell = "--",
                    ELower = double.NaN,
                    EUpper = double.NaN,
                    Lambda = double.NaN,
                    FlavourMatch = SameFlavourContent(vector.GroupedFlavour, observed.Flavour),
                    ChargeMatch = vector.Q == observed.Q
                }                                                                                                                                                                      ;
                if (result.FlavourMatch && result.ChargeMatch) {
                    var parsed = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(vector.StepVector)                                                                       ;
                    result.SpinMatch = parsed.IsComplete &&
                        OmnisyndeticBaryonCalculator.InputParser.BookkeepingOK(parsed, observed.Q, spin).Ok                                                                            ;
                    if (result.SpinMatch) {
                        var position     = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(parsed, observed.Q, spin)                                         ;
                        result.SpinMatch = position.Ok                                                                                                                                 ;
                        if (position.Ok && OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(
                                position.L, position.U, observed.Q, out var energy)) {
                            result.IntervalAvailable = true                                                                                                                            ;
                            result.Cell = "⟨" + position.L.ToString(Inv) + "," +
                                (position.U.HasValue ? position.U.Value.ToString(Inv) : "∅") + "⟩"                                                                                     ;
                            result.ELower = energy.EMin                                                                                                                                ;
                            result.EUpper = energy.EMax                                                                                                                                ;
                            result.MassWithinInterval = measured &&
                                observed.ObservedMassMeV >= energy.EMin - 1e-8 &&
                                observed.ObservedMassMeV <= energy.EMax + 1e-8                                                                                                         ;
                            if (result.MassWithinInterval) {
                                result.InverseSolved = OmnisyndeticBaryonCalculator.Register.TrySolveLambdaForTotalEnergy(
                                    position.L, position.U, observed.Q, observed.ObservedMassMeV,
                                    out double lambda, out _) && double.IsFinite(lambda)                                                                                               ;
                                if (result.InverseSolved) {
                                    result.Lambda = lambda                                                                                                                             ;
                                }
                            }
                        }
                    }
                }
                candidates.Add(result)                                                                                                                                                 ;
            }
        }
        candCache = candidates                                                                                                                                                         ;
        return candidates                                                                                                                                                              ;
    }

    public static List<Row> Build() {
        if (rowsCache != null) {
            return rowsCache                                                                                                                                                           ;
        }
        var results                = new List<Row>()                                                                                                                                   ;
        List<Candidate> candidates = BuildCandidates()                                                                                                                                 ;
        foreach (var observed in OmnisyndeticBaryonCalculator.GetAtlasAuditRecords()) {
            var matches         = new List<string>()                                                                                                                                   ;
            var structural      = new List<string>()                                                                                                                                   ;
            Candidate displayed = null                                                                                                                                                 ;
            int massCount       = 0                                                                                                                                                    ;
            foreach (var candidate in candidates) {
                if (!string.Equals(candidate.Name, observed.Name, StringComparison.Ordinal)) {
                    continue                                                                                                                                                           ;
                }
                if (!candidate.StructuralMatch) {
                    continue                                                                                                                                                           ;
                }
                structural.Add(candidate.Vector)                                                                                                                                       ;
                if (displayed == null) {
                    displayed = candidate                                                                                                                                              ;
                }
                if (candidate.MassMatch) {
                    massCount++                                                                                                                                                        ;
                    matches.Add(candidate.Vector)                                                                                                                                      ;
                    if (massCount == 1) {
                        displayed = candidate                                                                                                                                          ;
                    }
                }
            }
            bool measured = double.IsFinite(observed.ObservedMassMeV)                                                                                                                  ;
            var row = new Row {
                Name = observed.Name,
                Flavour = observed.Flavour,
                Charge = observed.Q,
                Spin = observed.SigmaLift > 0 ? "3/2" : "1/2",
                CatalogueStatus = measured ? OmnisyndeticCatalogueStatus.Get(observed.Name) : "unmeasured",
                ObservedMass = observed.ObservedMassMeV,
                HasObservation = measured,
                CandidateCount = structural.Count,
                MassMatches = massCount,
                CandidateVectors = string.Join(" ", (massCount > 0 ? matches : structural).ToArray()),
                FlavourChargeSpinMatch = structural.Count > 0,
                MassMatch = massCount > 0,
                Cell = displayed != null ? displayed.Cell : "--",
                ELower = displayed != null ? displayed.ELower : double.NaN,
                EUpper = displayed != null ? displayed.EUpper : double.NaN,
                RecoveredLambda = displayed != null ? displayed.Lambda : double.NaN
            }                                                                                                                                                                          ;
            row.Status = structural.Count == 0 ? "NO STRUCTURAL RETURN" :
                !measured ? "PREDICTION / MASS UNTESTED" :
                massCount == 0 ? "MASS / INVERSE FAIL" :
                "MASS MATCH"                                                                                                                                                           ;
            results.Add(row)                                                                                                                                                           ;
        }
        rowsCache = results                                                                                                                                                            ;
        return results                                                                                                                                                                 ;
    }

    public static string Csv() {
        var output = new StringBuilder()                                                                                                                                               ;
        output.AppendLine("name,flavour,Q,J,reference_status,observed_MeV,structural_vector_count,mass_matching_vector_count,vectors,cell,E_lower_MeV,E_upper_MeV,recovered_lambda,flavour_charge_spin,mass_inverse_test,status");
        foreach (var row in Build()) {
            output.AppendLine(string.Join(",", new[] {
                Quote(row.Name), Quote(row.Flavour), row.Charge.ToString(Inv), row.Spin,
                Quote(row.CatalogueStatus), row.HasObservation ? Number(row.ObservedMass) : "",
                row.CandidateCount.ToString(Inv), row.MassMatches.ToString(Inv), Quote(row.CandidateVectors),
                Quote(row.Cell), Number(row.ELower), Number(row.EUpper), LambdaNumber(row.RecoveredLambda),
                row.FlavourChargeSpinMatch ? "PASS" : "FAIL",
                row.HasObservation ? (row.MassMatch ? "PASS" : "FAIL") : "NOT MEASURED",
                Quote(row.Status)
            }))                                                                                                                                                                        ;
        }
        return output.ToString()                                                                                                                                                       ;
    }

    public static string CandidateCsv() {
        var output = new StringBuilder(1024 * 1024)                                                                                                                                    ;
        output.AppendLine("reference,forward_vector,forward_flavour,forward_Q,reference_J,flavour_gate,charge_gate,spin_gate,interval_gate,observed_mass_MeV,energy_min_MeV,energy_max_MeV,mass_gate,inverse_gate,lambda,cell,first_failed_gate");
        foreach (var candidate in BuildCandidates()) {
            output.AppendLine(string.Join(",", new[] {
                Quote(candidate.Name), Quote(candidate.Vector), Quote(candidate.Flavour),
                candidate.Charge.ToString(Inv), candidate.Spin.ToString("F1", Inv),
                Flag(candidate.FlavourMatch), Flag(candidate.ChargeMatch), Flag(candidate.SpinMatch),
                Flag(candidate.IntervalAvailable), candidate.HasObservation ? Number(candidate.ObservedMass) : "",
                Number(candidate.ELower), Number(candidate.EUpper),
                candidate.HasObservation ? Flag(candidate.MassWithinInterval) : "NOT MEASURED",
                candidate.HasObservation ? Flag(candidate.InverseSolved) : "NOT MEASURED",
                LambdaNumber(candidate.Lambda), Quote(candidate.Cell), Quote(candidate.GateStatus)
            }))                                                                                                                                                                        ;
        }
        return output.ToString()                                                                                                                                                       ;
    }

    private static string Flag(bool value) => value ? "PASS" : "FAIL"                                                                                                                  ;
    private static string Number(double value) => double.IsFinite(value) ? value.ToString("F6", Inv) : ""                                                                              ;
    private static string LambdaNumber(double value) => double.IsFinite(value) ? value.ToString("F9", Inv) : ""                                                                        ;
    private static string Quote(string value) {
        value = value ?? ""                                                                                                                                                            ;
        return value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0 ? value : "\"" + value.Replace("\"", "\"\"") + "\""                                                                ;
    }
    private static bool SameFlavourContent(string left, string right) {
        if (left == null || right == null || left.Length != right.Length) {
            return false                                                                                                                                                               ;
        }
        char[] a = left.ToCharArray(), b = right.ToCharArray()                                                                                                                         ;
        Array.Sort(a)                                                                                                                                                                  ;
        Array.Sort(b)                                                                                                                                                                  ;
        return new string(a) == new string(b)                                                                                                                                          ;
    }


}


#endregion

#region Classifier and audit tables
#if UNITY_EDITOR
#endif


public static class OmnisyndeticTableExporter {

    private const string CsvName            = "omnisyndetic_complete_125_row_classifier.csv"                                                                                           ; // csv file name
    private const string TexFile            = "omnisyndetic_four_charge_tier_atlas.tex"                                                                                                ; // latex file name
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture                                                                                                             ;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void OmnisyndeticSaveCsv(string filename, string text)                                                                                                       ;
#endif

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct OpenFileName {
        public int structSize                                                                                                                                                          ;
        public IntPtr owner                                                                                                                                                            ;
        public IntPtr instance                                                                                                                                                         ;
        public string filter                                                                                                                                                           ;
        public string customFilter                                                                                                                                                     ;
        public int maxCustomFilter                                                                                                                                                     ;
        public int filterIndex                                                                                                                                                         ;
        public StringBuilder file                                                                                                                                                      ;
        public int maxFile                                                                                                                                                             ;
        public StringBuilder fileTitle                                                                                                                                                 ;
        public int maxFileTitle                                                                                                                                                        ;
        public string initialDir                                                                                                                                                       ;
        public string title                                                                                                                                                            ;
        public int flags                                                                                                                                                               ;
        public short fileOffset                                                                                                                                                        ;
        public short fileExtension                                                                                                                                                     ;
        public string defaultExt                                                                                                                                                       ;
        public IntPtr customData                                                                                                                                                       ;
        public IntPtr hook                                                                                                                                                             ;
        public string templateName                                                                                                                                                     ;
        public IntPtr reservedPtr                                                                                                                                                      ;
        public int reservedInt                                                                                                                                                         ;
        public int flagsEx                                                                                                                                                             ;
    }

    [DllImport("Comdlg32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetSaveFileName(ref OpenFileName data)                                                                                                                  ;
#endif


    public static void ExportCompleteCellTable() => SaveText(
        "omnisyndetic_all_returned_cells.csv", BuildCompleteCellCsv(),
        "Save all returned cell and coherence results", "CSV files\0*.csv\0All files\0*.*\0\0", "csv", true)                                                                           ;

    public static void ExportCompleteDecayTable() => SaveText(
        "omnisyndetic_all_125_outgoing_candidates.csv", BuildCompleteDecayCsv(),
        "Save all 125-record outgoing candidate results", "CSV files\0*.csv\0All files\0*.*\0\0", "csv", true)                                                                         ;

    public static void ExportUniqueDecayTable() => SaveText(
        "omnisyndetic_75_slot_candidate_edges.csv", BuildUniqueDecayCsv(),
        "Save unique structural candidate comparisons", "CSV files\0*.csv\0All files\0*.*\0\0", "csv", true)                                                                           ;

    public static void ExportPrintTable(string kind) => SaveText(
        "omnisyndetic_print_" + kind + ".html", BuildPrintHtml(kind),
        "Save printable full result table", "HTML files\0*.html\0All files\0*.*\0\0", "html", false)                                                                                   ;

    public static string BuildCompleteCellCsv() {
        var sb = new StringBuilder(180000)                                                                                                                                             ;
        AppendCsvLine(sb, "ordered_row", "wdv", "flavour", "terminal_FT", "signed_charge", "opposed_requirement",
            "n1", "n2", "n3", "n4", "n5", "Ndisp", "J12_count", "J32_count", "spin_cell_side",
            "cell_L", "cell_U", "cell_positions_on_strata", "stratum_L_measure_rad", "stratum_U_measure_rad",
            "stratum_cell_width", "E_min_MeV", "E_max_MeV", "E_midpoint_MeV", "E_in_min_MeV", "E_in_max_MeV", "E_out_min_MeV", "E_out_max_MeV",
            "kappa_min", "kappa_max", "C_min", "C_max", "C_from_kappa_min", "C_from_kappa_max",
            "lambda_lower_min", "lambda_lower_max", "lambda_upper_min", "lambda_upper_max",
            "K2_curvature", "K3_curvature", "K4_curvature", "K_at_L_when_defined", "K_at_U_when_defined",
            "calculation_scope")                                                                                                                                                       ;
        foreach (var row in BuildDisplayRows()) {
            string compact = row.StepVector.Replace("(", "").Replace(")", "").Replace(",", "")                                                                                         ;
            var parsed     = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(compact)                                                                                     ;
            var cells      = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(parsed,row.Q)                                                                ;
            for(int ci=0;ci<cells.Count;ci++) {
                var cell   = cells[ci]                                                                                                                                                 ;
                bool ok    = OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(cell.L,cell.U,row.Q,out var x)                                                                  ;
                double pL  = OmnisyndeticBaryonCalculator.Register.GetStratumMeasure(cell.L)                                                                                           ; // lower stratum measure P_L
                double pU  = cell.U.HasValue?OmnisyndeticBaryonCalculator.Register.GetStratumMeasure(cell.U.Value):double.NaN                                                          ; // upper stratum measure P_U
                var counts = new int[6]; foreach (char t in compact) counts[t-'0']++                                                                                                  ;
                AppendCsvLine(sb, row.Row.ToString(Inv), compact, row.OrderedFlavour, row.TerminalTF,
                    row.Q.ToString(Inv), (-row.Q).ToString(Inv),
                    counts[1].ToString(Inv),counts[2].ToString(Inv),counts[3].ToString(Inv),counts[4].ToString(Inv),counts[5].ToString(Inv),
                    row.DistinctDepths.ToString(Inv),row.GroundSpinHalf.ToString(Inv),row.GroundSpinThreeHalf.ToString(Inv),
                    cells.Count>1?(ci==0?"base spin 1/2":"outward spin 3/2") : (row.GroundSpinHalf==0?"spin 3/2 only":"shared spin organisations"),
                    cell.L.ToString(Inv),cell.U.HasValue?cell.U.Value.ToString(Inv):"∅",
                    OmnisyndeticCompletionDecay.CellPos(cell.L,cell.U),F9(pL),F9(pU),cell.U.HasValue?(cell.U.Value-cell.L).ToString(Inv):"U=∅",
                    ok?F9(x.EMin):"",ok?F9(x.EMax):"",ok?F9((x.EMin+x.EMax)/2.0):"",
                    ok?F9(x.EInMin):"",ok?F9(x.EInMax):"",ok?F9(x.EOutMin):"",ok?F9(x.EOutMax):"",
                    ok?F9(x.KappaMin):"",ok?F9(x.KappaMax):"",ok?F9(x.CMin):"",ok?F9(x.CMax):"",
                    ok?F9(Math.Exp(-x.KappaMin)):"",ok?F9(Math.Exp(-x.KappaMax)):"",
                    ok?F9(x.LambdaLMin):"",ok?F9(x.LambdaLMax):"",ok?F9(x.LambdaUMin):"",ok?F9(x.LambdaUMax):"",
                    F9(OmnisyndeticCompletionDecay.CurvatureK(2)),F9(OmnisyndeticCompletionDecay.CurvatureK(3)),F9(OmnisyndeticCompletionDecay.CurvatureK(4)),
                    F9(OmnisyndeticCompletionDecay.CurvatureK(cell.L)),
                    cell.U.HasValue?F9(OmnisyndeticCompletionDecay.CurvatureK(cell.U.Value)):"",
                    "CLASSIFIED CELL INTERVAL; NOT CURRENT LIVE RADIAL PROBE")                                                                                                         ;
            }
        }
        return sb.ToString()                                                                                                                                                           ;
    }

    public static string BuildUniqueDecayCsv() {
        var sb = new StringBuilder(240000)                                                                                                                                             ;
        AppendCsvLine(sb,"parent_slot","parent_WDV_profile","parent_orientation","parent_J","parent_cell","parent_cell_positions_on_strata",
            "daughter_slot","daughter_WDV_profile","daughter_orientation","daughter_J","daughter_cell","daughter_cell_positions_on_strata",
            "parent_Q","daughter_Q","charge_difference_Qparent_minus_Qdaughter","indexed_completed_parent_daughter_wdv_pair","indexed_signed_difference",
            "F_gained","F_lost","role_changed_count","rule_family","upper_nonrise","delta_width","D_distance",
            "parent_C_lowerbranch_min","parent_C_lowerbranch_max","daughter_C_lowerbranch_min","daughter_C_lowerbranch_max",
            "coherence_branch_comparison","parent_FT","daughter_FT",
            "parent_boolean_light_counterpart","daughter_boolean_light_counterpart","parent_antipodal_roles","daughter_antipodal_roles",
            "parent_lower_midpoint_C","daughter_lower_midpoint_C","parent_upper_midpoint_C","daughter_upper_midpoint_C",
            "emitted_particle_not_calculated","evidence_level")                                                                                                                        ;
        foreach(var e in OmnisyndeticCompletionDecay.Calculate().Links) {
            AppendDecayCsvRow(sb,e,"",false)                                                                                                                                           ;
        }
        return sb.ToString()                                                                                                                                                           ;
    }
    private static void AppendDecayCsvRow(StringBuilder sb,OmnisyndeticCompletionDecay.Link e,string ordered,bool withOrdered) {
        var a    = e.Parent; var b=e.Daughter                                                                                                                                         ;
        var vals = new List<string>()                                                                                                                                                  ;
        if(withOrdered) {
            vals.Add(ordered)                                                                                                                                                          ;
        }
        vals.AddRange(new[]{a.Id.ToString(Inv),a.Profile,a.Orientation,a.Spin==0.5?"1/2":"3/2",a.Cell,a.CellPos,
            b.Id.ToString(Inv),b.Profile,b.Orientation,b.Spin==0.5?"1/2":"3/2",b.Cell,b.CellPos,
            a.Q.ToString(Inv),b.Q.ToString(Inv),e.ChargeOut.ToString(Inv),e.Witness,e.SignedDifference,
            e.FGain.ToString(Inv),e.FLoss.ToString(Inv),e.RoleChanges.ToString(Inv),e.Operation,e.UStatus,
            e.WidthComparable?e.WidthChange.ToString(Inv):"U=∅",e.WidthComparable?e.DDistance.ToString(Inv):"U=∅",
            a.HasInterval?F9(a.CMin):"",a.HasInterval?F9(a.CMax):"",b.HasInterval?F9(b.CMin):"",b.HasInterval?F9(b.CMax):"",
            e.CStatus,a.Truth,b.Truth,a.LgtBln,b.LgtBln,a.AntipodalRoles,b.AntipodalRoles,
            F9(a.CL),F9(b.CL),a.U.HasValue?F9(a.CU):"",b.U.HasValue?F9(b.CU):"",
            "NOT SELECTED","PRELIMINARY STRUCTURAL DAUGHTER PATH; physical exclusivity not established"})                                                                              ;
        AppendCsvLine(sb,vals.ToArray())                                                                                                                                               ;
    }
    public static string BuildCompleteDecayCsv() {
        var unique    = BuildUniqueDecayCsv()                                                                                                                                          ;
        int newline   = unique.IndexOf('\n')                                                                                                                                           ;
        string header = (newline>=0?unique.Substring(0,newline).TrimEnd('\r'):unique.Trim())                                                                                           ;
        var sb        = new StringBuilder(500000)                                                                                                                                      ;
        sb.Append("ordered_parent_wdv,").Append(header).Append('\n')                                                                                                                   ;
        foreach(var record in OmnisyndeticCompletionDecay.Calculate().Records)
            foreach(var edge in record.Links) {
                AppendDecayCsvRow(sb,edge,record.Winding,true)                                                                                                                         ;
            }
        return sb.ToString()                                                                                                                                                           ;
    }

    public static string BuildPrintHtml(string kind) {
        string data=kind=="decay"?BuildCompleteDecayCsv():kind=="cells"?BuildCompleteCellCsv():BuildCompleteOrderedTableCsv()                                                          ;
        var table = ReadCsv(data)                                                                                                                                                      ;
        var sb    = new StringBuilder(data.Length*3)                                                                                                                                   ;
        sb.Append("<!doctype html><html lang='en'><meta charset='utf-8'><title>Omnisyndetic ")
          .Append(Html(kind)).Append(" complete table</title><style>")
          .Append("body{font:12px system-ui,Arial;margin:20px;color:#152238}h1{font-size:20px}p{max-width:1100px}")
          .Append("table{border-collapse:collapse;width:max-content;font-size:9px}th,td{border:1px solid #cad2dd;padding:5px 7px;white-space:nowrap}")
          .Append("th{background:#203550;color:white;position:sticky;top:0}tbody tr:nth-child(even){background:#eff4f8}")
          .Append("@page{size:A3 landscape;margin:8mm}@media print{th{position:static}thead{display:table-header-group}body{margin:0}}")
          .Append("</style><h1>Omnisyndetic: ").Append(Html(kind)).Append("</h1>")
          .Append("<p>All rows generated by the calculator. The coherence and κ ranges describe returned cell intervals; the live λ probe is a separate evaluation. ")
          .Append("Decay rows are proposed structural daughter candidates, not independently verified physical decay channels. ")
          .Append("For easier reading, print A3 landscape or open the CSV in a spreadsheet.</p><table><thead><tr>")                                                                    ;
        if(table.Count>0) {
            foreach(var h in table[0]) {
                sb.Append("<th>").Append(Html(h)).Append("</th>")                                                                                                                      ;
            }
            sb.Append("</tr></thead><tbody>")                                                                                                                                          ;
            for(int i=1;i<table.Count;i++) {
                sb.Append("<tr>")                                                                                                                                                      ;
                foreach(var val in table[i]) {
                    sb.Append("<td>").Append(Html(val)).Append("</td>")                                                                                                                ;
                }
                sb.Append("</tr>")                                                                                                                                                     ;
            }
        }
        sb.Append("</tbody></table></html>")                                                                                                                                           ;
        return sb.ToString()                                                                                                                                                           ;
    }
    private static string Html(string text) => (text??"").Replace("&","&amp;").Replace("<","&lt;").Replace(">","&gt;").Replace("\"","&quot;")                                          ;
    private static List<List<string>> ReadCsv(string input) {
        var rows=new List<List<string>>();var row=new List<string>();var cell=new StringBuilder();bool quote=false;
        foreach(char c in input.TrimStart('\uFEFF')) {
            if(c=='\"') { if(quote) { quote=false; } else quote=true; }
            else if(c==','&&!quote) {row.Add(cell.ToString());cell.Clear();}
            else if((c=='\n'||c=='\r')&&!quote) {
                if(c=='\r') {
                    continue                                                                                                                                                           ;
                }
                row.Add(cell.ToString());cell.Clear();rows.Add(row);row=new List<string>();
            } else cell.Append(c)                                                                                                                                                      ;
        }
        if(cell.Length>0||row.Count>0){row.Add(cell.ToString());rows.Add(row);}
        return rows                                                                                                                                                                    ;
    }

    private readonly struct PositionReturn {
        public readonly int L                                                                                                                                                          ;
        public readonly int? U                                                                                                                                                         ;
        public PositionReturn(int l, int? u) { L = l; U = u; }
    }

    public sealed class DisplayRow {
        public int Row                                                                                                                                                                 ;
        public string StepVector                                                                                                                                                       ;
        public int Q                                                                                                                                                                   ;
        public int ReciprocalChargeH, DistinctDepths, GroundSpinHalf, GroundSpinThreeHalf                                                                                              ;
        public string ReturnABC                                                                                                                                                        ;
        public string WitnessSides                                                                                                                                                     ;
        public string TerminalTF                                                                                                                                                       ;
        public int NPlus                                                                                                                                                               ;
        public string ChargeCalculation                                                                                                                                                ;
        public string OrderedFlavour                                                                                                                                                   ;
        public string GroupedFlavour                                                                                                                                                   ;
        public string Positions                                                                                                                                                        ;
        public string Intervals                                                                                                                                                        ;
        public string ELowerHalf, EUpperHalf, ELowerThreeHalf, EUpperThreeHalf                                                                                                         ;
        public string Symmetry                                                                                                                                                         ;
        public string MidpointHalf, DeltaLowerHalf, DeltaUpperHalf                                                                                                                     ;
        public string MidpointThreeHalf, DeltaLowerThreeHalf, DeltaUpperThreeHalf                                                                                                      ;
    }

    private sealed class VectorRow {
        public int Row                                                                                                                                                                 ;
        public int A, B, C, Q, N1, N2, N3, N4, N5                                                                                                                                      ;
        public OmnisyndeticBaryonCalculator.BooleanChargeReturn BooleanCharge                                                                                                          ;
        public string OrderedFlavour                                                                                                                                                   ;
        public string GroupedFlavour                                                                                                                                                   ;
        public List<PositionReturn> Positions                                                                                                                                          ;
        public int AbsQ => Math.Abs(Q)                                                                                                                                                 ;
    }

    public static void ExportCompleteOrderedTable() {
        try {
            string csv = BuildCompleteOrderedTableCsv()                                                                                                                                ;
            Debug.Log("OMNISYNDETIC COMPLETE 125-ROW CLASSIFIER TABLE\n" + csv)                                                                                                        ;
            SaveText(CsvName, csv, "Save Omnisyndetic classifier table", "CSV files\0*.csv\0All files\0*.*\0\0", "csv", true)                                                          ;
        }
        catch (Exception ex) {
            Debug.LogError("Omnisyndetic CSV export failed: " + ex)                                                                                                                    ;
        }
    }

    public static void ExportCompleteLatexAtlas() {
        try {
            string tex = BuildCompleteLatexAtlas()                                                                                                                                     ;
            Debug.Log("OMNISYNDETIC FOUR-TIER LATEX ATLAS GENERATED (" + tex.Length.ToString(Inv) + " characters)")                                                                    ;
            SaveText(TexFile, tex, "Save Omnisyndetic four-tier LaTeX atlas", "LaTeX files\0*.tex\0All files\0*.*\0\0", "tex", false)                                                  ;
        }
        catch (Exception ex) {
            Debug.LogError("Omnisyndetic LaTeX atlas export failed: " + ex)                                                                                                            ;
        }
    }

    public static void SaveReconstructionText(string name, string tex) {
        SaveText(name, tex, "Save Omnisyndetic reconstruction", "LaTeX files\0*.tex\0All files\0*.*\0\0", "tex", false)                                                                ;
    }

    public static void SaveReconstructionArchive(string name, byte[] archive) {
#if UNITY_WEBGL && !UNITY_EDITOR
        Debug.LogError("ZIP export requires the desktop build or Unity Editor. The WebGL text bridge cannot safely write binary ZIP files.")                                           ;
#elif UNITY_EDITOR
        string path = EditorUtility.SaveFilePanel("Save Omnisyndetic reconstructions", Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), name, "zip")             ;
        if (!string.IsNullOrEmpty(path)) {
            File.WriteAllBytes(path, archive)                                                                                                                                          ;
        }
#elif UNITY_STANDALONE_WIN
        string path = ChooseWindowsSavePath(name, "Save Omnisyndetic reconstructions", "ZIP archives\0*.zip\0All files\0*.*\0\0", "zip")                                               ;
        if (!string.IsNullOrEmpty(path)) {
            File.WriteAllBytes(path, archive)                                                                                                                                          ;
        }
#else
        string path = Path.Combine(Application.persistentDataPath, name)                                                                                                               ;
        File.WriteAllBytes(path, archive)                                                                                                                                              ;
        Debug.Log("Saved Omnisyndetic archive to " + path)                                                                                                                             ;
#endif
    }

    private static void SaveText(string fileName, string text, string title, string filter, string extension, bool withBom) {
#if UNITY_WEBGL && !UNITY_EDITOR
        OmnisyndeticSaveCsv(fileName, text)                                                                                                                                            ;
#elif UNITY_EDITOR
        string path = EditorUtility.SaveFilePanel(title, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), fileName, extension)                                   ;
        if (string.IsNullOrEmpty(path)) {
            return                                                                                                                                                                     ;
        }
        File.WriteAllText(path, text, new UTF8Encoding(withBom))                                                                                                                       ;
#elif UNITY_STANDALONE_WIN
        string path = ChooseWindowsSavePath(fileName, title, filter, extension)                                                                                                        ;
        if (string.IsNullOrEmpty(path)) {
            return                                                                                                                                                                     ;
        }
        File.WriteAllText(path, text, new UTF8Encoding(withBom))                                                                                                                       ;
#else
        string path = Path.Combine(Application.persistentDataPath, fileName)                                                                                                           ;
        File.WriteAllText(path, text, new UTF8Encoding(withBom))                                                                                                                       ;
        Debug.Log("Saved Omnisyndetic export to " + path)                                                                                                                              ;
#endif
    }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    private static string ChooseWindowsSavePath(string fileName, string title, string filter, string defaultExt) {
        var file = new StringBuilder(1024)                                                                                                                                             ;
        file.Append(fileName)                                                                                                                                                          ;

        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)                                                                                         ;
        var data = new OpenFileName {
            structSize = Marshal.SizeOf(typeof(OpenFileName)),
            filter = filter,
            filterIndex = 1,
            file = file,
            maxFile = file.Capacity,
            fileTitle = new StringBuilder(256),
            maxFileTitle = 256,
            initialDir = Directory.Exists(desktop) ? desktop : null,
            title = title,
            defaultExt = defaultExt,
            flags = 0x00000002 | 0x00000800
        }                                                                                                                                                                              ;

        return GetSaveFileName(ref data) ? data.file.ToString() : ""                                                                                                                   ;
    }
#endif

    public static List<DisplayRow> BuildDisplayRows() {
        List<VectorRow> rows = BuildRows()                                                                                                                                             ;
        var display          = new List<DisplayRow>(rows.Count)                                                                                                                        ;

        for (int i = 0; i < rows.Count; i++) {
            VectorRow r   = rows[i]                                                                                                                                                    ;
            var positions = new List<string>(r.Positions.Count)                                                                                                                        ;
            var intervals = new List<string>(r.Positions.Count)                                                                                                                        ;

            foreach (PositionReturn position in r.Positions) {
                string label = PositionDisplay(position)                                                                                                                               ;
                positions.Add(label)                                                                                                                                                   ;

                if (OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(position.L, position.U, r.Q, out var interval)) {
                    intervals.Add(F3(interval.EMin) + "–" + F3(interval.EMax))                                                                                                         ;
                }
                else
                    intervals.Add("--")                                                                                                                                                ;
            }

            display.Add(new DisplayRow {
                Row = r.Row,
                StepVector = $"({r.A},{r.B},{r.C})",
                Q = r.Q,
                ReciprocalChargeH = OmnisyndeticWindingReconstruction.H(r.A, r.B, r.C),
                DistinctDepths = OmnisyndeticWindingReconstruction.GroundStates(r.A, r.B, r.C).DistinctDepths,
                GroundSpinHalf = OmnisyndeticWindingReconstruction.GroundStates(r.A, r.B, r.C).SpinHalf,
                GroundSpinThreeHalf = 1,
                ReturnABC = ReturnCode('A', r.A) + "/" + ReturnCode('B', r.B) + "/" + ReturnCode('C', r.C),
                WitnessSides = WitnessSides(r),
                TerminalTF = r.BooleanCharge.TerminalTF,
                NPlus = r.BooleanCharge.NPlus,
                ChargeCalculation = r.BooleanCharge.NPlus.ToString(Inv) + "−1=" + Signed(r.Q),
                OrderedFlavour = r.OrderedFlavour,
                GroupedFlavour = r.GroupedFlavour,
                Positions = string.Join(" | ", positions),
                Intervals = string.Join("; ", intervals),
                ELowerHalf = SpinEnergy(r.A, r.B, r.C, r.Q, 0.5, false),
                EUpperHalf = SpinEnergy(r.A, r.B, r.C, r.Q, 0.5, true),
                ELowerThreeHalf = SpinEnergy(r.A, r.B, r.C, r.Q, 1.5, false),
                EUpperThreeHalf = SpinEnergy(r.A, r.B, r.C, r.Q, 1.5, true),
                Symmetry = TrySpinBounds(r.A, r.B, r.C, r.Q, 0.5, out _, out _)
                    ? SymmetryTerm(r.A, r.B, r.C, r.Q, 0.5) : SymmetryTerm(r.A, r.B, r.C, r.Q, 1.5),
                MidpointHalf = SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 0.5, 0),
                DeltaLowerHalf = SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 0.5, -1),
                DeltaUpperHalf = SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 0.5, +1),
                MidpointThreeHalf = SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 1.5, 0),
                DeltaLowerThreeHalf = SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 1.5, -1),
                DeltaUpperThreeHalf = SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 1.5, +1)
            })                                                                                                                                                                         ;
        }

        return display                                                                                                                                                                 ;
    }

    public static string SpinEnergy(int a, int b, int c, int q, double spin, bool upper) {
        var parsed = new OmnisyndeticBaryonCalculator.InputParser.ParsedInput {
            HasStepVector = true, StepA = a, StepB = b, StepC = c, StepCount = 3
        }                                                                                                                                                                              ;
        if (!OmnisyndeticBaryonCalculator.InputParser.BookkeepingOK(parsed, q, spin).Ok) {
            return "--"                                                                                                                                                                ;
        }
        var returned = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(parsed, q, spin)                                                                      ;
        if (!returned.Ok) {
            return "--"                                                                                                                                                                ;
        }
        if (!OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(returned.L, returned.U, q, out var energy)) {
            return "--"                                                                                                                                                                ;
        }
        return F3(upper ? energy.EMax : energy.EMin)                                                                                                                                   ;
    }

    private static bool TrySpinBounds(int a, int b, int c, int q, double spin, out double lower, out double upper) {
        lower = upper = double.NaN                                                                                                                                                     ;
        var parsed = new OmnisyndeticBaryonCalculator.InputParser.ParsedInput {
            HasStepVector = true, StepA = a, StepB = b, StepC = c, StepCount = 3
        }                                                                                                                                                                              ;
        if (!OmnisyndeticBaryonCalculator.InputParser.BookkeepingOK(parsed, q, spin).Ok) {
            return false                                                                                                                                                               ;
        }
        var cell = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(parsed, q, spin)                                                                          ;
        if (!cell.Ok || !OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(cell.L, cell.U, q, out var energy)) {
            return false                                                                                                                                                               ;
        }
        lower = energy.EMin                                                                                                                                                            ;
        upper = energy.EMax                                                                                                                                                            ;
        return double.IsFinite(lower) && double.IsFinite(upper)                                                                                                                        ;
    }

    private static string SpinSymmetryComponent(int a, int b, int c, int q, double spin, int which) {
        if (!TrySpinBounds(a, b, c, q, spin, out double lower, out double upper)) {
            return "--"                                                                                                                                                                ;
        }
        double centre = (lower + upper) * 0.5                                                                                                                                          ;
        double delta  = which < 0 ? lower - centre : which > 0 ? upper - centre : centre                                                                                               ;
        return delta.ToString("F6", Inv)                                                                                                                                               ;
    }

    private static string SymmetryTerm(int a, int b, int c, int q, double spin) {
        if (!TrySpinBounds(a, b, c, q, spin, out double lower, out double upper)) {
            return "--"                                                                                                                                                                ;
        }
        double centre = (lower + upper) * 0.5                                                                                                                                          ;
        return "(" + (lower - centre).ToString("+0.000;-0.000;0.000", Inv) + ")+" +
            "(" + (upper - centre).ToString("+0.000;-0.000;0.000", Inv) + ")=0"                                                                                                        ;
    }

    public static void ExportReverseAuditLatex() {
        SaveText("omnisyndetic_reverse_audit.tex", BuildReverseAuditLatex(),
            "Save reverse audit LaTeX", "LaTeX files\0*.tex\0All files\0*.*\0\0", "tex", false)                                                                                        ;
    }

    public static void ExportReverseAuditCandidates() {
        SaveText("omnisyndetic_reverse_all_candidate_gates.csv", OmnisyndeticReverseAudit.CandidateCsv(),
            "Save all reverse candidate gates", "CSV files\0*.csv\0All files\0*.*\0\0", "csv", true)                                                                                   ;
    }

    public static void ExportReverseAudit() {
        SaveText("omnisyndetic_reverse_audit.csv", OmnisyndeticReverseAudit.Csv(),
            "Save reverse audit", "CSV files\0*.csv\0All files\0*.*\0\0", "csv", true)                                                                                                 ;
    }

    public static HashSet<string> BuildOccupiedPositionSet(int q) {
        var occupied = new HashSet<string>(StringComparer.Ordinal)                                                                                                                     ;
        foreach (VectorRow row in BuildRows()) {
            if (q != row.Q) {
                continue                                                                                                                                                               ;
            }
            foreach (PositionReturn position in row.Positions) {
                occupied.Add(PositionNumeric(position))                                                                                                                                ;
            }
        }
        return occupied                                                                                                                                                                ;
    }

    public static string BuildCompleteOrderedTableCsv() {
        List<VectorRow> rows = BuildRows()                                                                                                                                             ;
        var sb               = new StringBuilder(96 * 1024)                                                                                                                            ;
        sb.Append('\uFEFF')                                                                                                                                                            ;
        AppendCsvLine(sb,
            "row", "hexagon_witness_order", "witness_returns_A_B_C", "step_vector",
            "terminal_TF_A_B_C", "is_F_A", "is_F_B", "is_F_C",
            "Nplus_F", "Qcnt_calculation", "insertion_I_equals_minus_Qcnt", "charge_fractions",
            "Q_over_ech", "abs_Q", "ordered_flavour", "grouped_flavour",
            "n1", "n2", "n3", "n4", "n5",
            "H_reciprocal_charge", "Ndisp", "ground_J_1_2_count", "ground_J_3_2_count",
            "cell_numeric", "cell_paper", "upper_status",
            "returned_energy_intervals_MeV", "kappa_intervals", "coherence_intervals",
            "lambda_L_intervals", "lambda_U_intervals",
            "J_1_2_E_lower_MeV", "J_1_2_E_upper_MeV", "J_3_2_E_lower_MeV", "J_3_2_E_upper_MeV",
            "J_1_2_centre_MeV", "J_1_2_delta_lower_MeV", "J_1_2_delta_upper_MeV",
            "J_3_2_centre_MeV", "J_3_2_delta_lower_MeV", "J_3_2_delta_upper_MeV", "signed_midpoint_subtraction_MeV",
            "complete_cell_positions_on_strata", "complete_cell_stratum_measures_rad", "K2_curvature_centre", "K3_curvature_centre", "K4_curvature_centre",
            "energy_inward_intervals_MeV", "energy_outward_intervals_MeV")                                                                                                             ;

        foreach (VectorRow r in rows) {
            var numericPositions   = new List<string>()                                                                                                                                ;
            var paperPositions     = new List<string>()                                                                                                                                ;
            var upperStatuses      = new List<string>()                                                                                                                                ;
            var energyIntervals    = new List<string>()                                                                                                                                ;
            var kappaIntervals     = new List<string>()                                                                                                                                ;
            var coherenceIntervals = new List<string>()                                                                                                                                ;
            var lambdaLIntervals   = new List<string>()                                                                                                                                ;
            var lambdaUIntervals   = new List<string>()                                                                                                                                ;
            var cellPos            = new List<string>()                                                                                                                                ; // seven-stratum positions of each returned cell
            var cellMsrs           = new List<string>()                                                                                                                                ; // P_L and P_U stratum measures
            var energyInwards      = new List<string>()                                                                                                                                ;
            var energyOutwards     = new List<string>()                                                                                                                                ;

            foreach (PositionReturn position in r.Positions) {
                string numeric = PositionNumeric(position)                                                                                                                             ;
                string paper   = PositionPaper(position)                                                                                                                               ;
                numericPositions.Add(numeric)                                                                                                                                          ;
                paperPositions.Add(paper)                                                                                                                                              ;
                upperStatuses.Add(position.U.HasValue ? "bounded upper returned" : "empty upper recovery (∅)")                                                                         ;
                cellPos.Add(OmnisyndeticCompletionDecay.CellPos(position.L,position.U))                                                                                                ;
                cellMsrs.Add(OmnisyndeticCompletionDecay.CellP(position.L,position.U))                                                                                                 ;

                if (OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(position.L, position.U, r.Q, out var interval)) {
                    energyIntervals.Add($"{paper}: [{F4(interval.EMin)}, {F4(interval.EMax)}]")                                                                                        ;
                    energyInwards.Add($"{paper}: [{F4(interval.EInMin)}, {F4(interval.EInMax)}]")                                                                                      ;
                    energyOutwards.Add($"{paper}: [{F4(interval.EOutMin)}, {F4(interval.EOutMax)}]")                                                                                   ;
                    kappaIntervals.Add($"{paper}: [{F9(interval.KappaMin)}, {F9(interval.KappaMax)}]")                                                                                 ;
                    coherenceIntervals.Add($"{paper}: [{F9(interval.CMin)}, {F9(interval.CMax)}]")                                                                                     ;
                    lambdaLIntervals.Add($"{paper}: [{F9(interval.LambdaLMin)}, {F9(interval.LambdaLMax)}]")                                                                           ;
                    lambdaUIntervals.Add(position.U.HasValue
                        ? $"{paper}: [{F9(interval.LambdaUMin)}, {F9(interval.LambdaUMax)}]"
                        : $"{paper}: no bounded upper root in admitted upper radial domain")                                                                                           ;
                }
                else {
                    energyIntervals.Add(paper + ": NO CONTINUOUS ROW")                                                                                                                 ;
                    energyInwards.Add(paper + ": NO CONTINUOUS ROW")                                                                                                                   ;
                    energyOutwards.Add(paper + ": NO CONTINUOUS ROW")                                                                                                                  ;
                    kappaIntervals.Add(paper + ": NO CONTINUOUS ROW")                                                                                                                  ;
                    coherenceIntervals.Add(paper + ": NO CONTINUOUS ROW")                                                                                                              ;
                    lambdaLIntervals.Add(paper + ": NO CONTINUOUS ROW")                                                                                                                ;
                    lambdaUIntervals.Add(paper + ": NO CONTINUOUS ROW")                                                                                                                ;
                }
            }

            AppendCsvLine(sb,
                r.Row.ToString(Inv),
                "dwA > iwC > dwB > iwA > dwC > iwB > dwA",
                WitnessSides(r),
                $"({r.A},{r.B},{r.C})",
                r.BooleanCharge.TerminalTF,
                FFlag(r.A), FFlag(r.B), FFlag(r.C),
                r.BooleanCharge.NPlus.ToString(Inv),
                r.BooleanCharge.NPlus.ToString(Inv) + " - 1 = " + r.Q.ToString(Inv),
                r.BooleanCharge.Insertion.ToString(Inv),
                FractionText(r.A) + " + " + FractionText(r.B) + " + " + FractionText(r.C) + " = " + r.Q.ToString(Inv),
                r.Q.ToString(Inv), r.AbsQ.ToString(Inv), r.OrderedFlavour, r.GroupedFlavour,
                r.N1.ToString(Inv), r.N2.ToString(Inv), r.N3.ToString(Inv), r.N4.ToString(Inv), r.N5.ToString(Inv),
                OmnisyndeticWindingReconstruction.H(r.A, r.B, r.C).ToString(Inv),
                OmnisyndeticWindingReconstruction.GroundStates(r.A, r.B, r.C).DistinctDepths.ToString(Inv),
                OmnisyndeticWindingReconstruction.GroundStates(r.A, r.B, r.C).SpinHalf.ToString(Inv),
                "1",
                string.Join(" | ", numericPositions), string.Join(" | ", paperPositions), string.Join(" | ", upperStatuses),
                string.Join(" ; ", energyIntervals), string.Join(" ; ", kappaIntervals), string.Join(" ; ", coherenceIntervals),
                string.Join(" ; ", lambdaLIntervals), string.Join(" ; ", lambdaUIntervals),
                SpinEnergy(r.A, r.B, r.C, r.Q, 0.5, false), SpinEnergy(r.A, r.B, r.C, r.Q, 0.5, true),
                SpinEnergy(r.A, r.B, r.C, r.Q, 1.5, false), SpinEnergy(r.A, r.B, r.C, r.Q, 1.5, true),
                SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 0.5, 0),
                SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 0.5, -1),
                SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 0.5, +1),
                SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 1.5, 0),
                SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 1.5, -1),
                SpinSymmetryComponent(r.A, r.B, r.C, r.Q, 1.5, +1),
                TrySpinBounds(r.A, r.B, r.C, r.Q, 0.5, out _, out _) ||
                TrySpinBounds(r.A, r.B, r.C, r.Q, 1.5, out _, out _)
                    ? "(E_lower-E_c)+(E_upper-E_c)=0 by midpoint definition" : "NOT AVAILABLE",
                string.Join(" | ",cellPos),string.Join(" | ",cellMsrs),
                F9(OmnisyndeticCompletionDecay.CurvatureK(2)),
                F9(OmnisyndeticCompletionDecay.CurvatureK(3)),
                F9(OmnisyndeticCompletionDecay.CurvatureK(4)),
                string.Join(" | ",energyInwards), string.Join(" | ",energyOutwards))                                                                                                   ;
        }

        return sb.ToString()                                                                                                                                                           ;
    }

    public static string BuildCompleteLatexAtlas() {
        if (!OmnisyndeticBaryonCalculator.Register.ValidatePaperProtocol(out string protocolReason)) {
            throw new InvalidOperationException("Current equations failed the classifier protocol: " + protocolReason)                                                                 ;
        }

        List<VectorRow> allRows = BuildRows()                                                                                                                                          ;
        var sb                  = new StringBuilder(512 * 1024)                                                                                                                        ;
        AppendLatexPreamble(sb)                                                                                                                                                        ;
        int[] tiers = { -1, 0, +1, +2 }                                                                                                                                                ;
        for (int i = 0; i < tiers.Length; i++) {
            AppendLatexTierPage(sb, allRows, tiers[i], 13 + i, 58 + i)                                                                                                                 ;
        }
        AppendSpinComparisonLatex(sb, allRows)                                                                                                                                         ;
        AppendReverseAuditLatex(sb)                                                                                                                                                    ;
        sb.AppendLine("\\end{document}")                                                                                                                                               ;
        return sb.ToString()                                                                                                                                                           ;
    }

    private static void AppendLatexPreamble(StringBuilder sb) {
        sb.AppendLine("\\documentclass[10pt]{article}")                                                                                                                                ;
        sb.AppendLine("\\usepackage[a4paper,margin=9mm]{geometry}")                                                                                                                    ;
        sb.AppendLine("\\usepackage[T1]{fontenc}")                                                                                                                                     ;
        sb.AppendLine("\\usepackage{lmodern}")                                                                                                                                         ;
        sb.AppendLine("\\usepackage{amsmath,amssymb}")                                                                                                                                 ;
        sb.AppendLine("\\usepackage{booktabs,array,longtable}")                                                                                                                        ;
        sb.AppendLine("\\usepackage[table]{xcolor}")                                                                                                                                   ;
        sb.AppendLine("\\usepackage{pdflscape}")                                                                                                                                       ;
        sb.AppendLine("\\usepackage{caption}")                                                                                                                                         ;
        sb.AppendLine("\\usepackage{adjustbox}")                                                                                                                                       ;
        sb.AppendLine("\\usepackage{tikz,pgfplots}")                                                                                                                                   ;
        sb.AppendLine("\\usetikzlibrary{patterns.meta}")                                                                                                                               ;
        sb.AppendLine("\\pgfplotsset{compat=1.18}")                                                                                                                                    ;
        sb.AppendLine("\\definecolor{indigo}{HTML}{493A72}")                                                                                                                           ;
        sb.AppendLine("\\definecolor{ink}{HTML}{252536}")                                                                                                                              ;
        sb.AppendLine("\\definecolor{lavender}{HTML}{E9E3F0}")                                                                                                                         ;
        sb.AppendLine("\\definecolor{plum}{HTML}{6D497A}")                                                                                                                             ;
        sb.AppendLine("\\definecolor{ochre}{HTML}{A77932}")                                                                                                                            ;
        sb.AppendLine("\\definecolor{sky}{HTML}{E7EDF5}")                                                                                                                              ;
        sb.AppendLine("\\definecolor{OSRadialLine}{HTML}{607B9B}")                                                                                                                     ;
        sb.AppendLine("\\newcommand{\\NA}{\\varnothing}")                                                                                                                              ;
        sb.AppendLine("\\newcommand{\\Pair}[2]{\\langle #1,#2\\rangle}")                                                                                                               ;
        sb.AppendLine("\\pagestyle{empty}")                                                                                                                                            ;
        sb.AppendLine("\\setlength{\\parindent}{0pt}")                                                                                                                                 ;
        sb.AppendLine("\\begin{document}")                                                                                                                                             ;
        sb.AppendLine("\\raggedbottom")                                                                                                                                                ;
    }

    private static void AppendSpinComparisonLatex(StringBuilder sb, List<VectorRow> vectors) {
        sb.AppendLine("\\clearpage\\begin{landscape}")                                                                                                                                 ;
        sb.AppendLine("{\\Large\\bfseries Complete 125-vector spin and energy-bound audit}\\par\\smallskip")                                                                           ;
        sb.AppendLine("{\\small 125 ordered finite returns. Each spin reading is evaluated independently with the original cell rule. An unavailable return is shown as --, not zero.}\\par");
        sb.AppendLine("\\[E_c=\\frac{E_{\\min}+E_{\\max}}2,\\qquad (E_{\\min}-E_c)+(E_{\\max}-E_c)=0\\]")                                                                              ;
        sb.AppendLine("\\begingroup\\fontsize{8}{10}\\selectfont\\setlength{\\tabcolsep}{6pt}\\renewcommand{\\arraystretch}{1.08}")                                                    ;
        sb.AppendLine("\\begin{longtable}{@{}r c c c c r r r r c l@{}}")                                                                                                               ;
        sb.AppendLine("\\toprule row & $\\vec s$ & T/F & $Q$ & flavour & $J=1/2$ lo & $J=1/2$ hi & $J=3/2$ lo & $J=3/2$ hi & $\\Sigma\\Delta$ & decay scope " + @"\\")                 ;
        sb.AppendLine("\\midrule\\endfirsthead")                                                                                                                                       ;
        sb.AppendLine("\\toprule row & $\\vec s$ & T/F & $Q$ & flavour & $J=1/2$ lo & $J=1/2$ hi & $J=3/2$ lo & $J=3/2$ hi & $\\Sigma\\Delta$ & decay scope " + @"\\")                 ;
        sb.AppendLine("\\midrule\\endhead")                                                                                                                                            ;
        foreach (VectorRow r in vectors) {
            sb.Append(r.Row).Append(" & $(").Append(r.A).Append(",").Append(r.B).Append(",").Append(r.C)
              .Append(")$ & ").Append(r.BooleanCharge.TerminalTF).Append(" & ").Append(r.Q)
              .Append(" & ").Append(LatexText(r.OrderedFlavour)).Append(" & ")
              .Append(SpinEnergy(r.A,r.B,r.C,r.Q,0.5,false)).Append(" & ")
              .Append(SpinEnergy(r.A,r.B,r.C,r.Q,0.5,true)).Append(" & ")
              .Append(SpinEnergy(r.A,r.B,r.C,r.Q,1.5,false)).Append(" & ")
              .Append(SpinEnergy(r.A,r.B,r.C,r.Q,1.5,true)).Append(" & ")
              .Append(TrySpinBounds(r.A, r.B, r.C, r.Q, 0.5, out _, out _) ||
                      TrySpinBounds(r.A, r.B, r.C, r.Q, 1.5, out _, out _) ? "0" : "--").Append(" & ")
              .Append(r.OrderedFlavour.IndexOf('c') >= 0 || r.OrderedFlavour.IndexOf('b') >= 0
                  ? "not tested" : "light scope").AppendLine(" " + @"\\")                                                                                                              ;
        }
        sb.AppendLine("\\bottomrule\\end{longtable}\\endgroup\\end{landscape}")                                                                                                        ;
    }

    public static string BuildReverseAuditLatex() {
        var sb = new StringBuilder()                                                                                                                                                   ;
        AppendLatexPreamble(sb)                                                                                                                                                        ;
        AppendReverseAuditLatex(sb)                                                                                                                                                    ;
        sb.AppendLine("\\end{document}")                                                                                                                                               ;
        return sb.ToString()                                                                                                                                                           ;
    }

    private static void AppendReverseAuditLatex(StringBuilder sb) {
        sb.AppendLine("\\clearpage\\begin{landscape}")                                                                                                                                 ;
        sb.AppendLine("{\\Large\\bfseries Reverse Audit - Joint Constraint Test}\\par\\smallskip")                                                                                     ;
        sb.AppendLine("{\\footnotesize The observational audit contains 47 source masses. The displayed $J$ is the board assignment; the three doubly charmed observations have unmeasured experimental $J^P$.}\\par\\medskip")     ;
        sb.AppendLine("{\\scriptsize $E_c=(E_{\\min}+E_{\\max})/2$, $(E_{\\min}-E_c)+(E_{\\max}-E_c)=0$ (midpoint identity, not an independent physical prediction).}\\par\\medskip")  ;
        sb.AppendLine("\\begingroup\\fontsize{7.5}{9.5}\\selectfont\\setlength{\\tabcolsep}{1.5pt}\\renewcommand{\\arraystretch}{1.15}")                                               ;
        sb.AppendLine("\\begin{longtable}{@{}p{30mm} l r c r r l r r r l@{}}")                                                                                                         ;
        sb.AppendLine("\\toprule Name & flavour & $Q$ & $J$ & $m_{\\rm obs}$ & vectors & cell & $E_{\\min}$ & $E_{\\max}$ & $\\lambda_*$ & mass test \\\\")                            ;
        sb.AppendLine("\\midrule\\endfirsthead")                                                                                                                                       ;
        sb.AppendLine("\\toprule Name & flavour & $Q$ & $J$ & $m_{\\rm obs}$ & vectors & cell & $E_{\\min}$ & $E_{\\max}$ & $\\lambda_*$ & mass test \\\\")                            ;
        sb.AppendLine("\\midrule\\endhead")                                                                                                                                            ;
        foreach (var r in OmnisyndeticReverseAudit.Build()) {
            sb.Append(LatexText(r.Name)).Append(" & ").Append(LatexText(r.Flavour)).Append(" & ")
              .Append(r.Charge).Append(" & ").Append(r.Spin).Append(" & ")
              .Append(r.HasObservation ? F3(r.ObservedMass) : "--").Append(" & ")
              .Append(r.CandidateCount).Append(" & ").Append(LatexText(r.Cell)).Append(" & ")
              .Append(F3(r.ELower)).Append(" & ").Append(F3(r.EUpper)).Append(" & ")
              .Append(F9(r.RecoveredLambda)).Append(" & ")
              .Append(r.HasObservation ? (r.MassMatch ? "PASS" : "FAIL") : "UNMEASURED").AppendLine(" \\\\")                                                                           ;
        }
        sb.AppendLine("\\bottomrule\\end{longtable}\\endgroup\\end{landscape}")                                                                                                        ;
        sb.AppendLine("\\clearpage\\begin{landscape}")                                                                                                                                 ;
        sb.AppendLine("{\\Large\\bfseries Reverse audit - compatible vector detail}\\par\\smallskip")                                                                                  ;
        sb.AppendLine("{\\footnotesize Each row is one forward vector that satisfies flavour, charge, spin and returned interval.\\par}")                                              ;
        sb.AppendLine("\\begingroup\\fontsize{7.5}{9.5}\\selectfont\\setlength{\\tabcolsep}{3pt}")                                                                                     ;
        sb.AppendLine("\\begin{longtable}{@{}p{32mm} c c r r c c r l@{}}")                                                                                                             ;
        sb.AppendLine("\\toprule reference & $\\vec s$ & $J$ & $E_{\\min}$ & $E_{\\max}$ & mass & inverse & $\\lambda_*$ & cell \\\\")                                                 ;
        sb.AppendLine("\\midrule\\endfirsthead")                                                                                                                                       ;
        sb.AppendLine("\\toprule reference & $\\vec s$ & $J$ & $E_{\\min}$ & $E_{\\max}$ & mass & inverse & $\\lambda_*$ & cell \\\\")                                                 ;
        sb.AppendLine("\\midrule\\endhead")                                                                                                                                            ;
        foreach (var candidate in OmnisyndeticReverseAudit.BuildCandidates()) {
            if (!candidate.StructuralMatch) {
                continue                                                                                                                                                               ;
            }
            sb.Append(LatexText(candidate.Name)).Append(" & ").Append(LatexText(candidate.Vector)).Append(" & ")
              .Append(candidate.Spin == 1.5 ? "$3/2$" : "$1/2$").Append(" & ")
              .Append(F3(candidate.ELower)).Append(" & ").Append(F3(candidate.EUpper)).Append(" & ")
              .Append(!candidate.HasObservation ? "--" : candidate.MassWithinInterval ? "PASS" : "FAIL")
              .Append(" & ").Append(!candidate.HasObservation ? "--" : candidate.InverseSolved ? "PASS" : "FAIL")
              .Append(" & ").Append(F9(candidate.Lambda)).Append(" & ").Append(LatexText(candidate.Cell)).AppendLine(" \\\\")                                                          ;
        }
        sb.AppendLine("\\bottomrule\\end{longtable}\\endgroup\\end{landscape}")                                                                                                        ;
    }

    private static void AppendLatexTierPage(StringBuilder sb, List<VectorRow> allRows, int q, int tableNumber, int figureNumber) {
        var rows = allRows.FindAll(r => r.Q == q)                                                                                                                                      ;
        var exactRows            = OmnisyndeticBaryonCalculator.Register.GetExactIntervalRows(Math.Abs(q))                                                                             ;
        HashSet<string> occupied = BuildOccupiedPositionSet(q)                                                                                                                         ;

        sb.AppendLine("\\clearpage")                                                                                                                                                   ;
        sb.AppendLine("\\begin{landscape}")                                                                                                                                            ;
        sb.AppendLine("\\thispagestyle{plain}")                                                                                                                                        ;
        sb.AppendLine("\\vspace*{\\fill}")                                                                                                                                             ;
        sb.AppendLine("\\begin{center}")                                                                                                                                               ;
        sb.AppendLine("{\\LARGE\\bfseries Charge Tier $Q=" + LatexSignedQ(q) + "$: Ordered Classifier Atlas}\\par")                                                                    ;
        sb.AppendLine("\\vspace{.5mm}")                                                                                                                                                ;
        sb.AppendLine("{\\small " + rows.Count.ToString(Inv) + " ordered configurations - returned witness order, cell and radial-energy image from one exhausted tier.}\\par")        ;
        sb.AppendLine("\\vspace{2mm}")                                                                                                                                                 ;
        sb.AppendLine("\\begin{minipage}[c]{0.515\\linewidth}")                                                                                                                        ;
        sb.AppendLine("\\centering")                                                                                                                                                   ;
        AppendLatexTierTable(sb, rows, q, tableNumber)                                                                                                                                 ;
        sb.AppendLine("\\end{minipage}\\hfill")                                                                                                                                        ;
        sb.AppendLine("\\begin{minipage}[c]{0.470\\linewidth}")                                                                                                                        ;
        sb.AppendLine("\\centering")                                                                                                                                                   ;
        AppendLatexTierGraph(sb, exactRows, occupied, q, figureNumber)                                                                                                                 ;
        sb.AppendLine("\\end{minipage}")                                                                                                                                               ;
        sb.AppendLine("\\end{center}")                                                                                                                                                 ;
        sb.AppendLine("\\vspace*{\\fill}")                                                                                                                                             ;
        sb.AppendLine("\\end{landscape}")                                                                                                                                              ;
    }

    private static void AppendLatexTierTable(StringBuilder sb, List<VectorRow> rows, int q, int tableNumber) {
        double fontSize = rows.Count >= 50 ? 5.15 : (rows.Count >= 35 ? 5.35 : 5.55)                                                                                                   ;
        double leading  = rows.Count >= 50 ? 5.50 : (rows.Count >= 35 ? 5.70 : 5.95)                                                                                                   ;
        sb.AppendLine("{\\scriptsize $S_6=(\\mathrm{dwA},\\mathrm{iwC},\\mathrm{dwB},\\mathrm{iwA},\\mathrm{dwC},\\mathrm{iwB})$. F for $\\{1,4\\}$; T for $\\{2,3,5\\}$. $Q_{\\mathrm{cnt}}=N_+-1$, where $N_+$ counts F.}\\par\\vspace{1mm}");
        sb.AppendLine("\\begingroup")                                                                                                                                                  ;
        sb.AppendLine("\\fontsize{" + F2(fontSize) + "}{" + F2(leading) + "}\\selectfont")                                                                                             ;
        sb.AppendLine("\\setlength{\\tabcolsep}{1.05pt}")                                                                                                                              ;
        sb.AppendLine("\\renewcommand{\\arraystretch}{0.91}")                                                                                                                          ;
        sb.AppendLine("\\rowcolors{2}{sky!32}{white}")                                                                                                                                 ;
        sb.AppendLine("\\begin{adjustbox}{max width=\\linewidth}")                                                                                                                     ;
        sb.AppendLine("\\begin{tabular}{@{}r c c c c c c c r r c@{}}")                                                                                                                 ;
        sb.AppendLine("\\rowcolor{indigo!12}")                                                                                                                                         ;
        sb.AppendLine("\\textbf{row} & \\textbf{$\\vec s$} & \\textbf{ret. $A/B/C$} & \\textbf{T/F} & \\textbf{$N_+$} & \\textbf{$N_+-1$} & \\textbf{flavour} & \\textbf{$\\langle L,U\\rangle$} & \\textbf{$E_{\\min}$} & \\textbf{$E_{\\max}$} & \\textbf{$\\Sigma\\Delta$} \\\\");
        sb.AppendLine("\\midrule")                                                                                                                                                     ;

        foreach (VectorRow r in rows) {
            string route = ReturnCode('A', r.A) + "/" + ReturnCode('B', r.B) + "/" + ReturnCode('C', r.C)                                                                              ;
            string flavour = "\\ensuremath{\\mathrm{" + LatexText(r.OrderedFlavour) + "}"                                                                                              ;
            if (!string.Equals(r.OrderedFlavour, r.GroupedFlavour, StringComparison.Ordinal))
                flavour += "\\!\\mapsto\\!\\mathrm{" + LatexText(r.GroupedFlavour) + "}"                                                                                               ;
            flavour += "}"                                                                                                                                                             ;

            var cells       = new List<string>()                                                                                                                                       ;
            var lowerEnergy = new List<string>()                                                                                                                                       ;
            var upperEnergy = new List<string>()                                                                                                                                       ;
            foreach (PositionReturn p in r.Positions) {
                cells.Add(LatexCellBare(p))                                                                                                                                            ;
                if (OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(p.L, p.U, q, out var interval)) {
                    lowerEnergy.Add(F2(interval.EMin))                                                                                                                                 ;
                    upperEnergy.Add(F2(interval.EMax))                                                                                                                                 ;
                }
                else { lowerEnergy.Add("--"); upperEnergy.Add("--"); }
            }

            sb.Append(r.Row.ToString(Inv)).Append(" & ")
              .Append("$(").Append(r.A).Append(',').Append(r.B).Append(',').Append(r.C).Append(")$ & ")
              .Append("\\ensuremath{\\mathrm{").Append(LatexText(route)).Append("}} & ")
              .Append("\\texttt{").Append(r.BooleanCharge.TerminalTF).Append("} & ")
              .Append(r.BooleanCharge.NPlus).Append(" & ")
              .Append(r.Q).Append(" & ")
              .Append(flavour).Append(" & ")
              .Append("$").Append(string.Join("$\\,|\\,$", cells)).Append("$ & ")
              .Append(string.Join("/", lowerEnergy)).Append(" & ")
              .Append(string.Join("/", upperEnergy)).Append(" & ")
              .Append(lowerEnergy.Count > 0 && lowerEnergy[0] != "--" ? "0" : "--").AppendLine(" " + @"\\")                                                                            ;
        }

        sb.AppendLine("\\bottomrule")                                                                                                                                                  ;
        sb.AppendLine("\\end{tabular}")                                                                                                                                                ;
        sb.AppendLine("\\end{adjustbox}")                                                                                                                                              ;
        sb.AppendLine("\\endgroup")                                                                                                                                                    ;
        sb.AppendLine("\\vspace{1mm}")                                                                                                                                                 ;
        sb.AppendLine("\\parbox{\\linewidth}{\\raggedright\\tiny \\textit{Return key:} $\\mathrm{DW}$ = directed witness; $\\mathrm{IW}$ = inherited witness; final letter = returned relatum. Where flavour order differs from its canonical reading, the cell is ordered$\\mapsto$canonical.}");
        sb.AppendLine("\\captionsetup{font=scriptsize,skip=2pt}\\captionof{table}{Ordered classifier, $Q=" + LatexSignedQ(q) + "$}")                                                   ;
    }

    private static void AppendLatexTierGraph(StringBuilder sb, OmnisyndeticBaryonCalculator.Register.ExactIntervalInfo[] exactRows,
        HashSet<string> occupied, int q, int figureNumber) {

        const int curveSamples = 241                                                                                                                                                   ;
        double lmin            = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                       ;
        double lmax            = OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                                       ;
        double l0              = OmnisyndeticBaryonCalculator.Register.Lambda0                                                                                                         ;

        double yMin         = double.PositiveInfinity, yMax = 0.0                                                                                                                      ;
        var curve           = new List<string>(curveSamples)                                                                                                                           ;
        double centreEnergy = double.NaN                                                                                                                                               ;
        for (int i = 0; i < curveSamples; i++) {
            double lam = lmin + (lmax - lmin) * i / (curveSamples - 1.0)                                                                                                               ;
            double phi = OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lam, q)                                                                                                      ;
            var state  = OmnisyndeticBaryonCalculator.Register.State(lam, phi)                                                                                                         ;
            var energy = OmnisyndeticBaryonCalculator.Register.Energies(lam, state.ClosureDeviationMagnitude, state.C)                                                                 ;
            if (!double.IsFinite(energy.ETot) || !(energy.ETot > 0.0)) {
                continue                                                                                                                                                               ;
            }
            if (Math.Abs(lam - l0) < (lmax - lmin) / curveSamples) {
                centreEnergy = energy.ETot                                                                                                                                             ;
            }
            yMin = Math.Min(yMin, energy.ETot)                                                                                                                                         ;
            yMax = Math.Max(yMax, energy.ETot)                                                                                                                                         ;
            curve.Add("(" + F9(lam) + "," + F6(energy.ETot) + ")")                                                                                                                     ;
        }
        foreach (var row in exactRows) {
            if (double.IsFinite(row.EMin) && row.EMin > 0) {
                yMin = Math.Min(yMin, row.EMin)                                                                                                                                        ;
            }
            if (double.IsFinite(row.EMax) && row.EMax > 0) {
                yMax = Math.Max(yMax, row.EMax)                                                                                                                                        ;
            }
        }
        if (!double.IsFinite(yMin) || yMin <= 0) {
            yMin = 200.0                                                                                                                                                               ;
        }
        double graphYMin = Math.Min(200.0, yMin * 0.88)                                                                                                                                ;
        double graphYMax = Math.Max(40000.0, yMax * 1.08)                                                                                                                              ;

        sb.AppendLine("\\begin{adjustbox}{max width=\\linewidth}")                                                                                                                     ;
        sb.AppendLine("\\begin{tikzpicture}")                                                                                                                                          ;
        sb.AppendLine("\\begin{semilogyaxis}[")                                                                                                                                        ;
        sb.AppendLine("width=.78\\linewidth,height=13.70cm,")                                                                                                                          ;
        sb.AppendLine("xmin=" + F9(lmin) + ",xmax=1.0,ymin=" + F3(graphYMin) + ",ymax=" + F3(graphYMax) + ",")                                                                         ;
        sb.AppendLine("axis lines=left,axis line style={indigo!62!black,line width=.55pt},tick style={indigo!48!black},")                                                              ;
        sb.AppendLine("xlabel={$\\lambda$},ylabel={$E_{\\rm tot}^{(G)}\\,[\\mathrm{MeV}]$},")                                                                                          ;
        sb.AppendLine("xlabel style={font=\\scriptsize},ylabel style={font=\\scriptsize},")                                                                                            ;
        sb.AppendLine("xtick={" + F9(lmin) + "," + F9(l0) + ",1.0},xticklabels={$\\lambda_{\\min}$,$\\lambda_0$,$\\lambda_{\\max}$},")                                                 ;
        sb.AppendLine("ytick={250,500,1000,5000,10000,30000},yticklabels={250,500,1000,5000,10000,30000},")                                                                            ;
        sb.AppendLine("xticklabel style={font=\\scriptsize,text=ink!88},yticklabel style={font=\\tiny,text=ink!88},")                                                                  ;
        sb.AppendLine("grid=major,grid style={ink!8},clip=false,log basis y=10]")                                                                                                      ;

        var boundaries = new SortedSet<double>()                                                                                                                                       ;
        foreach (var row in exactRows) {
            boundaries.Add(row.EMin); boundaries.Add(row.EMax);
            string key      = PositionNumeric(new PositionReturn(row.L, row.U))                                                                                                        ;
            bool isOccupied = occupied.Contains(key)                                                                                                                                   ;
            if (isOccupied) {
                sb.AppendLine("\\path[fill=lavender,opacity=.95] (axis cs:" + F9(lmin) + "," + F6(row.EMin) + ") rectangle (axis cs:1," + F6(row.EMax) + ");")                         ;
            }
            else
                sb.AppendLine("\\path[pattern={Lines[angle=45,distance=2.0pt,line width=.24pt]},pattern color=ink!35] (axis cs:" + F9(lmin) + "," + F6(row.EMin) + ") rectangle (axis cs:1," + F6(row.EMax) + ");");
        }
        foreach (double b in boundaries) {
            sb.AppendLine("\\draw[ink!18,line width=.40pt] (axis cs:" + F9(lmin) + "," + F6(b) + ")--(axis cs:1.008," + F6(b) + ");")                                                  ;
        }

        double cap = double.NaN                                                                                                                                                        ;
        foreach (var row in exactRows)
            if (row.U.HasValue && (!double.IsFinite(cap) || row.EMax > cap)) {
                cap = row.EMax                                                                                                                                                         ;
            }
        if (cap > 0.0) {
            sb.AppendLine("\\draw[plum!90!black,densely dashed,line width=1.0pt] (axis cs:" + F9(lmin) + "," + F6(cap) + ")--(axis cs:1.008," + F6(cap) + ");")                        ;
            double labelY = Math.Min(graphYMax / 1.08, cap * 1.07)                                                                                                                     ;
            sb.AppendLine("\\node[anchor=east,font=\\scriptsize\\bfseries,text=plum!92!black,fill=white,inner sep=1pt] at (axis cs:0.985," + F6(labelY) + ") {produced cap $" + F3(cap / 1000.0) + "\\,\\mathrm{GeV}$};");
        }

        sb.AppendLine("\\addplot[OSRadialLine,line width=1.25pt] coordinates {" + string.Join(" ", curve) + "};")                                                                      ;
        if (double.IsFinite(centreEnergy))
            sb.AppendLine("\\node[circle,fill=ink,inner sep=1.1pt] at (axis cs:" + F9(l0) + "," + F6(centreEnergy) + ") {};")                                                          ;

        var observedPoints = new List<string>()                                                                                                                                        ;
        foreach (var audit in OmnisyndeticBaryonCalculator.GetAtlasAuditRecords()) {
            if (audit.Q != q || !double.IsFinite(audit.ObservedMassMeV)) {
                continue                                                                                                                                                               ;
            }
            foreach (var row in exactRows) {
                double tol = 1e-8 * Math.Max(1.0, Math.Abs(audit.ObservedMassMeV))                                                                                                     ;
                if (audit.ObservedMassMeV < row.EMin - tol || audit.ObservedMassMeV > row.EMax + tol) {
                    continue                                                                                                                                                           ;
                }
                if (OmnisyndeticBaryonCalculator.Register.TrySolveLambdaForTotalEnergy(row.L, row.U, q, audit.ObservedMassMeV, out double auditLambda, out _)) {
                    observedPoints.Add("(" + F9(auditLambda) + "," + F6(audit.ObservedMassMeV) + ")")                                                                                  ;
                    break                                                                                                                                                              ;
                }
            }
        }
        if (observedPoints.Count > 0)
            sb.AppendLine("\\addplot[only marks,mark=*,mark size=0.95pt,ink] coordinates {" + string.Join(" ", observedPoints) + "};")                                                 ;

        var labelRows = new List<OmnisyndeticBaryonCalculator.Register.ExactIntervalInfo>(exactRows)                                                                                   ;
        labelRows.Sort((a, b) => a.EMin.CompareTo(b.EMin))                                                                                                                             ;
        double logLo = Math.Log(Math.Max(graphYMin * 1.25, 250.0))                                                                                                                     ;
        double logHi = Math.Log(graphYMax / 1.12)                                                                                                                                      ;
        sb.AppendLine("\\node[anchor=west,font=\\scriptsize\\bfseries,text=ink!72] at (axis cs:1.075," + F6(graphYMax / 1.13) + ") {interval pair};")                                  ;
        for (int i = 0; i < labelRows.Count; i++) {
            var row             = labelRows[i]                                                                                                                                         ;
            string key          = PositionNumeric(new PositionReturn(row.L, row.U))                                                                                                    ;
            bool isOccupied     = occupied.Contains(key)                                                                                                                               ;
            string bracketStyle = isOccupied ? "plum!88!black,solid" : "ink!58,densely dashed"                                                                                         ;
            string textStyle    = isOccupied ? "plum!92!black" : "ink!72"                                                                                                              ;
            double midY         = Math.Sqrt(Math.Max(1e-9, row.EMin) * Math.Max(1e-9, row.EMax))                                                                                       ;
            double frac = labelRows.Count == 1 ? 0.5 : i / (labelRows.Count - 1.0)                                                                                                     ;
            double labelY = Math.Exp(logLo + (logHi - logLo) * frac)                                                                                                                   ;
            sb.AppendLine("\\draw[" + bracketStyle + ",line width=.62pt] (axis cs:1.008," + F6(row.EMin) + ")--(axis cs:1.008," + F6(row.EMax) + ");")                                 ;
            sb.AppendLine("\\draw[" + bracketStyle + ",line width=.62pt] (axis cs:1.003," + F6(row.EMin) + ")--(axis cs:1.013," + F6(row.EMin) + ");")                                 ;
            sb.AppendLine("\\draw[" + bracketStyle + ",line width=.62pt] (axis cs:1.003," + F6(row.EMax) + ")--(axis cs:1.013," + F6(row.EMax) + ");")                                 ;
            sb.AppendLine("\\draw[" + textStyle + ",line width=.30pt] (axis cs:1.024," + F6(midY) + ")--(axis cs:1.064," + F6(labelY) + ");")                                          ;
            sb.AppendLine("\\node[anchor=west,font=\\scriptsize,text=" + textStyle + ",fill=white,inner sep=.8pt] at (axis cs:1.082," + F6(labelY) + ") {$" + LatexCellBare(new PositionReturn(row.L, row.U)) + "$};");
        }

        sb.AppendLine("\\end{semilogyaxis}")                                                                                                                                           ;
        sb.AppendLine("\\end{tikzpicture}")                                                                                                                                            ;
        sb.AppendLine("\\end{adjustbox}")                                                                                                                                              ;
        sb.AppendLine("\\par\\vspace{.5mm}")                                                                                                                                           ;
        AppendLatexGraphLegend(sb)                                                                                                                                                     ;
        sb.AppendLine("\\captionsetup{font=scriptsize,skip=2pt}\\captionof{figure}{$Q=" + LatexSignedQ(q) + "$ energy intervals}")                                                     ;
    }

    private static void AppendLatexGraphLegend(StringBuilder sb) {
        sb.AppendLine("\\begin{center}")                                                                                                                                               ;
        sb.AppendLine("\\scriptsize\\setlength{\\tabcolsep}{3.0pt}")                                                                                                                   ;
        sb.AppendLine("\\begin{tabular}{@{}ll ll ll@{}}")                                                                                                                              ;
        sb.AppendLine("\\tikz{\\draw[OSRadialLine,line width=1.1pt] (0,.08)--(.42,.08);} & radial-energy image &")                                                                     ;
        sb.AppendLine("\\tikz{\\draw[plum!85!black,fill=lavender,line width=.45pt] (0,0) rectangle (.42,.16);} & occupied support &")                                                  ;
        sb.AppendLine("\\tikz{\\draw[ink!35,pattern={Lines[angle=45,distance=1.6pt,line width=.22pt]},pattern color=ink!35] (0,0) rectangle (.42,.16);} & striped gap / unfilled interval \\\\");
        sb.AppendLine("\\tikz{\\draw[ink!95,line width=.85pt] (0,.08)--(.42,.08);} & observed mass &")                                                                                 ;
        sb.AppendLine("\\tikz{\\node[text=ochre!92!black,font=\\scriptsize] at (.21,.08) {$\\blacktriangle$};} & prospective state &")                                                 ;
        sb.AppendLine("\\tikz{\\draw[plum!90!black,densely dashed,line width=1pt] (0,.08)--(.42,.08);} & produced cap")                                                                ;
        sb.AppendLine("\\end{tabular}\\\\[1pt]")                                                                                                                                       ;
        sb.AppendLine("\\textcolor{ink!72}{Thin horizontal guides run across the graph at every returned boundary. Right-hand brackets show the exact interval width; leader lines only separate the pair labels for legibility.}");
        sb.AppendLine("\\end{center}")                                                                                                                                                 ;
    }

    private static List<VectorRow> BuildRows() {
        var rows = new List<VectorRow>(125)                                                                                                                                            ;
        for (int a = 1; a <= 5; a++)
        for (int b = 1; b <= 5; b++)
        for (int c = 1; c <= 5; c++) {
            int[] n           = new int[6]; n[a]++; n[b]++; n[c]++                                                                                                                    ;
            var booleanCharge = OmnisyndeticBaryonCalculator.DeriveBooleanCharge(a, b, c)                                                                                              ;
            int q             = booleanCharge.QCount                                                                                                                                   ;
            var v = new[] { a, b, c }                                                                                                                                                  ;
            var grouped = new[] { a, b, c }; Array.Sort(grouped);
            rows.Add(new VectorRow {
                A = a, B = b, C = c, Q = q, BooleanCharge = booleanCharge,
                N1 = n[1], N2 = n[2], N3 = n[3], N4 = n[4], N5 = n[5],
                OrderedFlavour = FlavourWord(v), GroupedFlavour = FlavourWord(grouped),
                Positions = CompatiblePositions(a, b, c, q)
            })                                                                                                                                                                         ;
        }

        rows.Sort((x, y) => {
            int k = x.AbsQ.CompareTo(y.AbsQ); if (0 != k) return k;
            k = x.Q.CompareTo(y.Q); if (0 != k) return k;
            k = x.A.CompareTo(y.A); if (0 != k) return k;
            k = x.B.CompareTo(y.B); if (0 != k) return k;
            return x.C.CompareTo(y.C)                                                                                                                                                  ;
        })                                                                                                                                                                             ;
        for (int i = 0; i < rows.Count; i++) {
            rows[i].Row = i + 1                                                                                                                                                        ;
        }
        return rows                                                                                                                                                                    ;
    }

    private static List<PositionReturn> CompatiblePositions(int a, int b, int c, int q) {
        var parsed = new OmnisyndeticBaryonCalculator.InputParser.ParsedInput {
            HasStepVector = true,
            StepA = a,
            StepB = b,
            StepC = c,
            StepCount = 3
        }                                                                                                                                                                              ;
        List<OmnisyndeticBaryonCalculator.FinitePosition> source =
            OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(parsed, q)                                                                                    ;
        var positions = new List<PositionReturn>(source.Count)                                                                                                                         ;
        for (int i = 0; i < source.Count; i++) {
            positions.Add(new PositionReturn(source[i].L, source[i].U))                                                                                                                ;
        }
        return positions                                                                                                                                                               ;
    }

    private static string ReturnCode(char anchor, int step) {
        string[] path = OmnisyndeticBaryonCalculator.ReturnPathFor(anchor, step)                                                                                                       ;
        if (null == path || 0 == path.Length) {
            return "--"                                                                                                                                                                ;
        }
        return path[path.Length - 1].ToUpperInvariant()                                                                                                                                ;
    }

    private static string WitnessSides(VectorRow row) =>
        "dwA>" + ReturnCode('A', row.A) + " / dwB>" + ReturnCode('B', row.B) +
        " / dwC>" + ReturnCode('C', row.C)                                                                                                                                             ;

    private static string FFlag(int step) =>
        OmnisyndeticBaryonCalculator.IsFTerminal(step) ? "true" : "false"                                                                                                              ;

    private static string FractionText(int step) =>
        OmnisyndeticBaryonCalculator.IsFTerminal(step) ? "+2/3" : "-1/3"                                                                                                               ;

    private static string Signed(int value) => value > 0 ? "+" + value.ToString(Inv) : value.ToString(Inv)                                                                             ;

    private static string FlavourWord(int[] vector) {
        var letters = new char[vector.Length]                                                                                                                                          ;
        for (int index = 0; index < vector.Length; index++) {
            letters[index] = OmnisyndeticBaryonCalculator.FlavourForStep(vector[index])                                                                                                ;
        }
        return new string(letters)                                                                                                                                                     ;
    }

    private static string PositionNumeric(PositionReturn s) => $"[{s.L},{(s.U.HasValue ? s.U.Value.ToString(Inv) : "0")}]"                                                             ;
    private static string PositionPaper(PositionReturn s) => $"⟨{s.L},{(s.U.HasValue ? s.U.Value.ToString(Inv) : "∅")}⟩"                                                               ;
    private static string PositionDisplay(PositionReturn s) => $"<{s.L},{(s.U.HasValue ? s.U.Value.ToString(Inv) : "Ø")}>"                                                             ;
    private static string LatexCell(PositionReturn s) => "$\\langle " + s.L.ToString(Inv) + "," + (s.U.HasValue ? s.U.Value.ToString(Inv) : "\\varnothing") + "\\rangle$"              ;
    private static string LatexCellBare(PositionReturn s) => "\\langle " + s.L.ToString(Inv) + "," + (s.U.HasValue ? s.U.Value.ToString(Inv) : "\\varnothing") + "\\rangle"            ;
    private static string LatexSignedQ(int q) => q > 0 ? "+" + q.ToString(Inv) : q.ToString(Inv)                                                                                       ;
    private static string LatexFlavour(string s) => "\\texttt{" + LatexText(s) + "}"                                                                                                   ;
    private static string LatexText(string s) => (s ?? string.Empty).Replace("\\", "\\textbackslash{}").Replace("&", "\\&").Replace("%", "\\%").Replace("#", "\\#").Replace("_", "\\_").Replace("{", "\\{").Replace("}", "\\}");
    private static string F2(double x) => double.IsFinite(x) ? x.ToString("F2", Inv) : ""                                                                                              ;
    private static string F3(double x) => double.IsFinite(x) ? x.ToString("F3", Inv) : ""                                                                                              ;
    private static string F4(double x) => double.IsFinite(x) ? x.ToString("F4", Inv) : ""                                                                                              ;
    private static string F6(double x) => double.IsFinite(x) ? x.ToString("F6", Inv) : ""                                                                                              ;
    private static string F9(double x) => double.IsFinite(x) ? x.ToString("F9", Inv) : ""                                                                                              ;

    private static void AppendCsvLine(StringBuilder sb, params string[] fields) {
        for (int i = 0; i < fields.Length; i++) {
            if (i > 0) {
                sb.Append(',')                                                                                                                                                         ;
            }
            sb.Append(Csv(fields[i]))                                                                                                                                                  ;
        }
        sb.Append("\r\n")                                                                                                                                                              ;
    }

    private static string Csv(string value) {
        value = value ?? string.Empty                                                                                                                                                  ;
        if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) {
            return value                                                                                                                                                               ;
        }
        return "\"" + value.Replace("\"", "\"\"") + "\""                                                                                                                               ;
    }
}


#endregion

#region Winding reconstruction
public static class OmnisyndeticWindingReconstruction
{
    public readonly struct GroundOrganisation
    {
        public readonly int DistinctDepths                                                                                                                                             ;
        public readonly int SpinHalf                                                                                                                                                   ;
        public readonly int SpinThreeHalf                                                                                                                                              ;
        public int Total => SpinHalf + SpinThreeHalf                                                                                                                                   ;
        public GroundOrganisation(int count)
        {
            DistinctDepths = count                                                                                                                                                     ;
            SpinHalf       = count - 1                                                                                                                                                 ;
            SpinThreeHalf  = 1                                                                                                                                                         ;
        }
    }

    public readonly struct ReconstructedContent
    {
        public readonly int N1, N2, N3, N4, N5                                                                                                                                         ;
        public int QCount => N1 + N4 - 1                                                                                                                                               ;
        public int DistinctDepths => (N1 > 0 ? 1 : 0) + (N2 > 0 ? 1 : 0) +
            (N3 > 0 ? 1 : 0) + (N4 > 0 ? 1 : 0) + (N5 > 0 ? 1 : 0)                                                                                                                     ;
        public int Total => N1 + N2 + N3 + N4 + N5                                                                                                                                     ;
        public ReconstructedContent(int n1, int n2, int n3, int n4, int n5)
        {
            N1 = n1; N2 = n2; N3 = n3; N4 = n4; N5 = n5;
        }
        public int Count(int step)
        {
            switch (step)
            {
                case 1: return N1                                                                                                                                                      ;
                case 2: return N2                                                                                                                                                      ;
                case 3: return N3                                                                                                                                                      ;
                case 4: return N4                                                                                                                                                      ;
                case 5: return N5                                                                                                                                                      ;
                default: throw new ArgumentOutOfRangeException(nameof(step))                                                                                                           ;
            }
        }
        public string UnorderedKey => new string('1', N1) + new string('2', N2) +
            new string('3', N3) + new string('4', N4) + new string('5', N5)                                                                                                            ;
    }

    private static int Weight(int step)
    {
        if (step < 1 || step > 5) {
            throw new ArgumentOutOfRangeException(nameof(step))                                                                                                                        ;
        }
        int threeChi = step == 1 || step == 4 ? 2 : -1                                                                                                                                 ;
        return 60 * step + 60 / step + 20 * threeChi                                                                                                                                   ;
    }

    public static double RemainingStepEchoFraction(int step)
    {
        Weight(step)                                                                                                                                                                   ;
        return 1.0 / (6 - step)                                                                                                                                                        ;
    }

    public static double TraversedReciprocal(int step)
    {
        Weight(step)                                                                                                                                                                   ;
        return 1.0 / step                                                                                                                                                              ;
    }

    public static double ReciprocalChargeSum(int a, int b, int c)
    {
        int[] steps = { a, b, c }                                                                                                                                                      ;
        double total = 0.0                                                                                                                                                             ;
        foreach (int step in steps)
            total += step + TraversedReciprocal(step) +
                (step == 1 || step == 4 ? 2.0 / 3.0 : -1.0 / 3.0)                                                                                                                      ;
        return total                                                                                                                                                                   ;
    }

    public static int H(int a, int b, int c) => Weight(a) + Weight(b) + Weight(c)                                                                                                      ;

    public static ReconstructedContent DirectContent(int a, int b, int c)
    {
        int[] n = new int[6]                                                                                                                                                           ;
        n[ValidateStep(a)]++; n[ValidateStep(b)]++; n[ValidateStep(c)]++;
        return new ReconstructedContent(n[1], n[2], n[3], n[4], n[5])                                                                                                                  ;
    }

    private static int ValidateStep(int step)
    {
        Weight(step)                                                                                                                                                                   ;
        return step                                                                                                                                                                    ;
    }

    public static GroundOrganisation GroundStates(int a, int b, int c)
    {
        return new GroundOrganisation(DirectContent(a, b, c).DistinctDepths)                                                                                                           ;
    }

    public static bool TryInvertH(int h, out ReconstructedContent content)
    {
        content = default                                                                                                                                                              ;
        if (h < 390 || h > 885) return false                                                                                                                                           ; // three active weights
        int n5 = (3 * h) % 5                                                                                                                                                           ;
        int n3 = h == 540 ? 3 : (3 - h % 3) % 3                                                                                                                                        ;
        int m = 3 - n3 - n5                                                                                                                                                            ;
        if (m < 0) {
            return false                                                                                                                                                               ;
        }
        int numer = h - 292 * n5 - 180 * n3 - 130 * m                                                                                                                                  ;
        if (numer % 15 != 0) {
            return false                                                                                                                                                               ;
        }
        int v = numer / 15                                                                                                                                                             ;
        if (v < 0) {
            return false                                                                                                                                                               ;
        }
        int n4        = v / 11                                                                                                                                                         ;
        int remainder = v - 11 * n4                                                                                                                                                    ;
        if (remainder % 2 != 0) {
            return false                                                                                                                                                               ;
        }
        int n1 = remainder / 2                                                                                                                                                         ;
        int n2 = m - n1 - n4                                                                                                                                                           ;
        if (n1 < 0 || n2 < 0 || n3 < 0 || n4 < 0 || n5 < 0 ||
            n1 > 3 || n2 > 3 || n3 > 3 || n4 > 3 || n5 > 3) return false                                                                                                               ;
        content = new ReconstructedContent(n1, n2, n3, n4, n5)                                                                                                                         ;
        return content.Total == 3 &&
            h == 160 * n1 + 130 * n2 + 180 * n3 + 295 * n4 + 292 * n5                                                                                                                  ;
    }
}

#endregion
