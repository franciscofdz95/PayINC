#include "stdafx.h"
#include "MessageDecryptor.h"

#define TRACK_BUFFER1_LENGTH 1024*2
#define TRACK_BUFFER2_LENGTH 1024*2
#define KEY_SIZE 16
#define KSN_LENGTH 10
#define HEADER_LENGTH 8

BYTE Char2Hex(char ch) 
{
	if( ch >= '0' && ch <= '9')
		return BYTE(ch-'0');
	
	if(ch >= 'A' && ch <= 'F')
		return BYTE(ch-'A'+10);
	
	if(ch >= 'a' && ch <= 'f')
		return BYTE(ch-'a'+10);
	
	return 0;
}

BYTE Asc2Hex(char l, char r)
{
	return Char2Hex(l)*16 + Char2Hex(r);
}

MessageDecryptor::MessageDecryptor(void)
{
}

MessageDecryptor::~MessageDecryptor(void)
{
}

int MessageDecryptor::Decrypt(char* resString, int maxCount, const char* cryptedString, const char* strKey)
{
	strcpy_s(resString, maxCount, "Unexpected result");
	
	unsigned char derivationKey[KEY_SIZE];
	int keyLen = strlen(strKey) / 2;
	if (KEY_SIZE < keyLen)
		return -1;
	for (int i = 0; i < keyLen; i++)							
		derivationKey[i] = Asc2Hex(strKey[2*i], strKey[2*i + 1]);

	unsigned char nksn[KSN_LENGTH];

	BYTE track1Buffer[TRACK_BUFFER1_LENGTH];
	int dataLength = TRACK_BUFFER1_LENGTH;
	int res = PrepareData(nksn, KSN_LENGTH, track1Buffer, dataLength, cryptedString, strKey, 1);
	if (res != 0) return res;

	return DecryptData(resString, maxCount, nksn, derivationKey, track1Buffer, dataLength, 1);
}

int MessageDecryptor::Decrypt(char* resString, int maxCount, const char* cryptedString, const char* strKey, int decryptMode)
{
	strcpy_s(resString, maxCount, "Unexpected result");
	
	unsigned char derivationKey[KEY_SIZE];
	int keyLen = strlen(strKey) / 2;
	if (KEY_SIZE < keyLen)
		return -1;
	for (int i = 0; i < keyLen; i++)							
		derivationKey[i] = Asc2Hex(strKey[2*i], strKey[2*i + 1]);

	unsigned char nksn[KSN_LENGTH];

	BYTE track1Buffer[TRACK_BUFFER1_LENGTH];
	int dataLength = TRACK_BUFFER1_LENGTH;
	int res = PrepareData(nksn, KSN_LENGTH, track1Buffer, dataLength, cryptedString, strKey, decryptMode);
	if (res != 0) return res;

	return DecryptData(resString, maxCount, nksn, derivationKey, track1Buffer, dataLength, decryptMode);
}

