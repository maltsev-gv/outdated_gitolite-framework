/////////////////////////////////////////////////////////////////////////////////////////
// clist.inl
//
// CList definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __CLIST_INL_
#define __CLIST_INL_

//
// inline functions
//

// attributes (head and tail)
template<class TYPE, class ARG_TYPE>
inline int CList<TYPE, ARG_TYPE>::GetCount() const
{
    return m_nCount;
}

template<class TYPE, class ARG_TYPE>
inline BOOL CList<TYPE, ARG_TYPE>::IsEmpty() const
{
    return m_nCount == 0;
}

// peek at head or tail
template<class TYPE, class ARG_TYPE>
inline TYPE& CList<TYPE, ARG_TYPE>::GetHead()
{
    ASSERT(m_pNodeHead != NULL);
    return m_pNodeHead->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE CList<TYPE, ARG_TYPE>::GetHead() const
{
    ASSERT(m_pNodeHead != NULL);
    return m_pNodeHead->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE& CList<TYPE, ARG_TYPE>::GetTail()
{
    ASSERT(m_pNodeTail != NULL);
    return m_pNodeTail->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE CList<TYPE, ARG_TYPE>::GetTail() const
{
    ASSERT(m_pNodeTail != NULL);
    return m_pNodeTail->data;
}

template<class TYPE, class ARG_TYPE>
inline POSITION CList<TYPE, ARG_TYPE>::GetHeadPosition() const
{
    return (POSITION) m_pNodeHead;
}

template<class TYPE, class ARG_TYPE>
inline POSITION CList<TYPE, ARG_TYPE>::GetTailPosition() const
{
    return (POSITION) m_pNodeTail;
}

template<class TYPE, class ARG_TYPE>
inline TYPE& CList<TYPE, ARG_TYPE>::GetNext(POSITION& rPosition) // return *Position++
{
    CNode* pNode = (CNode*) rPosition;
    ASSERT_ADDRESS(pNode, CNode);

    rPosition = (POSITION) pNode->pNext;
    return pNode->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE CList<TYPE, ARG_TYPE>::GetNext(POSITION& rPosition) const // return *Position++
{
    CNode* pNode = (CNode*) rPosition;
    ASSERT_ADDRESS(pNode, CNode);

    rPosition = (POSITION) pNode->pNext;
    return pNode->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE& CList<TYPE, ARG_TYPE>::GetPrev(POSITION& rPosition) // return *Position--
{
    CNode* pNode = (CNode*) rPosition;
    ASSERT_ADDRESS(pNode, CNode);

    rPosition = (POSITION) pNode->pPrev;
    return pNode->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE CList<TYPE, ARG_TYPE>::GetPrev(POSITION& rPosition) const // return *Position--
{
    CNode* pNode = (CNode*) rPosition;
    ASSERT_ADDRESS(pNode, CNode);

    rPosition = (POSITION) pNode->pPrev;
    return pNode->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE& CList<TYPE, ARG_TYPE>::GetAt(POSITION position)
{
    CNode* pNode = (CNode*) position;
    ASSERT_ADDRESS(pNode, CNode);

    return pNode->data;
}

template<class TYPE, class ARG_TYPE>
inline TYPE CList<TYPE, ARG_TYPE>::GetAt(POSITION position) const
{
    CNode* pNode = (CNode*) position;
    ASSERT_ADDRESS(pNode, CNode);

    return pNode->data;
}

template<class TYPE, class ARG_TYPE>
inline void CList<TYPE, ARG_TYPE>::SetAt(POSITION pos, ARG_TYPE newElement)
{
    CNode* pNode = (CNode*) pos;
    ASSERT_ADDRESS(pNode, CNode);

    pNode->data = newElement;
}

#endif // __CLIST_INL_

