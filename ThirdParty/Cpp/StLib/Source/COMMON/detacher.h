/////////////////////////////////////////////////////////////////////////////////////////
// detacher.h
//
// simple ditachers implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __DETACHER_H_
#define __DETACHER_H_

//
// CDetacher class
//
// auto detacher of object handle. T object must have Detach() method

template <class T>
class CDetacher
{
public:
    // constructor/destructor
    CDetacher(T& object) : m_object(object) {}
    CDetacher(T* pObject) : m_object(*pObject) {}
    ~CDetacher() { m_object.Detach(); }

private:
    T& m_object;
};

#endif // __DETACHER_H_
