/////////////////////////////////////////////////////////////////////////////////////////
// datagrid.h
//
// data grid implementation
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __DATAGRID_H_
#define __DATAGRID_H_

// forward declaration
class CGridField;

//
// CGridAdapterI class
//
// All grid fields must write/read values to/from the grid with using of such adapter only.
// It is necessary because number of fields could be changed and all offsets will be changed.
// WARNING_MT: as several clients can change the same field simultaneously from different
// threads, so you have to synchronize methods

class CGridAdapterI
{
public:
    // main interface
    virtual NOTW UINT32 GetValue(UINT32 nFieldID, UINT32 nRec) const = 0;
    virtual NOTW UINT32 GetMaxValue(UINT32 nFieldID) = 0;
    virtual NOTW void SetValue(UINT32 nFieldID, UINT32 nRec, UINT32 nValue) = 0;
};



//
// CDataGrid class
//
// TODO: need to implement others way of data allocation, for example temp file etc.

class CDataGrid : private CGridAdapterI
{
public:
    // constructor/destructor
    NOTW CDataGrid();
    NOTW ~CDataGrid();

    // second level initialization
    NOTW void Init(UINT32 nRecsNum);

    // fields creation.WARNING: you have to delete any returning field manually, but be careful,
    // it must die ealy than grid, because it keeps reference on grid
    void CreateField(CGridField** ppField); // exception. Creates new field with null data.
        // Changes the value returned by GetFieldsNum method

    // fields operators
    NOTW UINT32 GetFieldsNum() const; // returns number of the fields that exist at the current
        // moment. Call of CreateField method changes fields number
    void GetField(UINT32 nFieldPos, CGridField** ppField); // exception. Returns snapshot of
        // grid field. WARNING: if you get fields with the same position then they will share
        // grid data. Asserts if field position is incorrect

    // implementation
    NOTW UINT32 GetRecsNum() const { ASSERT(m_bInited); return m_nRecsNum; }

    // overload operators
    NOTW const CDataGrid& operator=(const CDataGrid& another); // WARNING: exception is ignored
        // inside

    // serialization
    void Load(CLoadArchiveI& ar); // exception
    void Save(CSaveArchiveI& ar) const; // exception

private:
    // CGridAdapterI interface. WARNING_MT: not mt-safe
    virtual NOTW UINT32 GetValue(UINT32 nFieldID, UINT32 nRec) const;
    virtual NOTW UINT32 GetMaxValue(UINT32 nFieldID);
    virtual NOTW void SetValue(UINT32 nFieldID, UINT32 nRec, UINT32 nValue);

    // data accessors
    NOTW UINT32* _GetData() { ASSERT(m_bInited); return m_arData.GetData(); }
    NOTW const UINT32* _GetData() const { ASSERT(m_bInited); return m_arData.GetData(); }

    // offset helpers
    NOTW UINT32 _GetFieldOffset(UINT32 nFieldID) const;
    NOTW UINT32 _GetRecOffset(UINT32 nFieldID, UINT32 nRec) const;

    // ID conversion
    NOTW UINT32 _FieldID2FieldPos(UINT32 nFieldID) const;
    NOTW UINT32 _FieldPos2FieldID(UINT32 nFieldPos) const;

private:
    UINT32 m_nRecsNum;
    UINT32 m_nFieldsNum;

    CArray<BOOL, BOOL> m_arDirty; // TODO: must be removed on bit array in the future
    CArray<UINT32, UINT32> m_arMaxValues; // cache of max field values. Size of array is equal
        // to fields number. Contains valid value only if dirty flag is not set for proper field

    CArray<UINT32, UINT32&> m_arData; // contains data for all fields. Size of the array always
        // must be equal to m_nRecsNum * m_nFieldsNum

    // TODO: need to implement others way of data allocation, for example temp file etc.

#ifdef _DEBUG
    bool m_bInited; // false if Init has been never called
#endif
};

//
// CGridField class
//
// this class is just snapshot of the grid field. WARNING: instance of the field must not die 
// later than grid.

class CGridField
{
public:
    // destructor
    NOTW ~CGridField();

    // field value operators. Asserts if record position is incorrect
    NOTW UINT32 GetValue(UINT32 nRec) const;
    NOTW UINT32 GetMaxValue();
    NOTW void SetValue(UINT32 nRec, UINT32 nValue);

private:
    // hidden constructor. Could be created from DataGrid only
    NOTW CGridField(CGridAdapterI* pAdapter, UINT32 nFieldID);

    // friends
    friend class CDataGrid;

private:
    CGridAdapterI* m_pAdapter;
    UINT32 m_nFieldID;
};

#endif // __DATAGRID_H_