//accepts string card data
//returns:
//	*lengths of track data 
//	*byte array with data
int MessageDecryptor::PrepareData(BYTE* nksn, int ksnLength, BYTE* track1Buffer, int& track1Length, const char* cryptedString, const char* strKey, int nDecryptMode)
{
	ZeroMemory(track1Buffer, track1Length);

	bool bActivation = true;	// Security Level=4
	//int nDecryptMode = 2;		// 1- TDES; 2- AES
	int cryptedLength = strlen(cryptedString);

	BYTE key[16];
	for (int i = 0; i < 16; i++)
	{
		key[i] = Char2Hex(strKey[i * 2]) * 16 + Char2Hex(strKey[i*2 + 1]);
	}

	BYTE header[HEADER_LENGTH];
	ZeroMemory(header, sizeof(header));
	for (int i = 0; i < HEADER_LENGTH; i++)
	{
		header[i] = Char2Hex(cryptedString[i * 2]) * 16 + Char2Hex(cryptedString[i*2 + 1]); 
	}

	
	int encodingType = header[3];

	if (encodingType < 0x80)
	{
		// ISO/ABA Data Output Format
		if (encodingType == 0)				
		{
			
			for (int i = 0; i < ksnLength; i++)
				nksn[i] = Char2Hex(cryptedString[i*2 + cryptedLength - 13 * 2]) * 16 + Char2Hex(cryptedString[i*2 + cryptedLength - 13 * 2 + 1]);
			
			if (header[5])
			{
				// Masked Data - Track 1
			}
			
			if (header[6])
			{
				// Masked Data - Track 2
			}
			
			if (header[7])
			{
				// Masked Data - Track 3
			}

			int shiftSize;
			// Security Level=4
			if (bActivation && 0)
				shiftSize = 8;
			else
				shiftSize = 0;

			int encryptedTrackLength;
			if (nDecryptMode == 1) // TDES
			{
				if (((header[5] + header[6] + shiftSize) % 8) == 0)
					encryptedTrackLength = header[5] + header[6] + shiftSize;
				else
					encryptedTrackLength = ((header[5] + header[6] + shiftSize) / 8 + 1) * 8;
			}
			
			else if (nDecryptMode == 2) // AES
			{
				if (((header[5] + header[6]+shiftSize) % 16) == 0)
					encryptedTrackLength = header[5] + header[6]+shiftSize;
				else
					encryptedTrackLength = ((header[5] + header[6]+shiftSize) / 16 + 1) * 16;
			}
			
			track1Length = encryptedTrackLength;
			
			
			int unencryptedLength = header[5] + header[6] + header[7];
			for (int i = 0; i < encryptedTrackLength; i++)
				track1Buffer[i] = Char2Hex(cryptedString[i*2 + unencryptedLength + HEADER_LENGTH * 2])*16 + Char2Hex(cryptedString[i*2 + unencryptedLength + HEADER_LENGTH * 2 + 1]);
			
			//bTrk1 = true;
					
			int counter = nksn[9] | (nksn[8] << 8) | ((nksn[7] & 0x1f) << 16) ;
			if(!counter) 
			{
				//berror = 1;
				//MessageBox("The KSN can not be 0", "Warning", MB_ICONWARNING);			
			}				
			return 0;
		}
	}
	else // if (EncodingType >= 0x80)
	{
		// ISO/ABA Enhanced Data Output Format
		if (encodingType == 0x80)				
		{				

			for (int i=0; i < ksnLength; i++)
				nksn[i] = Char2Hex(cryptedString[i*2 + cryptedLength - 13 * 2]) * 16 + Char2Hex(cryptedString[i*2 + cryptedLength - 13 * 2 + 1]);

			/*
				Clear/mask data sent status byte:
				bit 0: 1--- if TK1 clear/mask data present 
				bit 1: 1--- if TK2 clear/mask data present
				bit 2: 1--- if TK3 clear/mask data present
				Bit 3:0-0
				Bit 4:0-0
				Bit 5:0-0
			*/
			BYTE bClearMaskDataStatus = Char2Hex(cryptedString[8 * 2]) * 16 + Char2Hex(cryptedString[8*2 + 1]);
			int unencryptedLength = 0;

			bool bTrk1 = false, bTrk2 = false, bTrk3 = false;

			BYTE encryptedTrack1Length = 0;
			BYTE encryptedTrack2Length = 0;
			BYTE encryptedTrack3Length = 0;
		
			if (header[5])
			{
				bTrk1 = true;

				if (bClearMaskDataStatus & 1)
					unencryptedLength += header[5];

				if (nDecryptMode == 1) // TDES
				{
					if ((header[5] % 8) == 0)
						encryptedTrack1Length = header[5];
					else
						encryptedTrack1Length = (header[5] / 8 + 1) * 8;
				}
				else if (nDecryptMode == 2) // AES
				{
					if ((header[5] % 16) == 0)
						encryptedTrack1Length = header[5];
					else
						encryptedTrack1Length = (header[5] / 16 + 1) * 16;
				}
				//DataLen1 = EncryptedTrack1Length;
			}
			
			if (header[6])
			{
				bTrk2 = true;

				if (bClearMaskDataStatus & 2)
					unencryptedLength += header[6];

				if (nDecryptMode == 1) // TDES
				{
					if ((header[6] % 8) == 0)
						encryptedTrack2Length = header[6];
					else
						encryptedTrack2Length = (header[6] / 8 + 1) * 8;
				}
				
				else if (nDecryptMode == 2) // AES
				{
					if ((header[6] % 16) == 0)
						encryptedTrack2Length = header[6];
					else
						encryptedTrack2Length = (header[6] / 16 + 1) * 16;
				}
				//DataLen2 = encryptedTrack2Length;
			}
			
				
			if (header[7])
			{
				bTrk3 = true;

				if (bClearMaskDataStatus & 4)
					unencryptedLength += header[7];

				if (nDecryptMode == 1) // TDES
				{
					if ((header[7] % 8) == 0)
						encryptedTrack3Length = header[7];
					else
						encryptedTrack3Length = (header[7] / 8 + 1) * 8;
				}
				
				else if (nDecryptMode == 2) // AES
				{
					if ((header[7] % 16) == 0)
						encryptedTrack3Length = header[7];
					else
						encryptedTrack3Length = (header[7] / 16 + 1) * 16;
				}


				//DataLen3 = EncryptedTrack3Length;
			}

			if (bTrk1)
			{
				int offset = unencryptedLength + (HEADER_LENGTH + 2) * 2;
				for (int i = 0; i < encryptedTrack1Length; i++)
				{
					track1Buffer[i] = Char2Hex(cryptedString[i*2 + offset])*16 + Char2Hex(cryptedString[i*2 + offset + 1]);
				}
				track1Length = encryptedTrack1Length;
				return 0;
			}

			/*if (bTrk2)
				for (int i = 0; i<EncryptedTrack2Length; i++)
					m_Track2Buffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+11];

			
			if (bTrk3)
				for (int i = 0; i<EncryptedTrack3Length; i++)
					m_Track3Buffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+EncryptedTrack2Length+11];*/

			// Security Level=4
			if (bActivation)
			{	
				/*if (bDecryptMode == 1) // TDES
				{
					for (i = 0; i<8; i++)
						m_SessionIDBuffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
				}
				
				else if (bDecryptMode == 2) // AES
				{
					for (i = 0; i<16; i++)
						m_SessionIDBuffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
				}*/
			}
				

			/*
				Encrypted data sent status
				bit 0: if 1-tk1 encrypted data present 
				bit 1: if 1-tk2 encrypted data present
				bit 2: if 1-tk3 encrypted data present
				bit 3: if 1-tk1 hash data present
				bit 4: if 1-tk2 hash data present
				bit 5: if 1-tk3 hash data present
				Bit 6: if 1-session ID present 
				Bit 7: if 1-KSN present
			*/
			//BYTE bEncryptedDataStatus = HID_Data[10];		
				
			/*for(i=0; i<10; i++)	
				m_nksn[i] = glm_nksn[i];			
			
			//Initial key
			if (!bIK)
			{
				m_str_initial_key = StrInitialKey;
				len = m_str_initial_key.GetLength();
				
				for(i=0; i<len/2; i++)							
					m_nderivation_key[i] = asctohex(m_str_initial_key.GetAt(2*i),m_str_initial_key.GetAt(2*i+1));
			}*/			
		}
	}

	/*int length;		
	BYTE tempLRC=0;
	BYTE tempCheckSum=0;
	
	CString strTemp;
	



	// Check length
	length = HID_Data[3]*256 + HID_Data[2];	

	strTemp.Format("length error!\r\nLength from Data: %04X\r\nCalculated length: %04X",length, HID_Data_Length-7);

  	if ( length != HID_Data_Length-7)
		return WrongLength;


	// LRC
	for (int i=4; i<HID_Data_Length-3; i++)
		tempLRC ^= HID_Data[i];

	strTemp.Format("LRC error!\r\nLRC from Data: %04X\r\nCalculated LRC: %04X",HID_Data[HID_Data_Length-3], tempLRC);
	
	if (tempLRC != HID_Data[HID_Data_Length-3])
		MessageBox(strTemp);


	// CheckSum
	for (int i=4; i<HID_Data_Length-3; i++)
		tempCheckSum += HID_Data[i];
	
	strTemp.Format("CheckSum error!\r\nCheckSum from Data: %04X\r\nCalculated CheckSum: %04X",HID_Data[HID_Data_Length-2], tempCheckSum);

	if (tempCheckSum != HID_Data[HID_Data_Length-2])
		MessageBox(strTemp);


	EncodingType = HID_Data[4];

	if (EncodingType < 0x80)
	{

		// Non ISO/ABA Data Output Format
		if ((EncodingType == 1) || (EncodingType == 3))
		{
			StrTmp = "Reader Output: (Non ISO/ABA Data Output Format)\r\n";
			for (int i=1; i<HID_Data_Length; i++)
			{		
				StringTmp.Format("%02X",HID_Data[i]);
				StrTmp += StringTmp;
			}
			
			
			StrTmp += "\r\n\r\nCard Data:\r\n";
			if (HID_Data[6])
			{				
				for (int i=0; i<HID_Data[6]; i++)
				{		
					StringTmp.Format("%C",HID_Data[i+9]);
					StrTmp += StringTmp;
				}
			}
			
			if (HID_Data[7])
			{				
				for (int i=HID_Data[6]+9; i<HID_Data[6]+HID_Data[7]+9; i++)
				{		
					StringTmp.Format("%C",HID_Data[i]);
					StrTmp += StringTmp;
				}
			}
			
			
			if (HID_Data[8])
			{				
				for (int i=HID_Data[6]+HID_Data[7]+9; i<HID_Data[6]+HID_Data[7]+HID_Data[8]+9; i++)
				{		
					StringTmp.Format("%C",HID_Data[i]);
					StrTmp += StringTmp;
				}
			}
			
			GetDlgItem(IDC_COMMAND)->SetWindowText(StrTmp);
			
			StrTmp = "";        
			GetDlgItem(IDC_RESP) -> SetWindowText(StrTmp);
		}
		
		// ISO/ABA Data Output Format
		else if (EncodingType == 0)				
		{
			StrTmp += "Reader Output: (ISO/ABA Data Output Format)";
			for (int i=0; i<10; i++)
				glm_nksn[i] = HID_Data[i+HID_Data_Length-13];
			
			for (int i=1; i<HID_Data_Length; i++)
			{		
				StringTmp.Format("%02X",HID_Data[i]);
				StrTmp += StringTmp;
			}
			
			
			StrTmp += "\r\n\r\nMasked Data: ";
			if (HID_Data[6])
			{	
				StrTmp += "\r\nTrack 1: ";
				
				for (int i=0; i<HID_Data[6]; i++)
				{		
					StringTmp.Format("%C",HID_Data[i+9]);
					StrTmp += StringTmp;
				}
			}
			
			if (HID_Data[7])
			{
				StrTmp += "\r\nTrack 2: ";
				
				for (int i=HID_Data[6]+9; i<HID_Data[6]+HID_Data[7]+9; i++)
				{		
					StringTmp.Format("%C",HID_Data[i]);
					StrTmp += StringTmp;
				}
			}
			
			if (HID_Data[8])
			{
				StrTmp += "\r\nTrack 3: ";
				
				for (int i=HID_Data[6]+HID_Data[7]+9; i<HID_Data[6]+HID_Data[7]+HID_Data[8]+9; i++)
				{		
					StringTmp.Format("%C",HID_Data[i]);
					StrTmp += StringTmp;
				}
			}
			
			
			UnencryptedLength = HID_Data[6]+HID_Data[7]+HID_Data[8];


			// Security Level=4
			if (bActivation)
				shiftSize = 8;
			else
				shiftSize = 0;


			if (bDecryptMode == 1) // TDES
			{
				if (((HID_Data[6] + HID_Data[7]+shiftSize) % 8) == 0)
					EncryptedTrackLength = HID_Data[6] + HID_Data[7]+shiftSize;
				else
					EncryptedTrackLength = ((HID_Data[6] + HID_Data[7]+shiftSize) / 8 + 1) * 8;
			}
			
			else if (bDecryptMode == 2) // AES
			{
				if (((HID_Data[6] + HID_Data[7]+shiftSize) % 16) == 0)
					EncryptedTrackLength = HID_Data[6] + HID_Data[7]+shiftSize;
				else
					EncryptedTrackLength = ((HID_Data[6] + HID_Data[7]+shiftSize) / 16 + 1) * 16;
			}
			
			DataLen = EncryptedTrackLength;
			
			for (i = 0; i<EncryptedTrackLength; i++)
				m_Track1Buffer[i] = HID_Data[i+UnencryptedLength+9];
			
			bTrk1 = true;
			bDecryption = true;	
			
			GetDlgItem(IDC_COMMAND)->SetWindowText(StrTmp);
			
			
			for (int i=0; i<10; i++)	
				m_nksn[i] = glm_nksn[i];			
			
			//Initial key
			if (!bIK)
			{
				m_str_initial_key = StrInitialKey;
				len = m_str_initial_key.GetLength();
				
				for (int i=0; i<len/2; i++)							
					m_nderivation_key[i] = asctohex(m_str_initial_key.GetAt(2*i),m_str_initial_key.GetAt(2*i+1));
			}
			
			
			counter = m_nksn[9] | (m_nksn[8] << 8) | ((m_nksn[7] & 0x1f) << 16) ;
			if(!counter) 
			{
				berror = 1;
				MessageBox("The KSN can not be 0", "Warning", MB_ICONWARNING);			
			}				
										
			Decryption();
		}


		// Raw Data Output Format
		else if (EncodingType == 4)				
		{
			StrTmp += "Reader Output: (Raw Data Output Format)";
			for (int i=0; i<10; i++)
				glm_nksn[i] = HID_Data[i+HID_Data_Length-13];
			
			for (int i=1; i<HID_Data_Length; i++)
			{		
				StringTmp.Format("%02X",HID_Data[i]);
				StrTmp += StringTmp;
			}				
			
			int UnencryptedLength = HID_Data[6]+HID_Data[7]+HID_Data[8];
		
			// Security Level=4
			if (bActivation)
				shiftSize = 8;
			else
				shiftSize = 0;


			if (bDecryptMode == 1) // TDES
			{
				if (((HID_Data[6]+HID_Data[7]+HID_Data[8]+shiftSize) % 8) == 0)
					EncryptedTrackLength = HID_Data[6]+HID_Data[7]+HID_Data[8]+shiftSize;
				else
					EncryptedTrackLength = ((HID_Data[6]+HID_Data[7]+HID_Data[8]+shiftSize) / 8 + 1) * 8;
			}
			
			else if (bDecryptMode == 2) // AES
			{
				if (((HID_Data[6]+HID_Data[7]+HID_Data[8]+shiftSize) % 16) == 0)
					EncryptedTrackLength = HID_Data[6]+HID_Data[7]+HID_Data[8]+shiftSize;
				else
					EncryptedTrackLength = ((HID_Data[6]+HID_Data[7]+HID_Data[8]+shiftSize) / 16 + 1) * 16;
			}
			
			DataLen = EncryptedTrackLength;
			
			for (i = 0; i<EncryptedTrackLength; i++)
				m_Track1Buffer[i] = HID_Data[i+9];
			
			bTrk1 = true;
			bDecryption = true;	
			
			GetDlgItem(IDC_COMMAND)->SetWindowText(StrTmp);
			
			
			for (int i=0; i<10; i++)	
				m_nksn[i] = glm_nksn[i];			
			
			//Initial key
			if (!bIK)
			{
				m_str_initial_key = StrInitialKey;
				len = m_str_initial_key.GetLength();
				
				for (int i=0; i<len/2; i++)							
					m_nderivation_key[i] = asctohex(m_str_initial_key.GetAt(2*i),m_str_initial_key.GetAt(2*i+1));
			}
																					
			Decryption();
		}

	}


	else // if (EncodingType >= 0x80)
	{

		// Non ISO/ABA Data Output Format
		if ((EncodingType == 0x81) || (EncodingType == 0x83))
		{
	
			/*
				Encrypted data sent status
				bit 0: if 1-tk1 encrypted data present 
				bit 1: if 1-tk2 encrypted data present
				bit 2: if 1-tk3 encrypted data present
				bit 3: if 1-tk1 hash data present
				bit 4: if 1-tk2 hash data present
				bit 5: if 1-tk3 hash data present
				Bit 6: if 1-session ID present 
				Bit 7: if 1-KSN present
			* /
			BYTE bEncryptedDataStatus = HID_Data[10];		
			
			if((bEncryptedDataStatus&0x07) > 0)
			{
				for (int i=0; i<10; i++)
					glm_nksn[i] = HID_Data[i+HID_Data_Length-13];					
							
				if (HID_Data[6])
				{
					bTrk1 = true;
				
					if (bDecryptMode == 1) // TDES
					{
						if ((HID_Data[6] % 8) == 0)
							EncryptedTrack1Length = HID_Data[6];
						else
							EncryptedTrack1Length = (HID_Data[6]/ 8 + 1) * 8;
					}
					
					else if (bDecryptMode == 2) // AES
					{
						if ((HID_Data[6] % 16) == 0)
							EncryptedTrack1Length = HID_Data[6];
						else
							EncryptedTrack1Length = (HID_Data[6] / 16 + 1) * 16;
					}
					
					DataLen1 = EncryptedTrack1Length;							
				}
				
					
				if (HID_Data[7])
				{
					bTrk2 = true;
				
					if (bDecryptMode == 1) // TDES
					{
						if ((HID_Data[7] % 8) == 0)
							EncryptedTrack2Length = HID_Data[7];
						else
							EncryptedTrack2Length = (HID_Data[7] / 8 + 1) * 8;
					}
					
					else if (bDecryptMode == 2) // AES
					{
						if ((HID_Data[7] % 16) == 0)
							EncryptedTrack2Length = HID_Data[7];
						else
							EncryptedTrack2Length = (HID_Data[7] / 16 + 1) * 16;
					}

					DataLen2 = EncryptedTrack2Length;
					
				}
				
					
				if (HID_Data[8])
				{
					bTrk3 = true;
				
					if (bDecryptMode == 1) // TDES
					{
						if ((HID_Data[8] % 8) == 0)
							EncryptedTrack3Length = HID_Data[8];
						else
							EncryptedTrack3Length = (HID_Data[8] / 8 + 1) * 8;
					}
					
					else if (bDecryptMode == 2) // AES
					{
						if ((HID_Data[8] % 16) == 0)
							EncryptedTrack3Length = HID_Data[8];
						else
							EncryptedTrack3Length = (HID_Data[8] / 16 + 1) * 16;
					}

					DataLen3 = EncryptedTrack3Length;
				}

	
				if (bTrk1)
					for (i = 0; i<EncryptedTrack1Length; i++)
						m_Track1Buffer[i] = HID_Data[i+11];

				if (bTrk2)
					for (i = 0; i<EncryptedTrack2Length; i++)
						m_Track2Buffer[i] = HID_Data[i+EncryptedTrack1Length+11];

				
				if (bTrk3)
					for (i = 0; i<EncryptedTrack3Length; i++)
						m_Track3Buffer[i] = HID_Data[i+EncryptedTrack1Length+EncryptedTrack2Length+11];

				// Security Level=4
				if (bActivation)
				{	
					if (bDecryptMode == 1) // TDES
					{
						for (i = 0; i<8; i++)
							m_SessionIDBuffer[i] = HID_Data[i+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
					}
					
					else if (bDecryptMode == 2) // AES
					{
						for (i = 0; i<16; i++)
							m_SessionIDBuffer[i] = HID_Data[i+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
					}
				}
		
								
				bDecryption = true;	
				
				GetDlgItem(IDC_COMMAND)->SetWindowText(StrTmp);
				
				
				for (int i=0; i<10; i++)	
					m_nksn[i] = glm_nksn[i];			
				
				//Initial key
				if (!bIK)
				{
					m_str_initial_key = StrInitialKey;
					len = m_str_initial_key.GetLength();
					
					for (int i=0; i<len/2; i++)							
						m_nderivation_key[i] = asctohex(m_str_initial_key.GetAt(2*i),m_str_initial_key.GetAt(2*i+1));
				}
				
															
				Decryption();
			}
		
			else
			{
				StrTmp = "Reader Output: (Non ISO/ABA Enhanced Data Output Format)\r\n";
				for (int i=1; i<HID_Data_Length; i++)
				{		
					StringTmp.Format("%02X",HID_Data[i]);
					StrTmp += StringTmp;
				}
				
				
				StrTmp += "\r\n\r\nCard Data:\r\n";
				if (HID_Data[6])
				{				
					for (int i=0; i<HID_Data[6]; i++)
					{		
						StringTmp.Format("%C",HID_Data[i+11]);
						StrTmp += StringTmp;
					}
				}
				
				if (HID_Data[7])
				{				
					for (int i=HID_Data[6]+11; i<HID_Data[6]+HID_Data[7]+11; i++)
					{		
						StringTmp.Format("%C",HID_Data[i]);
						StrTmp += StringTmp;
					}
				}
				
				
				if (HID_Data[8])
				{				
					for (int i=HID_Data[6]+HID_Data[7]+11; i<HID_Data[6]+HID_Data[7]+HID_Data[8]+11; i++)
					{		
						StringTmp.Format("%C",HID_Data[i]);
						StrTmp += StringTmp;
					}
				}
								
				GetDlgItem(IDC_COMMAND)->SetWindowText(StrTmp);
				
				StrTmp = "";        
				GetDlgItem(IDC_RESP) -> SetWindowText(StrTmp);
			}
		}
		
		// ISO/ABA Data Output Format
		else if (EncodingType == 0x80)				
		{				

			StrTmp += "Reader Output: (ISO/ABA Enhanced Data Output Format)";
			for (int i=0; i<10; i++)
				glm_nksn[i] = HID_Data[i+HID_Data_Length-13];
			
			for (int i=1; i<HID_Data_Length; i++)
			{		
				StringTmp.Format("%02X",HID_Data[i]);
				StrTmp += StringTmp;
			}
			

			/*
				Clear/mask data sent status byte:
				bit 0: 1--- if TK1 clear/mask data present 
				bit 1: 1--- if TK2 clear/mask data present
				bit 2: 1--- if TK3 clear/mask data present
				Bit 3:0-0
				Bit 4:0-0
				Bit 5:0-0
			* /
			BYTE bClearMaskDataStatus = HID_Data[9];

			if (bClearMaskDataStatus)
				StrTmp += "\r\n\r\nMasked Data: ";

		
			if (HID_Data[6])
			{
				bTrk1 = true;

				if (bClearMaskDataStatus & 1)
				{	
					StrTmp += "\r\nTrack 1: ";
					
					for (int i=0; i<HID_Data[6]; i++)
					{		
						StringTmp.Format("%C",HID_Data[i+11]);
						StrTmp += StringTmp;
					}

					UnencryptedLength += HID_Data[6];
				}

				if (bDecryptMode == 1) // TDES
				{
					if ((HID_Data[6] % 8) == 0)
						EncryptedTrack1Length = HID_Data[6];
					else
						EncryptedTrack1Length = (HID_Data[6] / 8 + 1) * 8;
				}
				
				else if (bDecryptMode == 2) // AES
				{
					if ((HID_Data[6] % 16) == 0)
						EncryptedTrack1Length = HID_Data[6];
					else
						EncryptedTrack1Length = (HID_Data[6] / 16 + 1) * 16;
				}
				

				DataLen1 = EncryptedTrack1Length;
				
			}
			
				
			if (HID_Data[7])
			{
				bTrk2 = true;

				if (bClearMaskDataStatus & 2)
				{
					StrTmp += "\r\nTrack 2: ";
					
					for (int i=UnencryptedLength+11; i<UnencryptedLength+HID_Data[7]+11; i++)
					{		
						StringTmp.Format("%C",HID_Data[i]);
						StrTmp += StringTmp;
					}
					UnencryptedLength += HID_Data[7];
				}


				if (bDecryptMode == 1) // TDES
				{
					if ((HID_Data[7] % 8) == 0)
						EncryptedTrack2Length = HID_Data[7];
					else
						EncryptedTrack2Length = (HID_Data[7] / 8 + 1) * 8;
				}
				
				else if (bDecryptMode == 2) // AES
				{
					if ((HID_Data[7] % 16) == 0)
						EncryptedTrack2Length = HID_Data[7];
					else
						EncryptedTrack2Length = (HID_Data[7] / 16 + 1) * 16;
				}


				DataLen2 = EncryptedTrack2Length;
				
			}
			
				
			if (HID_Data[8])
			{
				bTrk3 = true;

				if (bClearMaskDataStatus & 4)
				{
					StrTmp += "\r\nTrack 3: ";
					
					for (int i=UnencryptedLength+11; i<UnencryptedLength+HID_Data[8]+11; i++)
					{		
						StringTmp.Format("%C",HID_Data[i]);
						StrTmp += StringTmp;
					}
					UnencryptedLength += HID_Data[8];
				}


				if (bDecryptMode == 1) // TDES
				{
					if ((HID_Data[8] % 8) == 0)
						EncryptedTrack3Length = HID_Data[8];
					else
						EncryptedTrack3Length = (HID_Data[8] / 8 + 1) * 8;
				}
				
				else if (bDecryptMode == 2) // AES
				{
					if ((HID_Data[8] % 16) == 0)
						EncryptedTrack3Length = HID_Data[8];
					else
						EncryptedTrack3Length = (HID_Data[8] / 16 + 1) * 16;
				}


				DataLen3 = EncryptedTrack3Length;
			}

			if (bTrk1)
				for (i = 0; i<EncryptedTrack1Length; i++)
					m_Track1Buffer[i] = HID_Data[i+UnencryptedLength+11];

			if (bTrk2)
				for (i = 0; i<EncryptedTrack2Length; i++)
					m_Track2Buffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+11];

			
			if (bTrk3)
				for (i = 0; i<EncryptedTrack3Length; i++)
					m_Track3Buffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+EncryptedTrack2Length+11];

			// Security Level=4
			if (bActivation)
			{	
				if (bDecryptMode == 1) // TDES
				{
					for (i = 0; i<8; i++)
						m_SessionIDBuffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
				}
				
				else if (bDecryptMode == 2) // AES
				{
					for (i = 0; i<16; i++)
						m_SessionIDBuffer[i] = HID_Data[i+UnencryptedLength+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
				}
			}
				

			/*
				Encrypted data sent status
				bit 0: if 1-tk1 encrypted data present 
				bit 1: if 1-tk2 encrypted data present
				bit 2: if 1-tk3 encrypted data present
				bit 3: if 1-tk1 hash data present
				bit 4: if 1-tk2 hash data present
				bit 5: if 1-tk3 hash data present
				Bit 6: if 1-session ID present 
				Bit 7: if 1-KSN present
			* /
			BYTE bEncryptedDataStatus = HID_Data[10];		
	
		
			bDecryption = true;	
			
			GetDlgItem(IDC_COMMAND)->SetWindowText(StrTmp);
			
			
			for (int i=0; i<10; i++)	
				m_nksn[i] = glm_nksn[i];			
			
			//Initial key
			if (!bIK)
			{
				m_str_initial_key = StrInitialKey;
				len = m_str_initial_key.GetLength();
				
				for (int i=0; i<len/2; i++)							
					m_nderivation_key[i] = asctohex(m_str_initial_key.GetAt(2*i),m_str_initial_key.GetAt(2*i+1));
			}
			
			Decryption();
		}


		// Raw Data Output Format
		else if (EncodingType == 0x84)				
		{
			StrTmp += "Reader Output: (Raw Data Enhanced Output Format)";						
			
			for (int i=0; i<10; i++)
				glm_nksn[i] = HID_Data[i+HID_Data_Length-13];
			
			for (int i=1; i<HID_Data_Length; i++)
			{		
				StringTmp.Format("%02X",HID_Data[i]);
				StrTmp += StringTmp;
			}
			
		
			if (HID_Data[6])
			{
				bTrk1 = true;
			
				if (bDecryptMode == 1) // TDES
				{
					if ((HID_Data[6] % 8) == 0)
						EncryptedTrack1Length = HID_Data[6];
					else
						EncryptedTrack1Length = (HID_Data[6]/ 8 + 1) * 8;
				}
				
				else if (bDecryptMode == 2) // AES
				{
					if ((HID_Data[6] % 16) == 0)
						EncryptedTrack1Length = HID_Data[6];
					else
						EncryptedTrack1Length = (HID_Data[6] / 16 + 1) * 16;
				}
				

				DataLen1 = EncryptedTrack1Length;
				
			}
			
				
			if (HID_Data[7])
			{
				bTrk2 = true;
			
				if (bDecryptMode == 1) // TDES
				{
					if ((HID_Data[7] % 8) == 0)
						EncryptedTrack2Length = HID_Data[7];
					else
						EncryptedTrack2Length = (HID_Data[7] / 8 + 1) * 8;
				}
				
				else if (bDecryptMode == 2) // AES
				{
					if ((HID_Data[7] % 16) == 0)
						EncryptedTrack2Length = HID_Data[7];
					else
						EncryptedTrack2Length = (HID_Data[7] / 16 + 1) * 16;
				}


				DataLen2 = EncryptedTrack2Length;
				
			}
			
				
			if (HID_Data[8])
			{
				bTrk3 = true;
			
				if (bDecryptMode == 1) // TDES
				{
					if ((HID_Data[8] % 8) == 0)
						EncryptedTrack3Length = HID_Data[8];
					else
						EncryptedTrack3Length = (HID_Data[8] / 8 + 1) * 8;
				}
				
				else if (bDecryptMode == 2) // AES
				{
					if ((HID_Data[8] % 16) == 0)
						EncryptedTrack3Length = HID_Data[8];
					else
						EncryptedTrack3Length = (HID_Data[8] / 16 + 1) * 16;
				}


				DataLen3 = EncryptedTrack3Length;
			}


			if (bTrk1)
				for (i = 0; i<EncryptedTrack1Length; i++)
					m_Track1Buffer[i] = HID_Data[i+11];

			if (bTrk2)
				for (i = 0; i<EncryptedTrack2Length; i++)
					m_Track2Buffer[i] = HID_Data[i+EncryptedTrack1Length+11];

			
			if (bTrk3)
				for (i = 0; i<EncryptedTrack3Length; i++)
					m_Track3Buffer[i] = HID_Data[i+EncryptedTrack1Length+EncryptedTrack2Length+11];

			// Security Level=4
			if (bActivation)
			{	
				if (bDecryptMode == 1) // TDES
				{
					for (i = 0; i<8; i++)
						m_SessionIDBuffer[i] = HID_Data[i+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
				}
				
				else if (bDecryptMode == 2) // AES
				{
					for (i = 0; i<16; i++)
						m_SessionIDBuffer[i] = HID_Data[i+EncryptedTrack1Length+EncryptedTrack2Length+EncryptedTrack3Length+11];
				}
			}
	
			/*
				Encrypted data sent status
				bit 0: if 1-tk1 encrypted data present 
				bit 1: if 1-tk2 encrypted data present
				bit 2: if 1-tk3 encrypted data present
				bit 3: if 1-tk1 hash data present
				bit 4: if 1-tk2 hash data present
				bit 5: if 1-tk3 hash data present
				Bit 6: if 1-session ID present 
				Bit 7: if 1-KSN present
			* /
			BYTE bEncryptedDataStatus = HID_Data[10];		
	
		
			bDecryption = true;	
			
			GetDlgItem(IDC_COMMAND)->SetWindowText(StrTmp);
			
			
			for (int i=0; i<10; i++)	
				m_nksn[i] = glm_nksn[i];			
			
			//Initial key
			if (!bIK)
			{
				m_str_initial_key = StrInitialKey;
				len = m_str_initial_key.GetLength();
				
				for (int i=0; i<len/2; i++)							
					m_nderivation_key[i] = asctohex(m_str_initial_key.GetAt(2*i),m_str_initial_key.GetAt(2*i+1));
			}
												
			Decryption();
		}
	}


	
	TDES_Decryption(0, 0, 0, 0);*/
	return -1;
}

