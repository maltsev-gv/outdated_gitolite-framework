/////////////////////////////////////////////////////////////////////////////////////////
// arci.h
//
// save/load archive interface declaration
/////////////////////////////////////////////////////////////////////////////////////////

#ifndef __ARCI_H_
#define __ARCI_H_

//
// QArcOffset::Enum enum
//

namespace QArcOffset
{
enum Enum
{
    begin,  // move the object pointer lOff bytes forward from the beginning of the object.
    current,// move the file pointer lOff bytes from the current position in the object.
    end     // move the file pointer lOff bytes from the end of the object.
};
} // namespace

//
// CLoadArchiveI class
//

class CLoadArchiveI
{
public:
    virtual void Load(void* pBuffer, UINT32 nBufLen, UINT32* pnRead) = 0; // exception
        // reads data into the buffer from the object associated with archive. Fills pnRead
        // with number of the bytes transferred to the buffer (this value may be less than
        // buffer length if the end of file is reached). NOTE: you can rely on fact if the
        // Load method returns less bytes number than it is asked then the end of the
        // archive is reached

    virtual void Seek(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) = 0; // exception
        // repositions the pointer in the object associated with archive, who point to
        // the place of start of loading operation
};

//
// CSaveArchiveI class
//

class CSaveArchiveI
{
public:
    virtual void Save(const void* pBuffer, UINT32 nBufLen) = 0; // exception
        // writes byte data from a buffer to the object associated with archive. nBufLen
        // is the length of the input buffer in bytes

    virtual void Flush() = 0; // exception
        // forces any data remaining in the buffer to be written to the archive. Sets
        // position of current array marker to 0

    // realization of seek operation for save archive
    virtual void SeekW(INT32 lOffset, UINT32 nFrom, INT32* pnNewPos) = 0; // exception
        // repositions the pointer in the object associated with archive, who point to
        // the place of start of saving operation
};

#endif // __ARCI_H_
