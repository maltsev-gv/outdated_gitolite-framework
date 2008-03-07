/////////////////////////////////////////////////////////////////////////////////////////
// carray.h
//
// CArray definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CARRAY_H_
#define __CARRAY_H_
#if _MSC_VER >= 1400

#pragma warning( push, 3)

#pragma warning(disable: 4290)  // C++ Exception Specification ignored
#pragma warning(disable: 4701) // disable atlcoll.h(1012) warning C4701

#include <AtlBase.h>
#include <AtlColl.h>

template<class TYPE, class ARG_TYPE>
class CArray: public ATL::CAtlArray< TYPE, ATL::CElementTraits< TYPE > >
{
public:
    
	// constructors
	CArray()
	{
	}
	
	CArray(const CArray& robj)
	{
		TRY
		{
			Copy(robj); // exception
		}
		END_TRY;
	}

	CArray& operator=( const CArray& robj) throw()
	{
		TRY
		{
			Copy(robj); // exception
		}
		END_TRY;
		return *this;
	}

    void SetSize(size_t nNewSize, int nGrowBy = -1) throw (CException)
    {
        bool bIsDone = SetCount( nNewSize,nGrowBy);
        if (!bIsDone)
            VRF_OS_ERROR(E_OUTOFMEMORY); // exception
    }

    size_t GetSize() const throw ()
    {
        return GetCount();
    }
};

#pragma warning(pop)


#elif _MSC_VER >= 1300

#pragma warning( push, 3)

#pragma warning(disable: 4290)  // C++ Exception Specification ignored
#pragma warning(disable: 4701) // disable atlcoll.h(1012) warning C4701

#include <AtlBase.h>
#include <AtlColl.h>

template<class TYPE, class ARG_TYPE>
class CArray: public ATL::CAtlArray< TYPE, ATL::CElementTraits< TYPE > >
{
public:
    
    void SetSize(size_t nNewSize, int nGrowBy = -1) throw (CException)
    {
        bool bIsDone = SetCount( nNewSize,nGrowBy);
        if (!bIsDone)
            VRF_OS_ERROR(E_OUTOFMEMORY); // exception
    }

    size_t GetSize() const throw ()
    {
        return GetCount();
    }
};

#pragma warning(pop)


#else


#include "templhlp.h"

//
// CArray class
//
// WARNING: we rely on fact that all elements are stored in the CArray don't throw exceptions 
// during construction or destruction

template<class TYPE, class ARG_TYPE>
class CArray
{
public:
    // constructor/destructor
    NOTW CArray();
    NOTW ~CArray();

    // accessing elements
    NOTW TYPE GetAt(int nIndex) const;
    NOTW void SetAt(int nIndex, ARG_TYPE newElement);
    NOTW TYPE& ElementAt(int nIndex);

    // potentially growing the array
    void SetAtGrow(int nIndex, ARG_TYPE newElement); // exception
    int Add(ARG_TYPE newElement); // exception
    int Append(const CArray& src); // exception
    void Copy(const CArray& src); // exception

    // operations that move elements around
    void InsertAt(int nIndex, ARG_TYPE newElement, int nCount = 1); // exception
    void InsertAt(int nStartIndex, CArray* pNewArray); // exception
    void RemoveAt(int nIndex, int nCount = 1);

    // clean up functions
    void FreeExtra(); // exception
    NOTW void RemoveAll();

    // attributes
    NOTW int GetSize() const;
    NOTW int GetUpperBound() const;
    void SetSize(int nNewSize, int nGrowBy = -1); // exception

    // direct access to the element data (may return NULL)
    NOTW const TYPE* GetData() const;
    NOTW TYPE* GetData();

    // overloaded operator helpers
    NOTW TYPE operator[](int nIndex) const;
    NOTW TYPE& operator[](int nIndex);

private:
    // helpers
    NOTW void _RemoveAllElements(); // can be called even there is not any allocated element.
        // Calls destructors of elements

private:
    TYPE* m_pData;  // the actual array of data
    int m_nSize;    // # of elements (upperBound - 1)
    int m_nMaxSize; // max allocated
    int m_nGrowBy;  // grow amount
};

// constructor/destructor
template<class TYPE, class ARG_TYPE>
CArray<TYPE, ARG_TYPE>::CArray(): m_pData(NULL), m_nSize(0), m_nMaxSize(0), m_nGrowBy(0)
{
}

template<class TYPE, class ARG_TYPE>
CArray<TYPE, ARG_TYPE>::~CArray()
{
    _RemoveAllElements();
}

// accessing elements
template<class TYPE, class ARG_TYPE>
inline TYPE CArray<TYPE, ARG_TYPE>::GetAt(int nIndex) const
{
    ASSERT(nIndex >= 0 && nIndex < m_nSize);
    return m_pData[nIndex];
}

