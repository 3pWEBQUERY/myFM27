using System;

namespace FootballLegacy.Simulation.Match
{
    // Zweikämpfe (ME-24 bis ME-26): Tackling mit Zeitpunkt und Winkel, Grätsche, taktisches Foul,
    // Schulterduell und Luftduell. Fouls, Vorteil und Karten gehören zum Regelkern (ME-52, V7).
    public sealed partial class MatchEngine
    {
        private int advantageUntil = -1, advantageTeam, advantageX, advantageY, advantageFouler = -1;
        private CardKind? advantageCard;

        // Zweikampfhärte und Aggressivität bestimmen, ob auch gegrätscht wird.
        private int TackleReach(Actor foe, Actor owner)
        {
            int hardness = TeamOf(foe).Ins[Instruction.TackleHardness];
            bool slide = hardness == 2 || hardness == 1 && foe.Skill(PlayerAttribute.Aggression) >= V(P.SlideAggression);
            return (slide ? V(P.TackleSlide) : V(P.TackleStand)) * (M / 100);
        }

        // Steht zwischen dem Ballführenden und dem Tor kein weiterer Feldspieler?
        internal bool LastMan(Actor foe, Actor owner)
        {
            var team = TeamOf(foe);
            int goalX = -team.Dir * Pitch.HalfLength;
            if (Math.Abs(goalX - owner.X) > V(P.DogsoRange) * M) return false;
            int own = Math.Abs(goalX - owner.X);
            for (int i = team.Index * Slots + 1; i < team.Index * Slots + Slots; i++)
            {
                var mate = Actors[i];
                if (mate == null || mate == foe) continue;
                if (Math.Abs(goalX - mate.X) < own && Math.Abs(mate.Y - owner.Y) < V(P.DogsoWidth) * M) return false;
            }
            return true;
        }

        private bool WantsTackle(Actor foe, Actor owner, int gap)
        {
            var team = TeamOf(foe);
            int hardness = team.Ins[Instruction.TackleHardness];
            int loose = ToBall(owner);
            // Der Verteidiger wartet auf den Moment, in dem der Ball vom Fuss springt.
            // Wer sich zum Angriff entschieden hat, sticht zu. Sonst nur, wenn der Ball frei wird oder auf ihn zukommt.
            int will = foe.CommitUntil > Tick
                ? V(P.TackleWill) + (foe.Skill(PlayerAttribute.Aggression) - 10) * V(P.TackleAggression) + rules.HardnessWill[hardness] : 0;
            // Liegt der Ball näher beim Verteidiger als beim Ballführenden, muss er eingreifen, sonst ist der Gegner vorbei.
            if (gap < loose + V(P.TackleExposed) * (M / 100)) will += V(P.TackleClosing);
            if (gap > V(P.TackleStand) * (M / 100)) will = will * V(P.SlideWill) / 1000;
            // Verwarnte Spieler und Verteidiger im eigenen Strafraum gehen seltener in den Zweikampf.
            if (foe.Yellow > 0) will = will * V(P.BookedWill) / 1000;
            // Von hinten greift ein Verteidiger nur selten an.
            if (Math.Abs(FixedMath.Turn(owner.Facing, FixedMath.Atan2(owner.Y - foe.Y, owner.X - foe.X))) < 10923 && owner.Speed > 1500)
                will = will * V(P.BehindWill) / 1000;
            if (Pitch.InArea(owner.X, owner.Y, -team.Dir)) will = will * V(P.AreaWill) / 1000;
            return Chance(will);
        }

