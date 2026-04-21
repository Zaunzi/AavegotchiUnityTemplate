using System.Collections.Generic;
using UnityEngine;

// Maps raw Goldsky subgraph data → Aavegotchi_Data understood by the Unity SDK.
public static class GotchiTraitMapper
{
    // Aavegotchi collateral token addresses on Base (all lowercase).
    private static readonly Dictionary<string, ECollateral> CollateralByAddress =
        new Dictionary<string, ECollateral>
        {
            { "0x4200000000000000000000000000000000000006", ECollateral.wEth }, // WETH (Base)
            { "0x833589fcd6edb6e08f4c7c32d4f71b54bda02913", ECollateral.USDC },
            { "0x50c5725949a6f0c72e6c4a641f24049a917db0cb", ECollateral.Dai  },
            { "0x88fb150bdc53a65fe94dea0c9ba0a6daf8c6e196", ECollateral.Link },
            { "0xd9aaec86b65d86f6a7b5b1b0c42ffa531710b6ca", ECollateral.USDC }, // USDbC
        };

    public static Aavegotchi_Data Map(SubgraphGotchi gotchi)
    {
        var haunt = int.TryParse(gotchi.hauntId, out var h) ? h : 1;
        var collateral = ResolveCollateral(gotchi.collateral);

        var data = new Aavegotchi_Data
        {
            HauntID        = haunt,
            CollateralType = collateral,
        };

        // numericTraits: [NRG, AGG, SPK, BRN, EYS, EYC]
        if (gotchi.numericTraits != null && gotchi.numericTraits.Length >= 6)
        {
            data.EyeShape = TraitToEyeShape(gotchi.numericTraits[4], haunt, collateral);
            data.EyeColor = TraitToEyeColor(gotchi.numericTraits[5]);
        }

        // equippedWearables slot layout (contract spec):
        //   0=Body, 1=Face, 2=Eyes, 3=Head, 4=RightHand, 5=LeftHand, 6=Pet, 7=Background
        if (gotchi.equippedWearables != null && gotchi.equippedWearables.Length >= 7)
        {
            data.Body_WearableID      = gotchi.equippedWearables[0];
            data.Face_WearableID      = gotchi.equippedWearables[1];
            data.Eyes_WearableID      = gotchi.equippedWearables[2];
            data.Head_WearableID      = gotchi.equippedWearables[3];
            data.HandRight_WearableID = gotchi.equippedWearables[4];
            data.HandLeft_WearableID  = gotchi.equippedWearables[5];
            data.Pet_WearableID       = gotchi.equippedWearables[6];
        }

        return data;
    }

    private static ECollateral ResolveCollateral(string address)
    {
        if (string.IsNullOrEmpty(address))
            return ECollateral.wEth;

        var key = address.ToLower();
        return CollateralByAddress.TryGetValue(key, out var col) ? col : ECollateral.wEth;
    }

    // Trait value 0-99 → EEyeShape using standard Aavegotchi BRS tier ranges.
    // Tier  | Low-side   | High-side  | Notes
    // Myth  | 0          | 99         | Collateral-specific eyes (Mythical High)
    // Myth  | 1-3        | 96-98      | Haunt-specific mythical low eyes
    // Rare  | 4-8        | 91-95      | RareHigh (visually rare shapes)
    // Uncom | 9-25       | 74-90      | Uncommon shapes
    // Common| 26-73      |            | 3 common shapes
    private static EEyeShape TraitToEyeShape(int v, int haunt, ECollateral collateral)
    {
        // Mythical High → collateral-specific eyes (EEyeShape values 0-11 match ECollateral 0-11)
        if (v == 0 || v == 99)
            return (EEyeShape)(int)collateral;

        // Mythical Low → haunt-specific shapes
        if (v <= 3 || v >= 96)
        {
            bool isFirstVariant = (v <= 3) ? (v % 2 == 1) : (v % 2 == 0);
            if (haunt == 1)
                return isFirstVariant ? EEyeShape.MythicalLow1_H1 : EEyeShape.MythicalLow2_H1;
            else
                return isFirstVariant ? EEyeShape.MythicalLow1_H2 : EEyeShape.MythicalLow2_H2;
        }

        // Rare (4-8 or 91-95) → RareHigh shapes
        if ((v >= 4 && v <= 8) || (v >= 91 && v <= 95))
        {
            int idx = v <= 8 ? (v - 4) % 3 : (95 - v) % 3;
            return EEyeShape.RareHigh1 + idx;
        }

        // Rare Low (9-14 or 85-90)
        if ((v >= 9 && v <= 14) || (v >= 85 && v <= 90))
        {
            int idx = v <= 14 ? (v - 9) % 3 : (90 - v) % 3;
            return EEyeShape.RareLow1 + idx;
        }

        // Uncommon High (15-25 or 74-84)
        if ((v >= 15 && v <= 25) || (v >= 74 && v <= 84))
        {
            int idx = v <= 25 ? (v - 15) % 3 : (84 - v) % 3;
            return EEyeShape.UncommonHigh1 + idx;
        }

        // Uncommon Low (26-35 or 64-73)
        if ((v >= 26 && v <= 35) || (v >= 64 && v <= 73))
        {
            int idx = v <= 35 ? (v - 26) % 3 : (73 - v) % 3;
            return EEyeShape.UncommonLow1 + idx;
        }

        // Common (36-63) — 3 variants
        return EEyeShape.Common1 + ((v - 36) % 3);
    }

    // Trait value 0-99 → EEyeColor using BRS tier ranges.
    private static EEyeColor TraitToEyeColor(int v)
    {
        if (v == 0 || v == 99)                              return EEyeColor.Mythical_High;
        if ((v >= 1  && v <= 3)  || (v >= 96 && v <= 98)) return EEyeColor.Mythical_Low;
        if ((v >= 4  && v <= 8)  || (v >= 91 && v <= 95)) return EEyeColor.Rare_High;
        if ((v >= 9  && v <= 14) || (v >= 85 && v <= 90)) return EEyeColor.Rare_Low;
        if ((v >= 15 && v <= 25) || (v >= 74 && v <= 84)) return EEyeColor.Uncommon_High;
        if ((v >= 26 && v <= 35) || (v >= 64 && v <= 73)) return EEyeColor.Uncommon_Low;
        return EEyeColor.Common;
    }
}
