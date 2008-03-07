/////////////////////////////////////////////////////////////////////////////////////////
// mtqueue.h
//
// implementation of mt-safe queue of template objects, based on std::priority_queue
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MTQUEUE_H_
#define __MTQUEUE_H_

#pragma warning(push,3)
#include <queue>
#pragma warning(pop)

//
// CMtQueueT class, NOTE: TQueue can be either std::queue or priority_queue, see help
// typdef below: class CMtQueue and class CMtPriorityQueue (override your own classes
// if you need in it)

template <class T, class TQueue >
class CMtQueueT: public TQueue
{
public:
    // constructor/destructor
    NOTW CMtQueueT();
    NOTW ~CMtQueueT();

    // modifiers/selectors
    void Put(const T& data); // exception
    void Get(T* pBuf, size_t nBufLen, size_t* pWritten); // exception. Fills pWritten with
        // 0 if there is not any written data

    NOTW size_t GetSize(); // it's better don't rely on the returned value becase the next
        // call of the function can return another size (it can be changed on another
        // thread and you didn't know it)

protected:
    // helper functions. Override the following virtual functions if you use non STL queue
    virtual NOTW const T& _Front() const { return c.front(); }

    // push/pop. _Push() pushes data to the back. _Pop() pops data from the front
    virtual void _Push(const T& data) { push(data); } // exception
    virtual NOTW void _Pop() { pop(); }

    // empty/size
    virtual NOTW bool _Empty() { return empty(); }
    virtual NOTW size_t _Size() { return (size_t) size(); }

    // mt-support
    NOTW bool _Lock() { return m_guard.Lock(); }
    NOTW bool _Unlock() { return m_guard.Unlock(); }

private:
    CCriticalSection m_guard; // mt-safe
};

#pragma warning(push,3)
// constructor/destructor
template <class T, class TQueue>
CMtQueueT<T, TQueue>::CMtQueueT()
{
}

template <class T, class TQueue>
CMtQueueT<T, TQueue>::~CMtQueueT()
{
}

// modifiers/selectors
template <class T, class TQueue>
void CMtQueueT<T, TQueue>::Put(const T& data) // exception
{
    CAutoLock lock(&m_guard);
    _Push(data); // exception. Push back
}

template <class T, class TQueue>
void CMtQueueT<T, TQueue>::Get(T* pBuf, size_t nBufLen, size_t* pWritten) // exception
{
    ASSERT(nBufLen > 0);
    ASSERT_ARRAY_ADDRESS_OR_NULL(pBuf, T, nBufLen);
    ASSERT_ADDRESS(pWritten, size_t);

    CAutoLock lock(&m_guard);

    if ( _Empty() )
    {
        *pWritten = 0;
        return; // empty queue, nothing to do
    }

    size_t nNum2Write = nBufLen; // number to write, so much as possible

    if ( _Size() < nNum2Write )
        nNum2Write = _Size(); // size of the queue is less than we can write, shrink it

    for ( size_t nI = 0; nI < nNum2Write; nI++ )
    {
        // WARNING: for queue and priority_queue we use c.front() but for another queue
        // realization you should override the method below - _Front(), and possible some
        // others
        pBuf[nI] = _Front();
        _Pop(); // pop front
    }

    ASSERT(nNum2Write > 0 && nNum2Write == nI && nNum2Write <= nBufLen);
    *pWritten = nNum2Write;
}

template <class T, class TQueue>
size_t CMtQueueT<T, TQueue>::GetSize()
{
    CAutoLock lock(&m_guard);
    return _Size();
}

#pragma warning(pop)

//
// help typedefs
//

template<class T> class CMtQueue : public CMtQueueT< T, std::queue<T> >{};
template<class T> class CMtPriorityQueue : public CMtQueueT< T, std::priority_queue<T> >{};

#endif // __MTQUEUE_H_