        private void Tackle(Actor foe, Actor owner, int gap)
        {
            var team = TeamOf(foe);
            int hardness = team.Ins[Instruction.TackleHardness];
            bool slide = gap > V(P.TackleStand) * (M / 100);
            int approach = FixedMath.Atan2(owner.Y - foe.Y, owner.X - foe.X);
            // Für die Auswertung: Aktion des Ballführenden, Absicht des Verteidigers und Auslöser des Zweikampfs.
            int doing = (int)owner.Plan | (int)foe.Intent << 4 | (foe.CommitUntil > Tick ? 256 : 0)
                | (gap < ToBall(owner) + V(P.TackleExposed) * (M / 100) ? 512 : 0)
                | (ToBall(owner) > V(P.FootReach) * (M / 100) ? 1024 : 0);
            bool behind = Math.Abs(FixedMath.Turn(owner.Facing, approach)) < 10923 && owner.Speed > 1500;
            bool lastMan = LastMan(foe, owner);
            int tackling = foe.Skill(PlayerAttribute.Tackling);
            int sigma = V(P.TackleSigma) + (20 - tackling) * V(P.TackleSigmaPoint)
                + (owner.Skill(PlayerAttribute.Dribbling) + owner.Skill(PlayerAttribute.Agility) - 20) * V(P.TackleEvade)
                + (20 - foe.Skill(PlayerAttribute.Decisions)) * V(P.TackleTiming)
                + (slide ? V(P.SlideSigma) : 0) + (behind ? V(P.BehindSigma) : 0) + owner.Speed / 1000 * V(P.TackleSpeedSigma);
            sigma = (int)((long)sigma * foe.FatigueScatter(rules) / foe.Suitability);
            sigma = sigma * 1000 / (1000 + ToBall(owner) / (M / 100) * V(P.TackleLooseEase));
            int error = Math.Abs(Gauss(sigma));
            foe.Tackles++;
            foe.NextTackle = Tick + V(P.TackleCooldown);
            foe.CommitUntil = Tick;
            int foulAt = V(P.TackleFoul) - rules.HardnessFoul[hardness] - (foe.Skill(PlayerAttribute.Aggression) - 10) * V(P.FoulAggression)
                - (behind ? V(P.BehindFoul) : 0) - (slide ? V(P.SlideFoul) : 0)
                + (foe.Yellow > 0 ? V(P.BookedCare) : 0) + (Pitch.InArea(owner.X, owner.Y, -team.Dir) ? V(P.AreaCare) : 0);
            // Taktisches Foul: Ist der Konter nicht mehr sauber zu stoppen, nimmt der Verteidiger das Foul in Kauf.
            // Verwarnte Spieler und Verteidiger im eigenen Strafraum verzichten darauf.
            bool tactical = error >= V(P.TackleDeflect) && error < foulAt && Counter(owner) && !lastMan && foe.Yellow == 0
                && !Pitch.InArea(owner.X, owner.Y, -team.Dir)
                && Chance(V(P.TacticalFoul) + (foe.Skill(PlayerAttribute.Aggression) - 10) * V(P.TacticalAggression));
            if (error < V(P.TackleClean))
            {
                foe.TacklesWon++;
                Emit(MatchEventType.Tackle, EventOutcome.Clean, foe, owner.SquadIndex, slide ? 1 : 0, 0, 0, doing);
                owner.NextTouch = Tick + V(P.BeatenDelay);
                owner.Plan = PlanKind.None;
                if (slide)
                {
                    // Die Grätsche spielt den Ball weg, der Spieler liegt am Boden.
                    Arrive(foe, false);
                    Owner = -1;
                    Push(approach + Gauss(4000), V(P.TackleAway));
                    foe.DownUntil = Tick + V(P.SlideDown);
                }
                else
                {
                    Arrive(foe, true);
                    (Owner, ownerSince) = (foe.Index, Tick);
                    owner.NextTackle = Tick + 2 * V(P.BeatenDelay);
                    Ball.Kick(foe.VX, foe.VY, 0);
                    foe.Plan = PlanKind.None;
                    foe.NextTouch = Tick + V(P.TouchGap);
                    foe.NextDecision = Math.Min(foe.NextDecision, Tick + 2);
                    Predict();
                }
                Alert(1, foe.Index);
            }
            else if (error < V(P.TackleDeflect))
            {
                Emit(MatchEventType.Tackle, EventOutcome.Deflected, foe, owner.SquadIndex, slide ? 1 : 0, 0, 0, doing);
                Arrive(foe, false);
                Owner = -1;
                // Der Ball springt vom Fuss des Verteidigers weg oder läuft abgefälscht in der Laufrichtung des Angreifers weiter.
                bool onward = owner.Speed > 1500 && Chance(V(P.TackleOnward));
                Push((onward ? FixedMath.Atan2(owner.VY, owner.VX) : approach) + Gauss(9000), V(P.TackleAway));
                owner.NextTouch = Tick + V(P.BeatenDelay) / 2;
                owner.Plan = PlanKind.None;
                if (slide) foe.DownUntil = Tick + V(P.SlideDown);
                Alert(2);
            }
            else if (error > foulAt || tactical)
            {
                Emit(MatchEventType.Tackle, EventOutcome.Failed, foe, owner.SquadIndex, slide ? 1 : 0, 0, 0, doing);
                int severity = error - foulAt + (slide ? V(P.SlideSeverity) : 0) + (behind ? V(P.BehindSeverity) : 0) + rules.HardnessSeverity[hardness];
                if (slide) foe.DownUntil = Tick + V(P.SlideDown);
                Foul(foe, owner, severity, tactical, lastMan);
            }
            else
            {
                // Verfehlt: Der Angreifer ist vorbei, der Verteidiger braucht Zeit, um sich zu fangen.
                Emit(MatchEventType.Tackle, EventOutcome.Missed, foe, owner.SquadIndex, slide ? 1 : 0, 0, 0, doing);
                Emit(MatchEventType.TakeOn, EventOutcome.Won, owner, foe.SquadIndex);
                if (slide) foe.DownUntil = Tick + V(P.SlideDown);
                else
                {
                    foe.NextDecision = Tick + V(P.BeatenDelay);
                    (foe.VX, foe.VY) = (foe.VX / 3, foe.VY / 3);
                }
            }
        }

