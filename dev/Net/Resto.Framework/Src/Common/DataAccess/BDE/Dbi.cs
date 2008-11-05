using System;
using System.Runtime.InteropServices;

namespace Resto.Framework.Common.DataAccess.BDE
{
    /// <summary>
    /// Обертка над низкоуровневыми типами и функциями BDE. При разработке
    /// приложений рекомендуется использовать высокоуровневые классы
    /// <see cref="DbiEnvironment"/>, <see cref="DbiDatabase"/>,
    /// <see cref="DbiCursor"/> и <see cref="DbiRecord"/>.
    /// <para>
    /// Источник констант, описаний структур и сигнатур функций - заголовочный
    /// файл <c>idapi.h</c>. Комментарии сохранены.
    /// </para>
    /// </summary>
    /// <remarks>
    /// Здесь отражена только часть интерфейса BDE. Остальное будет добавляться
    /// по мене необходимости.
    /// </remarks>
    /// <exception cref="DllNotFoundException">
    /// Если библиотека BDE не установлена или в систме не указан
    /// путь до <c>idapi32.dll</c>.
    /// </exception>
    public class Dbi
    {
        #region Constants

        public const string DEFAULT_PASSWORD = "jIGGAe";

        public const string IDAPI32 = "idapi32.dll";

        public const UInt16 DBIINTFVER = 300;   // Version of the interface

        public const int DBIMAXPATHLEN = 260;   // Max path+file name len (excluding zero termination)
        public const int DBIMAXNAMELEN = 31;    // Name limit (table, field etc)
        public const int DBIMAXTBLNAMELEN = 260;// Max table name length
        public const int DBIMAXMSGLEN = 127;    // Max message len

        public const UInt16 DBIERR_NONE = 0;
        public const UInt16 DBIERR_BOF = 0x2201;
        public const UInt16 DBIERR_EOF = 0x2202;

        // Driver Types
        public const string szPARADOX = "PARADOX";
        public const string szDBASE = "DBASE";
        public const string szASCII = "ASCIIDRV";

        // Field Types (Logical)
        public const UInt16 fldUNKNOWN      = 0;
        public const UInt16 fldZSTRING      = 1;  // Null terminated string
        public const UInt16 fldDATE         = 2;  // Date     (32 bit)
        public const UInt16 fldBLOB         = 3;  // Blob
        public const UInt16 fldBOOL         = 4;  // Boolean  (16 bit)
        public const UInt16 fldINT16        = 5;  // 16 bit signed number
        public const UInt16 fldINT32        = 6;  // 32 bit signed number
        public const UInt16 fldFLOAT        = 7;  // 64 bit floating point
        public const UInt16 fldBCD          = 8;  // BCD
        public const UInt16 fldBYTES        = 9;  // Fixed number of bytes
        public const UInt16 fldTIME         = 10; // Time        (32 bit)
        public const UInt16 fldTIMESTAMP    = 11; // Time-stamp  (64 bit)
        public const UInt16 fldUINT16       = 12; // Unsigned 16 bit integer
        public const UInt16 fldUINT32       = 13; // Unsigned 32 bit integer
        public const UInt16 fldFLOATIEEE    = 14; // 80-bit IEEE float
        public const UInt16 fldVARBYTES     = 15; // Length prefixed var bytes
        public const UInt16 fldLOCKINFO     = 16; // Look for LOCKINFO typedef

        #endregion

        // Database/Table Share type
        public enum ShareMode
        {
            dbiOPENSHARED     = 0,              // Open shared  (Default)
            dbiOPENEXCL       = 1,              // Open exclusive
        }

        // Database/Table Access type
        public enum OpenMode
        {
            dbiREADWRITE      = 0,              // Read + Write   (Default)
            dbiREADONLY       = 1               // Read only
        }

        // Field Val Check type
        public enum FLDVchk
        {
            fldvNOCHECKS      = 0,              // Does not have explicit val checks
            fldvHASCHECKS     = 1,              // One or more val checks on the field
            fldvUNKNOWN       = 2               // Dont know at this time
        }

