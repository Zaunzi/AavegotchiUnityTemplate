using System;
using System.Collections.Generic;

[Serializable]
public class SubgraphResponse
{
    public SubgraphData data;
}

[Serializable]
public class SubgraphData
{
    public List<SubgraphGotchi> aavegotchis;
}

[Serializable]
public class SubgraphGotchi
{
    public string id;
    public string name;
    public string hauntId;
    public string collateral;
    public int[] numericTraits;         // [NRG, AGG, SPK, BRN, EYS, EYC]
    public int[] equippedWearables;     // 16 slots; indices 0-7 are used
    public int baseRarityScore;         // trait BRS from subgraph
    public int modifiedRarityScore;     // BRS including wearable bonuses
}