        // Läuft der Ballführende mit Tempo auf eine Abwehr in Unterzahl zu?
        private bool Counter(Actor owner)
        {
            var attack = TeamOf(owner);
            int dir = attack.Dir, ownX = owner.X * dir, behind = 0, ahead = 0;
            if (ownX < -10 * M) return false;
            for (int i = (1 - attack.Index) * Slots + 1; i < (1 - attack.Index) * Slots + Slots; i++)
                if (Actors[i] != null && Actors[i].X * dir > ownX + 2 * M) behind++;
            for (int i = attack.Index * Slots + 1; i < attack.Index * Slots + Slots; i++)
                if (Actors[i] != null && Actors[i].X * dir > ownX - 5 * M) ahead++;
            return behind <= ahead + 1 && behind <= V(P.CounterDefenders);
        }

        // Der Ball springt nach einem Zweikampf frei weg.
        private void Push(int direction, int speed)
        {
            speed = speed * (700 + rng.NextInt(0, 600)) / 1000;
            Ball.Kick((int)((long)speed * FixedMath.Cos(direction) >> 16), (int)((long)speed * FixedMath.Sin(direction) >> 16), 0);
            Predict();
        }

        // Mehrere Spieler erreichen den freien Ball im selben Schritt.
        private int Contest(int count)
        {
            int a = -1, b = -1, da = int.MaxValue, db = int.MaxValue;
            for (int n = 0; n < count; n++)
            {
                var actor = Actors[candidates[n]];
                int d = ToBall(actor) - (actor.Index == kickReceiver ? M / 2 : 0);
                if (actor.Team == 0) { if (d < da) (a, da) = (actor.Index, d); }
                else if (d < db) (b, db) = (actor.Index, d);
            }
            if (a < 0) return b;
            if (b < 0) return a;
            var first = Actors[a];
            var second = Actors[b];
            if (first.Keeper && MayHandle(first)) return a;
            if (second.Keeper && MayHandle(second)) return b;
            return Ball.Z > V(P.AerialHeight) * (M / 100) ? Aerial(first, second) : Ground(first, second, da, db);
        }

