/////////////////////////////////////////////////////////////////////////////////////////
// maptypes.h
//
// compatible map data types
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __MAPTYPES_H_
#define __MAPTYPES_H_

//
// CMapPoint type
//

class CMapPoint
{
public:
    // constructor/destructor
    NOTW CMapPoint(); // call Set method for initialization of map point
    NOTW CMapPoint(FLOAT64 nX, FLOAT64 nY);
    NOTW ~CMapPoint();

    // second level initialization
    NOTW void Set(FLOAT64 nX, FLOAT64 nY);
    NOTW void SetLatLon(double nLat, double nLon);

    // implementation
    NOTW FLOAT64 GetX() const; // asserts if point is empty
    NOTW FLOAT64 GetY() const; // asserts if point is empty

    NOTW double GetLat() const; // asserts if point is empty
    NOTW double GetLon() const; // asserts if point is empty

    NOTW void SetEmpty(); // sets invalid value for all map point members
    NOTW bool IsEmpty() const; // returns true if map point is empty

    NOTW CRectF64 GetBoundBox() const; // returns true bound box for point. Asserts if point
        // is not defined

    // point convertors
    NOTW CPointF64 ToPointF64() const; // returns CPointF64 equivalent
    NOTW CPoint ToCPoint() const; // returns CPoint equivalent of CMapPoint. WARNING: 
        // precision is lost

    // overload operators
    NOTW const CMapPoint& operator =(const CMapPoint& another);
    // TODO: need to implement more functions such as comparison, assignment, serialization

    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar) const; // exception

private:
    FLOAT64 m_nX;
    FLOAT64 m_nY;

    bool m_bEmpty;
};

//
// CMapLine type
//

class CMapLine
{
public:
    // constructor/destructor
    NOTW CMapLine(); // call Set method for initialization of map line
    NOTW CMapLine(const CMapPoint& pntStart, const CMapPoint& pntEnd);
    NOTW ~CMapLine();

    // second level initialization
    NOTW void Set(const CMapPoint& pntStart, const CMapPoint& pntEnd);
        // asserts if try to set empty point as start or stop

    // implementation
    NOTW CMapPoint GetStart() const; // asserts if start point is empty
    NOTW CMapPoint GetEnd() const; // asserts if stop point is empty

    NOTW void SetEmpty(); // sets invalid value for all map line members
    NOTW bool IsEmpty() const; // returns true if map line is empty
    NOTW CRectF64 GetBoundBox() const; // returns true bound box for line. Asserts if line
        // is not defined

    // overload operators
    NOTW const CMapLine& operator =(const CMapLine& another);
    // TODO: need to implement more functions such as comparison, assignment, serialization

    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar) const; // exception

private:
    CMapPoint m_pntStart; // point of start
    CMapPoint m_pntEnd; // point of end

    bool m_bEmpty;
};

//
// CMapRect type
//

class CMapRect
{
public:
    // constructor/destructor. WARNING: rect must be normalized (right bound must be greater
    // than left and top is greater than bottom)
    NOTW CMapRect(); // call Set method for rect initialization
    NOTW CMapRect(const CRectF64& rect);
    NOTW CMapRect(FLOAT64 nLeft, FLOAT64 nTop, FLOAT64 nRight, FLOAT64 nBottom);
    NOTW CMapRect(const CMapPoint& pntLT, const CMapPoint& pntRB);
    NOTW ~CMapRect();

    // second level initialization. Following functions assert if rect is not normalized
    NOTW void Set(FLOAT64 nLeft, FLOAT64 nTop, FLOAT64 nRight, FLOAT64 nBottom);
    NOTW void Set(const CMapPoint& pntLT, const CMapPoint& pntRB);
        // asserts if one of given points is empty

    // implementation
    NOTW void SetEmpty(); // sets invalid value for all rect members 
    NOTW bool IsEmpty() const; // returns true if map rect is empty
    NOTW CRectF64 GetBoundBox() const; // returns true bound box for rect. Asserts if rect
        // is not defined

    NOTW FLOAT64 GetWidth() const;
    NOTW FLOAT64 GetHeight() const;

    // points retrieval. Asserts if returned point is empty
    NOTW CMapPoint GetLeftTop() const;
    NOTW CMapPoint GetRightTop() const;
    NOTW CMapPoint GetRightBottom() const;
    NOTW CMapPoint GetLeftBottom() const;

    // overload operators
    NOTW const CMapRect& operator =(const CMapRect& another);
    // TODO: need to implement more functions such as comparison, assignment, serialization

    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar) const; // exception

private:
    FLOAT64 m_nLeft;
    FLOAT64 m_nTop;
    FLOAT64 m_nRight;
    FLOAT64 m_nBottom;

    bool m_bEmpty;
};

//
// CMapCircle type
//

class CMapCircle
{
public:
    // constructor/destructor
    NOTW CMapCircle(); // call Set method for circle initialization
    NOTW CMapCircle(const CRectF64& rect);
    NOTW CMapCircle(const CMapRect& rcBound);
    NOTW ~CMapCircle();

    // second level initialization
    NOTW void Set(const CMapRect& rcBound); // asserts if rect bound is empty

