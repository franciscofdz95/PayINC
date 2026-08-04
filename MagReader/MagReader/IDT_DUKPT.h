//IDT_DUKPT.h
#define _IDT_DUKPT_H_

// Get the Current Crypto Key	
void CurrentCryptoKey(int KeyManagment, BYTE *InitialKey, BYTE *KSN, BYTE *CurrentKey);

// TDES Encryption
void TDES_Encryption(BYTE *Data, BYTE *Key, BYTE *InitalVector, int Length);

// TDES Decryption
void TDES_Decryption(BYTE *Data, BYTE *Key, BYTE *InitalVector, int Length);

// AES Encryption
void AES_Encryption(BYTE *Data, BYTE *Key, BYTE *InitalVector, int Length);

// AES Decryption
void AES_Decryption(BYTE *Data, BYTE *Key, BYTE *InitalVector, int Length);

// Get the Initial Key
void GetInitalKey(BYTE *KSN, BYTE *BDK, BYTE *InitialKey);
