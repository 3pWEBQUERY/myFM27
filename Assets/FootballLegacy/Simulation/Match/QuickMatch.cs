using System;
using System.Collections.Generic;

namespace FootballLegacy.Simulation.Match
{
    // Rechenkern der Schnellsimulation nach V13. Die Partie läuft als Folge von Angriffsphasen: Jede Phase gehört
    // einer Mannschaft und endet mit Ballverlust, Foul, Abseits, Ecke oder Schuss. Ein Endstand wird nie gezogen,
    // ein Tor entsteht nur aus einem Schuss. Alle Wahrscheinlichkeiten folgen aus Aufstellung, Attributen,
    // Anweisungen, Ermüdung und Heimrecht. Beide Mannschaften führt derselbe Trainer nach den Regeln aus Tactics.txt,
    // gleichgültig, wer sie im Spiel führt. Gerechnet wird ganzzahlig mit dem Zufallsgenerator der Simulation.
    public static class QuickMatch
    {
        public static MatchResult Play(MatchRules rules, MatchInput input)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (input.Commands.Count > 0)
                throw new ArgumentException("Die Schnellsimulation kennt keine Eingriffe von der Seitenlinie.", nameof(input));
            return new QuickRun(rules, input).Play();
        }
    }

    internal enum QuickShot : byte { Open, SetPiece, FreeKick, Penalty }

    internal sealed class QuickMan
    {
        internal MatchSquadPlayer Source;
        internal int Index, Slot = -1, Suit = 1000, Energy, Yellows, Entered = -1, Left = -1;
        internal Position Pos;
        // Fähigkeiten als Mittel der zugehörigen Attribute mal 100.
        internal int Build, Threat, Stop, Finish, Long, Head, Keeper, Penalty, PenaltySave, FreeKick, Aggression, Drain;
        internal RatingInput Input;
        internal MatchPlayerResult Result;
    }

    internal sealed class QuickTeam
    {
        internal int Index, Goals, Shots, OnTarget, XgMillis, Phases, Fouls, Corners, Offsides, Subs, Windows, CoachShift, ShootoutGoals;
        internal MatchSide Side;
        internal TeamInstructions Chosen, Ins;
        internal QuickMan[] Men;
        internal readonly QuickMan[] At = new QuickMan[FormationShape.Slots];
        // Wirksame Stärken der Mannschaft in dieser Minute, Mittel der Attribute mal 100.
        internal int Build, Threat, Stop, Keeper, Aggression;
    }

    internal sealed class QuickRun
    {
        private const int Slots = FormationShape.Slots, Million = 1_000_000;
        private readonly MatchRules rules;
        private readonly TacticRules tactics;
        private readonly MatchInput input;
        private readonly SimulationRandom rng;
        private readonly int[] v;
        private readonly QuickTeam[] teams = new QuickTeam[2];
        private readonly List<MatchGoal> goals = new List<MatchGoal>();
        private readonly List<MatchCard> cards = new List<MatchCard>();
        private readonly List<MatchSubstitution> substitutions = new List<MatchSubstitution>();
        private readonly int[] weight = new int[Slots];
        private int period, elapsed;

        internal QuickRun(MatchRules rules, MatchInput input)
        {
            (this.rules, tactics, this.input, v) = (rules, rules.Tactics, input, rules.V);
            rng = new SimulationRandom(input.Seed);
            for (int side = 0; side < 2; side++)
            {
                var source = side == 0 ? input.Home : input.Away;
                var team = teams[side] = new QuickTeam { Index = side, Side = source, Chosen = source.Instructions, Ins = source.Instructions };
                team.Men = new QuickMan[source.Squad.Count];
                for (int i = 0; i < team.Men.Length; i++)
                {
                    var man = team.Men[i] = Man(source.Squad[i], i);
                    if (i < Slots) Enter(team, man, i, 0);
                }
            }
            // Anreise der Gäste (ME-63) wie in der Vollsimulation: Ein Teil des Ausdauerspeichers fehlt von Beginn an.
            int travel = Math.Min(input.TravelKm, V(P.TravelCap)) * V(P.TravelCost) / 100;
            foreach (var man in teams[1].Men) man.Energy = Math.Max(0, man.Energy - travel);
        }

        private int V(P parameter) => v[(int)parameter];

        private QuickMan Man(MatchSquadPlayer player, int index)
        {
            var profile = player.Profile;
            int S(PlayerAttribute attribute) => profile.HasAttribute(attribute) ? profile.Attribute(attribute) : rules.MissingSkill;
            var man = new QuickMan
            {
                Source = player, Index = index,
                Build = (2 * S(PlayerAttribute.Passing) + S(PlayerAttribute.FirstTouch) + S(PlayerAttribute.Technique) + S(PlayerAttribute.Vision)
                    + S(PlayerAttribute.Decisions) + S(PlayerAttribute.Teamwork)) * 100 / 7,
                Threat = (2 * S(PlayerAttribute.OffTheBall) + S(PlayerAttribute.Dribbling) + S(PlayerAttribute.Pace) + S(PlayerAttribute.Acceleration)
                    + S(PlayerAttribute.Flair) + S(PlayerAttribute.Anticipation) + S(PlayerAttribute.Crossing)) * 100 / 8,
                Stop = (2 * S(PlayerAttribute.Tackling) + 2 * S(PlayerAttribute.Marking) + 2 * S(PlayerAttribute.Positioning) + S(PlayerAttribute.Anticipation)
                    + S(PlayerAttribute.Strength) + S(PlayerAttribute.Concentration) + S(PlayerAttribute.Pace) + S(PlayerAttribute.WorkRate)) * 100 / 11,
                Finish = (3 * S(PlayerAttribute.Finishing) + S(PlayerAttribute.Composure) + S(PlayerAttribute.Technique)) * 100 / 5,
                Long = (2 * S(PlayerAttribute.LongShots) + S(PlayerAttribute.Technique) + S(PlayerAttribute.Finishing)) * 100 / 4,
                Head = (2 * S(PlayerAttribute.Heading) + S(PlayerAttribute.Jumping) + S(PlayerAttribute.Bravery)) * 100 / 4,
                Keeper = (3 * S(PlayerAttribute.Reflexes) + 2 * S(PlayerAttribute.Handling) + 2 * S(PlayerAttribute.GoalPositioning)
                    + S(PlayerAttribute.OneOnOnes) + S(PlayerAttribute.CommandOfArea) + S(PlayerAttribute.Anticipation)) * 100 / 10,
                Penalty = (2 * S(PlayerAttribute.Penalties) + S(PlayerAttribute.Composure)) * 100 / 3,
                PenaltySave = (S(PlayerAttribute.SavingPenalties) + S(PlayerAttribute.Reflexes)) * 100 / 2,
                FreeKick = (2 * S(PlayerAttribute.FreeKicks) + S(PlayerAttribute.Technique)) * 100 / 3,
                Aggression = S(PlayerAttribute.Aggression) * 100,
                Drain = Math.Max(0, rules.QuickDrain[0] - rules.QuickDrain[1] * S(PlayerAttribute.Stamina)),
                // Ausdauerspeicher zu Beginn wie in der Vollsimulation, hier in Millionsteln.
                Energy = Math.Clamp(profile.Condition * 10 - profile.AccumulatedFatigue * 2, 100, 1000) * 1000,
                Result = new MatchPlayerResult { PersonId = player.PersonId, Started = index < Slots, Keeper = profile.PrimaryPosition == Position.Goalkeeper }
            };
            man.Input.Position = profile.PrimaryPosition;
            return man;
        }

        private void Enter(QuickTeam team, QuickMan man, int slot, int minute)
        {
            (man.Slot, man.Pos, man.Entered) = (slot, team.Side.Formation.Positions[slot], minute);
            man.Suit = tactics.Suitability(man.Source.Profile.Suitability(man.Pos));
            man.Result.Played = true;
            team.At[slot] = man;
        }

        private void Leave(QuickTeam team, QuickMan man, int minute)
        {
            team.At[man.Slot] = null;
            (man.Slot, man.Left) = (-1, minute);
        }

        internal MatchResult Play()
        {
            for (period = 1; period <= 2; period++) PlayPeriod(Pitch.HalfMinutes);
            int regularHome = teams[0].Goals, regularAway = teams[1].Goals;
            bool extraTime = input.NeedsWinner && regularHome == regularAway, shootout = false;
            if (extraTime)
            {
                for (period = 3; period <= 4; period++) PlayPeriod(Pitch.ExtraHalfMinutes);
                shootout = teams[0].Goals == teams[1].Goals;
                if (shootout) Shootout();
            }
            return Result(regularHome, regularAway, extraTime, shootout);
        }

        private static int Offset(int period) => period <= 1 ? 0 : period == 2 ? 45 : period == 3 ? 90 : 105;

        private void PlayPeriod(int minutes)
        {
            if (period > 1)
            {
                // Pause: Die Spieler erholen sich wie in der Vollsimulation.
                int rest = (period == 2 ? rules.HalfTimeRecovery : rules.HalfTimeRecovery / 4) * 1000;
                foreach (var team in teams)
                    foreach (var man in team.At)
                        if (man != null) man.Energy = Math.Min(Million, man.Energy + rest);
            }
            for (int m = 0; m < minutes; m++)
            {
                elapsed = Offset(period) + m;
                Coach(teams[0]);
                Coach(teams[1]);
                Rate(teams[0]);
                Rate(teams[1]);
                for (int phase = V(P.QuickPhases); phase > 0; phase--) Phase();
                foreach (var team in teams)
                {
                    int effort = 1000 + rules.QuickPressDrain[team.Ins[Instruction.PressIntensity]] + rules.QuickTempoDrain[team.Ins[Instruction.Tempo]];
                    foreach (var man in team.At)
                        if (man != null) man.Energy = Math.Max(0, man.Energy - man.Drain * effort / 1000);
                }
            }
        }

        // Derselbe Trainer wie in der Vollsimulation: Mentalität nach Spielstand und Minute, müde Spieler positionsgetreu ersetzen.
        private void Coach(QuickTeam team)
        {
            int difference = team.Goals - teams[1 - team.Index].Goals;
            int shift = difference < 0 ? (elapsed >= tactics.ChaseHarderFromMinute ? 2 : elapsed >= tactics.ChaseFromMinute ? 1 : 0)
                : difference > 0 && elapsed >= tactics.ProtectFromMinute ? -1 : 0;
            if (shift != team.CoachShift)
            {
                team.CoachShift = shift;
                team.Ins = team.Chosen.With(Instruction.Mentality, Math.Clamp(team.Chosen[Instruction.Mentality] + shift, 0, 4))
                    .With(Instruction.TimeWasting, shift < 0 ? 1 : team.Chosen[Instruction.TimeWasting]);
            }
            if (elapsed < tactics.TiredFromMinute) return;
            int subs = tactics.Substitutions + (period >= 3 ? tactics.ExtraTimeSubstitutions : 0) - team.Subs;
            int windows = tactics.Windows + (period >= 3 ? tactics.ExtraTimeWindows : 0) - team.Windows;
            if (subs <= 0 || windows <= 0) return;
            bool changed = false;
            for (int n = 0; n < subs; n++)
            {
                // Der müdeste Feldspieler, für den ein Ersatz mit derselben Hauptposition bereitsteht.
                QuickMan worst = null, replacement = null;
                int worstEnergy = tactics.TiredBelowPermille * 1000;
                for (int slot = 1; slot < Slots; slot++)
                {
                    var man = team.At[slot];
                    if (man == null || man.Energy >= worstEnergy) continue;
                    QuickMan best = null;
                    foreach (var candidate in team.Men)
                        if (candidate.Entered < 0 && candidate.Source.Profile.PrimaryPosition == man.Pos
                            && (best == null || candidate.Source.Profile.Ability > best.Source.Profile.Ability)) best = candidate;
                    if (best != null) (worst, worstEnergy, replacement) = (man, man.Energy, best);
                }
                if (worst == null) break;
                int slotOfWorst = worst.Slot;
                Leave(team, worst, elapsed);
                Enter(team, replacement, slotOfWorst, elapsed);
                substitutions.Add(new MatchSubstitution(team.Index, elapsed + 1, 0, worst.Result.PersonId, replacement.Result.PersonId));
                team.Subs++;
                changed = true;
            }
            if (changed) team.Windows++;
        }

        // Stärken der Mannschaft aus den elf Plätzen. Ein leerer Platz nach einem Platzverweis zählt null.
        private void Rate(QuickTeam team)
        {
            long build = 0, threat = 0, stop = 0, aggression = 0, foulWeight = 0;
            for (int slot = 0; slot < Slots; slot++)
            {
                var man = team.At[slot];
                if (man == null) continue;
                int pos = (int)man.Pos, form = man.Suit * (1000 - (int)((long)V(P.QuickTired) * (Million - man.Energy) / Million)) / 1000;
                build += (long)rules.QuickBuildWeight[pos] * man.Build * form;
                threat += (long)rules.QuickThreatWeight[pos] * man.Threat * form;
                stop += (long)rules.QuickStopWeight[pos] * man.Stop * form;
                aggression += rules.QuickFoulWeight[pos] * man.Aggression;
                foulWeight += rules.QuickFoulWeight[pos];
            }
            var keeper = team.At[0];
            var ins = team.Ins;
            // Heimrecht (ME-63): Zuschauer stärken die Heimelf, der fremde Platz schwächt die Gäste. Einen festen Bonus gibt es nicht.
            int home = team.Index == 0 ? V(P.QuickCrowd) * input.CrowdPermille / 1000 : -V(P.QuickAwayPitch);
            var foe = teams[1 - team.Index].Ins;
            team.Build = (int)(build / rules.QuickBuildSum / 1000) * (1000 + home + rules.QuickTempoBuild[ins[Instruction.Tempo]]
                + rules.QuickPassLengthBuild[ins[Instruction.PassLength]] + rules.QuickPitchBuild[(int)input.Pitch]
                + rules.QuickPressBuild[foe[Instruction.PressIntensity]] + rules.QuickPressHeightBuild[foe[Instruction.PressHeight]]) / 1000;
            team.Threat = (int)(threat / rules.QuickThreatSum / 1000) * (1000 + home + rules.QuickMentalityThreat[ins[Instruction.Mentality]]
                + rules.QuickPassLengthThreat[ins[Instruction.PassLength]]
                + rules.QuickLineThreat[foe[Instruction.DefensiveLine]] + rules.QuickPressHeightThreat[foe[Instruction.PressHeight]]) / 1000;
            team.Stop = (int)(stop / rules.QuickStopSum / 1000) * (1000 + home + rules.QuickMentalityStop[ins[Instruction.Mentality]]
                + rules.QuickHardnessStop[ins[Instruction.TackleHardness]]) / 1000;
            // Steht nach einem Platzverweis kein Torhüter mehr im Tor, hütet es ein Feldspieler.
            team.Keeper = keeper == null ? rules.MissingSkill * 100 : keeper.Keeper * keeper.Suit / 1000;
            team.Aggression = foulWeight == 0 ? 1200 : (int)(aggression / foulWeight);
        }

        private void Phase()
        {
            QuickTeam home = teams[0], away = teams[1];
            // Wer auf Zeit spielt, hält den Ball und lässt einen Teil aller Phasen der Partie verstreichen: Beiden bleibt weniger Zeit.
            int wasteHome = home.Ins[Instruction.TimeWasting] > 0 ? V(P.QuickTimeWasting) : 0;
            int waste = wasteHome + (away.Ins[Instruction.TimeWasting] > 0 ? V(P.QuickTimeWasting) : 0);
            if (waste > 0)
            {
                int roll = rng.NextInt(0, 1000);
                if (roll < waste)
                {
                    (roll < wasteHome ? home : away).Phases++;
                    return;
                }
            }
            int share = Math.Clamp(500 + (home.Build - away.Build) * V(P.QuickPossession) / 1000, 200, 800);
            var team = rng.NextInt(0, 1000) < share ? home : away;
            var foe = teams[1 - team.Index];
            team.Phases++;
            int foul = Scale(V(P.QuickFoul), (foe.Aggression - 1200) * V(P.QuickFoulAggression) / 1000
                + rules.QuickHardnessFoul[foe.Ins[Instruction.TackleHardness]] + rules.QuickPressFoul[foe.Ins[Instruction.PressIntensity]]);
            int ownFoul = Scale(V(P.QuickFoulAttack), (team.Aggression - 1200) * V(P.QuickFoulAggression) / 1000
                + rules.QuickHardnessFoul[team.Ins[Instruction.TackleHardness]]);
            int offside = Scale(V(P.QuickOffside), rules.QuickLineOffside[foe.Ins[Instruction.DefensiveLine]]
                + rules.QuickPassLengthOffside[team.Ins[Instruction.PassLength]]);
            int edge = (team.Build + team.Threat) / 2 - foe.Stop;
            int chance = (int)((long)V(P.QuickChance) * Math.Clamp(1000 + edge * V(P.QuickChanceSlope) / 1000, 250, 3000) / 1000
                * (1000 + rules.QuickTempoChance[team.Ins[Instruction.Tempo]]) / 1000);
            // Ein Abseits beendet einen Angriff, aus dem sonst zum Teil ein Schuss geworden wäre. Weniger Abseits lässt mehr Angriffe laufen.
            chance = Math.Max(0, chance - (int)((long)(offside - V(P.QuickOffside)) * V(P.QuickOffsideCost) / 1000));
            int u = rng.NextInt(0, Million);
            if (u < foul)
            {
                Foul(foe, team, true);
                return;
            }
            if ((u -= foul) < ownFoul)
            {
                Foul(team, foe, false);
                return;
            }
            if ((u -= ownFoul) < offside)
            {
                team.Offsides++;
                return;
            }
            if ((u -= offside) < chance)
            {
                Shot(team, foe, QuickShot.Open, 0);
                return;
            }
            if (u - chance < V(P.QuickCorner)) Corner(team, foe, 0);
        }

        private static int Scale(int value, int permille) => (int)((long)value * Math.Max(100, 1000 + permille) / 1000);

        // Foul der einen Mannschaft an der anderen. Gegen die angreifende Mannschaft folgt daraus ein Freistoss oder Strafstoss.
        private void Foul(QuickTeam team, QuickTeam fouled, bool defending)
        {
            team.Fouls++;
            var man = Pick(team, 0, null);
            if (man == null) return;
            man.Input.Fouls++;
            // Zuschauer verschieben die Schwelle des Schiedsrichters zugunsten der Heimelf.
            int referee = (team.Index == 0 ? -1 : 1) * V(P.QuickCrowdReferee) * input.CrowdPermille / 1000;
            int yellow = Scale(V(P.QuickYellow) * 10, rules.QuickHardnessCard[team.Ins[Instruction.TackleHardness]] + referee);
            int red = Scale(V(P.QuickRed), rules.QuickHardnessCard[team.Ins[Instruction.TackleHardness]] + referee);
            int card = rng.NextInt(0, 10_000);
            if (card < red) Card(team, man, CardKind.Red);
            // Ein verwarnter Spieler hält sich zurück: Die zweite Verwarnung ist seltener als die erste.
            else if (card < red + (man.Yellows > 0 ? yellow * V(P.QuickSecondYellow) / 1000 : yellow))
                Card(team, man, ++man.Yellows >= 2 ? CardKind.SecondYellow : CardKind.Yellow);
            if (!defending) return;
            int kind = rng.NextInt(0, 1000);
            if (kind < V(P.QuickPenalty)) Shot(fouled, team, QuickShot.Penalty, 0);
            else if ((kind -= V(P.QuickPenalty)) < V(P.QuickFreeKickShot)) Shot(fouled, team, QuickShot.FreeKick, 0);
            else if (kind - V(P.QuickFreeKickShot) < V(P.QuickFreeKickCross)) Shot(fouled, team, QuickShot.SetPiece, 0);
        }

        private void Card(QuickTeam team, QuickMan man, CardKind kind)
        {
            cards.Add(new MatchCard(team.Index, elapsed + 1, 0, man.Result.PersonId, kind));
            if (kind != CardKind.Red) man.Result.YellowCards++;
            if (kind == CardKind.Yellow) return;
            man.Result.SentOff = true;
            bool keeper = man.Slot == 0;
            Leave(team, man, elapsed);
            // Nach einem Platzverweis des Torhüters geht der Feldspieler vom letzten besetzten Platz ins Tor.
            if (keeper)
                for (int slot = Slots - 1; slot > 0; slot--)
                    if (team.At[slot] != null)
                    {
                        var standIn = team.At[slot];
                        team.At[slot] = null;
                        (standIn.Slot, standIn.Pos) = (0, Position.Goalkeeper);
                        standIn.Suit = tactics.Suitability(standIn.Source.Profile.Suitability(Position.Goalkeeper));
                        team.At[0] = standIn;
                        break;
                    }
            Rate(team);
        }

        private void Corner(QuickTeam team, QuickTeam foe, int depth)
        {
            team.Corners++;
            if (rng.NextInt(0, 1000) < V(P.QuickCornerShot)) Shot(team, foe, QuickShot.SetPiece, depth + 1);
        }

        // Ein Schuss mit Zone und Wert der erwarteten Tore nach V18. Schütze und Torhüter entscheiden über den Ausgang.
        private void Shot(QuickTeam team, QuickTeam foe, QuickShot kind, int depth)
        {
            bool header = false;
            int xg, skill, keeper = foe.Keeper, blocked = V(P.QuickBlocked), saved = V(P.QuickSaved);
            QuickMan shooter;
            if (kind == QuickShot.Penalty)
            {
                shooter = Best(team, 1);
                if (shooter == null) return;
                (xg, skill, blocked, saved) = (rules.Xg[8], shooter.Penalty, 0, V(P.QuickPenaltySaved));
                var goalkeeper = foe.At[0];
                if (goalkeeper != null) keeper = (keeper + goalkeeper.PenaltySave) / 2;
            }
            else if (kind == QuickShot.FreeKick)
            {
                shooter = Best(team, 2);
                if (shooter == null) return;
                (xg, skill, blocked) = (rules.Xg[7], shooter.FreeKick, V(P.QuickFreeKickBlocked));
            }
            else
            {
                int share = kind == QuickShot.SetPiece ? V(P.QuickSetHeader)
                    : Scale(V(P.QuickHeader), rules.QuickWidthHeader[team.Ins[Instruction.Width]] + rules.QuickBuildUpHeader[team.Ins[Instruction.BuildUp]]);
                header = rng.NextInt(0, 1000) < share;
                int[] zones = kind == QuickShot.SetPiece || header ? rules.QuickZoneSet : rules.QuickZoneOpen;
                int zone = 0, roll = rng.NextInt(0, 1000);
                while (zone < 5 && (roll -= zones[zone]) >= 0) zone++;
                // Ein Kopfball fällt im Strafraum.
                if (header && zone > 3) zone = 3;
                shooter = Pick(team, header ? 2 : zone > 3 ? 3 : 1, null);
                if (shooter == null) return;
                xg = header ? rules.Xg[zone] * rules.Xg[6] / 1000 : rules.Xg[zone];
                skill = header ? shooter.Head : zone > 3 ? shooter.Long : shooter.Finish;
                if (header) blocked /= 2;
            }
            team.Shots++;
            team.XgMillis += xg;
            shooter.Result.Shots++;
            int goal = (int)((long)xg * V(P.QuickGoal) * Math.Clamp(1000 + (skill - keeper) * V(P.QuickFinishSlope) / 1000, 300, 2500) / 1000);
            goal = Math.Min(goal, 950_000);
            int u = rng.NextInt(0, Million);
            if (u < goal)
            {
                team.Goals++;
                team.OnTarget++;
                shooter.Result.ShotsOnTarget++;
                shooter.Result.Goals++;
                QuickMan assist = null;
                if (kind <= QuickShot.SetPiece && rng.NextInt(0, 1000) < V(P.QuickAssist)) assist = Pick(team, 4, shooter);
                if (assist != null) assist.Result.Assists++;
                var flags = (header ? GoalKind.Header : 0) | (kind != QuickShot.Open ? GoalKind.SetPiece : 0) | (kind == QuickShot.Penalty ? GoalKind.Penalty : 0);
                goals.Add(new MatchGoal(team.Index, elapsed + 1, 0, shooter.Result.PersonId, assist?.Result.PersonId ?? 0, flags));
                foreach (var man in foe.At)
                    if (man != null) man.Input.Conceded++;
                return;
            }
            u -= goal;
            int rest = Million - goal;
            if (u < (long)rest * saved / 1000)
            {
                team.OnTarget++;
                shooter.Result.ShotsOnTarget++;
                if (foe.At[0] != null) foe.At[0].Input.Saves++;
            }
            else if (u - (long)rest * saved / 1000 >= (long)rest * blocked / 1000) return;
            // Nach einer Parade oder einem geblockten Schuss gibt es zum Teil eine Ecke.
            if (kind != QuickShot.Penalty && depth < 3 && rng.NextInt(0, 1000) < V(P.QuickCornerAfterShot)) Corner(team, foe, depth);
        }

        // Zieht einen Spieler der Mannschaft nach Gewicht. Art 0 Foul, 1 Schuss, 2 Kopfball, 3 Fernschuss, 4 Vorlage.
        private QuickMan Pick(QuickTeam team, int mode, QuickMan except)
        {
            int sum = 0;
            for (int slot = 0; slot < Slots; slot++)
            {
                var man = team.At[slot];
                weight[slot] = 0;
                // Der Torhüter bleibt im Tor: Er schiesst und köpft nicht.
                if (man == null || man == except || slot == 0 && mode >= 1 && mode <= 3) continue;
                int pos = (int)man.Pos;
                weight[slot] = mode switch
                {
                    0 => rules.QuickFoulWeight[pos] * man.Aggression / 100,
                    1 => rules.QuickShootWeight[pos] * man.Finish / 100,
                    // Bei Kopfbällen rücken auch die Verteidiger auf.
                    2 => (rules.QuickShootWeight[pos] + rules.QuickStopWeight[pos] / 2) * man.Head / 100,
                    3 => (rules.QuickShootWeight[pos] + rules.QuickBuildWeight[pos]) * man.Long / 100,
                    _ => rules.QuickAssistWeight[pos] * man.Build / 100
                };
                sum += weight[slot];
            }
            if (sum <= 0) return null;
            int roll = rng.NextInt(0, sum);
            for (int slot = 0; slot < Slots; slot++)
                if ((roll -= weight[slot]) < 0) return team.At[slot];
            return null;
        }

        // Der beste Schütze auf dem Feld. Art 1 Strafstoss, 2 Freistoss.
        private static QuickMan Best(QuickTeam team, int mode)
        {
            QuickMan best = null;
            for (int slot = 1; slot < Slots; slot++)
            {
                var man = team.At[slot];
                if (man != null && (best == null || (mode == 1 ? man.Penalty > best.Penalty : man.FreeKick > best.FreeKick))) best = man;
            }
            return best ?? team.At[0];
        }

        // Elfmeterschiessen: je fünf Schützen im Wechsel, danach paarweise bis zur Entscheidung.
        private void Shootout()
        {
            var order = new List<QuickMan>[2];
            for (int side = 0; side < 2; side++)
            {
                order[side] = new List<QuickMan>();
                foreach (var man in teams[side].At)
                    if (man != null) order[side].Add(man);
                order[side].Sort((a, b) => a.Penalty != b.Penalty ? b.Penalty.CompareTo(a.Penalty) : a.Index.CompareTo(b.Index));
            }
            int first = rng.NextInt(0, 2);
            var kicks = new int[2];
            for (int n = 0; ; n++)
            {
                int side = (first + n) % 2;
                var team = teams[side];
                var foe = teams[1 - side];
                var shooter = order[side][kicks[side] % order[side].Count];
                int keeper = foe.At[0] != null ? (foe.Keeper + foe.At[0].PenaltySave) / 2 : foe.Keeper;
                int goal = (int)((long)rules.Xg[8] * V(P.QuickGoal) * Math.Clamp(1000 + (shooter.Penalty - keeper) * V(P.QuickFinishSlope) / 1000, 300, 2500) / 1000);
                if (rng.NextInt(0, Million) < Math.Min(goal, 950_000)) team.ShootoutGoals++;
                kicks[side]++;
                int ahead = teams[first].ShootoutGoals - teams[1 - first].ShootoutGoals;
                if (kicks[0] <= 5 && kicks[1] <= 5)
                {
                    // Entschieden, sobald der Rückstand mit den verbleibenden Schüssen nicht mehr aufzuholen ist.
                    int leftFirst = 5 - kicks[first], leftSecond = 5 - kicks[1 - first];
                    if (ahead > leftSecond || -ahead > leftFirst) return;
                }
                else if (kicks[0] == kicks[1] && ahead != 0) return;
            }
        }

        private MatchResult Result(int regularHome, int regularAway, bool extraTime, bool shootout)
        {
            int end = extraTime ? 120 : 90, cleanSheet = V(P.CleanSheetMinutes);
            var result = new MatchResult
            {
                FullSimulation = false, Goals = goals.AsReadOnly(), Cards = cards.AsReadOnly(), Substitutions = substitutions.AsReadOnly(),
                RegularHomeGoals = regularHome, RegularAwayGoals = regularAway, ExtraTime = extraTime, Shootout = shootout,
                ShootoutHome = teams[0].ShootoutGoals, ShootoutAway = teams[1].ShootoutGoals
            };
            int phases = teams[0].Phases + teams[1].Phases;
            for (int side = 0; side < 2; side++)
            {
                var team = teams[side];
                int against = teams[1 - side].Goals, outcome = Math.Sign(team.Goals - against);
                var players = new MatchPlayerResult[team.Men.Length];
                for (int i = 0; i < players.Length; i++)
                {
                    var man = team.Men[i];
                    var player = players[i] = man.Result;
                    if (!player.Played) continue;
                    // Wer eingesetzt wurde, hat mindestens eine Minute gespielt.
                    player.Minutes = Math.Max(1, (man.Left >= 0 ? man.Left : end) - man.Entered);
                    ref var rating = ref man.Input;
                    (rating.Minutes, rating.Goals, rating.Assists, rating.ShotsOnTarget, rating.ShotsOff, rating.Yellows, rating.SentOff, rating.Result) =
                        (player.Minutes, player.Goals, player.Assists, player.ShotsOnTarget, player.Shots - player.ShotsOnTarget,
                            player.YellowCards, player.SentOff, outcome);
                    player.RatingTenths = MatchRating.Tenths(rules, rating);
                    if (!player.Keeper) continue;
                    player.GoalsConceded = rating.Conceded;
                    player.CleanSheet = against == 0 && player.Minutes >= cleanSheet;
                }
                var line = new MatchTeamResult
                {
                    TeamId = team.Side.TeamId, Goals = team.Goals, Shots = team.Shots, ShotsOnTarget = team.OnTarget, ExpectedGoalsMillis = team.XgMillis,
                    PossessionPermille = phases == 0 ? 500 : side == 0 ? team.Phases * 1000 / phases : 1000 - teams[0].Phases * 1000 / phases,
                    Fouls = team.Fouls, Corners = team.Corners, Offsides = team.Offsides, Players = Array.AsReadOnly(players)
                };
                if (side == 0) result.Home = line; else result.Away = line;
            }
            return result;
        }
    }
}
