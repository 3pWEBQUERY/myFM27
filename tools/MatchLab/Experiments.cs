using FootballLegacy.Simulation;
using System.Globalization;

namespace FootballLegacy.MatchLab;

public static class Experiments
{
    private static readonly string[] Instructions =
        { "Mentality", "Tempo", "Width", "Passing", "Risk", "Press", "Line", "Tackling", "TimeWasting" };

    public static (Effect[] Attributes, Effect[] Instructions) Effects(MatchFactory factory,int trials)
    {
        if(trials<100) throw new ArgumentOutOfRangeException(nameof(trials));
        var rules=WorldRules.LoadDirectory(LabRunner.DirectoryName);
        Effect Read(string name,bool instruction)
        {
            var attr=instruction?default:Enum.Parse<PlayerAttribute>(name);
            var effect=instruction?DecisionProbes.Measure(factory,name,trials)
                :BallProbes.Supports(attr)?BallProbes.Measure(rules,name,trials)
                :MotionProbes.Supports(attr)?MotionProbes.Measure(rules,name,trials)
                :DecisionProbes.Measure(factory,name,trials);
            return new Effect(name,trials,effect.Change,effect.UnrelatedChange);
        }
        return (Enum.GetNames<PlayerAttribute>().Select(a=>Read(a,false)).ToArray(),
            Instructions.Select(i=>Read(i,true)).ToArray());
    }

    public static void Probe(MatchFactory factory,int trials)
    {
        var effects=Effects(factory,trials);
        Console.WriteLine("Gruppe | Merkmal | Messpaare | gerichtete Änderung | Kontrollabweichung");
        foreach(var group in new[]{("Attribut",effects.Attributes),("Anweisung",effects.Instructions)})
        {
            foreach(var e in group.Item2)
                Console.WriteLine(FormattableString.Invariant($"{group.Item1} | {e.Name} | {e.Trials} | {e.Change:F6} | {e.UnrelatedChange:F6}"));
            Console.WriteLine($"{group.Item1} · {group.Item2.Count(e=>e.Change>0 && e.UnrelatedChange==0)}/{group.Item2.Length} wirksam und Kontrolle unverändert");
        }
    }

    // Die Suche verwendet gleich starke Startelfen, neutralen Platz und feste
    // Anweisungen. Im Rückspiel wechselt der Kandidat die Seite.
    public static Evidence Measure(MatchFactory factory,ulong seed,int trials,int threads,string runSha256)
    {
        var effects=Effects(factory,trials);
        var strategies=new List<Strategy>();
        int[] values={25,50,75};
        for(int formation=0;formation<3;formation++)
        {
            var opponents=Enumerable.Range(1,factory.ClubCount).ToLookup(id=>factory.Strength(id));
            var pairs=Enumerable.Range(1,factory.ClubCount).SelectMany(team=>
                opponents[factory.Strength(team,formation)].Where(other=>other!=team).Select(other=>(team,other))).ToArray();
            if(pairs.Length==0) throw new InvalidDataException("Keine gleich starken Testpaare.");
            foreach(int mentality in values)
            foreach(int press in values)
            {
                var plan=new TeamPlan {Formation=formation,Mentality=mentality,Press=press};
                int wins=0;
                Parallel.For(0,trials,new ParallelOptions {MaxDegreeOfParallelism=threads},i=>
                {
                    var pair=pairs[(i/2)%pairs.Length];
                    bool home=(i%2)==0;
                    var setup=new MatchSetup(checked(seed+(ulong)i),home?pair.team:pair.other,home?pair.other:pair.team)
                        {Neutral=true,HomeCoach=false,AwayCoach=false};
                    if(home) setup.Home=plan; else setup.Away=plan;
                    var result=factory.Create(setup).Run(true);
                    if(home?result.Home.Goals>result.Away.Goals:result.Away.Goals>result.Home.Goals)
                        Interlocked.Increment(ref wins);
                });
                string name=string.Create(CultureInfo.InvariantCulture,$"{formation}/{mentality}/{press}");
                strategies.Add(new Strategy(name,trials,wins));
                Console.WriteLine($"Taktik {name} · {wins}/{trials} Siege");
            }
        }
        return new Evidence(runSha256,effects.Attributes,effects.Instructions,strategies.ToArray(),
            Pressing: PressingProbe.Measure(factory, seed, trials, threads));
    }
}
