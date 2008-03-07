/////////////////////////////////////////////////////////////////////////////////////////
// datagrid.cpp
//
// grid of the data implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "datagrid.h"
#include "memex.h"
#include "autoptr.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CDataGrid class
//

// constructor/destructor
CDataGrid::CDataGrid()
{
    m_nFieldsNum = 0; // there is not any field in the grid
    DBG_CODE(m_bInited = false);
}

CDataGrid::~CDataGrid()
{
}

// second level initialization
void CDataGrid::Init(UINT32 nRecsNum)
{
    ASSERT(nRecsNum > 0); // must be at least a record
    m_nRecsNum = nRecsNum;

    DBG_CODE(m_bInited = true);
}

// second level initialization
void CDataGrid::CreateField(CGridField** ppField) // exception
{
    ASSERT(m_bInited); // call init first
    ASSERT_ADDRESS(ppField, CGridField*);

    UINT32 nSize = static_cast<UINT32>(m_arData.GetSize());
    m_arData.SetSize(nSize + m_nRecsNum); // exception. Allocate extra buffer for new field

    UINT32* pData = m_arData.GetData();
    pData += nSize; // now pData points on the begging of data of the new field

    m_nFieldsNum++;
    UINT32 nFieldID = _FieldPos2FieldID(m_nFieldsNum - 1);

    m_arMaxValues.SetSize(m_nFieldsNum); // exception. Allocate new element for new field
    m_arMaxValues.SetAt(m_nFieldsNum - 1, 0); // there is not max value for new field now

    m_arDirty.SetSize(m_nFieldsNum); // exception. 
    m_arDirty.SetAt(m_nFieldsNum - 1, TRUE); // max value for new field must be calculated

    ASSERT_ARRAY_ADDRESS(pData, UINT32, m_nRecsNum); // pointer was gotten incorrectly

    // to null the data of new field (by default all new fields contain null data)
    VRF_MEMORY(MemSet(pData, 0, sizeof(UINT32) * m_nRecsNum)); // exception

    CGridField* pField = new CGridField(this, nFieldID); // exception
    *ppField = pField; // now the client is responsible for field deletion
}

// fields manipulators
UINT32 CDataGrid::GetFieldsNum() const
{
    ASSERT(m_bInited); // call init first
    return m_nFieldsNum;
}

void CDataGrid::GetField(UINT32 nFieldPos, CGridField** ppField) // exception
{
    ASSERT(m_bInited); // call init first
    ASSERT(nFieldPos < GetFieldsNum());
    ASSERT_ADDRESS(ppField, CGridField*);

    UINT32 nFieldID = _FieldPos2FieldID(nFieldPos);

    CGridField* pField = new CGridField(this, nFieldID); // exception
    *ppField = pField; // now the client is responsible for field deletion
}

// operators
const CDataGrid& CDataGrid::operator=(const CDataGrid& another)
{
    ASSERT(another.m_bInited); // try to copy not initialized grid

    if ( this != &another )
    {
        m_nRecsNum = another.m_nRecsNum;
        m_nFieldsNum = another.m_nFieldsNum;

        m_arDirty.Copy(another.m_arDirty); // WARNING: ignored exception
        m_arMaxValues.Copy(another.m_arMaxValues); // WARNING: ignored exception

        m_arData.Copy(another.m_arData); // WARNING: ignored exception
        DBG_CODE(m_bInited = true);
    }

    return *this;
}

// serialization
void CDataGrid::Load(CLoadArchiveI& ar) // exception
{
    // get grid records number
    ar >> m_nRecsNum; // exception
    ASSERT(m_nRecsNum > 0); // must be at least a record

    // get fields number for grid cell
    ar >> m_nFieldsNum; // exception
    ASSERT(m_nFieldsNum > 0); // must be at least a field

    // get fields data
    UINT32 nDataLen = m_nRecsNum * m_nFieldsNum;
    m_arData.SetSize(nDataLen); // exception

    UINT32 nRead;
    ar.Load(m_arData.GetData(), sizeof(UINT32) * nDataLen, &nRead); // exception
    VRF_FORMAT(nRead == sizeof(UINT32) * nDataLen); // exception

    m_arMaxValues.SetSize(m_nFieldsNum); // exception
	UINT32 nF;
    for(nF = 0; nF < m_nFieldsNum; nF++ )
        m_arMaxValues[nF] = 0;

    m_arDirty.SetSize(m_nFieldsNum); // exception
    for(nF = 0; nF < m_nFieldsNum; nF++ )
        m_arDirty[nF] = TRUE; // max values for all fields must be recalculated

    DBG_CODE(m_bInited = true);
}

