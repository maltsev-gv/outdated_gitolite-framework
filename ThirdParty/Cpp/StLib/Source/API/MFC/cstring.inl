/////////////////////////////////////////////////////////////////////////////////////////
// cstring.inl
//
// inline function for CString
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CSTRING_INL_
#define __CSTRING_INL_

//
// inline functions
//

inline CStringData* CString::GetData() const
{
    ASSERT(m_pchData != NULL); 
    return ((CStringData*)m_pchData) - 1; 
}

inline const CString& CString::operator=(const unsigned char* lpsz)
{
    *this = (LPCSTR)lpsz;
    return *this;
}

#ifdef _UNICODE
inline const CString& CString::operator+=(char ch)
{
    *this += (TCHAR)ch;
    return *this;
}

inline const CString& CString::operator=(char ch)
{
    *this = (TCHAR)ch;
    return *this;
}

inline CString __stdcall operator+(const CString& string, char ch)
{
    return string + (TCHAR)ch;
}

inline CString __stdcall operator+(char ch, const CString& string)
{
    return (TCHAR)ch + string;
}
#endif

inline int CString::GetAllocLength() const
{
    return GetData()->nAllocLength;
}


inline CString::operator LPCTSTR() const
{
    return m_pchData;
}

inline int PASCAL CString::SafeStrlen(LPCTSTR lpsz)
{
    return (lpsz == NULL) ? 0 : lstrlen(lpsz);
}

inline TCHAR CString::GetAt(int nIndex) const
{
    ASSERT(nIndex >= 0);
    ASSERT(nIndex < GetData()->nDataLength);
    return m_pchData[nIndex];
}

inline TCHAR CString::operator[](int nIndex) const
{
    // same as GetAt
    ASSERT(nIndex >= 0);
    ASSERT(nIndex < GetData()->nDataLength);
    return m_pchData[nIndex];
}

inline bool __stdcall operator==(const CString& s1, const CString& s2)
    { return s1.Compare(s2) == 0; }
inline bool __stdcall operator==(const CString& s1, LPCTSTR s2)
    { return s1.Compare(s2) == 0; }
inline bool __stdcall operator==(LPCTSTR s1, const CString& s2)
    { return s2.Compare(s1) == 0; }
inline bool __stdcall operator!=(const CString& s1, const CString& s2)
    { return s1.Compare(s2) != 0; }
inline bool __stdcall operator!=(const CString& s1, LPCTSTR s2)
    { return s1.Compare(s2) != 0; }
inline bool __stdcall operator!=(LPCTSTR s1, const CString& s2)
    { return s2.Compare(s1) != 0; }
inline bool __stdcall operator<(const CString& s1, const CString& s2)
    { return s1.Compare(s2) < 0; }
inline bool __stdcall operator<(const CString& s1, LPCTSTR s2)
    { return s1.Compare(s2) < 0; }
inline bool __stdcall operator<(LPCTSTR s1, const CString& s2)
    { return s2.Compare(s1) > 0; }
inline bool __stdcall operator>(const CString& s1, const CString& s2)
    { return s1.Compare(s2) > 0; }
inline bool __stdcall operator>(const CString& s1, LPCTSTR s2)
    { return s1.Compare(s2) > 0; }
inline bool __stdcall operator>(LPCTSTR s1, const CString& s2)
    { return s2.Compare(s1) < 0; }
inline bool __stdcall operator<=(const CString& s1, const CString& s2)
    { return s1.Compare(s2) <= 0; }
inline bool __stdcall operator<=(const CString& s1, LPCTSTR s2)
    { return s1.Compare(s2) <= 0; }
inline bool __stdcall operator<=(LPCTSTR s1, const CString& s2)
    { return s2.Compare(s1) >= 0; }
inline bool __stdcall operator>=(const CString& s1, const CString& s2)
    { return s1.Compare(s2) >= 0; }
inline bool __stdcall operator>=(const CString& s1, LPCTSTR s2)
    { return s1.Compare(s2) >= 0; }
inline bool __stdcall operator>=(LPCTSTR s1, const CString& s2)
    { return s2.Compare(s1) <= 0; }

#endif // __CSTRING_INL_