using JungleDegree.IdleRecycling.Economy;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// One step of the lot's play (decisions D4, D5), the same for the game (<see cref="LineGame"/>) and its captures: the
    /// session's clock (the tantrum), the Bibopzis' trips, the junk the villain threw, the heap on a buried machine (D13), the loads that landed in the funnel
    /// fed to the line, the line taking them out at what the machines carry, the machines moving with it, and the bales that reached the end loaded on the
    /// truck. Returns the real items sold this step: the truck's load when it drives off (the money and the cleaning are
    /// counted then, <see cref="LineSession.Deliver"/>). Allocates nothing.
    /// </summary>
    public static class LinePlay
    {
        /// <summary>
        /// The funnel holds this many seconds of what the machines carry, or one load (the larger): more spills, as the
        /// economy's surplus over the machines (it never counts it).
        /// </summary>
        public const double FunnelSeconds = 6d;

        public static double Step(float deltaTime, LineSession session, bool party, float speed, HelperCrew crew, TantrumView tantrum,
            BuriedView buried, LineFlow flow, LineMachines machines, TruckView truck)
        {
            if (!party)
            {
                session.Tick(deltaTime);
            }

            // IR.32 (D44): a clean lot has nothing left to collect: the crew plays and the line stands still, as at the party.
            bool done = party || session.IsParkReady;
            crew.SetPlaying(session.IsParkReady && !crew.Partying); // before the park, and in it once the cheering is over (IR.34)
            LineTuning numbers = session.Tuning;
            LineRates rates = session.Rates;
            float landed = crew.Run(deltaTime, session.Crew, numbers, session.Terrain.Fraction);
            tantrum.Run(deltaTime, session.Crew, crew, (float)numbers.TantrumThrowSeconds);
            buried.Run(deltaTime, party ? null : session.Crew);
            double capacity = done ? 0d : session.MachineCapacity; // a buried machine holds the line (D13)
            float perTrip = crew.LoadsPerTrip;
            if (landed > 0f && perTrip > 0f)
            {
                // What lands over a trip is what the crew brings (D19: its gear and specials in rates.Crew, 8 figures at most).
                double load = rates.Load * rates.Crew / perTrip;
                flow.Feed(landed * load, rates.Capacity * FunnelSeconds);
            }

            flow.Run(deltaTime, capacity, speed); // at the party and on a clean lot the Bibopzis cheer: the line empties
            machines.Run(deltaTime, flow, speed); // the machines move with what the line holds (IR.4f)
            truck.Receive(flow.StepItems, flow.StepBales);
            return truck.Run(deltaTime);
        }
    }
}
