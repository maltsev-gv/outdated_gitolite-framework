/////////////////////////////////////////////////////////////////////////////////////////////
// safearray.h
//
// implementation of wrapper for safe array
/////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __SAFEARRAY_H_
#define __SAFEARRAY_H_

#include "oaidl.h"

// forward declaration
class CLoadArchiveI;
class CSaveArchiveI;

//
// CSafeArray type
//

class CSafeArray : public tagVARIANT
{
public:
    // constructor/destructor
    NOTW CSafeArray();
    NOTW ~CSafeArray(); // calls Clear inside. Deallocates only variant types

    // second level initialization
    void Create(VARTYPE vtSrc, UINT32 nDims, DWORD* rgElements); // exception
    void Create(VARTYPE vtSrc, UINT32 nDims, SAFEARRAYBOUND* rgsabounds); // exception

    // implementation
    NOTW UINT32 GetDim();
    NOTW UINT32 GetElemSize();
    NOTW void Clear(); // clears only variant data types. Asserts if something was wrong

    // array data access
    void GetLBound(UINT32 nDim, long* pnLBound); // exception
    void GetUBound(UINT32 nDim, long* pnUBound); // exception
    void GetElement(long* nIndices, void* pvData); // exception
    void PutElement(long* nIndices, void* pvData); // exception
    void PtrOfIndex(long* nIndices, void** ppvData); // exception

    // direct data access
    void AccessData(void** ppvData); // exception
    void UnaccessData(); // exception. Must be called when you finish working with data

    // non-variants data types allocation. Use following functions only for allocation or 
    // deallocation of elements with data types other than variants
    void AllocData(); // exception
    void AllocDescriptor(UINT32 nDims); // exception

    // non-variants data types deallocation. 
    void Destroy(); // exception
    void DestroyData(); // exception. Doesn't destroy discriptor of the array
    void DestroyDescriptor(); // exception. Doesn't destroy the elements in the array
        // WARNING: all data were allocated in non-standard way must be freed up one of
        // these functions. If you try to deallocate such safe array as variant you will
        // have memory leaks

    // lock/unlock
    void Lock(); // exception
    void Unlock(); // exception

    // attach/detach
    NOTW void Attach(VARIANT& variant); // sets the given variant to VT_EMPTY
    NOTW VARIANT Detach(); // sets us to VT_EMPTY

    // assignment operators. WARNING_MT: some of these methods are not mt-safe
    const CSafeArray& operator=(const CSafeArray& another); // exception
    const CSafeArray& operator=(const SAFEARRAY& array); // exception
    const CSafeArray& operator=(const VARIANT& variant); // exception

    // LPVARIANT operator
    operator LPVARIANT();

    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar); // exception
};

// helper functions for one dimension arrays
void ReadFromArray(CSafeArray& array, BYTE** ppBuffer, UINT32* pnBufLen); // exception
    // allocates and returns copy of given array data. Throws an exception if array is
    // empty, also it throws the exception if dimension of array is greater than one, or
    // if some error occurs. Array is locked while data is writing in it. WARNING: client
    // must destroy returned buffer
void WriteToArray(CSafeArray* pArray, BYTE* pBuffer, UINT32 nBufLen); // exception
    // creates and writes the data in array. WARNING: old array's data are cleared. Array
    // is locked while data is writing in it

#endif // __SAFEARRAY_H_

