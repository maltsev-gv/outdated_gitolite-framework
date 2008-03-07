/////////////////////////////////////////////////////////////////////////////////////////
// prjzones.h
//
// projection zones definition
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PRJZONES_H_
#define __PRJZONES_H_

//
// NUtmZones::Enum
//

namespace NUtmZones
{

enum Enum
{
    eUTM_1N  = 1,
    eUTM_2N  = 2,
    eUTM_3N  = 3,
    eUTM_4N  = 4,
    eUTM_5N  = 5,
    eUTM_6N  = 6,
    eUTM_7N  = 7,
    eUTM_8N  = 8,
    eUTM_9N  = 9,
    eUTM_10N = 10,
    eUTM_11N = 11,
    eUTM_12N = 12,
    eUTM_13N = 13,
    eUTM_14N = 14,
    eUTM_15N = 15,
    eUTM_16N = 16,
    eUTM_17N = 17,
    eUTM_18N = 18,
    eUTM_19N = 19,
    eUTM_20N = 20,
    eUTM_21N = 21,
    eUTM_22N = 22,
    eUTM_23N = 23,
    eUTM_24N = 24,
    eUTM_25N = 25,
    eUTM_26N = 26,
    eUTM_27N = 27,
    eUTM_28N = 28,
    eUTM_29N = 29,
    eUTM_30N = 30,
    eUTM_31N = 31,
    eUTM_32N = 32,
    eUTM_33N = 33,
    eUTM_34N = 34,
    eUTM_35N = 35,
    eUTM_36N = 36,
    eUTM_37N = 37,
    eUTM_38N = 38,
    eUTM_39N = 39,
    eUTM_40N = 40,
    eUTM_41N = 41,
    eUTM_42N = 42,
    eUTM_43N = 43,
    eUTM_44N = 44,
    eUTM_45N = 45,
    eUTM_46N = 46,
    eUTM_47N = 47,
    eUTM_48N = 48,
    eUTM_49N = 49,
    eUTM_50N = 50,
    eUTM_51N = 51,
    eUTM_52N = 52,
    eUTM_53N = 53,
    eUTM_54N = 54,
    eUTM_55N = 55,
    eUTM_56N = 56,
    eUTM_57N = 57,
    eUTM_58N = 58,
    eUTM_59N = 59,
    eUTM_60N = 60,
    eUTM_1S  = 61,
    eUTM_2S  = 62,
    eUTM_3S  = 63,
    eUTM_4S  = 64,
    eUTM_5S  = 65,
    eUTM_6S  = 66,
    eUTM_7S  = 67,
    eUTM_8S  = 68,
    eUTM_9S  = 69,
    eUTM_10S = 70,
    eUTM_11S = 71,
    eUTM_12S = 72,
    eUTM_13S = 73,
    eUTM_14S = 74,
    eUTM_15S = 75,
    eUTM_16S = 76,
    eUTM_17S = 77,
    eUTM_18S = 78,
    eUTM_19S = 79,
    eUTM_20S = 80,
    eUTM_21S = 81,
    eUTM_22S = 82,
    eUTM_23S = 83,
    eUTM_24S = 84,
    eUTM_25S = 85,
    eUTM_26S = 86,
    eUTM_27S = 87,
    eUTM_28S = 88,
    eUTM_29S = 89,
    eUTM_30S = 90,
    eUTM_31S = 91,
    eUTM_32S = 92,
    eUTM_33S = 93,
    eUTM_34S = 94,
    eUTM_35S = 95,
    eUTM_36S = 96,
    eUTM_37S = 97,
    eUTM_38S = 98,
    eUTM_39S = 99,
    eUTM_40S = 100,
    eUTM_41S = 101,
    eUTM_42S = 102,
    eUTM_43S = 103,
    eUTM_44S = 104,
    eUTM_45S = 105,
    eUTM_46S = 106,
    eUTM_47S = 107,
    eUTM_48S = 108,
    eUTM_49S = 109,
    eUTM_50S = 110,
    eUTM_51S = 111,
    eUTM_52S = 112,
    eUTM_53S = 113,
    eUTM_54S = 114,
    eUTM_55S = 115,
    eUTM_56S = 116,
    eUTM_57S = 117,
    eUTM_58S = 118,
    eUTM_59S = 119,
    eUTM_60S = 120
};

} // namespace

// utm helpers
void UtmZone2UINT(NUtmZones::Enum zone, UINT32* pnZone);
void UINT2UtmZone(UINT32 nZone, NUtmZones::Enum* pnZone);
    // Converts utm zone to unique UINT identifier. WARNING: you shouldn't serialize utm zone 
    // as enum because it is not portable. Instead of enum you should you use these functions 
    // and serialize UINT32

//
// EUtmZoneArea
//
enum EUtmZoneArea { eNorth, eSouth };

void UtmZone2UINT(NUtmZones::Enum zone, UINT32* pnZone, EUtmZoneArea* pnArea);
    // converts utm zone to zone number and zone area.

#endif // __PRJZONES_H_