        // Luftduell (ME-25): Sprungreichweite, Absprungzeitpunkt, Stellung und Mut.
        private int Aerial(Actor a, Actor b)
        {
            int ra = AerialReach(a, b), rb = AerialReach(b, a);
            var winner = ra >= rb ? a : b;
            var loser = winner == a ? b : a;
            Emit(MatchEventType.AerialDuel, EventOutcome.Won, winner, loser.SquadIndex, 0, 0, 0, Math.Abs(ra - rb));
            loser.NextTouch = Tick + V(P.AerialLanding);
            winner.Airborne = loser.Airborne = V(P.AerialLanding);
            // Foul im Luftduell: Der Unterlegene geht mit dem Körper in den Gegner.
            int hardness = TeamOf(loser).Ins[Instruction.TackleHardness];
            if (Chance(V(P.AerialFoul) + (loser.Skill(PlayerAttribute.Aggression) - 10) * V(P.AerialFoulAggression) + rules.HardnessFoul[hardness] / 4))
            {
                Foul(loser, winner, rules.HardnessSeverity[hardness], false, false);
                return -1;
            }
            return winner.Index;
        }

        private int AerialReach(Actor actor, Actor rival)
        {
            int standing = actor.Profile.HeightCm * 10, top = rules.JumpTop(actor);
            // Zeitpunkt: Wer schlecht abspringt, erreicht nur einen Teil seiner Sprunghöhe.
            int timing = 1000 - Math.Min(900, Math.Abs(Gauss((21 - actor.Skill(PlayerAttribute.Anticipation)) * V(P.AerialTiming))));
            int reach = standing + (top - standing) * timing / 1000;
            // Stellung: Wer näher am Ball steht, kommt besser hin.
            reach -= ToBall(actor) / (M / 100) * V(P.AerialPosition) / 10;
            // Mut: Wer zurückzieht, springt nicht voll in den Zweikampf.
            if (!Chance(V(P.AerialBrave) + actor.Skill(PlayerAttribute.Bravery) * V(P.AerialBravePoint))) reach -= V(P.AerialShy);
            reach += (actor.Skill(PlayerAttribute.Strength) - rival.Skill(PlayerAttribute.Strength)) * V(P.AerialStrength);
            return reach + Gauss(V(P.AerialNoise));
        }

        // Kampf um den freien Ball am Boden: Nähe zum Ball, Kraft, Balance und Aggressivität.
        private int Ground(Actor a, Actor b, int da, int db)
        {
            int sa = GroundScore(a, da), sb = GroundScore(b, db);
            var winner = sa >= sb ? a : b;
            var loser = winner == a ? b : a;
            loser.NextTouch = Tick + V(P.GroundRecover);
            if (Distance(a, b) < V(P.ShoulderRange) * (M / 100))
                Emit(MatchEventType.ShoulderDuel, EventOutcome.Won, winner, loser.SquadIndex);
            return winner.Index;
        }

        private int GroundScore(Actor actor, int distance) =>
            -distance / (M / 100) * V(P.GroundDistance) + actor.Skill(PlayerAttribute.Strength) * V(P.GroundStrength)
            + actor.Skill(PlayerAttribute.Balance) * V(P.GroundBalance) + actor.Skill(PlayerAttribute.Aggression) * V(P.GroundAggression)
            + Gauss(V(P.GroundNoise));

