/////////////////////////////////////////////////////////////////////////////////////////
// cplex.h
//
// CPlex definition. NOTE: the following code was taken from MFC with some modification
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __AFXPLEX_H__
#define __AFXPLEX_H__

//
// CPlex struct
//
// warning variable length structure

struct CPlex
{
    CPlex* pNext;
    // BYTE data[maxNum*elementSize];

    void* data() { return this+1; }

    // like 'calloc' but no zero fill, may throw memory exceptions
    static CPlex* PASCAL Create(CPlex*& head, UINT nMax, UINT cbElement);
    void FreeDataChain(); // free this one and links
};

#endif //__AFXPLEX_H__

