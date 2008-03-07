/////////////////////////////////////////////////////////////////////////////////////////
// mapshapeh.h
//
// map shape helpers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MAPSHAPEH_H_
#define __MAPSHAPEH_H_

// forward declaration
class CLoadArchiveI;
class CSaveArchiveI;
class CMapShape;

//
// serialization
//

void LoadShape(CLoadArchiveI& ar, CP<CMapShape>* pcpShape); // exception
void SaveShape(CSaveArchiveI& ar, const CP<CMapShape>& cpShape); // exception

#endif // __MAPSHAPEH_H_