        // Körperkontakt mit dem Ballführenden (ME-24): Rempeln und Abschirmen, entschieden durch Kraft und Balance.
        private void Bump(Actor a, Actor b)
        {
            if (Owner < 0 || a.Team == b.Team) return;
            var owner = a.Index == Owner ? a : b.Index == Owner ? b : null;
            if (owner == null) return;
            var foe = owner == a ? b : a;
            if (foe.NextTackle > Tick || foe.DownUntil > Tick || foe.Keeper) return;
            foe.NextTackle = Tick + V(P.ShoulderCooldown);
            int push = (foe.Skill(PlayerAttribute.Strength) - owner.Skill(PlayerAttribute.Strength)) * V(P.ShoulderStrength)
                + (foe.Mass - owner.Mass) * V(P.ShoulderMass) - (owner.Skill(PlayerAttribute.Balance) - 10) * V(P.ShoulderBalance)
                + Gauss(V(P.ShoulderNoise));
            int hardness = TeamOf(foe).Ins[Instruction.TackleHardness];
            if (push > V(P.ShoulderWin))
            {
                Emit(MatchEventType.ShoulderDuel, EventOutcome.Won, foe, owner.SquadIndex, 1);
                if (Chance(V(P.ShoulderFoul) + (foe.Skill(PlayerAttribute.Aggression) - 10) * V(P.ShoulderFoulAggression) + rules.HardnessFoul[hardness] / 4))
                {
                    Foul(foe, owner, rules.HardnessSeverity[hardness], false, LastMan(foe, owner));
                    return;
                }
                owner.NextTouch = Tick + V(P.StumbleTicks);
                owner.Plan = PlanKind.None;
                (owner.VX, owner.VY) = (owner.VX / 2, owner.VY / 2);
                Owner = -1;
                Push(FixedMath.Atan2(owner.Y - foe.Y, owner.X - foe.X) + Gauss(8000), V(P.TackleAway) / 2);
                Alert(1);
            }
            else Emit(MatchEventType.ShoulderDuel, EventOutcome.Lost, foe, owner.SquadIndex, 1);
        }

        // Foul mit Vorteil, Karten, Notbremse und Strafstoss (V7).
        internal void Foul(Actor fouler, Actor victim, int severity, bool tactical, bool lastMan)
        {
            var team = TeamOf(fouler);
            var fouled = TeamOf(victim);
            team.Fouls++;
            fouler.Fouls++;
            bool penalty = Pitch.InArea(victim.X, victim.Y, -team.Dir);
            // Notbremse: klare Torchance vereitelt. Im Strafraum bleibt es beim Versuch, den Ball zu spielen, bei Gelb.
            bool dogso = lastMan && victim.Index == Owner && (victim.X - fouler.X) * fouled.Dir > -2 * M;
            // Wirkung des Publikums auf den Schiedsrichter (ME-63): Bei den Gästen fällt die Karte etwas früher.
            int yellowAt = V(P.YellowAt) + (fouler.Team == 1 ? -1 : 1) * V(P.CrowdReferee) * Input.CrowdPermille / 1000;
            // Die zweite Verwarnung sitzt weniger locker als die erste.
            if (fouler.Yellow > 0) yellowAt += V(P.SecondYellowCare);
            CardKind? card = dogso && !penalty ? CardKind.Red
                : severity > V(P.RedAt) ? CardKind.Red
                : tactical || dogso || severity > yellowAt ? CardKind.Yellow : (CardKind?)null;
            Emit(MatchEventType.Foul, penalty ? EventOutcome.Whistled : EventOutcome.None, fouler, victim.SquadIndex,
                (tactical ? 1 : 0) | (dogso ? 2 : 0) | (penalty ? 4 : 0), 0, 0, severity);
            victim.DownUntil = Tick + V(P.FoulDown);
            victim.Plan = PlanKind.None;
            if (Owner == victim.Index) Release();
            // Vorteil: Die gefoulte Mannschaft bleibt in aussichtsreicher Lage am Ball.
            if (!penalty && card != CardKind.Red && victim.X * fouled.Dir > -V(P.AdvantageZone) * M && AdvantagePossible(victim))
            {
                (advantageUntil, advantageTeam, advantageX, advantageY, advantageFouler, advantageCard) =
                    (Tick + V(P.AdvantageTicks), fouled.Index, victim.X, victim.Y, fouler.Index, card);
                return;
            }
            Whistle(fouled.Index, victim.X, victim.Y, fouler, card, penalty);
        }

