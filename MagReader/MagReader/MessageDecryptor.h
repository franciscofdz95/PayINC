#pragma once

#define ERR_BIT = 0x55000000

enum ReaderErrCodes
{
	WrongLength =  1

};

class MessageDecryptor
{
public:
	MessageDecryptor(void);
	~MessageDecryptor(void);

	static int Decrypt(char* resString, int maxCount, const char* cryptedString, const char* strKey);
	static int Decrypt(char* resString, int maxCount, const char* cryptedString, const char* strKey, int decryptMode);
private:
	static int PrepareData(BYTE* nksn, int ksnLength, BYTE* track1Buffer, int& track1Length, const char* cryptedString, const char* strKey, int nDecryptMode);
	static int DecryptData(char* resString, int maxCount, BYTE* nksn, BYTE* derivationKey, BYTE* track1Buffer, int dataLength, int nDecryptMode);

};