        // Field Rights
        public enum FLDRights
        {
            fldrREADWRITE     = 0,              // Field can be Read/Written
            fldrREADONLY      = 1,              // Field is Read only
            fldrNONE          = 2,              // No Rights on this field
            fldrUNKNOWN       = 3               // Dont know at this time
        }

        // Field translate mode
        public enum XLTMode
        {
            xltNONE           = 0,               // No translation  (Physical Types)
            xltRECORD         = 1,               // Record level translation (not supported)
            xltFIELD          = 2,               // Field level translation (Logical types)
        }

        // Lock types (Table level)
        public enum LockType
        {
            dbiNOLOCK         = 0,                 // No lock   (Default)
            dbiWRITELOCK      = 1,                 // Write lock
            dbiREADLOCK       = 2                  // Read lock
        }

        // Privileges
        public enum PRVType
        {
            prvNONE        = 0,                  // No privilege
            prvREADONLY    = 0x01,               // Read only Table or Field
            prvMODIFY      = 0x03,               // Read and Modify fields (non-key)
            prvINSERT      = 0x07,               // Insert + All of above
            prvINSDEL      = 0x0F,               // Delete + All of above
            prvFULL        = 0x1F,               // Full Writes
            prvUNKNOWN     = 0xFF                // Unknown
        }

        // Op types for Delayed Update cursor
        public enum DelayedUpdCmd
        {
            dbiDelayedUpdCommit          = 0,  // Commit the updates
            dbiDelayedUpdCancel          = 1,  // Rollback the updates
            dbiDelayedUpdCancelCurrent   = 2,  // Cancel the Current Rec Change.
            dbiDelayedUpdPrepare         = 3   // Phase1 of two Phase commit.
        }

        /// <summary>
        /// Enumerates query languages supported by BDE.
        /// </summary>
        public enum QueryLanguage
        {
            QRYLANG_UNKNOWN = 0,
            /// <summary>
            /// QBE query language
            /// </summary>
            QRYLANG_QBE = 1,
            /// <summary>
            /// SQL query language
            /// </summary>
            QRYLANG_SQL = 2
        }

        // Database handle
        [StructLayout(LayoutKind.Sequential)]
        public struct Db
        {
            public IntPtr Handle;
        }

        // Cursor handle
        [StructLayout(LayoutKind.Sequential)]
        public struct Cursor
        {
            public IntPtr Handle;
        }

