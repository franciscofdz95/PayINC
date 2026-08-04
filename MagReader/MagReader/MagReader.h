// The following ifdef block is the standard way of creating macros which make exporting 
// from a DLL simpler. All files within this DLL are compiled with the MAGREADER_EXPORTS
// symbol defined on the command line. this symbol should not be defined on any project
// that uses this DLL. This way any other project whose source files include this file see 
// MAGREADER_API functions as being imported from a DLL, whereas this DLL sees symbols
// defined with this macro as being exported.
#ifdef MAGREADER_EXPORTS
#define MAGREADER_API extern "C" __declspec(dllexport)
#else
#define MAGREADER_API __declspec(dllimport)
#endif

MAGREADER_API int MagGetTextA(char* resString, int maxCount, const char* cryptedString, const char* strKey);

MAGREADER_API int MagDecrypt(char* resString, int maxCount, const char* cryptedString, const char* strKey, int decryptMode);
