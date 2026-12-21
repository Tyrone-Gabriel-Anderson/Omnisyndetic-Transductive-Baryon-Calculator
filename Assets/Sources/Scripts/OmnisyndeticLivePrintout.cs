/*
This script has no determining effect on the rest of the calculation or the calculator.
It is used purely to output LaTeX and print calculations used directly in the published
work, including Volume II and the Visual Triad Guide. This minimises the potential
for human error in handwriting every step of every calculation and allows large
documents to show the full, back-to-back derivation. In particular, this calculator
produces a single documented printout of the entire derivation from the declared
geometry. It does not print the full proof set, but it does print the complete
step-by-step calculations for all 47 observed baryons audited as of this release.
*/

using System                                                                                                                                                                           ;
using System.Collections.Generic                                                                                                                                                       ;
using System.Globalization                                                                                                                                                             ;
using System.Linq                                                                                                                                                                      ;
using System.Text                                                                                                                                                                      ;
using System.Text.RegularExpressions                                                                                                                                                   ;

public static class OmnisyndeticLivePrintout
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture                                                                                                             ;
    private static string F(double value, int digits) {
        if (!double.IsFinite(value)) throw new InvalidOperationException("Non-numeric value in live printout.")                                                                        ;
        return value.ToString("F" + digits, Inv)                                                                                                                                       ;
    }
    private static string Cell(int l, int? u) => "\\langle " + l.ToString(Inv) + "," + (u.HasValue ? u.Value.ToString(Inv) : "\\varnothing") + "\\rangle"                              ;
    private static string PlainCell(int l, int? u) => "\\langle " + l + "," + (u.HasValue ? u.Value.ToString(Inv) : "\\varnothing") + "\\rangle"                                       ;
    private static string Wdv(int a,int b,int c) => a.ToString(Inv)+b.ToString(Inv)+c.ToString(Inv)                                                                                    ;
    private static string TexName(string name) => name.Replace("_", "\\_").Replace("+", "{+}").Replace("’", "'")                                                                       ;
    private static string NormaliseName(string name) => Regex.Replace(name.Replace("\\_", "_").Replace("{+}", "+").Replace("’", "'").Replace("{", "").Replace("}", ""), @"\s*\[\d+\]", "").Trim() ;
    private static void Demand(bool condition, string description) {
        if (!condition) throw new InvalidOperationException("Live manuscript production failed: " + description)                                                                       ;
    }
    private static string Between(string source, string first, string next, Func<string,string> transform) {
        int from = source.IndexOf(first, StringComparison.Ordinal)                                                                                                                     ;
        Demand(from >= 0, "missing section: " + first)                                                                                                                                 ;
        int to = source.IndexOf(next, from + first.Length, StringComparison.Ordinal)                                                                                                   ;
        Demand(to > from, "missing section end: " + next)                                                                                                                              ;
        return source.Substring(0, from) + transform(source.Substring(from,to-from)) + source.Substring(to)                                                                            ;
    }
    private static List<OmnisyndeticBaryonCalculator.FinitePosition> Positions(int a,int b,int c,int q) {
        var p = new OmnisyndeticBaryonCalculator.InputParser.ParsedInput { HasStepVector=true,StepCount=3,StepA=a,StepB=b,StepC=c }                                                    ;
        return OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveCompatiblePositions(p,q)                                                                                       ;
    }
    private static int[] Counts(int a,int b,int c) {
        var n = new int[6]; n[a]++; n[b]++; n[c]++; return n                                                                                                                           ;
    }
    private static int Charge(int a,int b,int c) => OmnisyndeticBaryonCalculator.ChargeFromStepVector(a,b,c)                                                                           ;
    private static string Bool(int a) => OmnisyndeticBaryonCalculator.IsFTerminal(a) ? "F" : "T"                                                                                       ;
    private static string Fraction(int a) => OmnisyndeticBaryonCalculator.IsFTerminal(a) ? "\\tfrac23" : "(-\\tfrac13)"                                                                ;
    private static string Echo(int a) => a==5 ? "1" : "\\tfrac{1}{"+(6-a)+"}"                                                                                                          ;
    private static int HStep(int n) => OmnisyndeticWindingReconstruction.H(n,n,n)/3                                                                                                    ;
    private static string Route(char anchor,int step) {
        var p = OmnisyndeticBaryonCalculator.ReturnPathFor(anchor,step)                                                                                                                ;
        Demand(p.Length>0,"missing route")                                                                                                                                             ;
        return "\\mathrm{"+p[p.Length-1].Substring(0,2)+"}_{"+p[p.Length-1].Substring(2)+"}"                                                                                           ;
    }
    private static List<OmnisyndeticBaryonCalculator.Register.ExactIntervalInfo> Rows(int q) =>
        OmnisyndeticBaryonCalculator.Register.GetExactIntervalRows(Math.Abs(q)).ToList()                                                                                               ;

    
    
    private static string RefreshBands(string source) {
        int sector    = -1                                                                                                                                                             ;
        int seen      = 0                                                                                                                                                              ;
        string result = Regex.Replace(source,@"(?m)^\\OSAtlasBand\{[-+]?\d+(?:\.\d+)?\}\{[-+]?\d+(?:\.\d+)?\}$",m=> {
            int[] charges = {-1,0,1,2}                                                                                                                                                 ;
            int[] lengths = {11,13,11,5}                                                                                                                                               ;
            if(sector<0 || seen==lengths[sector]) { sector++; seen=0; }
            Demand(sector<4,"too many original chart intervals")                                                                                                                       ;
            var all = Rows(charges[sector])                                                                                                                                            ;
            Demand(all.Count==lengths[sector],"changed chart sector row count")                                                                                                        ;
            var r = all[seen++]                                                                                                                                                        ;
            return "\\OSAtlasBand{"+r.EMin.ToString("G17",Inv)+"}{"+r.EMax.ToString("G17",Inv)+"}"                                                                                     ;
        })                                                                                                                                                                             ;
        Demand(sector==3 && seen==5,"four radial-energy sector charts not updated")                                                                                                    ;
        return result                                                                                                                                                                  ;
    }



    
    
    private static string RemoveArchivedCurveSamples(string source) {
        int removed   = 0                                                                                                                                                              ;
        string output = Regex.Replace(source,
            @"(?s)\\expandafter\\def\\csname OSCurve(Minus|Zero|Plus|PlusTwo)\\endcsname\{%.*?\n\};\}",
            m=> {removed++;return "% original OSCurve numerical samples replaced by live Register output";})                                                                           ;
        Demand(removed==4,"missing or duplicated original hard-coded sampled curves")                                                                                                  ;
        return output                                                                                                                                                                  ;
    }
    private static double ChargeFloor(int magnitude) {
        Demand(magnitude==1||magnitude==2,"charge-floor root only has nonzero m=1 or m=2")                                                                                             ;
        Func<double,double> equation=k=>1296.0*k*k*k-magnitude*magnitude*Math.Exp(2.0*(k-1.0))                                                                                         ;
        double low=0.0,high=3-2*Math.Sqrt(2.0)                                                                                                                                         ;
        Demand(equation(low)<0&&equation(high)>0,"no charge-floor root bracket")                                                                                                       ;
        for(int j=0;j<100;j++) {
            double mid = (low+high)/2.0                                                                                                                                                ;
            if(equation(mid)>0)high=mid;else low=mid                                                                                                                                   ;
        }
        return (low+high)/2.0                                                                                                                                                          ;
    }
    private static string RefreshSharedScalars(string source) {
        
        
        var constants = new Dictionary<string,double>(StringComparer.Ordinal) {
            {"1.4142135624",Math.Sqrt(2.0)},
            {"0.7071067812",OmnisyndeticBaryonCalculator.Register.Lambda0},
            {"0.2928932188",1.0-OmnisyndeticBaryonCalculator.Register.Lambda0},
            {"0.1715728753",Math.Pow(OmnisyndeticBaryonCalculator.Register.LambdaMin,2)},
            {"0.0486428361072",ChargeFloor(1)},
            {"0.078782905999",ChargeFloor(2)},
            {"27.41556778",OmnisyndeticBaryonCalculator.Register.NDM},
            {"197.39208802",OmnisyndeticBaryonCalculator.Register.NDS},
            {"173110.875431",OmnisyndeticBaryonCalculator.Register.M0G*OmnisyndeticBaryonCalculator.Register.UE}
        }                                                                                                                                                                              ;
        for(int i=1;i<=7;i++) {
            
            string[] original = {"0.0364756261","0.0527876176","0.0646513640",
                "0.0746529648","0.0791814264","0.0914308357","0.1069341941"}                                                                                                           ;
            constants[original[i-1]]=OmnisyndeticBaryonCalculator.Register.GetStratumCentre(i)                                                                                         ;
        }
        for(int i=1;i<=6;i++) {
            string[] original = {"0.0446316219","0.0587194908","0.0696521644",
                "0.0769171956","0.0853061311","0.0991825149"}                                                                                                                          ;
            constants[original[i-1]]=(OmnisyndeticBaryonCalculator.Register.GetStratumCentre(i)+
                OmnisyndeticBaryonCalculator.Register.GetStratumCentre(i+1))/2.0                                                                                                       ;
        }
        
        
        return Between(source,"\\begin{document}","\\section*{Calculate the proton}",body=>
            Regex.Replace(body,@"(?<![\d.])\d+\.\d+(?![\d.])",m=> {
                if(!constants.TryGetValue(m.Value,out double computed))return m.Value                                                                                                  ;
                return F(computed,m.Value.Length-m.Value.IndexOf('.')-1)                                                                                                               ;
            }))                                                                                                                                                                        ;
    }

    
    
    
    
    private static string RefreshSectorGraphs(string source, List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        string[] names = {"Zero","One","Two","Three"}                                                                                                                                  ;
        int[] charges  = {-1,0,1,2}                                                                                                                                                    ;
        for(int g=0;g<4;g++) {
            string start = "\\newcommand{\\OmniGraph"+names[g]+"}{%"                                                                                                                   ;
            string end   = g<3?"\\newcommand{\\OmniGraph"+names[g+1]+"}{%":"\\newcommand{\\OSPartPage}"                                                                                ;
            int q        = charges[g]                                                                                                                                                  ;
            source       = Between(source,start,end,block=>RefreshOneGraph(block,q,observed))                                                                                          ;
        }
        return source                                                                                                                                                                  ;
    }
    private static double ChartEnergy(double lambda,int q) {
        double phi    = OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lambda,q)                                                                                                     ;
        var state     = OmnisyndeticBaryonCalculator.Register.State(lambda,phi)                                                                                                        ;
        double result = OmnisyndeticBaryonCalculator.Register.Energies(lambda,state.ClosureDeviationMagnitude,state.C).ETot                                                            ;
        Demand(double.IsFinite(result)&&result>0,"unavailable charge-sector curve at Q="+q)                                                                                            ;
        return result                                                                                                                                                                  ;
    }
    private static string RefreshOneGraph(string block,int q,List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        var rows = Rows(q)                                                                                                                                                             ;
        
        
        var paths = Regex.Matches(block,@"\\path\[[^\r\n]*?\]\s*\(axis cs:[.\d]+,([.\d]+)\) rectangle \(axis cs:[.\d]+,([.\d]+)\);")                                                   ;
        Demand(paths.Count==rows.Count,"sector graph count disagrees with live interval count for Q="+q)                                                                               ;
        var oldBoundaries = new List<double>()                                                                                                                                         ;
        var newBoundaries = new List<double>()                                                                                                                                         ;
        for(int i=0;i<rows.Count;i++) {
            oldBoundaries.Add(double.Parse(paths[i].Groups[1].Value,Inv))                                                                                                              ;
            newBoundaries.Add(rows[i].EMin)                                                                                                                                            ;
        }
        oldBoundaries.Add(double.Parse(paths[paths.Count-1].Groups[2].Value,Inv))                                                                                                      ;
        newBoundaries.Add(rows[rows.Count-1].EMax)                                                                                                                                     ;
        
        
        Func<double,double> remap=y=> {
            for(int i=0;i<oldBoundaries.Count;i++) {
                if(Math.Abs(y-oldBoundaries[i])<1e-4) return newBoundaries[i]                                                                                                          ;
            }
            if(y<=oldBoundaries[0]||y>=oldBoundaries[oldBoundaries.Count-1]) return y                                                                                                  ;
            int j = 0                                                                                                                                                                  ;
            while(j+1<oldBoundaries.Count-1&&y>oldBoundaries[j+1]) j++                                                                                                                 ;
            double a=Math.Log(oldBoundaries[j]), b=Math.Log(oldBoundaries[j+1])                                                                                                        ;
            double ratio = (Math.Log(y)-a)/(b-a)                                                                                                                                       ;
            return Math.Exp(Math.Log(newBoundaries[j])*(1-ratio)+Math.Log(newBoundaries[j+1])*ratio)                                                                                   ;
        }                                                                                                                                                                              ;
        
        
        var cap = Regex.Match(block,@"\\draw\[plum!90!black,densely dashed[^\r\n]*?\(axis cs:[.\d]+,([.\d]+)\)")                                                                       ;
        Demand(cap.Success,"missing produced-cap graphic for sector "+q)                                                                                                               ;
        double oldCap = double.Parse(cap.Groups[1].Value,Inv)                                                                                                                          ;
        int capIndex  = -1                                                                                                                                                             ;
        for(int i=0;i<oldBoundaries.Count;i++) if(Math.Abs(oldBoundaries[i]-oldCap)<1e-4) capIndex=i                                                                                   ;
        Demand(capIndex>0,"could not identify charge-sector cap")                                                                                                                      ;
        string updated = Regex.Replace(block,@"\(axis cs:([.\d]+),([.\d]+)\)",m=>
            "(axis cs:"+m.Groups[1].Value+","+F(remap(double.Parse(m.Groups[2].Value,Inv)),6)+")")                                                                                     ;
        
        var curve   = new StringBuilder()                                                                                                                                              ;
        double lmin = OmnisyndeticBaryonCalculator.Register.LambdaMin                                                                                                                  ;
        double lmax = OmnisyndeticBaryonCalculator.Register.LambdaMax                                                                                                                  ;
        for(int i=0;i<=240;i++) {
            double l = lmin+(lmax-lmin)*i/240.0                                                                                                                                        ;
            curve.Append('(').Append(F(l,12)).Append(',').Append(F(ChartEnergy(l,q),9)).Append(") ")                                                                                   ;
        }
        int changed = 0                                                                                                                                                                ;
        updated     = Regex.Replace(updated,@"\\addplot\[OSStratumOne,line width=1\.25pt\] coordinates \{.*?\};",m=> {
            changed++; return "\\addplot[OSStratumOne,line width=1.25pt] coordinates {"+curve+"};"                                                                                     ;
        },RegexOptions.Singleline)                                                                                                                                                     ;
        Demand(changed==1,"failed to replace sector curve for Q="+q)                                                                                                                   ;
        
        
        var marks   = new StringBuilder()                                                                                                                                              ;
        int plotted = 0                                                                                                                                                                ;
        foreach(var record in observed.Where(x=>x.Q==q)) {
            var p = Selected(record)                                                                                                                                                   ;
            Demand(OmnisyndeticBaryonCalculator.Register.TrySolveLambdaForTotalEnergy(
                p.L,p.U,record.Q,record.ObservedMassMeV,out double lambda,out double twin),
                "cannot plot reconstructed radius for "+record.Name)                                                                                                                   ;
            if(p.U.HasValue&&double.IsFinite(twin)) lambda=Math.Max(lambda,twin)                                                                                                       ;
            Demand(Math.Abs(ChartEnergy(lambda,q)-record.ObservedMassMeV)<0.00005,"plot inversion energy differs for "+record.Name)                                                    ;
            marks.Append('(').Append(F(lambda,12)).Append(',').Append(F(record.ObservedMassMeV,9)).Append(") ")                                                                        ;
            plotted++                                                                                                                                                                  ;
        }
        Demand(plotted>0,"empty external audit marker sector "+q)                                                                                                                      ;
        changed = 0                                                                                                                                                                    ;
        updated = Regex.Replace(updated,@"\\addplot\[only marks,mark=\*,mark size=0\.95pt,ink\] coordinates \{.*?\};",m=> {
            changed++;return "\\addplot[only marks,mark=*,mark size=0.95pt,ink] coordinates {"+marks+"};"                                                                              ;
        },RegexOptions.Singleline)                                                                                                                                                     ;
        Demand(changed==1,"failed to replace observed catalogue markers for Q="+q)                                                                                                     ;
        changed = 0                                                                                                                                                                    ;
        updated = Regex.Replace(updated,@"produced cap \$[0-9.]+\\,\\mathrm\{GeV\}\$",m=>{
            changed++;return "produced cap $"+F(newBoundaries[capIndex]/1000.0,3)+"\\,\\mathrm{GeV}$"                                                                                  ;
        })                                                                                                                                                                             ;
        Demand(changed==1,"failed to regenerate cap for Q="+q)                                                                                                                         ;
        
        updated = updated.Replace("0.414213562",F(lmin,9)).Replace("0.707106781",F(OmnisyndeticBaryonCalculator.Register.Lambda0,9))                                                   ;
        return updated                                                                                                                                                                 ;
    }

    private static string Refresh125Summary(string source) {
        int count     = 0                                                                                                                                                              ;
        string result = Between(source,"\\section*{List the 125 returned cells}","\\section*{Calculate the winding depth vectors}",block=>
          Regex.Replace(block,@"(?m)^\d{3} & \d{3} & [FT]{3} & [+-]?\d+ & \d+ & .*? & \d+ \\\\$",m=> {
            int row = count++                                                                                                                                                          ;
            int a=row/25+1,b=(row/5)%5+1,c=row%5+1                                                                                                                                     ;
            int q         = Charge(a,b,c)                                                                                                                                              ;
            int d         = Counts(a,b,c).Count(n=>n>0)                                                                                                                                ;
            var positions = Positions(a,b,c,q)                                                                                                                                         ;
            Demand(positions.Count>=1&&positions.Count<=2,"no returned position at "+Wdv(a,b,c))                                                                                       ;
            return (row+1).ToString("D3",Inv)+" & "+Wdv(a,b,c)+" & "+Bool(a)+Bool(b)+Bool(c)+" & "+(q>0?"+":"")+q+
                " & "+d+" & $"+string.Join(";",positions.Select(p=>Cell(p.L,p.U)))+"$ & "+OmnisyndeticWindingReconstruction.H(a,b,c)+@" \\"                                            ;
          }))                                                                                                                                                                          ;
        Demand(count==125,"125-row summary had "+count+" replacements")                                                                                                                ;
        return result                                                                                                                                                                  ;
    }

    private static string Card(int index,int a,int b,int c) {
        int[] n = Counts(a,b,c)                                                                                                                                                        ;
        int q=Charge(a,b,c), abs=Math.Abs(q), nf=n[1]+n[4], distinct=n.Skip(1).Count(x=>x>0)                                                                                           ;
        int[] v   = {a,b,c}                                                                                                                                                            ;
        var cells = Positions(a,b,c,q)                                                                                                                                                 ;
        Demand(cells.Count==1||cells.Count==2,"invalid cell count in card")                                                                                                            ;
        var s = new StringBuilder(2048)                                                                                                                                                ;
        s.AppendLine("\\begin{triadcard}")                                                                                                                                             ;
        s.Append("\\cardhead{").Append(index.ToString("D3",Inv)).Append("}{").Append(Wdv(a,b,c)).Append("\\quad ").Append(Bool(a)).Append(Bool(b)).Append(Bool(c)).AppendLine("}")     ;
        s.Append("\\TriField{route}{$(").Append(Route('A',a)).Append(", ").Append(Route('B',b)).Append(", ").Append(Route('C',c)).AppendLine(")$}")                                    ;
        s.Append("\\TriField{counts}{$(").Append(string.Join(",",n.Skip(1))).AppendLine(")$}")                                                                                         ;
        s.Append("\\TriField{charge}{$").Append(string.Join(" + ",v.Select(Fraction))).Append("=").Append(q).AppendLine("$}")                                                          ;
        s.Append("\\TriField{F, m}{$").Append(n[1]).Append("+").Append(n[4]).Append("=").Append(nf).Append(",\\quad|").Append(q).Append("|=").Append(abs).AppendLine("$}")             ;
        s.Append("\\TriField{Echo}{$").Append(string.Join(" + ",v.Select(Echo))).Append("=")                                                                                           ;
        
        int common=60; int numer=v.Sum(x=>common/(6-x))                                                                                                                                ;
        int gcd=Gcd(numer,common); numer/=gcd; int denom=common/gcd                                                                                                                    ;
        s.Append(denom==1?numer.ToString(Inv):"\\tfrac{"+numer+"}{"+denom+"}").AppendLine("$}")                                                                                        ;
        
        int[] j = {0,72,135,200,270,360}                                                                                                                                               ;
        s.Append("\\TriField{J}{$").Append(string.Join("+",v.Select(x=>j[x].ToString(Inv)))).Append("=").Append(v.Sum(x=>j[x])).AppendLine("$}")                                       ;
        s.Append("\\TriField{H}{$").Append(string.Join("+",v.Select(x=>HStep(x).ToString(Inv)))).Append("=").Append(OmnisyndeticWindingReconstruction.H(a,b,c)).AppendLine("$}")       ;
        s.Append("\\TriField{N, J}{$").Append(distinct).Append(";\\quad(").Append(distinct-1).AppendLine(",1)$}")                                                                      ;
        if (a==b&&b==c) {
            s.Append("\\TriField{case}{$\\vec w=").Append(Wdv(a,b,c)).AppendLine("\\Rightarrow\\mathrm{aligned}$}")                                                                    ;
            s.Append("\\TriField{return}{$L=").Append(cells[0].L).Append(",\\ U=").Append(cells[0].U.HasValue?cells[0].U.Value.ToString(Inv):"\\empt").AppendLine("$}")                ;
        } else if (n[5]>0) {
            s.Append("\\TriField{case}{$n_5=").Append(n[5]).AppendLine(">0\\Rightarrow U=\\empt$}")                                                                                    ;
            s.Append("\\TriField{lower}{$L=").Append(cells[0].L).AppendLine("$}")                                                                                                      ;
        } else if (n[4]>0) {
            s.Append("\\TriField{case}{$n_4=").Append(n[4]).AppendLine(">0,\\ n_5=0\\Rightarrow U=7$}")                                                                                ;
            s.Append("\\TriField{lower}{$L=").Append(cells[0].L).AppendLine("$}")                                                                                                      ;
        } else {
            s.Append("\\TriField{lower}{$B(").Append(abs).Append(")=").Append(cells[0].L).AppendLine("$}")                                                                             ;
            s.Append("\\TriField{upper}{$U_{\\rm loc}=").Append(3+n[3]).Append(",\\ U_{\\rm out}=").Append(4+n[3]).AppendLine("$}")                                                    ;
        }
        s.Append("\\TriField{$\\therefore$}{$\\{").Append(string.Join(",\\ ",cells.Select(x=>Cell(x.L,x.U)))).AppendLine("\\}$}")                                                      ;
        foreach(var p in cells) {
            Demand(OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(p.L,p.U,q,out var band),"missing exact band")                                                             ;
            s.Append("\\noindent\\adjustbox{max width=\\linewidth}{\\hbox{\\fontsize{7.1}{8}\\selectfont $")
             .Append(Cell(p.L,p.U)).Append("$\\quad $\\kappa\\in[").Append(F(band.KappaMin,8)).Append(",").Append(F(band.KappaMax,8))
             .Append("]$\\quad $E\\in[").Append(F(band.EMin,2)).Append(",").Append(F(band.EMax,2)).AppendLine("]$ MeV}}\\par")                                                         ;
        }
        s.Append("\\end{triadcard}")                                                                                                                                                   ;
        return s.ToString()                                                                                                                                                            ;
    }
    private static int Gcd(int a,int b) { while(b!=0) { int r=a%b; a=b; b=r; } return Math.Abs(a); }
    private static string Refresh125Cards(string source) {
        int count     = 0                                                                                                                                                              ;
        string result = Between(source,"\\section*{Calculate the winding depth vectors}","\\OSPartPage{IV}",block=>
            Regex.Replace(block,@"(?s)\\begin\{triadcard\}\s*\\cardhead\{(\d{3})\}\{([1-5]{3})\\quad [FT]{3}\}.*?\\end\{triadcard\}",m=> {
                int index = int.Parse(m.Groups[1].Value,Inv)                                                                                                                           ;
                Demand(index==count+1,"WDV card out of sequence at "+index)                                                                                                            ;
                string w = m.Groups[2].Value                                                                                                                                           ;
                int a=w[0]-'0',b=w[1]-'0',c=w[2]-'0'                                                                                                                                   ;
                Demand(index==(a-1)*25+(b-1)*5+c,"wrong WDV card index")                                                                                                               ;
                count++                                                                                                                                                                ;
                return Card(index,a,b,c)                                                                                                                                               ;
            }))                                                                                                                                                                        ;
        Demand(count==125,"expected all 125 live detailed WDV cards, received "+count)                                                                                                 ;
        return result                                                                                                                                                                  ;
    }

    private static string Refresh29Intervals(string source) {
        return Between(source,"\\section*{Check the 29 intervals}","\\OSPartPage{III}",block=> {
            int total=0, col=0                                                                                                                                                         ;
            var s = new StringBuilder()                                                                                                                                                ;
            s.AppendLine("\\section*{Check the 29 intervals}")                                                                                                                         ;
            s.AppendLine("\\begin{multicols}{3}\\raggedcolumns\\fontsize{8.1}{9.6}\\selectfont")                                                                                       ;
            foreach(int q in new[]{0,1,2}) foreach(var band in Rows(q)) {
                if(col==10 || col==20) s.AppendLine("\\columnbreak")                                                                                                                   ;
                s.Append("\\TriCaption{$m=").Append(q).Append("$, $").Append(Cell(band.L,band.U)).AppendLine("$}")                                                                     ;
                s.Append("\\TriField{$\\kappa$}{ $[").Append(F(band.KappaMin,8)).Append(",").Append(F(band.KappaMax,8)).AppendLine("]$ }")                                             ;
                s.Append("\\TriField{$E$}{ $[").Append(F(band.EMin,3)).Append(",").Append(F(band.EMax,3)).AppendLine("]$ }")                                                           ;
                s.Append("\\TriField{$\\Delta E$}{ $").Append(F(band.EMax-band.EMin,3)).AppendLine("$ }")                                                                              ;
                total++; col++                                                                                                                                                         ;
            }
            Demand(total==29,"exact interval count is not 29")                                                                                                                         ;
            s.AppendLine("\\end{multicols}")                                                                                                                                           ;
            return s.ToString()                                                                                                                                                        ;
        })                                                                                                                                                                             ;
    }

    
    
    private static string Refresh32Boundaries(string source) {
        return Between(source,"\\section*{Return all 32 boundary events}","\\section*{Solve the first three crossings}",block=> {
            int q=-1,index=0, total=0                                                                                                                                                  ;
            var result = Regex.Replace(block,@"(?m)^(\d{2}) & (\d+\.\d+) & (\$.*?\$|--) \\\\$",m=> {
                int j = int.Parse(m.Groups[1].Value,Inv)                                                                                                                               ;
                if(j==0) { q++; index=0; }
                Demand(j==index&&q<3,"boundary event index mismatch")                                                                                                                  ;
                var rows    = Rows(q)                                                                                                                                                  ;
                double k    = j<rows.Count?rows[j].KappaMin:rows[rows.Count-1].KappaMax                                                                                                ;
                string cell = j<rows.Count?"$"+Cell(rows[j].L,rows[j].U)+"$":"--"                                                                                                      ;
                index++;total++                                                                                                                                                        ;
                return j.ToString("D2",Inv)+" & "+F(k,12)+" & "+cell+@" \\"                                                                                                            ;
            })                                                                                                                                                                         ;
            Demand(total==32,"expected 32 boundary events, got "+total)                                                                                                                ;
            return result                                                                                                                                                              ;
        })                                                                                                                                                                             ;
    }

    private static string RefreshCentres(string source) {
        return Between(source,"\\section*{Calculate the seven centres}","\\section*{Find the exact energy limits}",block => {
            int count=0, bcount=0                                                                                                                                                      ;
            string updated = Regex.Replace(block,@"\\kappa_([1-7])=(.*?=)(\d+\.\d+)",m=> {
                int n         = int.Parse(m.Groups[1].Value,Inv)                                                                                                                       ;
                double centre = OmnisyndeticBaryonCalculator.Register.GetStratumCentre(n)                                                                                              ;
                count++                                                                                                                                                                ;
                return "\\kappa_"+n+"="+m.Groups[2].Value+F(centre,10)                                                                                                                 ;
            })                                                                                                                                                                         ;
            updated = Regex.Replace(updated,@"b_\{(\d)(\d)\}=(\d+\.\d+)",m=> {
                int left=int.Parse(m.Groups[1].Value,Inv),right=int.Parse(m.Groups[2].Value,Inv)                                                                                       ;
                Demand(right==left+1,"invalid stratum midpoint index")                                                                                                                 ;
                double mid = (OmnisyndeticBaryonCalculator.Register.GetStratumCentre(left)+
                            OmnisyndeticBaryonCalculator.Register.GetStratumCentre(right))/2.0                                                                                         ;
                bcount++                                                                                                                                                               ;
                return "b_{"+left+right+"}="+F(mid,10)                                                                                                                                 ;
            })                                                                                                                                                                         ;
            Demand(count==7&&bcount==6,"all seven centres and six midpoints must be printed live")                                                                                     ;
            return updated                                                                                                                                                             ;
        })                                                                                                                                                                             ;
    }
    private static double EnergyAt(double kappa,int q,bool lower) {
        double cdev   = q==0 ? 0 : q*Math.Exp(kappa-1.0)/(36.0*kappa)                                                                                                                  ;
        double radial = kappa-cdev*cdev                                                                                                                                                ;
        Demand(radial>=-2e-13,"negative radial square at crossing")                                                                                                                    ;
        double lambda = OmnisyndeticBaryonCalculator.Register.Lambda0*(1.0+(lower?-1:1)*Math.Sqrt(Math.Max(0,radial)))                                                                 ;
        return OmnisyndeticBaryonCalculator.Register.Energies(lambda,cdev,Math.Exp(-kappa)).ETot                                                                                       ;
    }
    private static string RefreshCrossings(string source) {
        return Between(source,"\\section*{Solve the first three crossings}","\\section*{Check the 29 intervals}",block=>{
            var s = new StringBuilder()                                                                                                                                                ;
            s.AppendLine("\\section*{Solve the first three crossings}")                                                                                                                ;
            s.AppendLine("\\begin{multicols}{3}\\raggedcolumns\\fontsize{7.8}{9.0}\\selectfont")                                                                                       ;
            for(int q=0;q<=2;q++) {
                int bIndex = q==0?1:q==1?2:5                                                                                                                                           ;
                double b   = (OmnisyndeticBaryonCalculator.Register.GetStratumCentre(bIndex)+
                          OmnisyndeticBaryonCalculator.Register.GetStratumCentre(bIndex+1))/2.0                                                                                        ;
                double width = q==0?.010:q==1?.005:.004                                                                                                                                ;
                double known = Rows(q)[0].KappaMin                                                                                                                                     ;
                double a=Math.Floor((known+1e-13)/width)*width, end=a+width                                                                                                            ;
                double referenceEnergy = EnergyAt(b,q,false)                                                                                                                           ;
                Func<double,double> residual=x=>EnergyAt(x,q,true)-referenceEnergy                                                                                                     ;
                double fa=residual(a),fb=residual(end)                                                                                                                                 ;
                Demand(fa*fb<0,"crossing must start with a strict sign-changing bracket")                                                                                              ;
                string heading = q==0?"Neutral":q==1?"One charge":"Two charges"                                                                                                        ;
                s.Append("\\TriCaption{").Append(heading).Append(": $m=").Append(q).AppendLine("$}")                                                                                   ;
                s.Append("\\TriField{Function}{ $f_{").Append(bIndex).Append(",").Append(q).Append("}(x)=E_-(x;").Append(q)
                 .Append(")-E_+(b_").Append(bIndex).Append(";").Append(q).AppendLine(")$ }")                                                                                           ;
                s.Append("\\TriField{Boundary}{ $b_").Append(bIndex).Append("=").Append(F(b,15)).AppendLine("$ }")                                                                     ;
                s.Append("\\TriField{Start}{ $[").Append(F(a,3)).Append(",").Append(F(end,3)).AppendLine("]$ }")                                                                       ;
                s.AppendLine("\\begin{tabular}{@{}r r c@{}}\\toprule $j$ & $x_j$ & sign \\\\ \\midrule")                                                                               ;
                for(int j=0;j<42;j++) {
                    double x=(a+end)/2.0,fx=residual(x)                                                                                                                                ;
                    s.Append(j.ToString("D2",Inv)).Append(" & ").Append(F(x,15)).Append(" & $").Append(fx>=0?"+":"-").AppendLine(@"$ \\")                                              ;
                    if(fa*fx<=0) {end=x;fb=fx;} else {a=x;fa=fx;}
                }
                double root = (a+end)/2.0                                                                                                                                              ;
                Demand(Math.Abs(root-known)<5e-11,"boundary trace does not agree with the exact interval array")                                                                       ;
                s.Append("\\bottomrule\\end{tabular}\\par\\TriField{$\\therefore$}{ $").Append(F(root,14)).AppendLine("$ }")                                                           ;
                if(q<2) s.AppendLine("\\columnbreak")                                                                                                                                  ;
            }
            s.AppendLine("\\end{multicols}")                                                                                                                                           ;
            return s.ToString()                                                                                                                                                        ;
        })                                                                                                                                                                             ;
    }

    
    private static Dictionary<string, OmnisyndeticBaryonCalculator.AtlasAuditRecord> AuditLookup(
        List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        var dict = new Dictionary<string,OmnisyndeticBaryonCalculator.AtlasAuditRecord>(StringComparer.Ordinal)                                                                        ;
        foreach(var r in observed) {
            Demand(!dict.ContainsKey(r.Name),"duplicate source audit baryon "+r.Name)                                                                                                  ;
            dict.Add(r.Name,r)                                                                                                                                                         ;
        }
        Demand(dict.Count==47,"principal catalogue must contain 47 observed baryons")                                                                                                  ;
        return dict                                                                                                                                                                    ;
    }
    private static OmnisyndeticBaryonCalculator.FinitePosition Selected(OmnisyndeticBaryonCalculator.AtlasAuditRecord r) {
        var p = OmnisyndeticBaryonCalculator.InputParser.ParseFlavourOrSteps(r.Flavour)                                                                                                ;
        Demand(p.IsComplete,"bad flavour for "+r.Name)                                                                                                                                 ;
        var selected = OmnisyndeticBaryonCalculator.ReturnedPositionRules.DeriveReturnedPosition(p,r.Q,r.SigmaLift>0?1.5:0.5)                                                          ;
        Demand(selected.Ok,"no returned position for "+r.Name)                                                                                                                         ;
        return new OmnisyndeticBaryonCalculator.FinitePosition(selected.L,selected.U)                                                                                                  ;
    }
    private static string Refresh47Containment(string source, List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        var names      = AuditLookup(observed)                                                                                                                                         ;
        var used       = new HashSet<string>(StringComparer.Ordinal)                                                                                                                   ;
        string section = Between(source,"\\OSPartPage{IV}","\\section*{Calculate the 55 reverse audits}",block=> {
            var lines = block.Split('\n')                                                                                                                                              ;
            var kept  = new List<string>(lines.Length)                                                                                                                                 ;
            for(int i=0;i<lines.Length;i++) {
                const string prefix = "{\\color{indigo}\\bfseries "                                                                                                                    ;
                if(!lines[i].StartsWith(prefix,StringComparison.Ordinal)) {
                    kept.Add(lines[i])                                                                                                                                                 ;
                    continue                                                                                                                                                           ;
                }
                int end = lines[i].IndexOf("}\\quad",prefix.Length,StringComparison.Ordinal)                                                                                           ;
                Demand(end>0,"bad audit name line")                                                                                                                                    ;
                string originalTitle = lines[i].Substring(prefix.Length,end-prefix.Length)                                                                                             ;
                string name          = NormaliseName(originalTitle)                                                                                                                    ;
                Demand(i+1<lines.Length,"truncated containment record "+name)                                                                                                          ;
                if (!names.TryGetValue(name,out var r)) {
                    
                    
                    i++                                                                                                                                                                ;
                    continue                                                                                                                                                           ;
                }
                Demand(used.Add(name),"duplicate audit row: "+name)                                                                                                                    ;
                var p = Selected(r)                                                                                                                                                    ;
                Demand(OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(p.L,p.U,r.Q,out var b),"no band for "+r.Name)                                                         ;
                double m = r.ObservedMassMeV                                                                                                                                           ;
                Demand(double.IsFinite(m),"missing observed input for "+r.Name)                                                                                                        ;
                bool pass = m>=b.EMin-1e-6&&m<=b.EMax+1e-6                                                                                                                             ;
                kept.Add(prefix+originalTitle+"}\\quad $|Q|="+Math.Abs(r.Q)+",\\;"+Cell(p.L,p.U)+"$\\quad " +
                    "{\\color{auditneutral}\\tiny $"+F(m-b.EMin,3)+",\\;"+F(b.EMax-m,3)+"$}\\\\")                                                                                      ;
                kept.Add("\\( "+F(b.EMin,3)+"\\le "+F(m,3)+"\\le "+F(b.EMax,3)+"\\)\\quad "+
                    (pass?"\\textcolor{teal}{\\bfseries PASS}":"\\textcolor{red}{\\bfseries FAIL}")+"\\par\\vspace{.7mm}")                                                             ;
                i++                                                                                                                                                                    ;
                Demand(pass,"containment is not valid for "+r.Name)                                                                                                                    ;
            }
            return string.Join("\n",kept)                                                                                                                                              ;
        })                                                                                                                                                                             ;
        Demand(used.Count==47,"expected 47 live mass-containment rows; got "+used.Count)                                                                                               ;
        return section                                                                                                                                                                 ;
    }
    private readonly struct AuditProbe {
        public readonly double Lambda,Kappa,C,In,Out,Total                                                                                                                             ;
        public AuditProbe(double lambda,int q) {
            Lambda     = lambda                                                                                                                                                        ;
            double phi = OmnisyndeticBaryonCalculator.Register.SolvePhiAt(lambda,q)                                                                                                    ;
            var state  = OmnisyndeticBaryonCalculator.Register.State(lambda,phi)                                                                                                       ;
            Kappa=state.Kappa; C=state.C                                                                                                                                               ;
            var e = OmnisyndeticBaryonCalculator.Register.Energies(lambda,state.ClosureDeviationMagnitude,C)                                                                           ;
            In=e.EIn;Out=e.EOut;Total=e.ETot                                                                                                                                           ;
        }
    }
    private static string Refresh47Reverse(string source,List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        var names = AuditLookup(observed)                                                                                                                                              ;
        var used  = new HashSet<string>(StringComparer.Ordinal)                                                                                                                        ;
        return Between(source,"\\section*{Calculate the 55 reverse audits}","% ==== BEGIN records/112_values.tex ====",block=> {
            var lines   = block.Split('\n')                                                                                                                                            ;
            var removed = new HashSet<int>()                                                                                                                                           ;
            for(int i=0;i<lines.Length;i++) {
                const string prefix = "\\noindent{\\color{indigo}\\bfseries "                                                                                                          ;
                if(!lines[i].StartsWith(prefix,StringComparison.Ordinal)) continue                                                                                                     ;
                int end = lines[i].IndexOf("}\\quad",prefix.Length,StringComparison.Ordinal)                                                                                           ;
                Demand(end>0,"bad reverse audit row")                                                                                                                                  ;
                string originalTitle = lines[i].Substring(prefix.Length,end-prefix.Length)                                                                                             ;
                string name          = NormaliseName(originalTitle)                                                                                                                    ;
                if (!names.TryGetValue(name,out var r)) {
                    
                    int j = i+1                                                                                                                                                        ;
                    while(j<lines.Length && lines[j].StartsWith("$",StringComparison.Ordinal)) j++                                                                                     ;
                    Demand(j>=i+4,"cannot remove an incomplete historical reverse row: "+name)                                                                                         ;
                    for(int k=i;k<j;k++) removed.Add(k)                                                                                                                                ;
                    i = j-1                                                                                                                                                            ;
                    continue                                                                                                                                                           ;
                }
                Demand(used.Add(name),"duplicate reverse record "+name)                                                                                                                ;
                var p = Selected(r)                                                                                                                                                    ;
                Demand(OmnisyndeticBaryonCalculator.Register.TrySolveLambdaForTotalEnergy(p.L,p.U,r.Q,r.ObservedMassMeV,out double lambda,out double twin),"unsolved reverse radius "+name) ;
                var lower     = new AuditProbe(double.IsFinite(twin)?Math.Min(lambda,twin):lambda,r.Q)                                                                                 ;
                bool hasUpper = p.U.HasValue&&double.IsFinite(twin)                                                                                                                    ;
                var upper     = hasUpper?new AuditProbe(Math.Max(lambda,twin),r.Q):default                                                                                             ;
                Demand(Math.Abs(lower.Total-r.ObservedMassMeV)<0.00005,"lower mass inversion mismatch "+name)                                                                          ;
                if(hasUpper) Demand(Math.Abs(upper.Total-r.ObservedMassMeV)<0.00005,"upper mass inversion mismatch "+name)                                                             ;
                lines[i]=prefix+originalTitle+"}\\quad$m="+Math.Abs(r.Q)+"$, $"+Cell(p.L,p.U)+"$\\quad$M="+F(r.ObservedMassMeV,3)+"$ MeV\\par"                                         ;
                Demand(i+3<lines.Length,"truncated reverse row "+name)                                                                                                                 ;
                lines[++i]="$\\kappa_L="+F(lower.Kappa,8)+",\\;\\lambda_L="+F(lower.Lambda,8)+",\\;C_L="+F(lower.C,7)+"$\\par"                                                         ;
                lines[++i]="$E_{\\mathrm{in},L}="+F(lower.In,3)+",\\ E_{\\mathrm{out},L}="+F(lower.Out,3)+"$\\par"                                                                     ;
                if(hasUpper) {
                    lines[++i]="$\\kappa_U="+F(upper.Kappa,8)+",\\;\\lambda_U="+F(upper.Lambda,8)+"$\\par"                                                                             ;
                    lines[++i]="$E_{\\mathrm{in},U}="+F(upper.In,3)+",\\ E_{\\mathrm{out},U}="+F(upper.Out,3)+"$\\par"                                                                 ;
                } else {
                    lines[++i]="$U=\\varnothing$\\par"                                                                                                                                 ;
                }
            }
            Demand(used.Count==47,"expected 47 live reverse audits, got "+used.Count)                                                                                                  ;
            return string.Join("\n",lines.Where((line,index)=>!removed.Contains(index)))                                                                                               ;
        })                                                                                                                                                                             ;
    }


    
    
    private static string RefreshProtonRecordHeader(string source,List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        var proton = observed.Single(x=>x.Name=="Proton")                                                                                                                              ;
        var p      = Selected(proton)                                                                                                                                                  ;
        Demand(p.L==2 && p.U==3 && proton.Q==1,"proton record structure changed")                                                                                                      ;
        Demand(OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(p.L,p.U,proton.Q,out var band),"missing proton record interval")                                              ;
        Demand(OmnisyndeticBaryonCalculator.Register.TrySolveLambdaForTotalEnergy(p.L,p.U,proton.Q,proton.ObservedMassMeV,out double upper,out double lower),"missing proton record radial returns") ;
        var map = new Dictionary<string,double>(StringComparer.Ordinal) {
            {"emin",band.EMin},{"emid",(band.EMin+band.EMax)/2.0},
            {"emax",band.EMax},{"mass",proton.ObservedMassMeV},
            {"probe",upper},{"opposite",lower}
        }                                                                                                                                                                              ;
        return Between(source,"% ==== BEGIN records/112_values.tex ====","\\section*{Calculate the proton}",block=>{
            int count        = 0                                                                                                                                                       ;
            string refreshed = Regex.Replace(block,@"\b(emin|emid|emax|mass|probe|opposite)=([-+]?\d+\.\d+)",m=>{
                count++                                                                                                                                                                ;
                string before = m.Groups[2].Value                                                                                                                                      ;
                int digits    = before.Length-before.IndexOf('.')-1                                                                                                                    ;
                return m.Groups[1].Value+"="+F(map[m.Groups[1].Value],digits)                                                                                                          ;
            })                                                                                                                                                                         ;
            Demand(count==6,"proton compact record fields incomplete")                                                                                                                 ;
            return refreshed                                                                                                                                                           ;
        })                                                                                                                                                                             ;
    }

    
    
    
    
    private static string RefreshProton(string source,List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        var proton = observed.Single(x=>x.Name=="Proton")                                                                                                                              ;
        var p      = Selected(proton)                                                                                                                                                  ;
        Demand(p.L==2&&p.U==3&&proton.Q==1,"proton classifier relation changed; old page geometry requires review")                                                                    ;
        Demand(OmnisyndeticBaryonCalculator.Register.TryGetExactInterval(p.L,p.U,proton.Q,out var band),"proton band is missing")                                                      ;
        Demand(OmnisyndeticBaryonCalculator.Register.TrySolveLambdaForTotalEnergy(p.L,p.U,proton.Q,proton.ObservedMassMeV,out double lUpper,out double lLower),"proton radial returns could not be solved") ;
        var L = new AuditProbe(lLower,proton.Q)                                                                                                                                        ;
        var U = new AuditProbe(lUpper,proton.Q)                                                                                                                                        ;
        
        
        
        var live = new Dictionary<string,double>(StringComparer.Ordinal)                                                                                                               ;
        Action<string,double> a=(name,value)=>live[name]=value                                                                                                                         ;
        a("zero",0); a("NDM",OmnisyndeticBaryonCalculator.Register.NDM); a("NDS",OmnisyndeticBaryonCalculator.Register.NDS); a("M0",OmnisyndeticBaryonCalculator.Register.M0G*OmnisyndeticBaryonCalculator.Register.UE) ;
        a("lambda0",OmnisyndeticBaryonCalculator.Register.Lambda0); a("lmin",OmnisyndeticBaryonCalculator.Register.LambdaMin); a("lmax",OmnisyndeticBaryonCalculator.Register.LambdaMax) ;
        a("kmin",1.0/36.0); a("rmax2",Math.Pow(Math.Sqrt(2.0)-1.0,2))                                                                                                                  ;
        a("pi",Math.PI); a("P2",OmnisyndeticBaryonCalculator.Register.GetStratumMeasure(2)); a("mass",proton.ObservedMassMeV)                                                          ;
        a("deltaE",band.EMax-band.EMin); a("midE",(band.EMin+band.EMax)/2.0)                                                                                                           ;
        a("kband_lo",band.KappaMin);a("kband_hi",band.KappaMax)                                                                                                                        ;
        a("CBand_lo",band.CMin);a("CBand_hi",band.CMax)                                                                                                                                ;
        a("LLlo",band.LambdaLMin);a("LLhi",band.LambdaLMax)                                                                                                                            ;
        a("ULlo",band.LambdaUMin);a("ULhi",band.LambdaUMax)                                                                                                                            ;
        a("EinMin",band.EInMin);a("EinMax",band.EInMax)                                                                                                                                ;
        a("EoutMin",band.EOutMin);a("EoutMax",band.EOutMax)                                                                                                                            ;
        a("EMin",band.EMin);a("EMax",band.EMax)                                                                                                                                        ;
        a("k2",OmnisyndeticBaryonCalculator.Register.GetStratumCentre(2));a("k3",OmnisyndeticBaryonCalculator.Register.GetStratumCentre(3))                                            ;
        Action<string,AuditProbe> probe=(tag,v)=> {
            double rdev = (v.Lambda-OmnisyndeticBaryonCalculator.Register.Lambda0)/OmnisyndeticBaryonCalculator.Register.Lambda0                                                       ;
            double cdev = Math.Sqrt(Math.Max(0,v.Kappa-rdev*rdev))                                                                                                                     ;
            double delta=1-v.C, d=Math.Sqrt(Math.Max(0,delta))                                                                                                                         ;
            double alpha = (cdev*cdev+d*d)/(cdev*cdev+d*d+v.Lambda*v.Lambda)                                                                                                           ;
            double div   = v.Lambda/OmnisyndeticBaryonCalculator.Register.Lambda0+OmnisyndeticBaryonCalculator.Register.Lambda0/v.Lambda-2.0                                           ;
            double phi   = 2*Math.PI*(1+cdev)                                                                                                                                          ;
            var vars     = new Dictionary<string,double>{
                {"k",v.Kappa},{"lambda_",v.Lambda},{"r",rdev},{"r2",rdev*rdev},
                {"cdev",cdev},{"cdev2",cdev*cdev},{"C",v.C},{"D",d},
                {"delta",div},{"eps",delta},{"alpha",alpha},{"phi",phi},
                {"EIn",v.In},{"EOut",v.Out},{"ETot",v.Total}
            }                                                                                                                                                                          ;
            foreach(var entry in vars) a(tag+"_"+entry.Key,entry.Value)                                                                                                                ;
        }                                                                                                                                                                              ;
        probe("lower",L);probe("upper",U)                                                                                                                                              ;
        a("diffUpper",U.Kappa-OmnisyndeticBaryonCalculator.Register.GetStratumCentre(3))                                                                                               ;
        a("diffLower",L.Kappa-OmnisyndeticBaryonCalculator.Register.GetStratumCentre(2))                                                                                               ;
        
        
        double rdevUpper = (U.Lambda-OmnisyndeticBaryonCalculator.Register.Lambda0)/OmnisyndeticBaryonCalculator.Register.Lambda0                                                      ;
        double[] samples = {.5,.25,.125,.0625,.09375}                                                                                                                                  ;
        for(int i=0;i<samples.Length;i++) {
            double k=samples[i], c=Math.Exp(k-1)/(36*k)                                                                                                                                ;
            string id = "coarse"+(i+1).ToString(Inv)                                                                                                                                   ;
            a(id+"_k",k);a(id+"_c",c)                                                                                                                                                  ;
            a(id+"_f",k-c*c-rdevUpper*rdevUpper)                                                                                                                                       ;
            a(id+"_w",2.0/Math.Pow(2,i+1))                                                                                                                                             ;
        }
        
        
        double low=band.KappaMin,high=band.KappaMax                                                                                                                                    ;
        for(int j=0;j<50;j++) {
            double mid = (low+high)/2                                                                                                                                                  ;
            double cd  = Math.Exp(mid-1)/(36*mid)                                                                                                                                      ;
            double rad = mid-cd*cd                                                                                                                                                     ;
            Demand(rad>0,"proton bisection out of radial domain")                                                                                                                      ;
            double lam = OmnisyndeticBaryonCalculator.Register.Lambda0*(1-Math.Sqrt(rad))                                                                                              ;
            double f   = ChartEnergy(lam,proton.Q)-proton.ObservedMassMeV                                                                                                              ;
            string tag = "bis"+j.ToString(Inv)                                                                                                                                         ;
            a(tag+"_k",mid);a(tag+"_l",lam);a(tag+"_f",f);a(tag+"_w",high-low)                                                                                                         ;
            if(Math.Abs(f)<2e-14) { 
                if(f>=0)high=mid;else low=mid                                                                                                                                          ;
            } else if(f>=0) high=mid; else low=mid                                                                                                                                     ;
        }
        var names = OriginalProtonNumberIdentifiers                                                                                                                                    ;
        return Between(source,"\\section*{Calculate the proton}","\\section*{Closing note}",block=>{
            var found     = new HashSet<int>()                                                                                                                                         ;
            string result = Regex.Replace(block,@"\[\[OSP:(\d{3}):(\d{1,2})\]\]",match=> {
                int identifier = int.Parse(match.Groups[1].Value,Inv)                                                                                                                  ;
                int digits     = int.Parse(match.Groups[2].Value,Inv)                                                                                                                  ;
                Demand(names.TryGetValue(identifier,out string key),"unidentified proton calculation token: "+identifier)                                                              ;
                Demand(live.TryGetValue(key,out double value),"unavailable calculated proton field: "+key)                                                                             ;
                found.Add(identifier)                                                                                                                                                  ;
                string formatted = F(value,digits)                                                                                                                                     ;
                return OriginalProtonExplicitPlusIdentifiers.Contains(identifier)&&value>=0 ? "+"+formatted : formatted                                                                ;
            })                                                                                                                                                                         ;
            Demand(found.Count==names.Count,"not all original proton numbers were regenerated: "+found.Count+"/"+names.Count)                                                          ;
            
            
            
            
            result = Between(result,"\\subsection*{Opposite-side equal-energy solver trace}","\\subsection*{Branch comparison}",traceBlock=>{
                var rows     = Regex.Matches(traceBlock,@"(?m)^(0|[1-9]|33|37) & [-+]?\d+\.\d+ & [-+]?\d+\.\d+ & [-+]?\d+\.\d+ & [-+]?\d+\.\d+ \\\\\s*$")                              ;
                var expected = new HashSet<int>(Enumerable.Range(0,10)) {33,37}                                                                                                        ;
                foreach(Match row in rows) expected.Remove(int.Parse(row.Groups[1].Value,Inv))                                                                                         ;
                Demand(rows.Count==12 && expected.Count==0,
                    "the 12 proton solver rows are incomplete after live substitution")                                                                                                ;
                return traceBlock                                                                                                                                                      ;
            })                                                                                                                                                                         ;
            Demand(!result.Contains("[[OSP:"),"unresolved proton calculator output")                                                                                                   ;
            return result                                                                                                                                                              ;
        })                                                                                                                                                                             ;
    }
    private static readonly HashSet<int> OriginalProtonExplicitPlusIdentifiers = new HashSet<int> {1}                                                                                  ;
    private static readonly Dictionary<int,string> OriginalProtonNumberIdentifiers=
        new Dictionary<int,string> {
            {1,"upper_r"},
            {2,"bis37_f"},
            {3,"coarse4_f"},
            {4,"lower_r"},
            {5,"bis9_f"},
            {6,"bis7_f"},
            {7,"bis6_f"},
            {8,"bis3_f"},
            {9,"bis0_f"},
            {10,"bis5_f"},
            {11,"zero"},
            {12,"bis33_f"},
            {13,"bis9_w"},
            {14,"bis8_w"},
            {15,"bis7_w"},
            {16,"bis6_w"},
            {17,"bis5_w"},
            {18,"bis4_w"},
            {19,"diffUpper"},
            {20,"bis3_w"},
            {21,"bis2_w"},
            {22,"bis1_w"},
            {23,"diffLower"},
            {24,"bis0_w"},
            {25,"bis8_f"},
            {26,"lower_r2"},
            {27,"lower_delta"},
            {28,"kmin"},
            {29,"upper_delta"},
            {30,"upper_delta"},
            {31,"coarse1_c"},
            {32,"upper_r2"},
            {33,"coarse5_f"},
            {34,"coarse2_c"},
            {35,"kband_lo"},
            {36,"kband_lo"},
            {37,"k2"},
            {38,"lower_eps"},
            {39,"bis0_k"},
            {40,"bis3_k"},
            {41,"bis5_k"},
            {42,"bis6_k"},
            {43,"bis7_k"},
            {44,"bis9_k"},
            {45,"bis36_k"},
            {46,"bis38_k"},
            {47,"bis33_k"},
            {48,"lower_k"},
            {49,"bis8_k"},
            {50,"bis4_k"},
            {51,"bis2_k"},
            {52,"bis1_k"},
            {53,"kband_hi"},
            {54,"kband_hi"},
            {55,"coarse4_k"},
            {56,"upper_eps"},
            {57,"upper_eps"},
            {58,"k3"},
            {59,"upper_k"},
            {60,"upper_k"},
            {61,"upper_k"},
            {62,"coarse3_f"},
            {63,"coarse3_c"},
            {64,"coarse5_k"},
            {65,"upper_alpha"},
            {66,"upper_alpha"},
            {67,"coarse5_c"},
            {68,"coarse3_k"},
            {69,"upper_cdev"},
            {70,"upper_cdev"},
            {71,"upper_cdev"},
            {72,"coarse4_c"},
            {73,"upper_r"},
            {74,"lower_alpha"},
            {75,"lower_cdev"},
            {76,"lower_cdev"},
            {77,"coarse2_f"},
            {78,"lower_D"},
            {79,"lower_D"},
            {80,"coarse2_k"},
            {81,"upper_D"},
            {82,"upper_D"},
            {83,"upper_D"},
            {84,"lmin"},
            {85,"lmin"},
            {86,"coarse1_f"},
            {87,"coarse1_k"},
            {88,"LLlo"},
            {89,"LLlo"},
            {90,"bis1_l"},
            {91,"bis2_l"},
            {92,"bis4_l"},
            {93,"bis8_l"},
            {94,"bis37_l"},
            {95,"bis37_l"},
            {96,"lower_lambda_"},
            {97,"bis9_l"},
            {98,"bis7_l"},
            {99,"bis6_l"},
            {100,"bis5_l"},
            {101,"bis3_l"},
            {102,"bis0_l"},
            {103,"LLhi"},
            {104,"LLhi"},
            {105,"bis4_f"},
            {106,"lambda0"},
            {107,"lambda0"},
            {108,"ULlo"},
            {109,"ULlo"},
            {110,"upper_lambda_"},
            {111,"upper_lambda_"},
            {112,"upper_lambda_"},
            {113,"upper_lambda_"},
            {114,"ULhi"},
            {115,"ULhi"},
            {116,"upper_C"},
            {117,"upper_C"},
            {118,"upper_C"},
            {119,"CBand_lo"},
            {120,"lower_C"},
            {121,"lower_C"},
            {122,"CBand_hi"},
            {123,"lmax"},
            {124,"lmax"},
            {125,"lmax"},
            {126,"lmax"},
            {127,"EMax"},
            {128,"EMax"},
            {129,"EMax"},
            {130,"bis2_f"},
            {131,"M0"},
            {132,"M0"},
            {133,"upper_EIn"},
            {134,"upper_EIn"},
            {135,"upper_EIn"},
            {136,"NDS"},
            {137,"P2"},
            {138,"EinMin"},
            {139,"lower_EIn"},
            {140,"lower_EIn"},
            {141,"EinMax"},
            {142,"NDM"},
            {143,"NDM"},
            {144,"pi"},
            {145,"deltaE"},
            {146,"EoutMin"},
            {147,"bis1_f"},
            {148,"lower_EOut"},
            {149,"lower_EOut"},
            {150,"upper_phi"},
            {151,"lower_phi"},
            {152,"EMin"},
            {153,"EMin"},
            {154,"EMin"},
            {155,"upper_EOut"},
            {156,"upper_EOut"},
            {157,"upper_EOut"},
            {158,"EoutMax"},
            {159,"midE"},
            {160,"midE"},
            {161,"upper_ETot"},
            {162,"mass"},
            {163,"mass"},
            {164,"mass"},
            {165,"mass"},
        }                                                                                                                                                                              ;


    
    
    
    private static string TokeniseExactMasterProton(string source) {
        return Between(source,"\\section*{Calculate the proton}","% OS_LIVE_RECORD 2/55",block=>{
            var lines        = block.Split('\n')                                                                                                                                       ;
            string[] entries = protonHolotypeEntry.Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries)                                                                     ;
            Demand(entries.Length==238,"incomplete exact-master proton numerical map")                                                                                                 ;
            
            
            for(int j=entries.Length-1;j>=0;j--) {
                var f = entries[j].Split('|')                                                                                                                                          ;
                Demand(f.Length==5,"invalid proton placement metadata")                                                                                                                ;
                
                
                int line=int.Parse(f[0],Inv)-1,at=int.Parse(f[1],Inv)                                                                                                                  ;
                int id=int.Parse(f[3],Inv),digits=int.Parse(f[4],Inv)                                                                                                                  ;
                string old = f[2]                                                                                                                                                      ;
                Demand(line>=0&&line<lines.Length,"proton line index changed")                                                                                                         ;
                Demand(at>=0&&at+old.Length<=lines[line].Length &&
                    string.CompareOrdinal(lines[line],at,old,0,old.Length)==0,
                    "the exact master proton wording/numbers changed at line "+line)                                                                                                   ;
                lines[line]=lines[line].Substring(0,at)+"[[OSP:"+id.ToString("D3",Inv)+":"+digits.ToString(Inv)+"]]"+lines[line].Substring(at+old.Length)                              ;
            }
            return string.Join("\n",lines)                                                                                                                                             ;
        })                                                                                                                                                                             ;
    }
    private const string protonHolotypeEntry = @"10|38|0.842252213355|113|12
