namespace SmallWonders.Core.Persistence
{
    // Schema foundation only. No production codec/load or offline accounting is claimed at B1.
    public sealed class SaveHeader
    {
        public const int CurrentSchema=1;
        public int Schema=CurrentSchema;
        public string CoreVersion=Simulation.CoreVersion,DefinitionHash,ClockPolicy="250ms-active;biological-calendar-deferred";
        public ulong Seed;
        public long Tick,LifeCalendarOffsetMilliseconds,LastAccountedUtcMilliseconds,NextEntityId;
        public ulong ChoiceState,ChoiceStream,ExpeditionState,ExpeditionStream,DiscoveryState,DiscoveryStream,DemographicState,DemographicStream,OfflineState,OfflineStream;
    }
}
