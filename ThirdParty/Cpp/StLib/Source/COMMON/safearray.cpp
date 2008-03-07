/////////////////////////////////////////////////////////////////////////////////////////////
// safearray.cpp
//
// implementation of wrapper for safe array
/////////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "safearray.h"
#include "memex.h"
#include "autoptr.h"
#include "stackmem.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif // _DEBUG

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CSafeArray type
//

// constructor/destructor
CSafeArray::CSafeArray()
{
    memset(this, 0, sizeof(CSafeArray));
    vt = VT_EMPTY;
}

CSafeArray::~CSafeArray()
{
    Clear();
}

// second level initialization
void CSafeArray::Create(VARTYPE vtSrc, UINT32 nDims, DWORD* rgElements) // exception
{
    ASSERT(rgElements != NULL);
    ASSERT_ARRAY_ADDRESS(rgElements, DWORD, nDims);

    // Allocate and fill proxy array of bounds (with lower bound of zero)
    SAFEARRAYBOUND* rgsaBounds = new SAFEARRAYBOUND[nDims]; // exception

    for (UINT32 nIndex = 0; nIndex < nDims; nIndex++)
    {
        // assume lower bound is 0 and fill in element count
        rgsaBounds[nIndex].lLbound = 0;
        rgsaBounds[nIndex].cElements = rgElements[nIndex];
    }

    TRY
    {
        Create(vtSrc, nDims, rgsaBounds); // exception
    }
    CATCH_ALL(e)
    {
        delete[] rgsaBounds; // must free up memory
        THROW_LAST(); // exception
    }
    END_CATCH_ALL

    delete[] rgsaBounds;
}

void CSafeArray::Create(VARTYPE vtSrc, UINT32 nDims, SAFEARRAYBOUND* rgsabound) // exception
{
    ASSERT(nDims > 0);
    ASSERT(rgsabound != NULL);

    // validate the VARTYPE for SafeArrayCreate call
    ASSERT(!(vtSrc & VT_ARRAY));
    ASSERT(!(vtSrc & VT_BYREF));
    ASSERT(!(vtSrc & VT_VECTOR));
    ASSERT(vtSrc != VT_EMPTY);
    ASSERT(vtSrc != VT_NULL);

    Clear(); // free up old safe array if necessary

    parray = ::SafeArrayCreate(vtSrc, nDims, rgsabound);
    VRF_MEMORY(parray != NULL); // exception

    vt = unsigned short(vtSrc | VT_ARRAY);
}

// implementation
UINT32 CSafeArray::GetDim()
{
    return (UINT32)::SafeArrayGetDim(parray);
}

UINT32 CSafeArray::GetElemSize()
{
    return (UINT32)::SafeArrayGetElemsize(parray);
}

void CSafeArray::Clear()
{
    HRESULT hRes = ::VariantClear(this);
    ASSERT(hRes == NOERROR); // array was not cleared
}