int MessageDecryptor::DecryptData(char* resString, int maxCount, BYTE* nksn, BYTE* derivationKey, BYTE* track1Buffer, int dataLength, int nDecryptMode)
{
	
	//CString        message, strASCII, strHEX, strSessionID, strTmp;

	
	//strASCII = _T("Data in ASCII Format \r\n");
	//strHEX = _T("\r\nData in HEX Format \r\n");
	//strSessionID = _T("");
	//message = _T("");

	unsigned char  stringKSN[KSN_LENGTH];
	memcpy(stringKSN, nksn, KSN_LENGTH);
	BYTE initialKey[KEY_SIZE];
	GetInitalKey(stringKSN, derivationKey, initialKey);

	BYTE cryptoKey[KEY_SIZE];
	memset(cryptoKey, 0, KEY_SIZE);
	CurrentCryptoKey(0, initialKey, stringKSN, cryptoKey);

	
	/*if(m_CardType == 0){
		message = "Card Type: ISO/ABA\r\n";
	}else if (m_CardType == 1){
		message = "Card Type: AAMVA\r\n";
	}else if (m_CardType == 2){
		message = "Card Type: CADL\r\n";
	}else if (m_CardType == 3){
		message = "Card Type: Others\r\n";
	}*/
	

	if (/*EncodingType < 0x80*/1)
	{
		// TDES Decryption
		if (nDecryptMode == 1)
		{
			unsigned char init_vector[8] = {0,0,0,0,0,0,0,0};

			if (1/*bTrk1*/)
			{	
				TDES_Decryption(track1Buffer, cryptoKey, init_vector, dataLength);
				strcpy_s(resString, maxCount, (const char*)track1Buffer);
				return 0;
							
				// Display Decrypted ASCII Data
				/*for(i = 0; i < (int) DataLen; i++)					
				{
					strTmp.Format("%C", track1Buffer[i]);
					strASCII += strTmp;
				}*/
			
				/*strASCII += "\r\n";

				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen; i++)
				{
					strTmp.Format("%02X", m_Track1Buffer[i]);
					strHEX += strTmp;
				}*/
			}	
		}

		// AES Decryption
		else	
		{
			unsigned char init_vector[16] = {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0};				
			
			if (1)
			{	
				AES_Decryption(track1Buffer, cryptoKey, init_vector, dataLength);
				strcpy_s(resString, maxCount, (const char*)track1Buffer);
				return 0;
				/**
				// Display Decrypted ASCII Data
				for(i = 0; i < (int) DataLen; i++)					
				{
					strTmp.Format("%C", m_Track1Buffer[i]);
					strASCII += strTmp;
				}
			
				strASCII += "\r\n";
				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen; i++)
				{
					strTmp.Format("%02X", m_Track1Buffer[i]);
					strHEX += strTmp;
				}
				**/
			}		
		}
		
		/*if (!KBMode) // USB HID
		{				
			if ((HID_Data[8]) && (EncodingType==0))
			{				
				for (int i=HID_Data[6]+HID_Data[7]+9; i<HID_Data[6]+HID_Data[7]+HID_Data[8]+9; i++)
				{		
					strTmp.Format("%C",HID_Data[i]);
					strASCII+= strTmp;
				}
			}
		}					
		
		else	// USB KB
		{								
			if ((USBKB_Data[8]) && (EncodingType==0))
				strASCII += StrUSBKB.Mid(16+USBKB_Data[6]+USBKB_Data[7],USBKB_Data[8]);
			
			GetDlgItem(IDC_COMMAND)->SetWindowText(_T(""));
			GetDlgItem(IDC_COMMAND)->SetFocus();				
		}*/
		
	
		/*if (bActivation) // Display Session ID
		{	
			strSessionID += _T("\r\nSession ID: ");
			

			if (!KBMode) // USB HID
			{
				for(i = HID_Data[6]+HID_Data[7]; i < HID_Data[6]+HID_Data[7]+8; i++)
				{
					strTmp.Format("%02X ", m_Track1Buffer[i]);
					strSessionID += strTmp;
				}				
			}
			
			else	// USB KB			
			{
				for(i = USBKB_Data[6]+USBKB_Data[7]; i < USBKB_Data[6]+USBKB_Data[7]+8; i++)
				{
					strTmp.Format("%02X ", m_Track1Buffer[i]);
					strSessionID += strTmp;
				}
			}
		}*/

	}
	

	
	else // if (EncodingType >= 0x80)
	{
		// TDES Decryption
		/*if (bDecryptMode == 1)	
		{
			unsigned char init_vector[8] = {0,0,0,0,0,0,0,0};
			
			if (bTrk1)
			{
				TDES_Decryption(m_Track1Buffer, m_cryptoKey, init_vector, DataLen1);
				
				// Display Decrypted ASCII Data
				for(i = 0; i < (int) DataLen1; i++)
				{
					strTmp.Format("%C", m_Track1Buffer[i]);
					strASCII += strTmp;
				}			
				strASCII += "\r\n";

				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen1; i++)
				{
					strTmp.Format("%02X", m_Track1Buffer[i]);
					strHEX += strTmp;
				}
				strHEX += "\r\n";
			}

			if (bTrk2)
			{	
				TDES_Decryption(m_Track2Buffer, m_cryptoKey, init_vector, DataLen2);
			
				// Display Decrypted ASCII Data
				for(i = 0; i < (int) DataLen2; i++)
				{
					strTmp.Format("%C", m_Track2Buffer[i]);
					strASCII += strTmp;
				}			
				strASCII += "\r\n";

				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen2; i++)
				{
					strTmp.Format("%02X", m_Track2Buffer[i]);
					strHEX += strTmp;
				}
				strHEX += "\r\n";
			}

			if (bTrk3)
			{	
				TDES_Decryption(m_Track3Buffer, m_cryptoKey, init_vector, DataLen3);
				
				// Display Decrypted ASCII Data
				for(i = 0; i < (int) DataLen3; i++)
				{
					strTmp.Format("%C", m_Track3Buffer[i]);
					strASCII += strTmp;
				}			
				strASCII += "\r\n";

				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen3; i++)
				{
					strTmp.Format("%02X", m_Track3Buffer[i]);
					strHEX += strTmp;
				}
				strHEX += "\r\n";
			}	


			if (bActivation) // Display Session ID
			{	
				strSessionID = "\r\nSession ID: ";
				TDES_Decryption(m_SessionIDBuffer, m_cryptoKey, init_vector, 8);
				
				// Display Decrypted Session ID
				for(i = 0; i < 8; i++)
				{
					strTmp.Format("%02X", m_SessionIDBuffer[i]);
					strSessionID += strTmp;
				}
			}	
		}*/
				
			
			
		// AES Decryption
		/*else if (bDecryptMode == 2)					
		{
			unsigned char init_vector[16] = {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0};	
					
			if (bTrk1)
			{
				AES_Decryption(m_Track1Buffer, m_cryptoKey, init_vector, DataLen1);
						
				// Display Decrypted ASCII Data
				for(i = 0; i < (int) DataLen1; i++)
				{
					strTmp.Format("%C", m_Track1Buffer[i]);
					strASCII += strTmp;
				}			
				strASCII += "\r\n";

				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen1; i++)
				{
					strTmp.Format("%02X", m_Track1Buffer[i]);
					strHEX += strTmp;
				}
				strHEX += "\r\n";
			}

			if (bTrk2)
			{
				AES_Decryption(m_Track2Buffer, m_cryptoKey, init_vector, DataLen2);
		
				// Display Decrypted ASCII Data
				for(i = 0; i < (int) DataLen2; i++)
				{
					strTmp.Format("%C", m_Track2Buffer[i]);
					strASCII += strTmp;
				}			
				strASCII += "\r\n";

				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen2; i++)
				{
					strTmp.Format("%02X", m_Track2Buffer[i]);
					strHEX += strTmp;
				}
				strHEX += "\r\n";
			}

			if (bTrk3)
			{	
				AES_Decryption(m_Track3Buffer, m_cryptoKey, init_vector, DataLen3);
				
				// Display Decrypted ASCII Data
				for(i = 0; i < (int) DataLen3; i++)
				{
					strTmp.Format("%C", m_Track3Buffer[i]);
					strASCII += strTmp;
				}			
				strASCII += "\r\n";

				// Display Decrypted HEX Data
				for(i = 0; i < (int) DataLen3; i++)
				{
					strTmp.Format("%02X", m_Track3Buffer[i]);
					strHEX += strTmp;
				}
				strHEX += "\r\n";
			}	


			if (bActivation) // Display Session ID
			{	
				strSessionID = "\r\nSession ID: ";
				AES_Decryption(m_SessionIDBuffer, m_cryptoKey, init_vector, 16);
				
				// Display Decrypted Session ID
				for(i = 0; i < 16; i++)
				{
					strTmp.Format("%02X", m_SessionIDBuffer[i]);
					strSessionID += strTmp;
				}
			}
		}*/
	

		/*if (KBMode) // USB KB
		{
			GetDlgItem(IDC_COMMAND)->SetWindowText(_T(""));
			GetDlgItem(IDC_COMMAND)->SetFocus();
		}*/				
	
	}
	
	// Key
	/*strTmp.Format("Key Value: %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X", \
		m_cryptoKey[0],m_cryptoKey[1],m_cryptoKey[2], m_cryptoKey[3],m_cryptoKey[4],\
		m_cryptoKey[5], m_cryptoKey[6], m_cryptoKey[7],m_cryptoKey[8],m_cryptoKey[9],\
		m_cryptoKey[0x0a], m_cryptoKey[0x0b],m_cryptoKey[0x0c], \
		m_cryptoKey[0x0d], m_cryptoKey[0x0e], m_cryptoKey[0x0f]);
	
	message += strTmp;
	
	// KSN
	strTmp.Format("\r\nKSN: %02X %02X %02X %02X %02X %02X %02X %02X %02X %02X", \
		glm_nksn[0],glm_nksn[1],glm_nksn[2], glm_nksn[3],glm_nksn[4],\
		glm_nksn[5], glm_nksn[6], glm_nksn[7],glm_nksn[8],glm_nksn[9]);
	
	message += strTmp;

	// Display Session ID
	if (bActivation)
		message += strSessionID;


	if ((EncodingType==4)||(EncodingType==84))
		message += "\r\n\r\nDecrypted Data:\r\n" + strHEX;
	else
		message += "\r\n\r\nDecrypted Data:\r\n" + strASCII + "\r\n" + strHEX;*/
	return -1;
}