        private bool AdvantagePossible(Actor victim)
        {
            int best = int.MaxValue, bestTeam = -1;
            for (int i = 0; i < Actor.Players; i++)
            {
                var actor = Actors[i];
                if (actor == null || actor == victim || actor.DownUntil > Tick) continue;
                int ticks = TicksTo(actor, Ball.X + Ball.VX * 6, Ball.Y + Ball.VY * 6);
                if (ticks < best) (best, bestTeam) = (ticks, actor.Team);
            }
            return bestTeam == victim.Team && best < V(P.AdvantageReach);
        }

        // Laufender Vorteil: Verliert die Mannschaft den Ball, wird das Foul nachträglich gepfiffen.
        private void Advantage()
        {
            if (advantageUntil < 0 || Phase != MatchPhase.Play) return;
            var fouler = advantageFouler >= 0 ? Actors[advantageFouler] : null;
            bool lost = (Owner >= 0 && Actors[Owner].Team != advantageTeam) || (Holder >= 0 && Actors[Holder].Team != advantageTeam);
            if (lost)
            {
                advantageUntil = -1;
                Whistle(advantageTeam, advantageX, advantageY, fouler, advantageCard, false);
            }
            else if (Tick >= advantageUntil)
            {
                advantageUntil = -1;
                EmitTeam(MatchEventType.Advantage, advantageTeam);
                // Die Karte folgt bei der nächsten Unterbrechung.
                if (advantageCard != null && fouler != null) pendingCard = (fouler.Index, advantageCard.Value);
            }
        }

        private (int Index, CardKind Kind)? pendingCard;

        private void Whistle(int team, int x, int y, Actor fouler, CardKind? card, bool penalty)
        {
            advantageUntil = -1;
            int dir = Teams[team].Dir;
            int lost = 0;
            if (card != null && fouler != null && Actors[fouler.Index] == fouler) { Book(fouler, card.Value); lost = V(P.CardDelay); }
            if (penalty)
            {
                Teams[team].Penalties++;
                SetRestart(RestartKind.Penalty, team, dir * (Pitch.HalfLength - Pitch.SpotDistance), 0, V(P.PenaltyDelay), true);
            }
            else SetRestart(RestartKind.DirectFreeKick, team, Math.Clamp(x, -Pitch.HalfLength + M, Pitch.HalfLength - M),
                Math.Clamp(y, -Pitch.HalfWidth + M, Pitch.HalfWidth - M), V(P.FreeKickDelay) + lost, lost > 0);
        }

        private void Book(Actor actor, CardKind kind)
        {
            var team = TeamOf(actor);
            if (kind == CardKind.Yellow)
            {
                team.Yellows++;
                if (++actor.Yellow >= 2) kind = CardKind.SecondYellow;
            }
            Emit(MatchEventType.Card, EventOutcome.None, actor, 255, (int)kind, 0, 0, Minute);
            if (kind == CardKind.Yellow) return;
            team.Reds++;
            SendOff(actor);
        }

        // Platzverweis: Der Spieler verlässt das Feld. Fehlt danach der Torhüter, geht ein Feldspieler ins Tor.
        private void SendOff(Actor actor)
        {
            var team = TeamOf(actor);
            actor.Minutes += Tick - actor.EnteredTick;
            team.Left[actor.SquadIndex] = true;
            team.SlotOf[actor.SquadIndex] = -1;
            team.Distance += actor.Distance;
            sendingOff = true;
            Retire(actor);
            sendingOff = false;
            Actors[actor.Index] = null;
            if (!actor.Keeper) return;
            for (int i = team.Index * Slots + Slots - 1; i > team.Index * Slots; i--)
            {
                var stand = Actors[i];
                if (stand == null) continue;
                Actors[i] = null;
                (stand.Index, stand.Slot) = (team.Index * Slots, 0);
                Actors[stand.Index] = stand;
                team.SlotOf[stand.SquadIndex] = 0;
                Assign(team, stand);
                stand.Role = rules.Tactics.DefaultRole(Position.Goalkeeper);
                break;
            }
        }
    }
}
