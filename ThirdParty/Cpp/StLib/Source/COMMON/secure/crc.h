/////////////////////////////////////////////////////////////////////////////////////////
// crc.h
//
// CRC algorithm
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef _CRCSUPPORT_H__
    #define _CRCSUPPORT_H__

    
    #ifdef __cplusplus
        extern "C" {
    #endif                               
        // CRC32 
        NOTW unsigned long GetCRC32( DWORD dwCrcPrev, const BYTE *pbtBuff, DWORD dwsBuff);
        // CRC16
        NOTW unsigned short GetCRC16( WORD wCrcPrev, const unsigned char *pbtBuff, DWORD dwsBuff);
        
    #ifdef __cplusplus
        }
    #endif
        
    DWORD GetCRC32( CLoadArchiveI &rAr, DWORD dwnBytesToRead, DWORD dwCrcPrev); //exception
    WORD GetCRC16( CLoadArchiveI &rAr, DWORD dwnBytesToRead, WORD wCrcPrev); //exception

#endif