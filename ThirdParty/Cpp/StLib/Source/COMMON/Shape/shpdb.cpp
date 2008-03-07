/////////////////////////////////////////////////////////////////////////////////////////
// shpdb.cpp
//
// shape file database access classes
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "shpdb.h"
#include "shpdbll.h"
#include "shapeim.h"
#include "arcim.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////////////
//
// CIndexDatabase class
//

// constructor/destructor
CIndexDatabase::CIndexDatabase() : m_pShxFile(0), m_nRecords(0)
{
}

CIndexDatabase::~CIndexDatabase()
{
    Close();
}

// second level Init
void CIndexDatabase::Open(LPCTSTR lpszFileName) // exception
{
    ASSERT_STRING(lpszFileName);

TRY
{
    m_pShxFile = new CFileArchiveIm; // exception
    m_pShxFile->Init(lpszFileName, NOpenFlags::ModeRead); // exception

    CLoadArchiveI& ar = static_cast<CLoadArchiveI&>(*m_pShxFile);

    CShpFileHeader shxHeader; // format of .shx header are the same to .shp
    shxHeader.Load(ar); // exception. Normalizes byte order inside

    ASSERT(shxHeader.IsLoaded()); // has to be loaded, otherwise threw an exception
    VRF_FORMAT(CShpFileHeader::CheckShxHeader(&shxHeader)); // exception

    // calc number of records
    ASSERT(shxHeader.m_fileLength >= 0); // must be checked by the above function
    UINT32 nSize = shxHeader.m_fileLength;

    m_nRecords = (nSize - sizeof(SShpFileHeader)) / sizeof(SShxRecordHeader);
}
CATCH_ALL(e)
{
    Close(); // to return the object in state like before calling
    THROW_LAST(); // exception
}
END_CATCH_ALL
}

// main interface
void CIndexDatabase::GetShapeInfo(UINT32 nRec, CShapeOffsetAndLength* pShape) // exception
{
    ASSERT(_IsOpen()); // open first
    ASSERT_ADDRESS(pShape, CShapeOffsetAndLength);
    ASSERT(nRec < m_nRecords);

    CLoadArchiveI& ar = static_cast<CLoadArchiveI&>(*m_pShxFile);

    CShxRecordHeader recH; // loader of shx record header
    recH.Load(ar, nRec); // exception. Normalizes byte order inside

    ASSERT(recH.IsLoaded()); // has to be loaded, otherwise threw an exception

    pShape->m_nLength = recH.m_contentLength; // in bytes
    pShape->m_nOffset = recH.m_offset; // in bytes
}

// close file
void CIndexDatabase::Close()
{
    if ( m_pShxFile != 0 )
    {
        delete m_pShxFile;
        m_pShxFile = 0;
    }
    else
        ASSERT(m_nRecords == 0); // m_pShxFile is allocated before records number init

    m_nRecords = 0;
}

UINT32 CIndexDatabase::GetRecordsNumber() const
{
    ASSERT(_IsOpen()); // open first
    return m_nRecords;
}

/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////////////////////
//
// CShapeDatabase class
//
// Shape file interface. dbf part of shape file is not included
//

// consts
const TCHAR CShapeDatabase::m_szSHP_EXT[] = _T(".shp");
const TCHAR CShapeDatabase::m_szSHX_EXT[] = _T(".shx");

// helpers
void CShapeDatabase::_CloseFiles()
{
    if ( m_pShpFile )
    {
        delete m_pShpFile;
        m_pShpFile = 0;
    }

    m_shxDB.Close(); // nothing happens if index database wasn't opened
}

// constrcutor/destructor
CShapeDatabase::CShapeDatabase() : m_pShpFile(0)
{
}

CShapeDatabase::~CShapeDatabase()
{
    _CloseFiles();
}

// second level initialization
void CShapeDatabase::Open(LPCTSTR lpszFileName) // exception
{
    ASSERT_STRING(lpszFileName);
    VRF_NOT_SUPPORTED(!_IsOpen()); // exception. open only once

TRY
{
    m_pShpFile = new CFileArchiveIm; // exception
    m_pShpFile->Init(lpszFileName, NOpenFlags::ModeRead); // exception

    CLoadArchiveI& ar = static_cast<CLoadArchiveI&>(*m_pShpFile);
    m_shpHeader.Load(ar); // exception

    ASSERT(m_shpHeader.IsLoaded()); // has to be loaded, otherwise threw an exception
    VRF_FORMAT(CShpFileHeader::CheckShpHeader(&m_shpHeader)); // exception

    TCHAR szDrive[_MAX_DRIVE];
    TCHAR szDir[_MAX_DIR];
    TCHAR szFName[_MAX_FNAME];
    _tsplitpath(lpszFileName, szDrive, szDir, szFName, NULL);

    // accoroding to ESRI's specification: index file has the same title name like the main 
    // file and specific extension .shx
    TCHAR szShxFile[_MAX_PATH + 1];
    _tmakepath(szShxFile, szDrive, szDir, szFName, m_szSHX_EXT); // just change extension

    // WARNING: we rely on fact that index file always is present near the main file. We don't
    // support the case when index file is absent at all
    m_shxDB.Open(szShxFile); // exception. Opens the file for reading (we don't support any 
        // modes expect read-only in this version)
}
CATCH_ALL(e)
{
    _CloseFiles();
    THROW_LAST();
}
END_CATCH_ALL
}

// object type
UINT32 CShapeDatabase::GetShapeType() const
{
    ASSERT(_IsOpen()); // open file first
    return m_shpHeader.m_shapeType;
}

// map extent
void CShapeDatabase::GetBoundBox(CRectFloat64* pRect) const
{
    ASSERT_ADDRESS(pRect, CRectFloat64);
    ASSERT(_IsOpen()); // open file first
    ASSERT(m_shpHeader.IsLoaded());

    *pRect = m_shpHeader.m_bndBox;
}

// record functions
UINT32 CShapeDatabase::GetRecordsNumber() const
{
    ASSERT(_IsOpen()); // open file first
    return m_shxDB.GetRecordsNumber();
}

CP<CShapeF64I> CShapeDatabase::GetRecord(UINT32 nRec) // exception
{
    ASSERT(nRec < GetRecordsNumber()); // open file first

    // get offset of required record
    CShapeOffsetAndLength offset;
    m_shxDB.GetShapeInfo(nRec, &offset); // exception

    INT32 nOffset = offset.m_nOffset; // record offset
    VRF_FORMAT(nOffset >= sizeof(SShpFileHeader) && nOffset < m_shpHeader.m_fileLength); 
        // exception. Offset is incorrect

    CLoadArchiveI& ar = static_cast<CLoadArchiveI&>(*m_pShpFile);

    // create record of proper shape type
    CShapeRecordFactory fact;
    CP<CShapeF64I> cpRec = fact.CreateRecord(m_shpHeader.m_shapeType, ar, nOffset); // exception

    return cpRec;
}
