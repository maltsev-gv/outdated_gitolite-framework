/////////////////////////////////////////////////////////////////////////////////////////
// ProgressPartPathed.cpp
//
// CProgressPartPathed implementation
/////////////////////////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include <ui\ProgressPartPathed.h>
#include <ui\nullprog.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

//CProgressPartPathed implementation

const UINT32 CProgressPartPathed::m_scuiMaxPath = _MAX_PATH;

CProgressPartPathed::~CProgressPartPathed()
{
    if( _tcslen(m_strOldTitle)>0 )
    {
        CProgressPart::SetTitle( m_strOldTitle );
    }
    else
    {
        CProgressPart::SetTitle( _T("") );
    }
}

// CProgressI interface
void CProgressPartPathed::SetTitle(LPCTSTR lpszName)
{
    if( _tcslen( m_strOldTitle )>0 )
    {
        TCHAR strBuff[m_scuiMaxPath];
        _tcscpy( strBuff, m_strOldTitle );
        _tcscat( strBuff, _T("\\"));
        _tcscat( strBuff, lpszName);
        CProgressPart::SetTitle( strBuff );
    }
    else
    {
        CProgressPart::SetTitle( lpszName );
    }
}

//production factory
//creates and initialise an instance of CProgressPartPathed 
CP<CProgressPart> CProgressPartPathed::CreateInstance( UINT32 nPartsNum, CProgressI* pProgress )
{
    CProgressPartPathed * p=0;
    typedef CP<CProgressPart> CProgressPartPtr;
    CProgressPartPtr pProgressPartPathed = 
        CProgressPartPtr(  p = new CProgressPartPathed );
    ASSERT( !pProgressPartPathed.IsNull() );
    //Init
    if( 0 != pProgress )
    {
        pProgressPartPathed->Init( nPartsNum, pProgress );
    }
    else
    {
		CNullProgress prgNull;
        pProgressPartPathed->Init( nPartsNum, &prgNull );
    }
    UINT32 uiMaxPath;
    p->GetTitle( 
        p->m_strOldTitle, 
        p->m_scuiMaxPath, &uiMaxPath );
    //
    return pProgressPartPathed;
}