template<class TYPE, class ARG_TYPE>
inline void CArray<TYPE, ARG_TYPE>::SetAt(int nIndex, ARG_TYPE newElement)
{
    ASSERT(nIndex >= 0 && nIndex < m_nSize);
    m_pData[nIndex] = newElement;
}

template<class TYPE, class ARG_TYPE>
inline TYPE& CArray<TYPE, ARG_TYPE>::ElementAt(int nIndex)
{
    ASSERT(nIndex >= 0 && nIndex < m_nSize);
    return m_pData[nIndex];
}

// potentially growing the array
template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::SetAtGrow(int nIndex, ARG_TYPE newElement)
{
    ASSERT(nIndex >= 0);

    if ( nIndex >= m_nSize )
        SetSize(nIndex + 1, -1);

    m_pData[nIndex] = newElement;
}

template<class TYPE, class ARG_TYPE>
inline int CArray<TYPE, ARG_TYPE>::Add(ARG_TYPE newElement)
{
    int nIndex = m_nSize;
    SetAtGrow(nIndex, newElement);
    return nIndex;
}

template<class TYPE, class ARG_TYPE>
int CArray<TYPE, ARG_TYPE>::Append(const CArray& src)
{
    ASSERT(this != &src);   // cannot append to itself

    int nOldSize = m_nSize;
    SetSize(m_nSize + src.m_nSize);

    CopyElements<TYPE>(m_pData + nOldSize, src.m_pData, src.m_nSize);
    return nOldSize;
}

template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::Copy(const CArray& src)
{
    ASSERT(this != &src);   // cannot copy to itself

    SetSize(src.m_nSize);
    CopyElements<TYPE>(m_pData, src.m_pData, src.m_nSize);
}

// operations that move elements around
template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::InsertAt(int nIndex, ARG_TYPE newElement, 
                                      int nCount /*=1*/) // exception
{
    ASSERT(nIndex >= 0); // will expand to meet need
    ASSERT(nCount > 0); // zero or negative size not allowed

    if (nIndex >= m_nSize)
        SetSize(nIndex + nCount, -1); // exception. Adding after the end of the array. 
        // grow so nIndex is valid

    else
    {
        // inserting in the middle of the array
        int nOldSize = m_nSize;
        SetSize(m_nSize + nCount, -1); // exception. Grow it to new size

        // destroy intial data before copying over it and shift old data up to fill gap
        DestructElements<TYPE>(&m_pData[nOldSize], nCount);
        memmove(&m_pData[nIndex + nCount], &m_pData[nIndex], (nOldSize - nIndex) * sizeof(TYPE));

        // re-init slots we copied from
        ConstructElements<TYPE>(&m_pData[nIndex], nCount);
    }

    // insert new value in the gap
    ASSERT(nIndex + nCount <= m_nSize);
    while (nCount--)
        m_pData[nIndex++] = newElement;
}

template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::InsertAt(int nStartIndex, CArray* pNewArray) // exception
{
    ASSERT_ADDRESS(pNewArray, CArray);
    ASSERT(nStartIndex >= 0);

    if ( pNewArray->GetSize() > 0 )
    {
        InsertAt(nStartIndex, pNewArray->GetAt(0), pNewArray->GetSize()); // exception
        for (int i = 0; i < pNewArray->GetSize(); i++)
        {
            SetAt(nStartIndex + i, pNewArray->GetAt(i));
        }
    }

    else
        NULL_OP(); // attempt to copy empty array
}

template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::RemoveAt(int nIndex, int nCount)
{
    ASSERT(nIndex >= 0);
    ASSERT(nCount >= 0);
    ASSERT(nIndex + nCount <= m_nSize);

    int nMoveCount = m_nSize - (nIndex + nCount);
    DestructElements<TYPE>(&m_pData[nIndex], nCount);
        // just remove a range of elements but don't release memory. Memory will be released
        // in the destructor

    // shift all element to avoid a hole inside of array
    if ( nMoveCount )
        memmove(&m_pData[nIndex], &m_pData[nIndex + nCount], nMoveCount * sizeof(TYPE));

    m_nSize -= nCount;
}

// clean up functions
template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::FreeExtra() // exception
{
    if (m_nSize != m_nMaxSize)
    {
        // shrink to desired size
        TYPE* pNewData = NULL;
        if ( m_nSize != 0 )
        {
            pNewData = (TYPE*) new BYTE[m_nSize * sizeof(TYPE)]; // exception
            // copy new data from old
            memcpy(pNewData, m_pData, m_nSize * sizeof(TYPE));
        }

        // get rid of old stuff (note: no destructors called)
        delete[] (BYTE*)m_pData;
        m_pData = pNewData;
        m_nMaxSize = m_nSize;
    }
}