10|66|0.621368231955|94|12
14|60|737.05892327|153|8
14|73|1078.66696956|128|8
15|48|183.043713915|135|9
15|86|755.228374085|155|9
15|124|938.272088|162|6
51|12|0.614443658016|89|12
51|27|0.633043724223|103|12
51|56|0.818146180059|109|12
51|71|0.856956875701|114|12
52|7|737.05892327|153|8
52|20|1078.66696956|128|8
268|3|27.415567780803777|143|15
270|3|173110.87543059382|131|11
334|32|0.05271991390330270|36|17
334|54|0.05530591249241260|53|17
335|22|0.94619565060552700|119|17
335|44|0.94864567774101600|122|17
336|32|0.61444365801574600|88|17
336|54|0.63304372422329300|104|17
337|32|0.8181461800586910|108|16
337|53|0.85695687570121100|115|17
338|46|246.50107614590300|138|14
338|67|253.30710786582300|141|14
339|48|490.5578471286160|146|13
339|68|825.35986169300200|158|14
340|22|737.0589232745190|154|13
340|42|1078.666969558820|127|12
343|25|907.8629464166720|159|13
356|154|0.84225221335459900|111|17
359|54|0.19112450306483200|73|17
360|18|0.1682042907056980|70|16
361|46|0.06482125908358600|59|17
362|23|0.93723497064430400|118|17
363|20|0.06276502935569550|56|17
364|17|0.25052949797518000|82|17
365|8|0.11375864889185000|65|17
366|23|0.03066730268564610|30|17
367|17|183.04371391485400|134|14
368|18|755.22837408511400|156|14
369|18|938.2720879999680|161|13
370|88|1.0000000000000000|126|16
373|76|0.62136823195501600|96|17
378|12|0.41421356|84|8
378|23|1.00000000|123|8
379|11|0.70710678|106|8
380|26|0.842252213|110|9
384|11|0.0527199139|35|10
384|24|0.0553059125|54|10
385|26|737.058923|152|6
385|37|1078.666970|129|6
387|34|938.272088000|165|9
391|4|0.5000000000|87|10
391|19|0.0336961478|31|10
391|34|0.4623359940|86|10
391|49|1.0000000000|124|10
392|4|0.2500000000|80|10
392|19|0.0524851725|34|10
392|34|0.2107167310|77|10
392|49|0.5000000000|87|10
393|4|0.1250000000|68|10
393|19|0.0926360044|63|10
393|34|0.0798899950|62|10
393|49|0.2500000000|80|10
394|4|0.0625000000|55|10
394|19|0.1740469452|72|10
394|34|-0.0043209148|3|10
394|50|0.1250000000|68|10
395|4|0.0937500000|64|10
395|19|0.1197145255|67|10
395|34|0.0428898567|33|10
395|49|0.0625000000|55|10
397|67|0.064821259084|61|12
411|14|0.842252213355|113|12
423|14|0.707106781187|107|12
424|19|0.414213562373|85|12
425|19|1.00000000000|125|11
426|9|27.4155677808|142|10
427|9|197.392088022|136|9
428|18|0.0277777777778|28|13
440|8|0.842252213355|113|12
440|23|0.707106781187|107|12
440|39|0.707106781187|107|12
441|2|+0.191124503065|1|12
445|19|0.0365285756718|32|13
459|31|0.0365285756718|32|13
463|7|0.0648212590836|60|13
464|31|0.16820429071|71|11
468|17|0.16820429071|71|11
478|28|0.0648212590836|60|13
482|30|7.34004403515|150|11
492|3|0.937234970644|117|12
493|8|0.0627650293557|57|13
494|3|0.250529497975|81|12
505|7|3.14159265359|144|11
506|12|0.0646513639651|58|13
507|14|0.00016989511853|19|14
516|1|0.0306673026856|29|13
522|1|0.1137586488919|66|13
532|9|27.4155677808|142|10
532|24|0.842252213355|113|12
532|40|0.937234970644|117|12
533|2|183.043713915|135|9
538|16|183.043713915|135|9
544|1|173110.875431|132|6
552|23|755.228374085|155|9
555|17|755.228374085|155|9
561|1|938.27208800|164|8
569|2|183.043713915|135|9
569|16|755.228374085|155|9
570|2|938.27208800|164|8
577|1|1.00000000000|125|11
582|14|0.621368231955|94|12
594|14|0.707106781187|107|12
595|19|0.414213562373|85|12
596|19|1.00000000000|125|11
597|9|27.4155677808|142|10
598|9|197.392088022|136|9
599|18|0.0277777777778|28|13
611|8|0.621368231955|94|12
611|23|0.707106781187|107|12
611|39|0.707106781187|107|12
612|2|-0.121252619141|4|12
616|19|0.0147021976487|26|13
630|31|0.0147021976487|26|13
634|7|0.0542501969817|45|13
635|31|0.19886678791|76|11
639|17|0.19886678791|76|11
649|28|0.0542501969817|45|13
653|30|7.53270218705|151|11
663|3|0.947195091500|121|12
664|8|0.0528049085002|38|13
665|3|0.229793186366|78|12
676|7|2.09439510239|137|11
677|12|0.0527876176298|37|13
678|14|0.00146257935193|23|14
687|1|0.0167308580019|27|13
693|1|0.1930246420910|74|13
703|9|27.4155677808|142|10
703|24|0.621368231955|94|12
703|40|0.947195091500|121|12
704|2|250.748814283|140|9
709|16|250.748814283|140|9
715|1|173110.875431|132|6
723|23|687.523273716|148|9
726|17|687.523273716|148|9
732|1|938.27208800|164|8
740|2|250.748814283|140|9
740|16|687.523273716|148|9
741|2|938.27208800|164|8
748|1|1.00000000000|125|11
763|46|938.27208800|164|8
764|44|938.27208800|164|8
778|4|0.05401291319786|39|14
778|23|0.6230365621434|102|13
778|41|-31.387769820|9|9
778|57|0.002585998589|24|12
779|4|0.05465941284514|52|14
779|23|0.6185927616522|90|13
779|41|54.278402024|147|9
779|56|0.001292999295|22|12
780|4|0.05433616302150|51|14
780|23|0.6207747912267|91|13
780|41|11.387230622|130|9
780|56|0.000646499647|21|12
781|4|0.05417453810968|40|14
781|23|0.6218952836155|101|13
781|41|-10.015064343|8|9
781|57|0.000323249824|20|12
782|4|0.05425535056559|50|14
782|23|0.6213324946555|92|13
782|41|0.682421006|105|9
782|55|0.000161624912|18|12
783|4|0.05421494433763|41|14
783|23|0.6216132466598|100|13
783|41|-4.667241616|10|9
783|56|0.000080812456|17|12
784|4|0.05423514745161|42|14
784|23|0.6214727108961|99|13
784|41|-1.992639731|7|9
784|56|0.000040406228|16|12
785|4|0.05424524900860|43|14
785|23|0.6214025629417|98|13
785|41|-0.655166649|6|9
785|56|0.000020203114|15|12
786|4|0.05425029978709|49|14
786|23|0.6213675188533|93|13
786|41|0.013612865|25|9
786|55|0.000010101557|14|12
787|4|0.05424777439785|44|14
787|23|0.6213850384096|97|13
787|41|-0.320780471|5|9
787|56|0.000005050778|13|12
788|5|0.05425019698173|47|14
788|24|0.6213682319550|95|13
788|42|0.000000001|12|9
788|56|0.000000000000|11|12
789|5|0.05425019698172|46|14
789|24|0.6213682319550|95|13
789|42|-0.000000001|2|9
789|57|0.000000000000|11|12
796|20|0.621368231955|94|12
797|43|938.27208800|164|8
806|14|0.8422522133546|112|13
806|32|0.6213682319550|95|13
807|21|+0.191124503065|1|12
807|39|-0.121252619141|4|12
808|21|0.1682042907|69|10
808|36|0.1988667879|75|10
809|11|0.064821259084|61|12
809|28|0.054250196982|48|12
811|6|0.93723497064|116|11
811|22|0.94719509150|120|11
812|6|0.25052949798|83|11
812|22|0.22979318637|79|11
813|26|183.04371391|133|8
813|41|250.74881428|139|8
814|27|755.22837409|157|8
814|42|687.52327372|149|8
815|27|938.2720880|163|7
815|41|938.2720880|163|7
823|23|737.05892327|153|8
823|38|1078.66696956|128|8
824|25|341.608046284|145|9
825|32|907.86294642|160|8
826|40|938.27208800|164|8
829|73|0.621368231955|94|12
829|124|938.27208800|164|8
910|34|0.614443658016|89|12
910|49|0.633043724223|103|12
911|34|0.818146180059|109|12
911|49|0.856956875701|114|12
912|29|737.05892327|153|8
912|42|1078.66696956|128|8
913|21|0.842252213355|113|12
914|26|0.621368231955|94|12
915|25|938.27208800|164|8"                                                                                                                                                             ;

    public static string Refresh(string master, List<OmnisyndeticBaryonCalculator.AtlasAuditRecord> observed) {
        Demand(master!=null&&observed!=null,"missing master or audit catalogue")                                                                                                       ;
        Demand(observed.Count==47,"47 principal observed records are required")                                                                                                        ;
        foreach(var o in observed) Demand(double.IsFinite(o.ObservedMassMeV),"unmeasured record in required 47: "+o.Name)                                                              ;
        string s = RemoveArchivedCurveSamples(TokeniseExactMasterProton(master))                                                                                                       ;
        s        = RefreshSharedScalars(s)                                                                                                                                             ;
        s        = RefreshSectorGraphs(s,observed)                                                                                                                                     ;
        s        = RefreshBands(s)                                                                                                                                                     ;
        s        = Refresh125Summary(s)                                                                                                                                                ;
        s        = Refresh125Cards(s)                                                                                                                                                  ;
        s        = Refresh29Intervals(s)                                                                                                                                               ;
        s        = RefreshCentres(s)                                                                                                                                                   ;
        s        = Refresh32Boundaries(s)                                                                                                                                              ;
        s        = RefreshCrossings(s)                                                                                                                                                 ;
        s        = Refresh47Containment(s,observed)                                                                                                                                    ;
        s        = Refresh47Reverse(s,observed)                                                                                                                                        ;
        s        = RefreshProtonRecordHeader(s,observed)                                                                                                                               ;
        s        = RefreshProton(s,observed)                                                                                                                                           ;
        Demand(Regex.Matches(s,@"\\cardhead\{\d{3}\}").Count==125,"truncated WDV calculations")                                                                                        ;
        return s                                                                                                                                                                       ;
    }
}