// array data access
void CSafeArray::GetLBound(UINT32 nDim, long* pnLbound) // exception
{
    ASSERT_ADDRESS(pnLbound, long);

    HRESULT hRes = ::SafeArrayGetLBound(parray, nDim, pnLbound);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::GetUBound(UINT32 nDim, long* pnUbound) // exception
{
    ASSERT_ADDRESS(pnUbound, long);

    HRESULT hRes = ::SafeArrayGetUBound(parray, nDim, pnUbound);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::GetElement(long* nIndices, void* pvData) // exception
{
    HRESULT hRes = ::SafeArrayGetElement(parray, nIndices, pvData);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::PutElement(long* nIndices, void* pvData) // exception
{
    HRESULT hRes = ::SafeArrayPutElement(parray, nIndices, pvData);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::PtrOfIndex(long* nIndices, void** ppvData) // exception
{
    HRESULT hRes = ::SafeArrayPtrOfIndex(parray, nIndices, ppvData);
    VRF_OS_ERROR(hRes); // exception
}

// direct data access
void CSafeArray::AccessData(void** ppvData) // exception
{
    HRESULT hRes = ::SafeArrayAccessData(parray, ppvData);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::UnaccessData() // exception
{
    HRESULT hRes = ::SafeArrayUnaccessData(parray);
    VRF_OS_ERROR(hRes); // exception
}

// non-variants data types allocation
void CSafeArray::AllocData() // exception
{
    HRESULT hRes = ::SafeArrayAllocData(parray);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::AllocDescriptor(UINT32 nDims) // exception
{
    HRESULT hRes = ::SafeArrayAllocDescriptor(nDims, &parray);
    VRF_OS_ERROR(hRes); // exception
}

// non-variants data types deallocation
void CSafeArray::Destroy() // exception
{
    HRESULT hRes = ::SafeArrayDestroy(parray);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::DestroyData() // exception
{
    HRESULT hRes = ::SafeArrayDestroyData(parray);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::DestroyDescriptor() // exception
{
    HRESULT hRes = ::SafeArrayDestroyDescriptor(parray);
    VRF_OS_ERROR(hRes); // exception
}

// lock/unlock
void CSafeArray::Lock() // exception
{
    HRESULT hRes = ::SafeArrayLock(parray);
    VRF_OS_ERROR(hRes); // exception
}

void CSafeArray::Unlock() // exception
{
    HRESULT hRes = ::SafeArrayUnlock(parray);
    VRF_OS_ERROR(hRes); // exception
}

// attach/detach
void CSafeArray::Attach(VARIANT& variant)
{
    ASSERT(variant.vt & VT_ARRAY);
    Clear(); // free up previous safe array if necessary

    memcpy(this, &variant, sizeof(variant));
    variant.vt = VT_EMPTY;  // give us the control of data
}

VARIANT CSafeArray::Detach()
{
    VARIANT varResult = *this;
    vt = VT_EMPTY; // let new variant controls data

    return varResult;
}

// assignment operators
const CSafeArray& CSafeArray::operator=(const CSafeArray& another) // exception
{
    ASSERT(another.vt & VT_ARRAY);

    // WARNING_MT: VariantCopy is not mt-safe
    HRESULT hRes = ::VariantCopy(this, (LPVARIANT)&another);
    VRF_OS_ERROR(hRes); // exception

    return *this;
}

const CSafeArray& CSafeArray::operator=(const SAFEARRAY& array) // exception
{
    HRESULT hRes = ::SafeArrayCopy((LPSAFEARRAY)&array, &parray);
    VRF_OS_ERROR(hRes); // exception

    vt = VT_ARRAY; // unknown element type
    return *this;
}

const CSafeArray& CSafeArray::operator=(const VARIANT& variant) // exception
{
    ASSERT(variant.vt & VT_ARRAY);

    HRESULT hRes = ::VariantCopy(this, (LPVARIANT)&variant);
    VRF_OS_ERROR(hRes); // exception

    return *this;
}

// LPVARIANT operator
CSafeArray::operator LPVARIANT()
{
    ASSERT(vt != VT_EMPTY); // somebody tries to get not inited array
    return this;
}

// serialization
void CSafeArray::Load(CLoadArchiveI& ar) // exception
{
    Clear(); // set us to VT_EMPTY, nothing happens if we are empty

    VARTYPE vtTemp;
    ar >> vtTemp; // exception

    if ( VT_EMPTY == vtTemp )
        return; // nothing to load if array is empty

    else if ( (VARTYPE(VT_ARRAY) & vtTemp) == 0 )
        VRF_NOT_SUPPORTED(false); // exception

    UINT32 nDims; // number of dimensions in the array
    ar >> nDims; // exception

    CStackMemT<SAFEARRAYBOUND, 4> buf; // use stack to avoid memory allocation on the heap
    SAFEARRAYBOUND* pBounds = buf.Allocate(nDims); // exception

    UINT32 nElements = 1; // total elements number in the array

    // load bounds for all dimension
    for ( UINT32 nI = 0; nI < nDims; nI++ )
    {
        UINT32 nBElements; // number of elements in the current dimension
        ar >> nBElements; // exception, deal with fixed data type only

        UINT32 nLBound; // low bound of current dimension
        ar >> nLBound; // exception

        pBounds[nI].cElements = nBElements;
        pBounds[nI].lLbound = nLBound;

        nElements *= pBounds[nI].cElements; // accumulate total elements number
    }

    ASSERT(nElements > 0); // incorrect archive, at least 1 element must exist
    VRF_FORMAT(nElements > 0); // exception

    VARTYPE vtSrc = VARTYPE(VARTYPE(~VT_ARRAY) & vtTemp); // type of array's elements
    Create(vtSrc, nDims, pBounds); // exception

    void* pArrayData = 0;
    AccessData((void**)&pArrayData); // exception

TRY
{
    // load the types we support (we don't support loading of some data types now, for 
    // example IUnknown, pointers etc)
    for ( UINT32 nE = 0; nE < nElements; nE++ )
    {
        switch ( vtSrc )
        {
        case VT_UI1:
        case VT_I1:
            ar >> ((BYTE*)pArrayData)[nE]; // exception
            break;
        case VT_I2:
        case VT_UI2:
        case VT_BOOL:
            ar >> ((short*)pArrayData)[nE]; // exception
            break;
        case VT_I4:
        case VT_UI4:
        case VT_R4:
        case VT_INT:
        case VT_UINT:
        case VT_ERROR:
            ar >> ((long*)pArrayData)[nE]; // exception
            break;
        case VT_R8:
        case VT_CY:
        case VT_DATE:
            ar >> ((double*)pArrayData)[nE]; // exception
            break;
        case VT_VARIANT:
            ar >> ((VARIANT*)pArrayData)[nE]; // exception
            break;
        case VT_BSTR:
            ar >> ((BSTR*)pArrayData)[nE]; // exception
            break;
        default:
            ASSERT(false); // such array type is not supported
            VRF_NOT_SUPPORTED(false); // exception
        }
    }

    UnaccessData(); // exception
}
CATCH_ALL(e)
{
    UnaccessData(); // exception
    THROW_LAST(); // exception
}
END_CATCH_ALL
}

void CSafeArray::Save(CSaveArchiveI& ar) // exception
{
    ar << vt; // exception

    if ( VT_EMPTY == vt )
        return; // nothing to save if array is empty

    else if ( (VARTYPE(VT_ARRAY) & vt) == 0 )
        VRF_NOT_SUPPORTED(false); // exception

    UINT32 nDims = GetDim(); // number of dimensions in the array
    ar << nDims; // exception

    UINT32 nElements = 1; // total elements number in the array

    // save bounds for all dimension
    for ( UINT32 nI = 1; nI <= nDims; nI++ )
    {
        long nLBound; // lower bound index
        GetLBound(nI, &nLBound); // exeption

        long nUBound; // upper bound index
        GetUBound(nI, &nUBound); // exception

        ASSERT(nLBound <= nUBound); // incorrect array
        VRF_NOT_SUPPORTED(nLBound <= nUBound); // exception

        long nBElements = nUBound - nLBound + 1; // number of elements in the dimension

        ar << (UINT32)nBElements; // exception
        ar << (UINT32)nLBound; // exception

        nElements *= nBElements; // accumulate total elements number
    }

    ASSERT(nElements > 0); // incorrect archive, at least 1 element must exist
    VRF_FORMAT(nElements > 0); // exception

    void* pArrayData = 0;
    AccessData((void**)&pArrayData); // exception

TRY
{
    VARTYPE vtSrc = VARTYPE(VARTYPE(~VT_ARRAY) & vt); // type of array's elements

    // save the types we support (we don't support saving of some data types now, for 
    // example IUnknown, pointers etc)
    for ( UINT32 nE = 0; nE < nElements; nE++ )
    {
        switch ( vtSrc )
        {
        case VT_UI1:
        case VT_I1:
            ar << ((BYTE*)pArrayData)[nE]; // exception
            break;
        case VT_I2:
        case VT_UI2:
        case VT_BOOL:
            ar << ((short*)pArrayData)[nE]; // exception
            break;
        case VT_I4:
        case VT_UI4:
        case VT_R4:
        case VT_INT:
        case VT_UINT:
        case VT_ERROR:
            ar << ((long*)pArrayData)[nE]; // exception
            break;
        case VT_R8:
        case VT_CY:
        case VT_DATE:
            ar << ((double*)pArrayData)[nE]; // exception
            break;
        case VT_VARIANT:
            ar << ((VARIANT*)pArrayData)[nE]; // exception
            break;
        case VT_BSTR:
            ar << ((BSTR*)pArrayData)[nE]; // exception
            break;
        default:
            ASSERT(false); // such array type is not supported
            VRF_NOT_SUPPORTED(false); // exception
        }
    }

    UnaccessData(); // exception
}
CATCH_ALL(e)
{
    UnaccessData(); // exception
    THROW_LAST(); // exception
}
END_CATCH_ALL
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// helper functions for one dimension arrays
//

void ReadFromArray(CSafeArray& array, BYTE** ppBuffer, UINT32* pnBufLen) // exception
{
    ASSERT_ADDRESS(ppBuffer, BYTE*);
    ASSERT_ADDRESS(pnBufLen, UINT32);

    ASSERT(array.vt != VT_EMPTY); // array must not be empty
    VRF_NOT_SUPPORTED(array.vt != VT_EMPTY); // exception

    UINT32 nDim = array.GetDim();
    ASSERT(nDim == 1); // we work only with one dimension arrays
    VRF_NOT_SUPPORTED(nDim == 1); // exception

    long nLBound;
    array.GetLBound(1, &nLBound); // exception. Get index of low bound

    long nUBound;
    array.GetUBound(1, &nUBound); // exception. Get index of upper bound

    ASSERT(nUBound >= nLBound); // something wrong with our array
    VRF_NOT_SUPPORTED(nUBound >= nLBound); // exception

    UINT32 nElemSize = array.GetElemSize();
    UINT32 nBufLen = (nUBound - nLBound + 1) * nElemSize; // total size of the array data is 
        // number of array elements is multiplied by size of one element

    CAutoAP<BYTE> apBuffer(new BYTE[nBufLen]); // exception
    BYTE* pBuffer = apBuffer.Get();

    void* pData;
    array.AccessData(&pData); // exception

    bool bCopy = MemCpy(pBuffer, pData, nBufLen);
    array.UnaccessData(); // exception

    VRF_MEMORY(bCopy); // exception

    *ppBuffer = apBuffer.Release();
    *pnBufLen = nBufLen;
}

void WriteToArray(CSafeArray* pArray, BYTE* pBuffer, UINT32 nBufLen) // exception
{
    ASSERT_ARRAY_ADDRESS_RONLY(pBuffer, BYTE, nBufLen);

    DWORD dwrgElements = (DWORD) nBufLen;
    pArray->Create(VT_UI1, 1, &dwrgElements); // exception

    void* pData;
    pArray->AccessData(&pData); // exception. Lock data

    // serialize data to the array
    bool bCopy = MemCpy(pData, pBuffer, nBufLen);
    pArray->UnaccessData(); // exception. Unlock data

    VRF_MEMORY(bCopy); // exception
}