    // implementation
    NOTW CMapRect GetBound() const; // asserts if returned rect is empty

    NOTW void SetEmpty(); // sets invalid value for all circle members
    NOTW bool IsEmpty() const; // returns true if map circle is empty
    NOTW CRectF64 GetBoundBox() const; // returns true bound box for circle. Asserts if circle
        // is not defined

    // overload operators
    NOTW const CMapCircle& operator =(const CMapCircle& another);
    // TODO: need to implement more functions such as comparison, assignment, serialization
    
    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar) const; // exception

private:
    CMapRect m_rcBound;
    bool m_bEmpty;
};

//
// CMapRing type
//

class CMapRing
{
public:
    // constructor/destructor
    NOTW CMapRing(); // call Set method for ring initialization
    NOTW CMapRing(const CMapCircle& inner, const CMapCircle& outer);
    NOTW ~CMapRing();

    // second level initialization
    NOTW void Set(const CMapCircle& inner, const CMapCircle& outer);
        // assert if rect bound is empty. WARNING: inner circle must lie inside the outer

    // implementation
    NOTW CMapCircle GetInner() const; // asserts if inner is empty
    NOTW CMapCircle GetOuter() const; // asserts if outer is empty

    NOTW void SetEmpty(); // sets invalid value for all ring members
    NOTW bool IsEmpty() const; // returns true if map ring is empty
    NOTW CRectF64 GetBoundBox() const; // returns true bound box for ring. Asserts if ring
        // is not defined

    // overload operators
    NOTW const CMapRing& operator =(const CMapRing& another);
    // TODO: need to implement more functions such as comparison, assignment, serialization
    
    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar) const; // exception

private:
    CMapCircle m_inner;
    CMapCircle m_outer;

    bool m_bEmpty;
};

//
// CMapPie type
//

class CMapPie
{
public:
    // constructor/destructor
    NOTW CMapPie(); // call Set method for ring initialization
    NOTW CMapPie(const CMapCircle& inner, const CMapCircle& outer, UINT16 nStart, 
                                                                          UINT16 nStop);
    NOTW ~CMapPie();

    // second level initialization
    NOTW void Set(const CMapCircle& inner, const CMapCircle& outer, UINT16 nInner, 
                                                                          UINT16 nOuter);
        // assert if rect bound is empty. WARNING: inner circle must lie inside the outer

    // implementation
    NOTW CMapCircle GetInner() const; // asserts if inner is empty
    NOTW CMapCircle GetOuter() const; // asserts if outer is empty

    NOTW UINT16 GetStartAngle() const;
    NOTW UINT16 GetStopAngle() const;

    NOTW void SetEmpty(); // sets invalid value for all pie members
    NOTW bool IsEmpty() const; // returns true if map pie is empty
    NOTW CRectF64 GetBoundBox() const; // returns true bound box for ring. Asserts if ring
        // is not defined

    // overload operators
    NOTW const CMapPie& operator =(const CMapPie& another);
    // TODO: need to implement more functions such as comparison, assignment
    
    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar) const; // exception

private:
    CMapCircle m_inner;
    CMapCircle m_outer;

    UINT16 m_nStartAngle;
    UINT16 m_nStopAngle;

    bool m_bEmpty;
};

//
// CMapCross type
//

class CMapCross: public CMapPoint
{
public:
    // constructor/destructor
    NOTW CMapCross() // call Set method for initialization of map point
    {
    }

    NOTW CMapCross(FLOAT64 nX, FLOAT64 nY)
        : CMapPoint(nX, nY)
    {
    }
    
    NOTW ~CMapCross()
    {
    }

private:
};


//
// CMapTAComposite type
//

class CMapTAComposite
{
public:
    //constructor/destructor
    NOTW CMapTAComposite():
        m_cpRing(),
        m_cpBS(),
        m_cpPosition(),
        m_bIsEmpty(true)
        { }

    NOTW CMapTAComposite( CMapRing &p_rRing,
                          CMapPoint &p_rBS,
                          CMapPoint &p_rPosition ):
        m_cpRing( p_rRing.GetInner(), p_rRing.GetOuter() ),
        m_cpBS( p_rBS.GetX(), p_rBS.GetY() ),
        m_cpPosition( p_rPosition.GetX(), p_rPosition.GetY() ),
        m_bIsEmpty(false)
        { }

    NOTW ~CMapTAComposite(){}

    NOTW bool IsEmpty() const{ return m_bIsEmpty;} // returns true if map point is empty

    NOTW void GetRing(CMapRing &p_rRing) const
    {
        p_rRing.Set(m_cpRing.GetInner(), m_cpRing.GetOuter() );
    };
    
    NOTW void GetBS(CMapPoint &p_rBS) const
    {
        p_rBS.Set(m_cpBS.GetX(), m_cpBS.GetY());
    };

    NOTW void GetPosition(CMapPoint &p_rPosition) const
    {
        p_rPosition.Set(m_cpPosition.GetX(), m_cpPosition.GetY());
    };

private:
    CMapRing  m_cpRing;
    CMapPoint m_cpBS;
    CMapPoint m_cpPosition;
    bool m_bIsEmpty;
};


#include "maptypes.inl"

#endif // __MAPTYPES_H_

