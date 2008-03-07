/////////////////////////////////////////////////////////////////////////////////////////
// ProgressPartPathed.h
//
// ProgressPartPathed indicator implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __PROGRESSPARTPATHED_H_
#define __PROGRESSPARTPATHED_H_

#include <ui\progpart.h>

//
// CProgressPartPathed class
//

//CProgressPartPathed added 'pathed' functionality for SetTitle
//method.
//So that it transmits to the m_pProgress pathed values 
//example 'title of m_pProgress'\'title of CProgressPartPathed' 
#pragma warning(disable : 4355)

class CProgressPartPathed: public CProgressPart, public CAutoDelImpl<CProgressPart>
{
public:
    //destructor
    // set old title in the parent CProgressI
    virtual ~CProgressPartPathed();

    // CProgressI interface
    virtual NOTW void SetTitle(LPCTSTR lpszName);

    //production factory
    //creates and initialise an instance of CProgressPartPathed 
    static CP<CProgressPart> 
        CreateInstance( UINT32 nPartsNum, CProgressI* pProgress ); 
private:
    CProgressPartPathed():
        CProgressPart(), CAutoDelImpl<CProgressPart>(this)
        { m_strOldTitle[0]=0;}
private:
    static const UINT32 m_scuiMaxPath;
    TCHAR m_strOldTitle[_MAX_PATH];
};

#pragma warning(default : 4355)

#endif