template<class TYPE, class ARG_TYPE>
inline void CArray<TYPE, ARG_TYPE>::RemoveAll()
{
    _RemoveAllElements();
}

// attributes
template<class TYPE, class ARG_TYPE>
inline int CArray<TYPE, ARG_TYPE>::GetSize() const
{
    return m_nSize;
}

template<class TYPE, class ARG_TYPE>
inline int CArray<TYPE, ARG_TYPE>::GetUpperBound() const
{
    return m_nSize - 1;
}

template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::SetSize(int nNewSize, int nGrowBy /*= - 1*/) // exception
{
    ASSERT(nNewSize >= 0);

    if ( nGrowBy != -1 )
        m_nGrowBy = nGrowBy;  // set new size

    if ( nNewSize == 0 )
        _RemoveAllElements(); // shrink to nothing

    else if ( m_pData == NULL )
    {
        // create one with exact size
        m_pData = (TYPE*) new BYTE[nNewSize * sizeof(TYPE)]; // exception
        ConstructElements<TYPE>(m_pData, nNewSize);
        m_nSize = m_nMaxSize = nNewSize;
    }

    else if ( nNewSize <= m_nMaxSize )
    {
        if ( nNewSize > m_nSize )
            ConstructElements<TYPE>(&m_pData[m_nSize], nNewSize - m_nSize); // we can fit
            // all new elements in old buffer. So we don't need to allocate extra memory, 
            // but just need to construct the new elements

        else if ( m_nSize > nNewSize )
            DestructElements<TYPE>(&m_pData[nNewSize], m_nSize - nNewSize);// The new size 
            // is smaller than the old size, then the array is truncated and all unused 
            // elements are released. Note: unused memory is not release, it is kept for 
            // future use

        else
            ASSERT(m_nSize == nNewSize); // nothing to do. We were asked about the elements 
            // number like we have

        m_nSize = nNewSize;
    }

    else
    {
        // otherwise, grow array
        int nGrowBy = m_nGrowBy;
        if (nGrowBy == 0)
        {
            // heuristically determine growth when nGrowBy == 0. This avoids heap fragmentation 
            // in many situations
            nGrowBy = m_nSize / 8;
            nGrowBy = (nGrowBy < 4) ? 4 : ((nGrowBy > 1024) ? 1024 : nGrowBy);
        }

        int nNewMax;
        if ( nNewSize < m_nMaxSize + nGrowBy )
            nNewMax = m_nMaxSize + nGrowBy;  // granularity
        else
            nNewMax = nNewSize;  // no slush

        ASSERT(nNewMax >= m_nMaxSize);  // no wrap around
        TYPE* pNewData = (TYPE*) new BYTE[nNewMax * sizeof(TYPE)]; // exception

        // copy new data from old
        memcpy(pNewData, m_pData, m_nSize * sizeof(TYPE));

        // construct remaining elements
        ASSERT(nNewSize > m_nSize);
        ConstructElements<TYPE>(&pNewData[m_nSize], nNewSize-m_nSize);

        delete[] (BYTE*)m_pData; // get rid of old stuff. WARNING: no destructors called
        m_pData = pNewData;
        m_nSize = nNewSize;
        m_nMaxSize = nNewMax;
    }
}

// direct access to the element data (may return NULL)
template<class TYPE, class ARG_TYPE>
inline const TYPE* CArray<TYPE, ARG_TYPE>::GetData() const
{
    return (const TYPE*)m_pData;
}

template<class TYPE, class ARG_TYPE>
inline TYPE* CArray<TYPE, ARG_TYPE>::GetData()
{
    return (TYPE*)m_pData;
}

// overloaded operator helpers
template<class TYPE, class ARG_TYPE>
inline TYPE CArray<TYPE, ARG_TYPE>::operator[](int nIndex) const
{
    return GetAt(nIndex);
}

template<class TYPE, class ARG_TYPE>
inline TYPE& CArray<TYPE, ARG_TYPE>::operator[](int nIndex)
{
    return ElementAt(nIndex);
}

// helpers
template<class TYPE, class ARG_TYPE>
void CArray<TYPE, ARG_TYPE>::_RemoveAllElements()
{
    if ( m_pData != NULL )
    {
        DestructElements<TYPE>(m_pData, m_nSize);
        delete[] (BYTE*)m_pData;
        m_pData = NULL;
    }

    m_nSize = 0;
    m_nMaxSize = 0;
}

#endif // _MSC_VER >= 1300

#endif // __CARRAY_H_
