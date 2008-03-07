/////////////////////////////////////////////////////////////////////////////////////////
// stackmem.h
//
// helpers used for creating and managing buffers
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __STACKMEM_H_
#define __STACKMEM_H_

//
// CStackMem class
//
// try to allocate asked buffer on the stack, if it's impossible then allocates the buffer
// on the heap

class CStackMem
{
public:
    // constructor/destructor
    NOTW CStackMem();
    NOTW ~CStackMem(); // destroys allocated memory

    // memory allocation. // WARNING: allocated buffer will be destroyed in the destructor
    // Therefore if need to use the buffer after the object death, you have to copy the
    // buffer
    void* Allocate(size_t nSize); // exception. Allocate requested buffer in bytes. Removes
        // old buffer, therefore can be called several times

protected:
    // hooks for derived classes
    virtual NOTW UINT32 _GetStackBufSize() = 0;
    virtual NOTW void* _GetStackBuf() = 0;

private:
    void* m_pBuf; // buffer on the heap, used in case if stack buffer is not enough to fit
        // requested data
    size_t m_nSize; // size of the heap buffer
};

//
// DECLARE_STACK_MEM macros
//

#define DECLARE_STACK_MEM_BUFFER(CLASS_NAME, BUF_SIZE)\
\
class CLASS_NAME : public CStackMem\
{\
public:\
    /* constructor/destructor*/\
    NOTW CLASS_NAME() {}\
    NOTW ~CLASS_NAME() {}\
\
protected:\
    /* hooks of base class*/\
    virtual NOTW size_t _GetStackBufSize(){ return sizeof(m_buf); }\
    virtual NOTW void* _GetStackBuf() { return (void*)m_buf; }\
\
private:\
    BYTE m_buf[BUF_SIZE];\
};

//
// some stackmem definitions
//
DECLARE_STACK_MEM_BUFFER(CStackMem16b,  16);
DECLARE_STACK_MEM_BUFFER(CStackMem32b,  32);
DECLARE_STACK_MEM_BUFFER(CStackMem64b,  64);
DECLARE_STACK_MEM_BUFFER(CStackMem128b, 128);
DECLARE_STACK_MEM_BUFFER(CStackMem256b, 256);
DECLARE_STACK_MEM_BUFFER(CStackMem512b, 512);
DECLARE_STACK_MEM_BUFFER(CStackMem1k,   1024);

//
// CStackMemT class
//
// WARNING: don't define too long buffer on the stack, because it can occur stack overflow

template<class TType, int TSize>
class CStackMemT : public CStackMem
{
public:
    // constructor/destructor
    NOTW CStackMemT() {}
    NOTW ~CStackMemT() {}

    // memory allocation
    TType* Allocate(size_t nNums); // exception, allocates buffer nNums * sizeof(TType)

protected:
    // hooks of base classes
    virtual NOTW UINT32 _GetStackBufSize(){ return sizeof(m_buf); }
    virtual NOTW void* _GetStackBuf() { return (void*)m_buf; }

private:
    TType m_buf[TSize];
};

// memory allocation
template<class TType, int TSize>
TType* CStackMemT<TType, TSize>::Allocate(size_t nNums) // exception
{
    return (TType*)CStackMem::Allocate(sizeof(TType) * nNums); // exception
}

#endif //__STACKMEM_H_

