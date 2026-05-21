using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace xPlusProject.QMSL_NET
{
    class QCPhone_Defines
    {
    }

    public sealed class PhoneConstants
    {
        private PhoneConstants() { }

        public const int AutoSearchComPort = 0xFFFF;
        public const int PhoneConnectTimeOutInSec = 10;
        public const int MaxDiagPktSize = 4096;
        public const int DefaultRespSize = 2048;
        public const int RespSize = 10000;
        public const int NumberOfDemodBitsInOneLogPacket = 20;
        public const int MaxLogMsgSize = 4096;

        public const int LOG_NOTHING = 0x0000;	//!<' log nothing
        public const int LOG_C_HIGH_LEVEL_START = 0x0200;	//!<' High level C function start, indicates the begining of a high level C function, which
        //!<' calls other low level C functions public internal to the library
        public const int LOG_C_HIGH_LEVEL_STOP = 0x4000;	//!<' High level C function stop
        public const int LOG_IO = 0x0001;	//!<' data IO (data public bytes)
        public const int LOG_FN = 0x0002;	//!<' function calls with parameters
        public const int LOG_RET = 0x0004;	//!<' function return data
        public const int LOG_INF = 0x0008;	//!<' general information (nice to know)--do not use this one, as
        //!<' this space needs to be reserved for async messages
        public const int LOG_ASYNC = 0x0008;	//!<' asynchronous messages
        public const int LOG_ERR = 0x0010;	//!<' critical error information
        public const int LOG_IO_AHDLC = 0x0020;	//!<' HDLC IO tracing (data public bytes)
        public const int LOG_FN_AHDLC = 0x0040;	//!<' HDLC layer function calls
        public const int LOG_RET_AHDLC = 0x0080;	//!<' HDLC function return data
        public const int LOG_INF_AHDLC = 0x0100;	//!<' HDLC general information
        public const int LOG_ERR_AHDLC = LOG_INF_AHDLC;	//!<' HDLC Error info merged with LOG_INF_AHDLC, to free up the log bit
        public const int LOG_IO_DEV = 0x0400;	//!<' device IO tracing (data public bytes)
        public const int LOG_FN_DEV = 0x0800;	//!<' device layer function calls
        public const int LOG_RET_DEV = 0x1000;	//!<' device function return data
        public const int LOG_INF_DEV = 0x2000;	//!<' device general information
        public const int LOG_ERR_DEV = LOG_INF_DEV;		//!<' device error information, merged with LOG_INF_DEV to free up the log bit

        public const int LOG_DEFAULT = (LOG_C_HIGH_LEVEL_START | LOG_C_HIGH_LEVEL_STOP | LOG_FN | LOG_IO | LOG_RET | LOG_ERR | LOG_ASYNC); //!<'  default settings

        public const int LOG_ALL = 0xFFFF;	//!<' everything

        public const int MaxNumDevices = 8;
        public const int MaxNumMeasActions = 16;
        public const int ESCMaxDevices = 8;
        public const int MaxNumFBRXBandWidth = 14;
        public const int QMSL_FB_GAIN_MEAS_XCORR_LOG_SIZE = 32;
        public const int QMSL_XPT_CAL_EXPANDED_PREDIST_SIZE = 64;
        public const int QMSL_XPT_CAL_MAX_AMAM_SIZE = 256;
        public const int QMSL_XPT_CAL_EQ_FIR_COEF_SIZE = 4;
        public const int QMSL_XPT_CAL_PREDIST_SIZE = 16;
        public const int QMSL_XPT_CAL_EXPANDED_DET_SIZE = 128;
        public const int QMSL_XPT_MAX_NUM_MEAS_POWERS = 10;
        public const int RX_MEAS_MAX_NUMPAYLOADS = 2;
        public const int NUM_FBRX_GAIN_STATES = 4;
        public const int NUM_RSB_GAIN_STATES = 8;
        public const int TXLIN_NUM_SEGMENTS = 64;
        public const int TXLIN_NUM_CHANNELS = 16;
    }

    public enum LibraryModeEnum
    {
        QPhoneMS = 0,
        QPST = 1
    };

    public enum nv_stat_enum_type
    {
        NV_DONE_S,          //!<' Request completed okay 
        NV_BUSY_S,          //!<' Request is queued
        NV_BADCMD_S,        //!<' Unrecognizable command field
        NV_FULL_S,          //!<' The NVM is full
        NV_FAIL_S,          //!<' Command failed, reason other than NVM was full 
        NV_NOTACTIVE_S,     //!<' Variable was not active
        NV_BADPARM_S,       //!<' Bad parameter in command block
        NV_READONLY_S,      //!<' Parameter is write-protected and thus read only
        NV_BADTG_S,         //!<' Item not valid for Target 
        NV_NOMEM_S,         //!<' free memory exhausted
        NV_NOTALLOC_S,      //!<' address is not a valid allocation
        NV_STAT_ENUM_PAD = 0x7FFF     //!<' Pad to 16 bits on ARM
    } ;

    public enum mode_enum_type
    {
        MODE_OFFLINE_A_F = 0,	//!<' Go to offline analog
        MODE_OFFLINE_D_F = 1,	//!<' Go to offline digital 
        MODE_RESET_F = 2,		//!<' Reset. Only exit from offline 
        MODE_FTM_F = 3,			//!<' FTM mode
        MODE_ONLINE_F = 4,		//!<' Go to Online 
        MODE_LPM_F = 5,			//!<' Low Power Mode (if supported)
        MODE_POWER_OFF_F = 6,	//!<' Power off (if supported)
        MODE_MAX_F = 7			//!<' Last (and invalid) mode enum value

    } ;

    public enum PhoneOperatingMode
    {
        SYS_OPRT_MODE_PWROFF = 0,
        SYS_OPRT_MODE_FTM = 1,
        SYS_OPRT_MODE_OFFLINE = 2,
        SYS_OPRT_MODE_OFFLINE_AMPS = 3,
        SYS_OPRT_MODE_OFFLINE_CDMA = 4,
        SYS_OPRT_MODE_ONLINE = 5,
        SYS_OPRT_MODE_LPM = 6,
        SYS_OPRT_MODE_RESET = 7,
        SYS_OPRT_MODE_NET_TEST_GW = 8,
        SYS_OPRT_MODE_OFFLINE_IF_NOT_FTM = 9,
        SYS_OPRT_MODE_PSEUDO_ONLINE = 10,

        SYS_OPRT_MODE_APQ_DIAG_ALIVE = 12,
        SYS_OPRT_MODE_APQ_DIAG_NO_RESPONSE = 13 
    }

    public enum FTM_Mode_Id_Enum
    {
        FTM_MODE_ID_CDMA_1X = 0,		//!<' RF CDMA 1X mode - RX0
        FTM_MODE_ID_WCDMA = 1,		//!<' RF WCDMA mode
        FTM_MODE_ID_GSM = 2,		//!<' RF GSM Mode
        FTM_MODE_ID_CDMA_1X_RX1 = 3,		//!<' RF CDMA 1X mode - RX1
        FTM_MODE_ID_BLUETOOTH = 4,		//!<' Bluetooth
        FTM_MODE_ID_CDMA_1X_CALL = 7,		//!<' CALL CDMA 1X mode 
        FTM_MODE_ID_HDR_C = 8,		//!<' HDC non signaling
        FTM_MODE_ID_LOGGING = 9,		//!<' FTM Logging
        FTM_MODE_ID_AGPS = 10,		//!<' Async GPS
        FTM_MODE_ID_PMIC = 11,		//!<' PMIC FTM Command
        FTM_MODE_GSM_BER = 13,		//!<' GSM BER
        FTM_MODE_ID_AUDIO = 14,		//!<' Audio FTM
        FTM_MODE_ID_CAMERA = 15,		//!<' Camera
        FTM_MODE_WCDMA_BER = 16,		//!<' WCDMA BER
        FTM_MODE_ID_GSM_EXTENDED_C = 17,	//!<' GSM Extended commands
        FTM_MODE_CDMA_API_V2 = 18,		//!<' CDMA RF Cal API v2
        FTM_MODE_ID_MF_C = 19,		//!<' MediaFLO
        FTM_MODE_RF_COMMON = 20,		//!<' RF Common
        FTM_MODE_WCDMA_RX1 = 21,		//!<' WCDMA diversity RX (RX1)
        FTM_MODE_WLAN = 22,		//!<' WLAN FTM
        FTM_MODE_QFUSE = 24,		//!<' QFUSE FTM
        FTM_MODE_ID_MF_NS = 26,
        FTM_MODE_ID_LTE = 29,       //!<' LTE FTM Calibration
        FTM_MODE_ID_CDMA_1X_C2 = 32,       //!<' CDMA SV Path mode - Chain 2
        FTM_MODE_IRAT = 33,       //!<' FTM IRAT
        FTM_MODE_LTE_RX1 = 35,       //!<' LTE FTM Calibration Diversity
        FTM_MODE_ID_1X_C3_C = 40,   //!<' FTM_1X_C3_C
        FTM_MODE_ID_TDSCDMA = 42,  //!<' FTM_MODE_ID_TDSCDMA
        FTM_MODE_ID_TDSCDMA_RX1 = 43,   //!<' FTM_MODE_ID_TDSCDMA_RX1
        FTM_MODE_ID_1X_C4_C = 45,   //!<' FTM_1X_C4_C
        FTM_MODE_ID_LTE_C3 = 47,    //!<' LTE Mode ID for SCell Primary
        FTM_MODE_ID_LTE_C4 = 48,    //!<' LTE Mode ID for SCell Secondary
        FTM_MODE_ID_GSM_C2 = 49,    //!<' FTM_GSM_C2_C (chain 2)

        FTM_MODE_ID_PRODUCTION = 0x8000,	//!<' Production FTM
        FTM_MODE_ID_LTM = 0x8001	//!<' LTM
    } ;

    public enum FTM_SecondaryChainMode
    {
        FTM_Secondary_Rx_Disabled = 0,
        FTM_Secondary_Rx_Diversity = 1,
        FTM_Secondary_Rx_OFS = 2
    };

    public enum FTM_RF_Mode_Enum
    {

        PHONE_MODE_FM = 1,             //!<' FM
        PHONE_MODE_SLEEP = 2,              //!<' Sleep Mode
        PHONE_MODE_GPS = 3,                //!<' GPS
        PHONE_MODE_GPS_SINAD = 4,          //!<' GPS SINAD
        PHONE_MODE_CDMA_800 = 5,           //!<' CDMA 800
        PHONE_MODE_CDMA_1900 = 6,          //!<' CDMA 1900
        PHONE_MODE_CDMA_1800 = 8,          //!<' CDMA 1800
        PHONE_MODE_J_CDMA = 14,            //!<' JCDMA
        PHONE_MODE_CDMA_450 = 17,          //!<' CDMA 450
        PHONE_MODE_CDMA_IMT = 19,          //!<' CDMA IMT
        PHONE_MODE_CDMA_1900_EXT = 26, //!<' Secndary CDMA 1900MHz Band, Band Class 14
        PHONE_MODE_CDMA_450_EXT = 27,      //!<' CDMA BC 11 (450 Extension)
        PHONE_MODE_CDMA_800_SEC = 33,      //!<' Secondary CDMA 800MHz Band, Band Class 10


        PHONE_MODE_WCDMA_IMT = 9,          //!<' WCDMA IMT, Band I
        PHONE_MODE_GSM_900 = 10,           //!<' GSM 900
        PHONE_MODE_GSM_1800 = 11,          //!<' GSM 1800
        PHONE_MODE_GSM_1900 = 12,          //!<' GSM 1900
        PHONE_MODE_BLUETOOTH = 13,     //!<' Bluetooth
        PHONE_MODE_WCDMA_1900A = 15,       //!<' WCDMA 1900 A, Band II Add
        PHONE_MODE_WCDMA_1900B = 16,       //!<' WCDMA 1900 B, Band II Gen
        PHONE_MODE_GSM_850 = 18,           //!<' GSM 850
        PHONE_MODE_WCDMA_800 = 22,     //!<' WCDMA 800, Band V Gen
        PHONE_MODE_WCDMA_800A = 23,        //!<' WCDMA 800, Band V Add
        PHONE_MODE_WCDMA_1800 = 25,        //!<' WCDMA 1800, Band III
        PHONE_MODE_WCDMA_BC4 = 28,     //!<' WCDMA BC4-used for both Band IV Gen and Band IV Add
        PHONE_MODE_WCDMA_BC8 = 29,     //!<' WCDMA BC8, Band VIII

        PHONE_MODE_MF_700 = 30,            //!<' MediaFLO
        PHONE_MODE_WCDMA_BC9 = 31,     //!<' WCDMA BC9 (1750MHz & 1845MHz), Band IX
        PHONE_MODE_CDMA_BC15 = 32,     //!<' CDMA Band Class 15
        PHONE_MODE_LTE_B1 = 34,            //!<' LTE Band Class 1
        PHONE_MODE_LTE_B7 = 35,            //!<' LTE Band Class 7
        PHONE_MODE_LTE_B4 = 42,            //!<' LTE Band Class 4
        PHONE_MODE_LTE_B11 = 41,           //!<' LTE Band Class 11
        PHONE_MODE_LTE_B13 = 36,       //!<' LTE Band Class 13
        PHONE_MODE_LTE_B17 = 37,       //!<' LTE Band Class 17
        PHONE_MODE_LTE_B38 = 38,       //!<' LTE Band Class 38
        PHONE_MODE_LTE_B40 = 39,       //!<' LTE Band Class 40
        PHONE_MODE_WCDMA_1500 = 40,        //!<' WCDMA BC11 (1500MHz) Band XI

        PHONE_MODE_LTE_B2 = 43,
        PHONE_MODE_LTE_B3 = 44,
        PHONE_MODE_LTE_B5 = 45,
        PHONE_MODE_LTE_B6 = 46,
        PHONE_MODE_LTE_B8 = 47,
        PHONE_MODE_LTE_B9 = 48,
        PHONE_MODE_LTE_B10 = 49,
        PHONE_MODE_LTE_B12 = 50,
        PHONE_MODE_LTE_B14 = 51,
        PHONE_MODE_LTE_B15 = 52,
        PHONE_MODE_LTE_B16 = 53,
        PHONE_MODE_LTE_B18 = 54,
        PHONE_MODE_LTE_B19 = 55,
        PHONE_MODE_LTE_B20 = 56,
        PHONE_MODE_LTE_B21 = 57,
        PHONE_MODE_LTE_B22 = 58,
        PHONE_MODE_LTE_B23 = 59,
        PHONE_MODE_LTE_B24 = 60,
        PHONE_MODE_LTE_B25 = 61,
        PHONE_MODE_LTE_B26 = 62,
        PHONE_MODE_LTE_B27 = 63,
        PHONE_MODE_LTE_B28 = 64,
        PHONE_MODE_LTE_B29 = 65,
        PHONE_MODE_LTE_B30 = 66,
        PHONE_MODE_LTE_B31 = 67,
        PHONE_MODE_LTE_B32 = 68,
        PHONE_MODE_LTE_B33 = 69,
        PHONE_MODE_LTE_B34 = 70,
        PHONE_MODE_LTE_B35 = 71,
        PHONE_MODE_LTE_B36 = 72,
        PHONE_MODE_LTE_B37 = 73,
        PHONE_MODE_LTE_B39 = 74,

        PHONE_MODE_WCDMA_BC19 = 75,     //!<' WCDMA BC19 (subset of 800MHz) Band XIX
        PHONE_MODE_LTE_B41 = 76,
        PHONE_MODE_LTE_B42 = 77,

        /*TDSCDMA reserves 90 - 99*/
        PHONE_MODE_TDSCDMA_B34 = 90,
        PHONE_MODE_TDSCDMA_B39 = 91,
        PHONE_MODE_TDSCDMA_B40 = 92,

        /*
            QMSL Developers: please modify:
                - QLib.h  ->  QLIB_FTM_SET_MODE() 
                - Diag_FTM.cpp  ->  Diag_FTM::FTM_SET_MODE()
                - QLIBFTMPhone.cpp when this list is changed.
        */
        PHONE_MODE_MAX = 255				//!<' Maximum possible mode ID

    };

    public enum CDMA_Bands
    {
        CDMA_BC0 = 5,
        CDMA_BC1 = 6,
        CDMA_BC3 = 14,
        CDMA_BC4 = 8,
        CDMA_BC6 = 19,
        CDMA_BC15 = 32
    };

    public enum WCDMA_Bands
    {
        WCDMA_Band_I = 9,
        WCDMA_Band_II = 16,
        WCDMA_Band_III = 25,
        WCDMA_Band_IV = 28,
        WCDMA_Band_V = 22,
        WCDMA_Band_VIII = 29,
        WCDMA_Band_IX = 31
    };


    public enum GSM_Bands
    {
        GSM_Band_Cell_850 = 18,
        GSM_Band_PCS_1900 = 12,
        GSM_Band_EGSM_900 = 10,
        GSM_Band_DCS_1800 = 11
    };

    public enum GSM_ModulationScheme
    {
        MCS1 = 0,
        MCS2 = 1,
        MCS3 = 2,
        MCS4 = 3,
        MCS5 = 4,
        MCS6 = 5,
        MCS7 = 6,
        MCS8 = 7,
        MCS9 = 8
    }
}
