/////////////////////////////////////////////////////////////////////////////////////////
// byteswap.h
//
// helpers for bytes swap
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __BYTESWAP_H_
#define __BYTESWAP_H_

//
// helpers for bytes swap
//

inline NOTW DWORD Swap32Bytes(DWORD nVal)
{ 
    return
    (
      ( ( nVal & 0xff000000 ) >> 24 ) |
      ( ( nVal & 0x00ff0000 ) >> 8  ) |
      ( ( nVal & 0x0000ff00 ) << 8  ) |
      ( ( nVal & 0x000000ff ) << 24 ) 
    ); 
}

inline NOTW UINT64 Swap64Bytes(UINT64 nVal)
{
    return
    (
      ( ( nVal & 0xff00000000000000 ) >> 56 ) |
      ( ( nVal & 0x00ff000000000000 ) >> 40 ) |
      ( ( nVal & 0x0000ff0000000000 ) >> 24 ) |
      ( ( nVal & 0x000000ff00000000 ) >> 8  ) |
      ( ( nVal & 0x00000000ff000000 ) << 8  ) |
      ( ( nVal & 0x0000000000ff0000 ) << 24 ) |
      ( ( nVal & 0x000000000000ff00 ) << 40 ) |
      ( ( nVal & 0x00000000000000ff ) << 56 )
    );
}

#endif // __BYTESWAP_H_