void CDataGrid::Save(CSaveArchiveI& ar) const // exception
{
    ASSERT(m_bInited); // call init first
    ASSERT(m_nFieldsNum != 0); // attempt to save empty grid

    ar << m_nRecsNum; // exception
    ar << m_nFieldsNum; // exception

    UINT32 nDataSize = m_nRecsNum * m_nFieldsNum;
    ar.Save(m_arData.GetData(), sizeof(UINT32) * nDataSize); // exception
}

// CGridAdapterI interface
UINT32 CDataGrid::GetValue(UINT32 nFieldID, UINT32 nRec) const
{
    UINT32 nOffset = _GetRecOffset(nFieldID, nRec);
    const UINT32* pData = _GetData();

    ASSERT_ADDRESS(pData + nOffset, UINT32);
    return pData[nOffset];
}

UINT32 CDataGrid::GetMaxValue(UINT32 nFieldID)
{
    ASSERT(m_bInited); // call init first

    UINT32 nFieldPos = _FieldID2FieldPos(nFieldID);

    if ( !m_arDirty[nFieldPos] )
        return m_arMaxValues[nFieldPos]; // values of this field were not updated

    // values of given field have been updated since the last calculation of max field value, 
    // therefore we have to recalculate the new max value
    UINT32 nFieldOffset = _GetFieldOffset(nFieldID);
    UINT32* pData = _GetData() + nFieldOffset; // now pData points on given field data

    UINT32 nMaxV = 0;
    for ( UINT32 nR = 0; nR < m_nRecsNum; nR++ )
    {
        ASSERT_ADDRESS(pData + nR, UINT32);

        if ( nMaxV < pData[nR] )
            nMaxV = pData[nR];
    }

    m_arMaxValues[nFieldPos] = nMaxV;
    m_arDirty[nFieldPos] = FALSE;

    return nMaxV;
}

void CDataGrid::SetValue(UINT32 nFieldID, UINT32 nRec, UINT32 nValue)
{
    UINT32 nOffset = _GetRecOffset(nFieldID, nRec);
    UINT32* pData = _GetData();

    ASSERT_ADDRESS(pData + nOffset, UINT32);
    pData[nOffset] = nValue;

    UINT32 nFiedPos = _FieldID2FieldPos(nFieldID);
    m_arDirty[nFiedPos] = TRUE; // now max value in cache is not valid
}

// helper functions
UINT32 CDataGrid::_GetFieldOffset(UINT32 nFieldID) const
{
    UINT32 nFieldPos = _FieldID2FieldPos(nFieldID);
    UINT32 nOffset = nFieldPos * m_nRecsNum;

    ASSERT(nOffset < (UINT32)m_arData.GetSize()); // offset is incorrect
    return nOffset;
}

UINT32 CDataGrid::_GetRecOffset(UINT32 nFieldID, UINT32 nRec) const
{
    ASSERT(nRec < m_nRecsNum);

    // get data offset for the given fiels
    UINT32 nFieldOffset = _GetFieldOffset(nFieldID);
    UINT32 nRecOffset = nFieldOffset + nRec;

    ASSERT(nRecOffset < (UINT32)m_arData.GetSize()); // offset is incorrect
    return nRecOffset;
}

UINT32 CDataGrid::_FieldID2FieldPos(UINT32 nFieldID) const
{
    ASSERT(nFieldID < m_nFieldsNum);
    return nFieldID; // field ID is field position in this implementation
}

UINT32 CDataGrid::_FieldPos2FieldID(UINT32 nFieldPos) const
{
    ASSERT(nFieldPos < m_nFieldsNum);
    return nFieldPos; // field ID is field position in this implementation
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CGridField class
//

// cosntructor/destructor
CGridField::CGridField(CGridAdapterI* pAdapter, UINT32 nFieldID)
{
    ASSERT_ADDRESS(pAdapter, CGridAdapterI);
    m_pAdapter = pAdapter;
    m_nFieldID = nFieldID;
}

CGridField::~CGridField()
{
}

// field value operators
UINT32 CGridField::GetValue(UINT32 nRec) const
{
    ASSERT_ADDRESS(m_pAdapter, CGridAdapterI); // it seems, grid was deleted early than field
    return m_pAdapter->GetValue(m_nFieldID, nRec);
}

UINT32 CGridField::GetMaxValue()
{
    ASSERT_ADDRESS(m_pAdapter, CGridAdapterI); // it seems, grid was deleted early than field
    return m_pAdapter->GetMaxValue(m_nFieldID);
}

void CGridField::SetValue(UINT32 nRec, UINT32 nValue)
{
    ASSERT_ADDRESS(m_pAdapter, CGridAdapterI); // it seems, grid was deleted early than field
    m_pAdapter->SetValue(m_nFieldID, nRec, nValue);
}