        // Struct for defining the environ.
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public class Env
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXPATHLEN + 1)]
            public string szWorkDir;            // Working directory
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXPATHLEN + 1)]
            public string szIniFile;            // Configuration file
            public UInt16 bForceLocalInit;      // Force local initialization
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXNAMELEN + 1)]
            public string szLang;               // System language driver
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXNAMELEN + 1)]
            public string szClientName;         // Client name (documentary)
        }

        // Field Descriptor
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct FLDDesc
        {
            public UInt16 iFldNum;              // Field number (1..n)
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXNAMELEN + 1)]
            public string szName;               // Field name
            public UInt16 iFldType;             // Field type
            public UInt16 iSubType;             // Field subtype (if applicable)
            public Int16 iUnits1;               // Number of Chars, digits etc
            public Int16 iUnits2;               // Decimal places etc.
            public UInt16 iOffset;              // Offset in the record (computed)
            public UInt16 iLen;                 // Length in bytes (computed)
            public UInt16 iNullOffset;          // For Null bits (computed)
            public FLDVchk efldvVchk;           // Field Has vcheck (computed)
            public FLDRights efldrRights;       // Field Rights (computed)
            public UInt16 bCalcField;           // Is Calculated field (computed)
            public UInt16 iUnUsed0;
            public UInt16 iUnUsed1;
        }

        // Virtual Table properties
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct CURProps
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXTBLNAMELEN + 1)]
            public string szName;               // table name (no extension, if it can be derived)
            public UInt16 iFNameSize;           // Full file name size
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXNAMELEN + 1)]
            public string szTableType;          // Driver type
            public UInt16 iFields;              // No of fields in Table
            public UInt16 iRecSize;             // Record size (logical record)
            public UInt16 iRecBufSize;          // Record size (physical record)
            public UInt16 iKeySize;             // Key size
            public UInt16 iIndexes;             // Number of indexes
            public UInt16 iValChecks;           // Number of val checks
            public UInt16 iRefIntChecks;        // Number of Ref Integrity constraints
            public UInt16 iBookMarkSize;        // Bookmark size
            public UInt16 bBookMarkStable;      // Stable book marks
            public OpenMode eOpenMode;          // ReadOnly / RW
            public ShareMode eShareMode;        // Excl / Share
            public UInt16 bIndexed;             // Index is in use
            public Int16 iSeqNums;              // 1: Has Seqnums; 0: Has Record#
            // <0 (-1, -2, ...): None (e.g. SQL)
            public UInt16 bSoftDeletes;         // Supports soft deletes
            public UInt16 bDeletedOn;           // If above, deleted recs seen
            public UInt16 iRefRange;            // Not used
            public XLTMode exltMode;            // Translate Mode
            public UInt16 iRestrVersion;        // Restructure version number
            public UInt16 bUniDirectional;      // Cursor is uni-directional
            public PRVType eprvRights;          // Table  rights
            public UInt16 iFmlRights;           // Family rights
            public UInt16 iPasswords;           // Number of Aux passwords
            public UInt16 iCodePage;            // Code page (0 if unknown)
            public UInt16 bProtected;           // Table is protected by password
            public UInt16 iTblLevel;            // Driver dependent table level
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXNAMELEN + 1)]
            public string szLangDriver;         // Language driver name
            public UInt16 bFieldMap;            // Field map active
            public UInt16 iBlockSize;           // Physical file block size in K
            public UInt16 bStrictRefInt;        // Strict referential integrity
            public UInt16 iFilters;             // Number of filters
            public UInt16 bTempTable;           // Table is a temporary table
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public UInt16[] iUnUsed;
        }

        // Record properties
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public class RECProps
        {
            public UInt32 iSeqNum;               // When Seq# supported only
            public UInt32 iPhyRecNum;            // When Phy Rec#s supported only
            public UInt16 bRecChanged;           // Used by Delayed Updates Cur
            public UInt16 bSeqNumChanged;        // Not used
            public UInt16 bDeleteFlag;           // When soft delete supported only
        }

        // Error info
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct ErrInfo
        {
            public UInt16 iError;                // Last error code returned
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXMSGLEN + 1)]
            public string szErrCode;             // Error Code
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXMSGLEN + 1)]
            public string szContext1;            // Context dependent info
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXMSGLEN + 1)]
            public string szContext2;            // More context
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXMSGLEN + 1)]
            public string szContext3;            // Even more context
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXMSGLEN + 1)]
            public string szContext4;            // Yet some more context
        };

        // Error string
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct ErrorString
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = DBIMAXMSGLEN + 1)]
            public string pszError;
        }

        /// <summary>
        /// Проверяет значение кода возврата, если ошибка, то бросает
        /// исключение <see cref="DbiException"/>.
        /// </summary>
        /// <param name="result">Код возврата</param>
        public static void CheckError(UInt16 result)
        {
            if (result != DBIERR_NONE)
                throw new DbiException(result);
        }

        public static void CheckError(string message, UInt16 result)
        {
            if (result != DBIERR_NONE)
                throw new DbiException(message, result);
        }

        // Initialize the Engine
        // DO NOT CALL THIS DIRECTLY. Use the 'DbiInit' define below.
        [DllImport(IDAPI32, EntryPoint = "DbiInitFn")]
        private static extern UInt16 InitFn(
            UInt16 iVer,                // Interface Version
            Env pEnv);                  // Environment Structure/NULL

        // Initializes the engine environment. Default settings can be overwritten
        // by supplying the appropriate settings. Defaults are read from the system
        // configuration file. pEnv can be NULLP to get the system defaults.
        public static UInt16 Init(Env pEnv)
        {
            return InitFn(DBIINTFVER, pEnv);
        }

        // Exit engine
        [DllImport(IDAPI32, EntryPoint = "DbiExit")]
        public static extern UInt16 Exit();

        [DllImport(IDAPI32, EntryPoint = "DbiOpenDatabase")]
        public static extern UInt16 OpenDatabase(
            string pszDbName,                   // Database name
            string pszDbType,                   // Database type (NULL: Universal)
            OpenMode eOpenMode,                 // Open type
            ShareMode eShareMode,               // Share type
            string pszPassword,                 // Password
            UInt16 iOptFlds,                    // Number of optional Params
            [MarshalAs(UnmanagedType.LPArray)]
            FLDDesc[] pOptFldDesc,              // Optional Field Descriptors
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pOptParams,                  // Optional Params
            out Db phDb);                       // Returned database handle

        // Close a database
        [DllImport(IDAPI32, EntryPoint = "DbiCloseDatabase")]
        public static extern UInt16 CloseDatabase(
            ref Db phDb);               // Pointer to database handle

        // Set the current directory
        [DllImport(IDAPI32, EntryPoint = "DbiSetDirectory")]
        public static extern UInt16 SetDirectory(
            Db hDb,                     // Universal database handle
            byte[] pszDir);             // Directory/NULL

        // Add a password to current session
        [DllImport(IDAPI32, EntryPoint = "DbiAddPassword")]
        public static extern UInt16 AddPassword(
            string pszPassword);        // Password

        // Open a table
        [DllImport(IDAPI32, EntryPoint = "DbiOpenTable", CharSet = CharSet.Ansi)]
        public static extern UInt16 OpenTable(
            Db hDb,                     // Database handle
            string pszTableName,        // Table name or file name
            string pszDriverType,       // Driver type                 /NULL
            string pszIndexName,        // Index to be used for access /NULL
            string pszIndexTagName,     // Index tag name              /NULL
            UInt16 iIndexId,            // Index number                /0
            OpenMode eOpenMode,         // Read or RW
            ShareMode eShareMode,       // Excl or Share
            XLTMode exltMode,           // Xlate mode
            bool bUniDirectional,       // Uni or Bi directional
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pOptParams,          // Optional params /NULL
            out Cursor phCursor);       // Returns Cursor handle

        // Get Cursor properties
        [DllImport(IDAPI32, EntryPoint = "DbiGetCursorProps")]
        public static extern UInt16 GetCursorProps(
            Cursor hCursor,             // Cursor handle
            out CURProps pcurProps);    // Cursor properties

        // Closes cursor
        [DllImport(IDAPI32, EntryPoint = "DbiCloseCursor")]
        public static extern UInt16 CloseCursor(
            ref Cursor phCursor);       // Pntr to Cursor handle

        // Reset cursor to beginning
        [DllImport(IDAPI32, EntryPoint = "DbiSetToBegin")]
        public static extern UInt16 SetToBegin(
            Cursor hCursor);            // Cursor handle

        // Reset cursor to ending
        [DllImport(IDAPI32, EntryPoint = "DbiSetToEnd")]
        public static extern UInt16 SetToEnd(
            Cursor hCursor);            // Cursor handle

        // Find/Get the next record
        [DllImport(IDAPI32, EntryPoint = "DbiGetNextRecord")]
        public static extern UInt16 GetNextRecord(
            Cursor hCursor,             // Cursor handle
            LockType eLock,             // Optional lock request
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer(client)
            RECProps precProps);        // Optional record properties

        // Find/Get the prior record
        [DllImport(IDAPI32, EntryPoint = "DbiGetPriorRecord")]
        public static extern UInt16 GetPriorRecord(
            Cursor hCursor,             // Cursor handle
            LockType eLock,             // Optional lock request
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer(client)
            RECProps precProps);        // Optional record properties

        // Gets the current record
        [DllImport(IDAPI32, EntryPoint = "DbiGetRecord")]
        public static extern UInt16 GetRecord(
            Cursor hCursor,             // Cursor handle
            LockType eLock,             // Optional lock request
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer(client)
            RECProps precProps);        // Optional record properties

        // Get the current number of records
        [DllImport(IDAPI32, EntryPoint = "DbiGetRecordCount")]
        public static extern UInt16 GetRecordCount(
            Cursor hCursor,             // Cursor handle
            out UInt32 piRecCount);     // Number of records

        // Open a blob for access
        [DllImport(IDAPI32, EntryPoint = "DbiOpenBlob")]
        public static extern UInt16 OpenBlob(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Record Buffer
            UInt16 iField,              // Field number (1..n)
            OpenMode eOpenMode);        // Open for Read or RW

        // Gets the size of a blob
        [DllImport(IDAPI32, EntryPoint = "DbiGetBlobSize")]
        public static extern UInt16 GetBlobSize(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Record Buffer
            UInt16 iField,              // Field number of blob (1..n)
            out UInt32 piSize);         // Blob size in bytes

        // Read bytes from blob
        [DllImport(IDAPI32, EntryPoint = "DbiGetBlob")]
        public static extern UInt16 GetBlob(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Record Buffer
            UInt16 iField,              // Field number of blob (1..n)
            UInt32 iOffSet,             // Starting position
            UInt32 iLen,                // No of bytes to be read
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pDest,               // Destination
            out UInt32 piRead);         // Actual no of bytes read

        // Write bytes to blob
        [DllImport(IDAPI32, EntryPoint = "DbiPutBlob")]
        public static extern UInt16 PutBlob(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Record Buffer
            UInt16 iField,              // Field number of blob (1..n)
            UInt32 iOffSet,             // Starting position
            UInt32 iLen,                // No of bytes to put
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pSrc);               // pntr to Source

        // Reduces the blob size
        [DllImport(IDAPI32, EntryPoint = "DbiTruncateBlob")]
        public static extern UInt16 TruncateBlob(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Record Buffer
            UInt16 iField,              // Field number of blob (1..n)
            UInt32 iLen);               // New blob length

        // Closes the blob
        [DllImport(IDAPI32, EntryPoint = "DbiFreeBlob")]
        public static extern UInt16 FreeBlob(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Record Buffer
            UInt16 iField);             // Field number of blob (0..n)

        // Get Blob Heading
        [DllImport(IDAPI32, EntryPoint = "DbiGetBlobHeading")]
        public static extern UInt16 GetBlobHeading(
            Cursor hCursor,             // Cursor handle
            UInt16 iField,              // Field number of blob (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Record buffer of owner record
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pDest);              // Destination buffer

        // Initialize record area
        [DllImport(IDAPI32, EntryPoint = "DbiInitRecord")]
        public static extern UInt16 InitRecord(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff);           // Record buffer

        // Inserts a new record
        [DllImport(IDAPI32, EntryPoint = "DbiInsertRecord")]
        public static extern UInt16 InsertRecord(
            Cursor hCursor,             // Cursor handle
            LockType eLock,             // Optional lock on this rec
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff);           // New Record (client)

        // Inserts a new record
        [DllImport(IDAPI32, EntryPoint = "DbiAppendRecord")]
        public static extern UInt16 AppendRecord(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff);           // New Record (client)

        // Updates the current record
        [DllImport(IDAPI32, EntryPoint = "DbiModifyRecord")]
        public static extern UInt16 ModifyRecord(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf,             // Modified record
            bool bFreeLock);            // Free record lock

        // Deletes the current record
        [DllImport(IDAPI32, EntryPoint = "DbiDeleteRecord")]
        public static extern UInt16 DeleteRecord(
            Cursor hCursor,             // Cursor handle
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuf);            // Copy of deleted record

        // Return info on last error
        [DllImport(IDAPI32, EntryPoint = "DbiGetErrorInfo")]
        public static extern UInt16 GetErrorInfo(
            bool bFull,                 // If Full details
            out ErrInfo pErrInfo);      // Error Info

        // Get message for error code
        [DllImport(IDAPI32, EntryPoint = "DbiGetErrorString")]
        public static extern UInt16 GetErrorString(
            UInt16 rslt,                // Engine error code
            out ErrorString pszError);  // Error string for the error

        // Get field descriptions
        [DllImport(IDAPI32, EntryPoint = "DbiGetFieldDescs")]
        private static extern UInt16 GetFieldDescsImpl(
            Cursor hCursor,             // Cursor handle
            IntPtr pfldDesc);           // Array of field descriptors

        public static UInt16 GetFieldDescs(
            Cursor hCursor,             // Cursor handle
            FLDDesc[] pfldDesc)         // Array of field descriptors
        {
            UInt16 result;
            int size = Marshal.SizeOf(typeof(FLDDesc));
            IntPtr ptr = Marshal.AllocHGlobal(size * pfldDesc.Length);

            try
            {
                result = GetFieldDescsImpl(hCursor, ptr);
                if (result == 0)
                {
                    IntPtr elem = ptr;
                    for (int i = 0; i < pfldDesc.Length; ++i, elem = (IntPtr) (elem.ToInt32() + size))
                        pfldDesc[i] = (FLDDesc) Marshal.PtrToStructure(elem, typeof(FLDDesc));
                }
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }

            return result;
        }

        // Get Field value (generic)
        [DllImport(IDAPI32, EntryPoint = "DbiGetField")]
        public static extern UInt16 GetField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pDest,               // Destination field buffer
            out bool pbBlank);          // Returned : is field blank

        // Get Field value (Int16)
        [DllImport(IDAPI32, EntryPoint = "DbiGetField")]
        public static extern UInt16 GetField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            out Int16 pDest,            // Destination field buffer
            out bool pbBlank);          // Returned : is field blank

        // Get Field value (Int32)
        [DllImport(IDAPI32, EntryPoint = "DbiGetField")]
        public static extern UInt16 GetField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            out Int32 pDest,            // Destination field buffer
            out bool pbBlank);          // Returned : is field blank

        // Get Field value (UInt16)
        [DllImport(IDAPI32, EntryPoint = "DbiGetField")]
        public static extern UInt16 GetField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            out UInt16 pDest,           // Destination field buffer
            out bool pbBlank);          // Returned : is field blank

        // Get Field value (UInt32)
        [DllImport(IDAPI32, EntryPoint = "DbiGetField")]
        public static extern UInt16 GetField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            out UInt32 pDest,           // Destination field buffer
            out bool pbBlank);          // Returned : is field blank

        // Get Field value (double)
        [DllImport(IDAPI32, EntryPoint = "DbiGetField")]
        public static extern UInt16 GetField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            out double pDest,           // Destination field buffer
            out bool pbBlank);          // Returned : is field blank

        // Put a value in the record buffer (generic)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pSrc);               // Source field buffer

        // Put a value in the record buffer (null)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            IntPtr pSrc);               // Source field buffer

        // Put a value in the record buffer (string)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            [MarshalAs(UnmanagedType.LPStr)]
            string pSrc);               // Source field buffer

        // Put a value in the record buffer (Int16)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            ref Int16 pSrc);            // Source field buffer

        // Put a value in the record buffer (Int32)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            ref Int32 pSrc);            // Source field buffer

        // Put a value in the record buffer (UInt16)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            ref UInt16 pSrc);           // Source field buffer

        // Put a value in the record buffer (UInt32)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            ref UInt32 pSrc);           // Source field buffer

        // Put a value in the record buffer (double)
        [DllImport(IDAPI32, EntryPoint = "DbiPutField")]
        public static extern UInt16 PutField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pRecBuff,            // Record buffer
            ref double pSrc);           // Source field buffer

        // Verifies the field value
        [DllImport(IDAPI32, EntryPoint = "DbiVerifyField")]
        public static extern UInt16 VerifyField(
            Cursor hCursor,             // Cursor
            UInt16 iField,              // Field # (1..n)
            [MarshalAs(UnmanagedType.LPArray)]
            byte[] pSrc,                // Field Value
            ref byte pbBlank);          // Field is Blank (Returned)

        // Encode Date components into Date
        [DllImport(IDAPI32, EntryPoint = "DbiDateEncode")]
        public static extern UInt16 DateEncode(
            UInt16 iMon,                // Month    (1..12)
            UInt16 iDay,                // Day      (1..31)
            Int16 iYear,                // Year     (0..2**16-1)
            out Int32 pdateD);          // Encoded date

        // Decode Date into components
        [DllImport(IDAPI32, EntryPoint = "DbiDateDecode")]
        public static extern UInt16 DateDecode(
            Int32 dateD,                // Encoded Date
            out UInt16 piMon,           // Month
            out UInt16 piDay,           // Day
            out Int16 piYear);          // Year

        // Encode Time components into TIME
        [DllImport(IDAPI32, EntryPoint = "DbiTimeEncode")]
        public static extern UInt16 TimeEncode(
            UInt16 iHour,               // Hours (0..23)
            UInt16 iMin,                // Minutes (0..59)
            UInt16 iMilSec,             // Milli Seconds (0..59999)
            out Int32 ptimeT);          // Encoded Time

        // Decode TIME into components
        [DllImport(IDAPI32, EntryPoint = "DbiTimeDecode")]
        public static extern UInt16 TimeDecode(
            Int32 timeT,                // Encoded Time
            out UInt16 piHour,          // Hours (0..23)
            out UInt16 piMin,           // Minutes (0..59)
            out UInt16 piMilSec);       // Milli Seconds (0..59999)

        // Encode Date & Time into Date+Time
        [DllImport(IDAPI32, EntryPoint = "DbiTimeStampEncode")]
        public static extern UInt16 TimeStampEncode(
            Int32 dateD,                // Encoded Date
            Int32 timeT,                // Encoded Time
            out double ptsTS);          // Encoded Date+Time

        // Decode Date & Time from Date+Time
        [DllImport(IDAPI32, EntryPoint = "DbiTimeStampDecode")]
        public static extern UInt16 TimeStampDecode(
            double tsTS,                // Encoded Date+Time
            out Int32 pdateD,           // Encoded Date
            out Int32 ptimeT);          // Encoded Time

        // Copy one table to another
        [DllImport(IDAPI32, EntryPoint = "DbiCopyTable")]
        public static extern UInt16 CopyTable(
            Db hDb,                     // Database handle
            bool bOverWrite,            // True, to overwrite existing file
            string pszSrcTableName,     // Source table name
            string pszSrcDriverType,    // Source driver type
            string pszDestTableName);   // Destination table name

        // Deletes all records
        [DllImport(IDAPI32, EntryPoint = "DbiEmptyTable")]
        public static extern UInt16 EmptyTable(
            Db hDb,                     // Database handle
            Cursor hCursor,             // Cursor (OR)
            string pszTableName,        // Table name
            string pszDriverType);      // Driver type /NULL

        // Deletes all records
        [DllImport(IDAPI32, EntryPoint = "DbiEmptyTable")]
        public static extern UInt16 EmptyTable(
            Db hDb,                     // Database handle
            IntPtr zero_hCursor,        // Cursor (OR)
            string pszTableName,        // Table name
            string pszDriverType);      // Driver type /NULL

        // Put cursor in delayed update mode
        [DllImport(IDAPI32, EntryPoint = "DbiBeginDelayedUpdates")]
        public static extern UInt16 BeginDelayedUpdates(
            ref Cursor phCursor);       // In/Out : returns new Cursor

        // Convert cursor back to normal cursor
        [DllImport(IDAPI32, EntryPoint = "DbiEndDelayedUpdates")]
        public static extern UInt16 EndDelayedUpdates(
            ref Cursor phCursor);       // In/Out : returns original Cursor

        // Perform the specified operation
        [DllImport(IDAPI32, EntryPoint = "DbiApplyDelayedUpdates")]
        public static extern UInt16 ApplyDelayedUpdates(
            Cursor hCursor,             // Delayed update cursor handle
            DelayedUpdCmd eUpdCmd);     // Op Type: Commit or Rollback.

        /// <summary>
        /// This function is used to immediately prepare and execute a query.
        /// If the query returns a result set, the cursor handle to the result set is returned into the address given by phCur.
        /// If the query does not generate a result set, the returned cursor handle is zero.
        /// If no cursor handle address is given and a result set would be returned, the result set is discarded.
        /// </summary>
        /// <param name="hDb">The database handle.</param>
        /// <param name="queryLanguage">The <see cref="Resto.Framework.Common.DataAccess.BDE.QueryLanguage"/> value that specifies the query language, QBE or SQL.</param>
        /// <param name="query">The query string, formulated in the appropriate language.</param>
        /// <param name="phCursor">The returned cursor handle.</param>
        /// <returns></returns>
        [DllImport(IDAPI32, EntryPoint = "DbiQExecDirect")]
        public static extern UInt16 QExecDirect(
            Db hDb,
            QueryLanguage queryLanguage,
            string query,
            out Cursor phCursor);
    }
}