using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


/// <seealso href="https://github.com/mattosaurus/PgpCore/">
/// Adapted from PgpCore.
/// </seealso>
namespace CommonUtility
{
    public enum PGPFileType
    {
        Binary,
        Text,
        UTF8
    }

    internal class PGPCore : IDisposable //IPGPEncrypt, IPGPEncryptAsync, IPGPSign, IPGPSignAsync
    {
        private const int BufferSize = 0x10000;
        private const string DefaultFileName = "name";

        public CompressionAlgorithmTag CompressionAlgorithm { get; set; } = CompressionAlgorithmTag.Uncompressed;

        public SymmetricKeyAlgorithmTag SymmetricKeyAlgorithm { get; set; } = SymmetricKeyAlgorithmTag.TripleDes;

        public int PgpSignatureType { get; set; } = PgpSignature.DefaultCertification;

        public PublicKeyAlgorithmTag PublicKeyAlgorithm { get; set; } = PublicKeyAlgorithmTag.RsaGeneral;

        public PGPFileType FileType { get; set; } = PGPFileType.Binary;

        public HashAlgorithmTag HashAlgorithmTag { get; set; } = HashAlgorithmTag.Sha1;

        public IEncryptionKeys EncryptionKeys { get; private set; }

        public PGPCore(IEncryptionKeys encryptionKeys)
        {
            EncryptionKeys = encryptionKeys;
        }

        #region Encrypt
        /// <summary>
        /// PGP Encrypt the file.
        /// </summary>
        /// <param name="inputFile">Plain data file to be encrypted</param>
        /// <param name="outputFile">Output PGP encrypted file</param>
        /// <param name="armor">True, means a binary data representation as an ASCII-only text. Otherwise, false</param>
        /// <param name="withIntegrityCheck">True, to perform integrity packet check on input file. Otherwise, false</param>
        /// <param name="name">Name of encrypted file in message, defaults to the input file name</param>
        public void EncryptFile(FileInfo inputFile, FileInfo outputFile, bool armor = true, bool withIntegrityCheck = true, string name = DefaultFileName)
        {
            if (inputFile == null)
                throw new ArgumentException("InputFile");
            if (outputFile == null)
                throw new ArgumentException("OutputFile");
            if (EncryptionKeys == null)
                throw new ArgumentException("EncryptionKeys");
            if (!inputFile.Exists)
                throw new FileNotFoundException($"Input file [{inputFile.FullName}] does not exist.");

            using (FileStream inputStream = inputFile.OpenRead())
            using (Stream outputStream = outputFile.OpenWrite())
                EncryptStream(inputStream, outputStream, armor, withIntegrityCheck, name);
        }

        /// <summary>
		/// PGP Encrypt the stream.
		/// </summary>
		/// <param name="inputStream">Plain data stream to be encrypted</param>
		/// <param name="outputStream">Output PGP encrypted stream</param>
		/// <param name="armor">True, means a binary data representation as an ASCII-only text. Otherwise, false</param>
		/// <param name="withIntegrityCheck">True, to perform integrity packet check on input file. Otherwise, false</param>
		/// <param name="name">Name of encrypted file in message, defaults to the input file name</param>
		public void EncryptStream(Stream inputStream, Stream outputStream, bool armor = true, bool withIntegrityCheck = true, string name = DefaultFileName)
        {
            if (inputStream == null)
                throw new ArgumentException("InputStream");
            if (outputStream == null)
                throw new ArgumentException("OutputStream");
            if (EncryptionKeys == null)
                throw new ArgumentException("EncryptionKeys");
            if (inputStream.Position != 0)
                throw new ArgumentException("inputStream should be at start of stream");

            if (name == DefaultFileName && inputStream is FileStream fileStream)
            {
                string inputFilePath = fileStream.Name;
                name = Path.GetFileName(inputFilePath);
            }

            if (armor)
            {
                outputStream = new ArmoredOutputStream(outputStream);
            }

            PgpEncryptedDataGenerator pk =
                new PgpEncryptedDataGenerator(SymmetricKeyAlgorithm, withIntegrityCheck, new SecureRandom());

            foreach (PgpPublicKey publicKey in EncryptionKeys.EncryptKeys)
            {
                pk.AddMethod(publicKey);
            }

            Stream @out = pk.Open(outputStream, new byte[1 << 16]);

            if (CompressionAlgorithm != CompressionAlgorithmTag.Uncompressed)
            {
                PgpCompressedDataGenerator comData = new PgpCompressedDataGenerator(CompressionAlgorithm);
                Utilities.WriteStreamToLiteralData(comData.Open(@out), FileTypeToChar(), inputStream, name);
                comData.Close();
            }
            else
                Utilities.WriteStreamToLiteralData(@out, FileTypeToChar(), inputStream, name);

            @out.Close();

            if (armor)
            {
                outputStream.Close();
            }
        }

        /// <summary>
        /// Encrypt and sign the file pointed to by unencryptedFileInfo and
        /// </summary>
        /// <param name="inputFile">Plain data file path to be encrypted and signed</param>
        /// <param name="outputFile">Output PGP encrypted and signed file</param>
        /// <param name="armor">True, means a binary data representation as an ASCII-only text. Otherwise, false</param>
        /// <param name="withIntegrityCheck">True to include integrity packet during signing</param>
        public void EncryptFileAndSign(FileInfo inputFile, FileInfo outputFile, bool armor = true, bool withIntegrityCheck = true)
        {
            if (inputFile == null)
                throw new ArgumentException("InputFilePath");
            if (outputFile == null)
                throw new ArgumentException("OutputFilePath");
            if (EncryptionKeys == null)
                throw new ArgumentException("EncryptionKeys");

            if (!inputFile.Exists)
                throw new FileNotFoundException($"Input file [{inputFile.FullName}] does not exist.");

            using (Stream outputStream = outputFile.OpenWrite())
            {
                if (armor)
                {
                    using (var armoredOutputStream = new ArmoredOutputStream(outputStream))
                    {
                        OutputEncrypted(inputFile, armoredOutputStream, withIntegrityCheck);
                    }
                }
                else
                    OutputEncrypted(inputFile, outputStream, withIntegrityCheck);
            }
        }
        #endregion Encrypt

        #region Decrypt  
        /// <summary>
        /// PGP decrypt a given file.
        /// </summary>
        /// <param name="inputFile">PGP encrypted data file</param>
        /// <param name="outputFile">Output PGP decrypted file</param>
        public void DecryptFile(FileInfo inputFile, FileInfo outputFile)
        {
            if (inputFile == null)
                throw new ArgumentException("InputFile");
            if (outputFile == null)
                throw new ArgumentException("OutputFile");
            if (EncryptionKeys == null)
                throw new ArgumentNullException(nameof(EncryptionKeys), "Encryption Key not found.");

            if (!inputFile.Exists)
                throw new FileNotFoundException($"Encrypted File [{inputFile.FullName}] not found.");

            using (Stream inputStream = inputFile.OpenRead())
            using (Stream outStream = outputFile.OpenWrite())
                DecryptStream(inputStream, outStream);
        }

        /// <summary>
        /// PGP decrypt a given stream.
        /// </summary>
        /// <param name="inputStream">PGP encrypted data stream</param>
        /// <param name="outputStream">Output PGP decrypted stream</param>
        public Stream DecryptStream(Stream inputStream, Stream outputStream)
        {
            if (inputStream == null)
                throw new ArgumentException("InputStream");
            if (outputStream == null)
                throw new ArgumentException("OutputStream");
            if (EncryptionKeys == null)
                throw new ArgumentNullException(nameof(EncryptionKeys), "Encryption Key not found.");
            if (inputStream.Position != 0)
                throw new ArgumentException("inputStream should be at start of stream");

            Decrypt(inputStream, outputStream);
            return outputStream;
        }

        /// <summary>
        /// PGP decrypt and verify a given file.
        /// </summary>
        /// <param name="inputFile">PGP encrypted data file path to be decrypted and verified</param>
        /// <param name="outputFile">Output PGP decrypted and verified file</param>
        public void DecryptFileAndVerify(FileInfo inputFile, FileInfo outputFile)
        {
            if (inputFile == null)
                throw new ArgumentException("InputFile");
            if (outputFile == null)
                throw new ArgumentException("OutputFile");
            if (EncryptionKeys == null)
                throw new ArgumentException("EncryptionKeys");

            if (!inputFile.Exists)
                throw new FileNotFoundException($"Encrypted File [{inputFile.FullName}] not found.");

            using (Stream inputStream = inputFile.OpenRead())
            using (Stream outStream = outputFile.OpenWrite())
                DecryptStreamAndVerify(inputStream, outStream);
        }

        /// <summary>
        /// PGP decrypt and verify a given stream.
        /// </summary>
        /// <param name="inputStream">PGP encrypted data stream to be decrypted and verified</param>
        /// <param name="outputStream">Output PGP decrypted and verified stream</param>
        public Stream DecryptStreamAndVerify(Stream inputStream, Stream outputStream)
        {
            if (inputStream == null)
                throw new ArgumentException("InputStream");
            if (outputStream == null)
                throw new ArgumentException("OutputStream");
            if (EncryptionKeys == null)
                throw new ArgumentException("EncryptionKeys");
            if (inputStream.Position != 0)
                throw new ArgumentException("inputStream should be at start of stream");

            DecryptAndVerify(inputStream, outputStream);
            return outputStream;
        }
        #endregion Decrypt

        #region Private helpers
        private void OutputEncrypted(FileInfo inputFile, Stream outputStream, bool withIntegrityCheck)
        {
            using (Stream encryptedOut = ChainEncryptedOut(outputStream, withIntegrityCheck))
            {
                using (Stream compressedOut = ChainCompressedOut(encryptedOut))
                {
                    PgpSignatureGenerator signatureGenerator = InitSignatureGenerator(compressedOut);
                    using (Stream literalOut = ChainLiteralOut(compressedOut, inputFile))
                    {
                        using (FileStream inputFileStream = inputFile.OpenRead())
                        {
                            WriteOutputAndSign(compressedOut, literalOut, inputFileStream, signatureGenerator);
                        }
                    }
                }
            }
        }


        #region Decrypt
        /// <summary>
        /// PGP decrypt a given stream.
        /// </summary>
        /// <param name="inputStream">PGP encrypted data stream</param>
        /// <param name="outputStream">Output PGP decrypted stream</param>
        /// <returns></returns>
        private void Decrypt(Stream inputStream, Stream outputStream)
        {
            if (inputStream == null)
                throw new ArgumentException("InputStream");
            if (outputStream == null)
                throw new ArgumentException("OutputStream");

            PgpObjectFactory objFactory = new PgpObjectFactory(PgpUtilities.GetDecoderStream(inputStream));

            PgpObject obj = objFactory.NextPgpObject();

            // the first object might be a PGP marker packet.
            PgpEncryptedDataList enc = null;
            PgpObject message = null;

            if (obj is PgpEncryptedDataList dataList)
                enc = dataList;
            else if (obj is PgpCompressedData compressedData)
                message = compressedData;
            else
                enc = (PgpEncryptedDataList)objFactory.NextPgpObject();

            // If enc and message are null at this point, we failed to detect the contents of the encrypted stream.
            if (enc == null && message == null)
                throw new ArgumentException("Failed to detect encrypted content format.", nameof(inputStream));

            using (CompositeDisposable disposables = new CompositeDisposable())
            {
                // decrypt
                PgpPrivateKey privateKey = null;
                PgpPublicKeyEncryptedData pbe = null;
                if (enc != null)
                {
                    foreach (PgpPublicKeyEncryptedData publicKeyEncryptedData in enc.GetEncryptedDataObjects())
                    {
                        privateKey = EncryptionKeys.FindSecretKey(publicKeyEncryptedData.KeyId);

                        if (privateKey != null)
                        {
                            pbe = publicKeyEncryptedData;
                            break;
                        }
                    }

                    if (privateKey == null)
                        throw new ArgumentException("Secret key for message not found.");

                    Stream clear = pbe.GetDataStream(privateKey).DisposeWith(disposables);
                    PgpObjectFactory plainFact = new PgpObjectFactory(clear);

                    message = plainFact.NextPgpObject();

                    if (message is PgpOnePassSignatureList)
                    {
                        message = plainFact.NextPgpObject();
                    }
                }

                if (message is PgpCompressedData pgpCompressedData)
                {
                    Stream compDataIn = pgpCompressedData.GetDataStream().DisposeWith(disposables);
                    PgpObjectFactory objectFactory = new PgpObjectFactory(compDataIn);
                    message = objectFactory.NextPgpObject();

                    if (message is PgpOnePassSignatureList || message is PgpSignatureList)
                    {
                        message = objectFactory.NextPgpObject();
                        PgpLiteralData literalData = (PgpLiteralData)message;
                        Stream unc = literalData.GetInputStream();
                        Streams.PipeAll(unc, outputStream);
                    }
                    else
                    {
                        PgpLiteralData literalData = (PgpLiteralData)message;
                        Stream unc = literalData.GetInputStream();
                        Streams.PipeAll(unc, outputStream);
                    }
                }
                else if (message is PgpLiteralData literalData)
                {
                    Stream unc = literalData.GetInputStream();
                    Streams.PipeAll(unc, outputStream);

                    if (pbe.IsIntegrityProtected())
                    {
                        if (!pbe.Verify())
                        {
                            throw new PgpException("Message failed integrity check.");
                        }
                    }
                }
                else if (message is PgpOnePassSignatureList)
                    throw new PgpException("Encrypted message contains a signed message - not literal data.");
                else
                    throw new PgpException("Message is not a simple encrypted file.");
            }
        }
        #endregion Decrypt

        #region DecryptAndVerify
        /// <summary>
        /// PGP decrypt and verify a given stream.
        /// </summary>
        /// <param name="inputStream">PGP encrypted data stream to be decrypted and verified</param>
        /// <param name="outputStream">Output PGP decrypted and verified stream</param>
        private void DecryptAndVerify(Stream inputStream, Stream outputStream)
        {
            PgpObjectFactory objFactory = new PgpObjectFactory(PgpUtilities.GetDecoderStream(inputStream));

            PgpObject obj = objFactory.NextPgpObject();

            // the first object might be a PGP marker packet.
            PgpEncryptedDataList encryptedDataList = null;
            PgpObject message = null;

            if (obj is PgpEncryptedDataList dataList)
                encryptedDataList = dataList;
            else if (obj is PgpCompressedData compressedData)
                message = compressedData;
            else
                encryptedDataList = (PgpEncryptedDataList)objFactory.NextPgpObject();

            // If enc and message are null at this point, we failed to detect the contents of the encrypted stream.
            if (encryptedDataList == null && message == null)
                throw new ArgumentException("Failed to detect encrypted content format.", nameof(inputStream));

            using (CompositeDisposable disposables = new CompositeDisposable())
            {
                // decrypt
                PgpPrivateKey privateKey = null;
                PgpPublicKeyEncryptedData pbe = null;
                if (encryptedDataList != null)
                {
                    foreach (PgpPublicKeyEncryptedData publicKeyEncryptedData in
                             encryptedDataList.GetEncryptedDataObjects())
                    {
                        privateKey = EncryptionKeys.FindSecretKey(publicKeyEncryptedData.KeyId);

                        if (privateKey != null)
                        {
                            pbe = publicKeyEncryptedData;
                            break;
                        }
                    }

                    if (privateKey == null)
                        throw new ArgumentException("Secret key for message not found.");

                    Stream clear = pbe.GetDataStream(privateKey).DisposeWith(disposables);
                    PgpObjectFactory plainFact = new PgpObjectFactory(clear);

                    message = plainFact.NextPgpObject();

                    if (message is PgpOnePassSignatureList pgpOnePassSignatureList)
                    {
                        PgpOnePassSignature pgpOnePassSignature = pgpOnePassSignatureList[0];
                        var keyIdToVerify = pgpOnePassSignature.KeyId;

                        var verified = Utilities.FindPublicKey(keyIdToVerify, EncryptionKeys.VerificationKeys,
                            out PgpPublicKey _);
                        if (verified == false)
                            throw new PgpException("Failed to verify file.");

                        message = plainFact.NextPgpObject();
                    }
                    else if (!(message is PgpCompressedData))
                        throw new PgpException("File was not signed.");
                }

                if (message is PgpCompressedData cData)
                {
                    Stream compDataIn = cData.GetDataStream().DisposeWith(disposables);
                    PgpObjectFactory objectFactory = new PgpObjectFactory(compDataIn);
                    message = objectFactory.NextPgpObject();

                    long? keyIdToVerify = null;

                    if (message is PgpSignatureList pgpSignatureList)
                    {
                        keyIdToVerify = pgpSignatureList[0].KeyId;
                    }
                    else if (message is PgpOnePassSignatureList pgpOnePassSignatureList)
                    {
                        PgpOnePassSignature pgpOnePassSignature = pgpOnePassSignatureList[0];
                        keyIdToVerify = pgpOnePassSignature.KeyId;
                    }

                    if (keyIdToVerify.HasValue)
                    {
                        var verified = Utilities.FindPublicKey(keyIdToVerify.Value, EncryptionKeys.VerificationKeys,
                            out PgpPublicKey _);
                        if (verified == false)
                            throw new PgpException("Failed to verify file.");

                        message = objectFactory.NextPgpObject();
                        var literalData = (PgpLiteralData)message;
                        Stream unc = literalData.GetInputStream();
                        Streams.PipeAll(unc, outputStream);
                    }
                    else
                    {
                        throw new PgpException("File was not signed.");
                    }
                }
                else if (message is PgpLiteralData literalData)
                {
                    Stream unc = literalData.GetInputStream();
                    Streams.PipeAll(unc, outputStream);

                    if (pbe.IsIntegrityProtected())
                    {
                        if (!pbe.Verify())
                        {
                            throw new PgpException("Message failed integrity check.");
                        }
                    }
                }
                else
                    throw new PgpException("File was not signed.");
            }
        }
        #endregion DecryptAndVerify


        #region WriteOutputAndSign
        private void WriteOutputAndSign(Stream compressedOut, Stream literalOut, FileStream inputFilePath, PgpSignatureGenerator signatureGenerator)
        {
            int length;
            byte[] buf = new byte[BufferSize];
            while ((length = inputFilePath.Read(buf, 0, buf.Length)) > 0)
            {
                literalOut.Write(buf, 0, length);
                signatureGenerator.Update(buf, 0, length);
            }

            signatureGenerator.Generate().Encode(compressedOut);
        }
        #endregion WriteOutputAndSign

        #region ChainEncryptedOut
        private Stream ChainEncryptedOut(Stream outputStream, bool withIntegrityCheck)
        {
            var encryptedDataGenerator =
                new PgpEncryptedDataGenerator(SymmetricKeyAlgorithm, withIntegrityCheck, new SecureRandom());

            foreach (PgpPublicKey publicKey in EncryptionKeys.EncryptKeys)
            {
                encryptedDataGenerator.AddMethod(publicKey);
            }

            return encryptedDataGenerator.Open(outputStream, new byte[BufferSize]);
        }
        #endregion ChainEncryptedOut

        #region ChainCompressedOut
        private Stream ChainCompressedOut(Stream encryptedOut)
        {
            if (CompressionAlgorithm != CompressionAlgorithmTag.Uncompressed)
            {
                PgpCompressedDataGenerator compressedDataGenerator =
                    new PgpCompressedDataGenerator(CompressionAlgorithmTag.Zip);
                return compressedDataGenerator.Open(encryptedOut);
            }

            return encryptedOut;
        }
        #endregion ChainCompressedOut

        #region ChainLiteralOut
        private Stream ChainLiteralOut(Stream compressedOut, FileInfo file)
        {
            PgpLiteralDataGenerator pgpLiteralDataGenerator = new PgpLiteralDataGenerator();
            return pgpLiteralDataGenerator.Open(compressedOut, FileTypeToChar(), file.Name, file.Length,
                DateTime.UtcNow);
        }
        #endregion ChainLiteralOut

        #region InitSignatureGenerator
        private PgpSignatureGenerator InitSignatureGenerator(Stream compressedOut)
        {
            PublicKeyAlgorithmTag tag = EncryptionKeys.SigningSecretKey.PublicKey.Algorithm;
            PgpSignatureGenerator pgpSignatureGenerator = new PgpSignatureGenerator(tag, HashAlgorithmTag);
            pgpSignatureGenerator.InitSign(PgpSignature.BinaryDocument, EncryptionKeys.SigningPrivateKey);
            foreach (string userId in EncryptionKeys.SigningSecretKey.PublicKey.GetUserIds())
            {
                PgpSignatureSubpacketGenerator subPacketGenerator = new PgpSignatureSubpacketGenerator();
                subPacketGenerator.SetSignerUserId(false, userId);
                pgpSignatureGenerator.SetHashedSubpackets(subPacketGenerator.Generate());
                // Just the first one!
                break;
            }

            pgpSignatureGenerator.GenerateOnePassVersion(false).Encode(compressedOut);
            return pgpSignatureGenerator;
        }
        #endregion InitSignatureGenerator


        #region Misc Utilities
        private char FileTypeToChar()
        {
            if (FileType == PGPFileType.UTF8)
                return PgpLiteralData.Utf8;
            if (FileType == PGPFileType.Text)
                return PgpLiteralData.Text;
            return PgpLiteralData.Binary;
        }

        public void Dispose()
        { }
        #endregion Misc Utilities
        #endregion Private helpers

    }



    /// <summary>
    /// Encryption Keys
    /// 
    /// You can supply any or all of these, however, if PrivateKeys 
    /// are required Secret keys should also be supplied
    /// </summary>
    public interface IEncryptionKeys
    {
        IEnumerable<PgpPublicKey> EncryptKeys { get; }
        IEnumerable<PgpPublicKey> VerificationKeys { get; }
        PgpPrivateKey SigningPrivateKey { get; }
        PgpSecretKey SigningSecretKey { get; }
        PgpPublicKey MasterKey { get; }
        PgpPrivateKey PrivateKey { get; }
        PgpSecretKey SecretKey { get; }
        PgpSecretKeyRingBundle SecretKeys { get; }

        PgpPrivateKey FindSecretKey(long keyId);
    }
    public class EncryptionKeys : IEncryptionKeys
    {
        #region Instance Members (Public)

        public IEnumerable<PgpPublicKey> EncryptKeys => _encryptKeys.Value;
        public IEnumerable<PgpPublicKey> VerificationKeys => _verificationKeys.Value;
        public PgpPrivateKey SigningPrivateKey => _signingPrivateKey.Value;
        public PgpSecretKey SigningSecretKey => _signingSecretKey.Value;
        public PgpPublicKey MasterKey => _masterKey.Value;
        public PgpPrivateKey PrivateKey => SigningPrivateKey;
        public PgpSecretKey SecretKey => SigningSecretKey;
        public PgpSecretKeyRingBundle SecretKeys => _secretKeys.Value;

        #endregion Instance Members (Public)

        #region Instance Members (Private)

        private readonly string _passPhrase;

        private Lazy<IEnumerable<PgpPublicKey>> _encryptKeys;
        private Lazy<IEnumerable<PgpPublicKey>> _verificationKeys;
        private Lazy<PgpPublicKey> _masterKey;
        private Lazy<PgpPrivateKey> _signingPrivateKey;
        private Lazy<PgpSecretKey> _signingSecretKey;
        private Lazy<PgpSecretKeyRingBundle> _secretKeys;

        #endregion Instance Members (Private)

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the EncryptionKeys class.
        /// Two keys are required to encrypt and sign data. Your private key and the recipients public key.
        /// The data is encrypted with the recipients public key and signed with your private key.
        /// </summary>
        /// <param name="publicKey">The key used to encrypt the data</param>
        /// <param name="privateKey">The key used to sign the data.</param>
        /// <param name="passPhrase">The password required to access the private key</param>
        /// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        public EncryptionKeys(string publicKey, string privateKey, string passPhrase)
        {
            if (string.IsNullOrEmpty(publicKey))
                throw new ArgumentException("PublicKeyFilePath");
            if (string.IsNullOrEmpty(privateKey))
                throw new ArgumentException("PrivateKeyFilePath");
            if (passPhrase == null)
                throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");

            var keyRings = Utilities.ReadAllKeyRings(publicKey.GetStream());

            _secretKeys =
                new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKey.GetStream()));

            _passPhrase = passPhrase;
            InitializeKeys(keyRings);
        }

        /// <summary>
        /// Initializes a new instance of the EncryptionKeys class.
        /// Two keys are required to encrypt and sign data. Your private key and the recipients public key.
        /// The data is encrypted with the recipients public key and signed with your private key.
        /// </summary>
        /// <param name="publicKeyFile">The key used to encrypt the data</param>
        /// <param name="privateKeyFile">The key used to sign the data.</param>
        /// <param name="passPhrase">The password required to access the private key</param>
        /// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        public EncryptionKeys(FileInfo publicKeyFile, FileInfo privateKeyFile, string passPhrase)
        {
            if (publicKeyFile == null)
                throw new ArgumentException("PublicKeyFile");
            if (privateKeyFile == null)
                throw new ArgumentException("PrivateKeyFile");
            if (passPhrase == null)
                throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");

            if (!publicKeyFile.Exists)
                throw new FileNotFoundException($"Public Key file [{publicKeyFile.FullName}] does not exist.");
            if (!privateKeyFile.Exists)
                throw new FileNotFoundException($"Private Key file [{privateKeyFile.FullName}] does not exist.");

            var keyRings = Utilities.ReadAllKeyRings(publicKeyFile.OpenRead());

            _secretKeys =
                new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKeyFile.OpenRead()));
            _passPhrase = passPhrase;
            InitializeKeys(keyRings);
        }

        /// <summary>
        /// Initializes a new instance of the EncryptionKeys class.
        /// Two or more keys are required to encrypt and sign data. Your private key and the recipients public key(s).
        /// The data is encrypted with the recipients public key(s) and signed with your private key.
        /// </summary>
        /// <param name="publicKeys">The key(s) used to encrypt the data</param>
        /// <param name="privateKey">The key used to sign the data.</param>
        /// <param name="passPhrase">The password required to access the private key</param>
        /// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        //public EncryptionKeys(IEnumerable<string> publicKeys, string privateKey, string passPhrase)
        //{
        //    if (string.IsNullOrEmpty(privateKey))
        //        throw new ArgumentException("PrivateKeyFilePath");
        //    if (passPhrase == null)
        //        throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");

        //    string[] publicKeyStrings = publicKeys.ToArray(); // Avoid multiple enumeration
        //    foreach (string publicKey in publicKeyStrings)
        //    {
        //        if (string.IsNullOrEmpty(publicKey))
        //            throw new ArgumentException(nameof(publicKey));
        //    }

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeyStrings.Select(s => s.GetStream()));

        //    _secretKeys =
        //        new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKey.GetStream()));
        //    _passPhrase = passPhrase;
        //    InitializeKeys(keyRings);
        //}

        ///// <summary>
        ///// Initializes a new instance of the EncryptionKeys class.
        ///// Two or more keys are required to encrypt and sign data. Your private key and the recipients public key(s).
        ///// The data is encrypted with the recipients public key(s) and signed with your private key.
        ///// </summary>
        ///// <param name="publicKeyFiles">The key(s) used to encrypt the data</param>
        ///// <param name="privateKeyFile">The key used to sign the data.</param>
        ///// <param name="passPhrase">The password required to access the private key</param>
        ///// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        //public EncryptionKeys(IEnumerable<FileInfo> publicKeyFiles, FileInfo privateKeyFile, string passPhrase)
        //{
        //    // Avoid multiple enumerations of 'publicKeyFilePaths'
        //    FileInfo[] publicKeys = publicKeyFiles.ToArray();

        //    if (privateKeyFile == null)
        //        throw new ArgumentException("PrivateKeyFile");
        //    if (passPhrase == null)
        //        throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");

        //    if (!privateKeyFile.Exists)
        //        throw new FileNotFoundException($"Private Key file [{privateKeyFile.FullName}] does not exist.");

        //    FileInfo[] publicKeyFileInfos = publicKeys.ToArray(); // Avoid multiple enumeration

        //    foreach (FileInfo publicKeyFile in publicKeyFileInfos)
        //    {
        //        if (publicKeyFile == null)
        //            throw new ArgumentException(nameof(publicKeyFile.FullName));
        //        if (!File.Exists(publicKeyFile.FullName))
        //            throw new FileNotFoundException($"Input file [{publicKeyFile.FullName}] does not exist.");
        //    }

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeys.Select(fileInfo => fileInfo.OpenRead()));

        //    _secretKeys =
        //        new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKeyFile.OpenRead()));
        //    _passPhrase = passPhrase;
        //    InitializeKeys(keyRings);
        //}

        //public EncryptionKeys(string privateKey, string passPhrase)
        //{
        //    if (string.IsNullOrEmpty(privateKey))
        //        throw new ArgumentException("PrivateKey");

        //    _secretKeys =
        //        new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKey.GetStream()));
        //    _passPhrase = passPhrase ?? throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");
        //    InitializeKeys();
        //}

        //public EncryptionKeys(FileInfo privateKeyFile, string passPhrase)
        //{
        //    if (privateKeyFile is null)
        //        throw new ArgumentException("PrivateKeyFile");

        //    if (!privateKeyFile.Exists)
        //        throw new FileNotFoundException($"Private Key file [{privateKeyFile.FullName}] does not exist.");

        //    _secretKeys =
        //        new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKeyFile.OpenRead()));
        //    _passPhrase = passPhrase ?? throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");
        //    InitializeKeys();
        //}

        //public EncryptionKeys(Stream publicKeyStream, Stream privateKeyStream, string passPhrase)
        //{
        //    if (publicKeyStream == null)
        //        throw new ArgumentException("PublicKeyStream");
        //    if (privateKeyStream == null)
        //        throw new ArgumentException("PrivateKeyStream");
        //    if (passPhrase == null)
        //        throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeyStream);

        //    _secretKeys = new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKeyStream));
        //    _passPhrase = passPhrase;
        //    InitializeKeys(keyRings);
        //}

        //public EncryptionKeys(Stream privateKeyStream, string passPhrase)
        //{
        //    if (privateKeyStream == null)
        //        throw new ArgumentException("PrivateKeyStream");

        //    _secretKeys = new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKeyStream));
        //    _passPhrase = passPhrase ?? throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");
        //    InitializeKeys();
        //}

        //public EncryptionKeys(IEnumerable<Stream> publicKeyStreams, Stream privateKeyStream, string passPhrase)
        //{
        //    // Avoid multiple enumerations of 'publicKeyFilePaths'
        //    Stream[] publicKeyStreamArray = publicKeyStreams.ToArray();

        //    if (privateKeyStream == null)
        //        throw new ArgumentException("PrivateKeyStream");
        //    if (passPhrase == null)
        //        throw new ArgumentNullException(nameof(passPhrase), "Invalid Pass Phrase.");
        //    foreach (Stream publicKeyStream in publicKeyStreamArray)
        //    {
        //        if (publicKeyStream == null)
        //            throw new ArgumentException("PublicKeyStream");
        //    }

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeyStreamArray);

        //    _secretKeys = new Lazy<PgpSecretKeyRingBundle>(() => Utilities.ReadSecretKeyRingBundle(privateKeyStream));
        //    _passPhrase = passPhrase;
        //    InitializeKeys(keyRings);
        //}

        ///// <summary>
        ///// Initializes a new instance of the EncryptionKeys class.
        ///// Two keys are required to encrypt and sign data. Your private key and the recipients public key.
        ///// The data is encrypted with the recipients public key and signed with your private key.
        ///// </summary>
        ///// <param name="publicKey">The key used to encrypt the data</param>
        ///// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        //public EncryptionKeys(string publicKey)
        //{
        //    if (string.IsNullOrEmpty(publicKey))
        //        throw new ArgumentException("PublicKey");

        //    var keyRings = Utilities.ReadAllKeyRings(publicKey.GetStream());

        //    InitializeKeys(keyRings);
        //}

        ///// <summary>
        ///// Initializes a new instance of the EncryptionKeys class.
        ///// Two keys are required to encrypt and sign data. Your private key and the recipients public key.
        ///// The data is encrypted with the recipients public key and signed with your private key.
        ///// </summary>
        ///// <param name="publicKeyFile">The key used to encrypt the data</param>
        ///// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        //public EncryptionKeys(FileInfo publicKeyFile)
        //{
        //    if (publicKeyFile == null)
        //        throw new ArgumentException("PublicKeyFilePath");

        //    if (!publicKeyFile.Exists)
        //        throw new FileNotFoundException($"Public Key file [{publicKeyFile.FullName}] does not exist.");

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeyFile.OpenRead());

        //    InitializeKeys(keyRings);
        //}

        ///// <summary>
        ///// Initializes a new instance of the EncryptionKeys class.
        ///// Two keys are required to encrypt and sign data. Your private key and the recipients public key.
        ///// The data is encrypted with the recipients public key and signed with your private key.
        ///// </summary>
        ///// <param name="publicKeys">The keys used to encrypt the data</param>
        ///// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        //public EncryptionKeys(IEnumerable<string> publicKeys)
        //{
        //    string[] publicKeyStrings = publicKeys.ToArray();
        //    foreach (string publicKey in publicKeyStrings)
        //    {
        //        if (string.IsNullOrEmpty(publicKey))
        //            throw new ArgumentException(nameof(publicKey));
        //    }

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeyStrings.Select(s => s.GetStream()));

        //    InitializeKeys(keyRings);
        //}

        ///// <summary>
        ///// Initializes a new instance of the EncryptionKeys class.
        ///// Two keys are required to encrypt and sign data. Your private key and the recipients public key.
        ///// The data is encrypted with the recipients public key and signed with your private key.
        ///// </summary>
        ///// <param name="publicKeyFiles">The keys used to encrypt the data</param>
        ///// <exception cref="ArgumentException">Public key not found. Private key not found. Missing password</exception>
        //public EncryptionKeys(IEnumerable<FileInfo> publicKeyFiles)
        //{
        //    // Avoid multiple enumerations of 'publicKeyFiles'
        //    FileInfo[] publicKeys = publicKeyFiles.ToArray();

        //    foreach (FileInfo publicKeyFile in publicKeys)
        //    {
        //        if (publicKeyFile is null)
        //            throw new ArgumentException(nameof(publicKeyFile));
        //        if (!publicKeyFile.Exists)
        //            throw new FileNotFoundException($"Input file [{publicKeyFile.FullName}] does not exist.");
        //    }

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeys.Select(fileInfo => fileInfo.OpenRead()));

        //    InitializeKeys(keyRings);
        //}

        //public EncryptionKeys(Stream publicKeyStream)
        //{
        //    if (publicKeyStream == null)
        //        throw new ArgumentException("PublicKeyStream");

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeyStream);

        //    InitializeKeys(keyRings);
        //}

        //public EncryptionKeys(IEnumerable<Stream> publicKeyStreams)
        //{
        //    Stream[] publicKeys = publicKeyStreams.ToArray();

        //    foreach (Stream publicKey in publicKeys)
        //    {
        //        if (publicKey == null)
        //            throw new ArgumentException("PublicKeyStream");
        //    }

        //    var keyRings = Utilities.ReadAllKeyRings(publicKeys);

        //    InitializeKeys(keyRings);
        //}

        #endregion Constructors

        #region Public Methods

        public PgpPrivateKey FindSecretKey(long keyId)
        {
            PgpSecretKey pgpSecKey = SecretKeys.GetSecretKey(keyId);

            if (pgpSecKey == null)
                return null;

            return pgpSecKey.ExtractPrivateKey(_passPhrase.ToCharArray());
        }

        #endregion Public Methods

        #region Private Key

        private PgpPrivateKey ReadPrivateKey(PgpSecretKey secretKey, string passPhrase)
        {
            PgpPrivateKey privateKey = secretKey.ExtractPrivateKey(passPhrase.ToCharArray());
            if (privateKey != null)
                return privateKey;

            throw new ArgumentException("No private key found in secret key.");
        }

        #endregion Private Key

        #region Helper Methods

        private void InitializeKeys(IEnumerable<PgpPublicKeyRing> publicKeyRings = null) // Should only be run as the last step during construction!
        {
            if (publicKeyRings == null)
            {
                _masterKey = new Lazy<PgpPublicKey>(() => null);
                _encryptKeys = new Lazy<IEnumerable<PgpPublicKey>>(() => null);
                _verificationKeys = new Lazy<IEnumerable<PgpPublicKey>>(() => null);
            }
            else
            {
                // Need to consume the stream into a list before it is closed (can happen because of lazy instantiation).
                _masterKey = new Lazy<PgpPublicKey>(() =>
                    Utilities.FindMasterKey(publicKeyRings.First()));
                _encryptKeys = new Lazy<IEnumerable<PgpPublicKey>>(() =>
                    publicKeyRings.Select(Utilities.FindBestEncryptionKey).ToArray());
                _verificationKeys = new Lazy<IEnumerable<PgpPublicKey>>(() =>
                    publicKeyRings.Select(Utilities.FindBestVerificationKey).ToArray());
            }

            if (_secretKeys != null)
            {
                _signingSecretKey = new Lazy<PgpSecretKey>(() => Utilities.FindBestSigningKey(SecretKeys));
                if (SigningSecretKey != null)
                    _signingPrivateKey = new Lazy<PgpPrivateKey>(() => ReadPrivateKey(SigningSecretKey, _passPhrase));
            }
            else
            {
                _secretKeys = new Lazy<PgpSecretKeyRingBundle>(() => null);
            }
        }

        #endregion
    }

    /// <remarks>Basic utility class.</remarks>
    public static class Utilities
    {
        //public static MPInteger[] DsaSigToMpi(
        //    byte[] encoding)
        //{
        //    DerInteger i1, i2;

        //    try
        //    {
        //        Asn1Sequence s = (Asn1Sequence)Asn1Object.FromByteArray(encoding);

        //        i1 = (DerInteger)s[0];
        //        i2 = (DerInteger)s[1];
        //    }
        //    catch (IOException e)
        //    {
        //        throw new PgpException("exception encoding signature", e);
        //    }

        //    return new[] { new MPInteger(i1.Value), new MPInteger(i2.Value) };
        //}

        //public static MPInteger[] RsaSigToMpi(
        //byte[] encoding)
        //{
        //    return new[] { new MPInteger(new BigInteger(1, encoding)) };
        //}

        //public static string GetDigestName(
        //    HashAlgorithmTag hashAlgorithm)
        //{
        //    switch (hashAlgorithm)
        //    {
        //        case HashAlgorithmTag.Sha1:
        //            return "SHA1";
        //        case HashAlgorithmTag.MD2:
        //            return "MD2";
        //        case HashAlgorithmTag.MD5:
        //            return "MD5";
        //        case HashAlgorithmTag.RipeMD160:
        //            return "RIPEMD160";
        //        case HashAlgorithmTag.Sha224:
        //            return "SHA224";
        //        case HashAlgorithmTag.Sha256:
        //            return "SHA256";
        //        case HashAlgorithmTag.Sha384:
        //            return "SHA384";
        //        case HashAlgorithmTag.Sha512:
        //            return "SHA512";
        //        default:
        //            throw new PgpException("unknown hash algorithm tag in GetDigestName: " + hashAlgorithm);
        //    }
        //}

        //public static string GetSignatureName(
        //    PublicKeyAlgorithmTag keyAlgorithm,
        //    HashAlgorithmTag hashAlgorithm)
        //{
        //    string encAlg;
        //    switch (keyAlgorithm)
        //    {
        //        case PublicKeyAlgorithmTag.RsaGeneral:
        //        case PublicKeyAlgorithmTag.RsaSign:
        //            encAlg = "RSA";
        //            break;
        //        case PublicKeyAlgorithmTag.Dsa:
        //            encAlg = "DSA";
        //            break;
        //        case PublicKeyAlgorithmTag.ECDH:
        //            encAlg = "ECDH";
        //            break;
        //        case PublicKeyAlgorithmTag.ECDsa:
        //            encAlg = "ECDSA";
        //            break;
        //        case PublicKeyAlgorithmTag.ElGamalEncrypt: // in some malformed cases.
        //        case PublicKeyAlgorithmTag.ElGamalGeneral:
        //            encAlg = "ElGamal";
        //            break;
        //        default:
        //            throw new PgpException("unknown algorithm tag in signature:" + keyAlgorithm);
        //    }

        //    return GetDigestName(hashAlgorithm) + "with" + encAlg;
        //}

        //public static string GetSymmetricCipherName(
        //    SymmetricKeyAlgorithmTag algorithm)
        //{
        //    switch (algorithm)
        //    {
        //        case SymmetricKeyAlgorithmTag.Null:
        //            return null;
        //        case SymmetricKeyAlgorithmTag.TripleDes:
        //            return "DESEDE";
        //        case SymmetricKeyAlgorithmTag.Idea:
        //            return "IDEA";
        //        case SymmetricKeyAlgorithmTag.Cast5:
        //            return "CAST5";
        //        case SymmetricKeyAlgorithmTag.Blowfish:
        //            return "Blowfish";
        //        case SymmetricKeyAlgorithmTag.Safer:
        //            return "SAFER";
        //        case SymmetricKeyAlgorithmTag.Des:
        //            return "DES";
        //        case SymmetricKeyAlgorithmTag.Aes128:
        //            return "AES";
        //        case SymmetricKeyAlgorithmTag.Aes192:
        //            return "AES";
        //        case SymmetricKeyAlgorithmTag.Aes256:
        //            return "AES";
        //        case SymmetricKeyAlgorithmTag.Twofish:
        //            return "Twofish";
        //        case SymmetricKeyAlgorithmTag.Camellia128:
        //            return "Camellia";
        //        case SymmetricKeyAlgorithmTag.Camellia192:
        //            return "Camellia";
        //        case SymmetricKeyAlgorithmTag.Camellia256:
        //            return "Camellia";
        //        default:
        //            throw new PgpException("unknown symmetric algorithm: " + algorithm);
        //    }
        //}

        //public static int GetKeySize(SymmetricKeyAlgorithmTag algorithm)
        //{
        //    int keySize;
        //    switch (algorithm)
        //    {
        //        case SymmetricKeyAlgorithmTag.Des:
        //            keySize = 64;
        //            break;
        //        case SymmetricKeyAlgorithmTag.Idea:
        //        case SymmetricKeyAlgorithmTag.Cast5:
        //        case SymmetricKeyAlgorithmTag.Blowfish:
        //        case SymmetricKeyAlgorithmTag.Safer:
        //        case SymmetricKeyAlgorithmTag.Aes128:
        //        case SymmetricKeyAlgorithmTag.Camellia128:
        //            keySize = 128;
        //            break;
        //        case SymmetricKeyAlgorithmTag.TripleDes:
        //        case SymmetricKeyAlgorithmTag.Aes192:
        //        case SymmetricKeyAlgorithmTag.Camellia192:
        //            keySize = 192;
        //            break;
        //        case SymmetricKeyAlgorithmTag.Aes256:
        //        case SymmetricKeyAlgorithmTag.Twofish:
        //        case SymmetricKeyAlgorithmTag.Camellia256:
        //            keySize = 256;
        //            break;
        //        default:
        //            throw new PgpException("unknown symmetric algorithm: " + algorithm);
        //    }

        //    return keySize;
        //}

        //public static KeyParameter MakeKey(
        //    SymmetricKeyAlgorithmTag algorithm,
        //    byte[] keyBytes)
        //{
        //    string algName = GetSymmetricCipherName(algorithm);

        //    return ParameterUtilities.CreateKeyParameter(algName, keyBytes);
        //}

        //public static KeyParameter MakeRandomKey(
        //    SymmetricKeyAlgorithmTag algorithm,
        //    SecureRandom random)
        //{
        //    int keySize = GetKeySize(algorithm);
        //    byte[] keyBytes = new byte[(keySize + 7) / 8];
        //    random.NextBytes(keyBytes);
        //    return MakeKey(algorithm, keyBytes);
        //}

        //public static KeyParameter MakeKeyFromPassPhrase(
        //    SymmetricKeyAlgorithmTag algorithm,
        //    S2k s2K,
        //    char[] passPhrase)
        //{
        //    int keySize = GetKeySize(algorithm);
        //    byte[] pBytes = Strings.ToByteArray(new string(passPhrase));
        //    byte[] keyBytes = new byte[(keySize + 7) / 8];

        //    int generatedBytes = 0;
        //    int loopCount = 0;

        //    while (generatedBytes < keyBytes.Length)
        //    {
        //        IDigest digest;
        //        if (s2K != null)
        //        {
        //            string digestName = GetDigestName(s2K.HashAlgorithm);

        //            try
        //            {
        //                digest = DigestUtilities.GetDigest(digestName);
        //            }
        //            catch (Exception e)
        //            {
        //                throw new PgpException("can't find S2k digest", e);
        //            }

        //            for (int i = 0; i != loopCount; i++)
        //            {
        //                digest.Update(0);
        //            }

        //            byte[] iv = s2K.GetIV();

        //            switch (s2K.Type)
        //            {
        //                case S2k.Simple:
        //                    digest.BlockUpdate(pBytes, 0, pBytes.Length);
        //                    break;
        //                case S2k.Salted:
        //                    digest.BlockUpdate(iv, 0, iv.Length);
        //                    digest.BlockUpdate(pBytes, 0, pBytes.Length);
        //                    break;
        //                case S2k.SaltedAndIterated:
        //                    long count = s2K.IterationCount;
        //                    digest.BlockUpdate(iv, 0, iv.Length);
        //                    digest.BlockUpdate(pBytes, 0, pBytes.Length);

        //                    count -= iv.Length + pBytes.Length;

        //                    while (count > 0)
        //                    {
        //                        if (count < iv.Length)
        //                        {
        //                            digest.BlockUpdate(iv, 0, (int)count);
        //                            break;
        //                        }

        //                        digest.BlockUpdate(iv, 0, iv.Length);
        //                        count -= iv.Length;

        //                        if (count < pBytes.Length)
        //                        {
        //                            digest.BlockUpdate(pBytes, 0, (int)count);
        //                            count = 0;
        //                        }
        //                        else
        //                        {
        //                            digest.BlockUpdate(pBytes, 0, pBytes.Length);
        //                            count -= pBytes.Length;
        //                        }
        //                    }

        //                    break;
        //                default:
        //                    throw new PgpException("unknown S2k type: " + s2K.Type);
        //            }
        //        }
        //        else
        //        {
        //            try
        //            {
        //                digest = DigestUtilities.GetDigest("MD5");

        //                for (int i = 0; i != loopCount; i++)
        //                {
        //                    digest.Update(0);
        //                }

        //                digest.BlockUpdate(pBytes, 0, pBytes.Length);
        //            }
        //            catch (Exception e)
        //            {
        //                throw new PgpException("can't find MD5 digest", e);
        //            }
        //        }

        //        byte[] dig = DigestUtilities.DoFinal(digest);

        //        if (dig.Length > keyBytes.Length - generatedBytes)
        //        {
        //            Array.Copy(dig, 0, keyBytes, generatedBytes, keyBytes.Length - generatedBytes);
        //        }
        //        else
        //        {
        //            Array.Copy(dig, 0, keyBytes, generatedBytes, dig.Length);
        //        }

        //        generatedBytes += dig.Length;

        //        loopCount++;
        //    }

        //    Array.Clear(pBytes, 0, pBytes.Length);

        //    return MakeKey(algorithm, keyBytes);
        //}

        /// <summary>Write out the passed in file as a literal data packet.</summary>
        //public static async Task WriteFileToLiteralDataAsync(
        //    Stream output,
        //    char fileType,
        //    FileInfo file)
        //{
        //    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
        //    Stream pOut = lData.Open(output, fileType, file.Name, file.Length, file.LastWriteTime);
        //    await PipeFileContentsAsync(file, pOut, 4096);
        //    lData.Close();
        //}

        /// <summary>Write out the passed in file as a literal data packet.</summary>
        //public static void WriteFileToLiteralData(
        //    Stream output,
        //    char fileType,
        //    FileInfo file)
        //{
        //    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
        //    Stream pOut = lData.Open(output, fileType, file.Name, file.Length, file.LastWriteTime);
        //    PipeFileContents(file, pOut, 4096);
        //    lData.Close();
        //}

        ///// <summary>Write out the passed in file as a literal data packet in partial packet format.</summary>
        //public static async Task WriteFileToLiteralDataAsync(
        //    Stream output,
        //    char fileType,
        //    FileInfo file,
        //    byte[] buffer)
        //{
        //    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
        //    Stream pOut = lData.Open(output, fileType, file.Name, file.LastWriteTime, buffer);
        //    await PipeFileContentsAsync(file, pOut, buffer.Length);
        //    lData.Close();
        //}

        ///// <summary>Write out the passed in file as a literal data packet in partial packet format.</summary>
        //public static void WriteFileToLiteralData(
        //    Stream output,
        //    char fileType,
        //    FileInfo file,
        //    byte[] buffer)
        //{
        //    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
        //    Stream pOut = lData.Open(output, fileType, file.Name, file.LastWriteTime, buffer);
        //    PipeFileContents(file, pOut, buffer.Length);
        //    lData.Close();
        //}

        //public static async Task WriteStreamToLiteralDataAsync(
        //    Stream output,
        //    char fileType,
        //    Stream input,
        //    string name)
        //{
        //    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
        //    Stream pOut = lData.Open(output, fileType, name, input.Length, DateTime.Now);
        //    await PipeStreamContentsAsync(input, pOut, 4096);
        //    lData.Close();
        //}

        public static void WriteStreamToLiteralData(Stream output, char fileType, Stream input, string name)
        {
            PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
            Stream pOut = lData.Open(output, fileType, name, input.Length, DateTime.Now);
            PipeStreamContents(input, pOut, 4096);
            lData.Close();
        }

        //public static async Task WriteStreamToLiteralDataAsync(
        //    Stream output,
        //    char fileType,
        //    Stream input,
        //    byte[] buffer,
        //    string name)
        //{
        //    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
        //    Stream pOut = lData.Open(output, fileType, name, DateTime.Now, buffer);
        //    await PipeStreamContentsAsync(input, pOut, buffer.Length);
        //    lData.Close();
        //}

        //public static void WriteStreamToLiteralData(
        //    Stream output,
        //    char fileType,
        //    Stream input,
        //    byte[] buffer,
        //    string name)
        //{
        //    PgpLiteralDataGenerator lData = new PgpLiteralDataGenerator();
        //    Stream pOut = lData.Open(output, fileType, name, DateTime.Now, buffer);
        //    PipeStreamContents(input, pOut, buffer.Length);
        //    lData.Close();
        //}

        ///// <summary>
        ///// Opens a key ring file and returns first available sub-key suitable for encryption.
        ///// If such sub-key is not found, return master key that can encrypt.
        ///// </summary>
        ///// <param name="publicKeyStream">Input stream containing the public key contents</param>
        ///// <returns></returns>
        //public static PgpPublicKey ReadPublicKey(Stream publicKeyStream)
        //{
        //    using (Stream inputStream = PgpUtilities.GetDecoderStream(publicKeyStream))
        //    {
        //        PgpPublicKeyRingBundle pgpPub = new PgpPublicKeyRingBundle(inputStream);

        //        // we just loop through the collection till we find a key suitable for encryption, in the real
        //        // world you would probably want to be a bit smarter about this.
        //        // iterate through the key rings.
        //        foreach (PgpPublicKeyRing kRing in pgpPub.GetKeyRings())
        //        {
        //            List<PgpPublicKey> keys = kRing.GetPublicKeys()
        //                .Cast<PgpPublicKey>()
        //                .Where(k => k.IsEncryptionKey).ToList();

        //            const int encryptKeyFlags = PgpKeyFlags.CanEncryptCommunications | PgpKeyFlags.CanEncryptStorage;

        //            foreach (PgpPublicKey key in keys.Where(k => k.Version >= 4))
        //            {
        //                foreach (PgpSignature s in key.GetSignatures())
        //                {
        //                    if (s.HasSubpackets && s.GetHashedSubPackets().GetKeyFlags() == encryptKeyFlags)
        //                        return key;
        //                }
        //            }

        //            if (keys.Any())
        //                return keys.First();
        //        }
        //    }

        //    throw new ArgumentException("Can't find encryption key in key ring.");
        //}

        ///// <summary>
        ///// Parses a public key
        ///// </summary>
        ///// <param name="publicKey">The plain text value of the public key</param>
        ///// <returns></returns>
        //public static PgpPublicKey ReadPublicKey(string publicKey)
        //{
        //    if (string.IsNullOrEmpty(publicKey))
        //        throw new FileNotFoundException("Public key was not provided");

        //    return ReadPublicKey(publicKey.GetStream());
        //}

        ///// <summary>
        ///// Parses a public key
        ///// </summary>
        ///// <param name="publicKeyFile">The path to the public key file</param>
        ///// <returns></returns>
        //public static PgpPublicKey ReadPublicKey(FileInfo publicKeyFile)
        //{
        //    if (!publicKeyFile.Exists)
        //        throw new FileNotFoundException($"File {publicKeyFile} was not found");
        //    using (FileStream fs = publicKeyFile.OpenRead())
        //        return ReadPublicKey(fs);
        //}

        ///// <summary>
        ///// Constructs the PublicKeyRingBundle from a file
        ///// </summary>
        ///// <param name="publicKeyFile"></param>
        ///// <returns></returns>
        ///// <exception cref="FileNotFoundException"></exception>
        //public static PgpPublicKeyRingBundle ReadPublicKeyRingBundle(FileInfo publicKeyFile)
        //{
        //    if (!publicKeyFile.Exists)
        //        throw new FileNotFoundException($"File {publicKeyFile} was not found");
        //    using (FileStream fs = publicKeyFile.OpenRead())
        //        return ReadPublicKeyRingBundle(fs);
        //}

        /// <summary>
        /// Opens a key ring file and returns all public keys found.
        /// </summary>
        /// <param name="publicKeyStream">Input stream containing the public key contents</param>
        /// <returns></returns>
        public static PgpPublicKeyRingBundle ReadPublicKeyRingBundle(Stream publicKeyStream)
        {
            using (Stream inputStream = PgpUtilities.GetDecoderStream(publicKeyStream))
                return new PgpPublicKeyRingBundle(inputStream);
        }

        ///// <summary>
        ///// Returns all public key rings from multiple public key streams
        ///// </summary>
        ///// <param name="publicKeyStreams"></param>
        ///// <returns></returns>
        //public static IEnumerable<PgpPublicKeyRing> ReadAllKeyRings(IEnumerable<Stream> publicKeyStreams)
        //{
        //    var publicKeyBundles = publicKeyStreams.Select(ReadPublicKeyRingBundle);
        //    return ReadAllKeyRings(publicKeyBundles);
        //}

        /// <summary>
        /// Returns all public key rings from a public key stream
        /// </summary>
        /// <param name="publicKeyStream"></param>
        /// <returns></returns>
        public static IEnumerable<PgpPublicKeyRing> ReadAllKeyRings(Stream publicKeyStream)
        {
            var publicKeyBundles = ReadPublicKeyRingBundle(publicKeyStream);
            return publicKeyBundles.GetKeyRings().Cast<PgpPublicKeyRing>();
        }

        //private static IEnumerable<PgpPublicKeyRing> ReadAllKeyRings(IEnumerable<PgpPublicKeyRingBundle> publicKeyRingBundles)
        //{
        //    return publicKeyRingBundles.SelectMany(bundle => bundle.GetKeyRings().Cast<PgpPublicKeyRing>());
        //}

        /// <summary>
        /// Returns the secret key ring bundle from a private key stream
        /// </summary>
        /// <param name="privateKeyStream"></param>
        /// <returns></returns>
        public static PgpSecretKeyRingBundle ReadSecretKeyRingBundle(Stream privateKeyStream)
        {
            using (Stream inputStream = PgpUtilities.GetDecoderStream(privateKeyStream))
                return new PgpSecretKeyRingBundle(inputStream);
        }

        /// <summary>
        /// Finds and returns the public key most suitable for verification in a key ring. Master keys are prioritized
        /// </summary>
        /// <param name="publicKeys"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static PgpPublicKey FindBestVerificationKey(PgpPublicKeyRing publicKeys)
        {
            PgpPublicKey[] keys = publicKeys.GetPublicKeys().Cast<PgpPublicKey>().ToArray();

            // Has Key Flags for signing content
            PgpPublicKey[] verificationKeys = keys.Where(key => GetSigningScore(key) >= 3).ToArray();
            // Failsafe, get master key with signing capabilities.
            if (!verificationKeys.Any())
                verificationKeys = keys.Where(key => GetSigningScore(key) >= 1).ToArray();

            PgpPublicKey signingKey = verificationKeys.OrderByDescending(GetSigningScore).FirstOrDefault();
            if (signingKey == null)
                throw new ArgumentException("No verification keys in keyring");

            return signingKey;
        }

        /// <summary>
        /// Finds and returns the public key most suitable for encryption in a key ring. Master keys are prioritized
        /// </summary>
        /// <param name="publicKeys"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static PgpPublicKey FindBestEncryptionKey(PgpPublicKeyRing publicKeys)
        {
            PgpPublicKey[] keys = publicKeys.GetPublicKeys().Cast<PgpPublicKey>().ToArray();
            // Is encryption key and has the two encryption key flags
            PgpPublicKey[] encryptKeys = keys.Where(key => GetEncryptionScore(key) >= 4).ToArray();

            // If no suitable encryption keys are found, get master key with encryption capability
            if (!encryptKeys
                    .Any())
                encryptKeys = keys.Where(key => GetEncryptionScore(key) >= 3).ToArray();

            // Otherwise get any keys with encryption capability
            if (!encryptKeys
                    .Any())
                encryptKeys = keys.Where(key => GetEncryptionScore(key) >= 2).ToArray();

            PgpPublicKey encryptionKey = encryptKeys.OrderByDescending(GetEncryptionScore).FirstOrDefault();
            if (encryptionKey == null)
                throw new ArgumentException("No encryption keys in keyring");
            return encryptionKey;
        }

        /// <summary>
        /// Finds the first secret key in the key ring suitable for signing. 
        /// </summary>
        /// <param name="secretKeyRingBundle">The key ring bundle to search</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">When no rings are suitable for signing</exception>
        public static PgpSecretKey FindBestSigningKey(PgpSecretKeyRingBundle secretKeyRingBundle)
        {
            PgpSecretKeyRing[] keyRings = secretKeyRingBundle.GetKeyRings().Cast<PgpSecretKeyRing>().ToArray();

            var secretKeys = keyRings.SelectMany(ring => ring.GetSecretKeys().Cast<PgpSecretKey>())
                .OrderByDescending(GetSigningScore).ToArray();

            if (!secretKeys.Any())
                throw new ArgumentException("Could not find any signing keys in keyring");
            return secretKeys.First();
        }

        /// <summary>
        /// Finds and returns the master key
        /// </summary>
        /// <param name="publicKeys"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static PgpPublicKey FindMasterKey(PgpPublicKeyRing publicKeys)
        {
            PgpPublicKey[] keys = publicKeys.GetPublicKeys().Cast<PgpPublicKey>().ToArray();

            return keys.Single(x => x.IsMasterKey);
        }

        /// <summary>
        /// Checks if the key with the given id is present in the collection of public keys, and if it is, return it.
        /// </summary>
        /// <param name="keyId"></param>
        /// <param name="verificationKeys"></param>
        /// <param name="verificationKey"></param>
        /// <returns></returns>
        public static bool FindPublicKey(long keyId, IEnumerable<PgpPublicKey> verificationKeys,
            out PgpPublicKey verificationKey)
        {
            var foundKeys = verificationKeys.Where(key =>
                key.KeyId == keyId ||
                key.GetSignatures().Cast<PgpSignature>().Any(signature => signature.KeyId == keyId)).ToArray();
            verificationKey = foundKeys.FirstOrDefault();
            return foundKeys.Any();
        }

        //private static async Task PipeFileContentsAsync(FileInfo file, Stream pOut, int bufSize)
        //{
        //    using (FileStream inputStream = file.OpenRead())
        //    {
        //        byte[] buf = new byte[bufSize];

        //        int len;
        //        while ((len = await inputStream.ReadAsync(buf, 0, buf.Length)) > 0)
        //        {
        //            await pOut.WriteAsync(buf, 0, len);
        //        }
        //    }
        //}

        //private static void PipeFileContents(FileInfo file, Stream pOut, int bufSize)
        //{
        //    using (FileStream inputStream = file.OpenRead())
        //    {
        //        byte[] buf = new byte[bufSize];

        //        int len;
        //        while ((len = inputStream.Read(buf, 0, buf.Length)) > 0)
        //        {
        //            pOut.Write(buf, 0, len);
        //        }
        //    }
        //}

        //private static async Task PipeStreamContentsAsync(Stream input, Stream pOut, int bufSize)
        //{
        //    byte[] buf = new byte[bufSize];

        //    int len;
        //    while ((len = await input.ReadAsync(buf, 0, buf.Length)) > 0)
        //    {
        //        await pOut.WriteAsync(buf, 0, len);
        //    }
        //}

        private static void PipeStreamContents(Stream input, Stream pOut, int bufSize)
        {
            byte[] buf = new byte[bufSize];

            int len;
            while ((len = input.Read(buf, 0, buf.Length)) > 0)
            {
                pOut.Write(buf, 0, len);
            }
        }

        private const int ReadAhead = 60;

        //private static bool IsPossiblyBase64(
        //    int ch)
        //{
        //    return ch >= 'A' && ch <= 'Z' || ch >= 'a' && ch <= 'z'
        //                                  || ch >= '0' && ch <= '9' || ch == '+' || ch == '/'
        //                                  || ch == '\r' || ch == '\n';
        //}

        ///// <summary>
        ///// Return either an ArmoredInputStream or a BcpgInputStream based on whether
        ///// the initial characters of the stream are binary PGP encodings or not.
        ///// </summary>
        //public static Stream GetDecoderStream(
        //    Stream inputStream)
        //{
        //    // TODO Remove this restriction?
        //    if (!inputStream.CanSeek)
        //        throw new ArgumentException("inputStream must be seek-able", nameof(inputStream));

        //    long markedPos = inputStream.Position;

        //    int ch = inputStream.ReadByte();
        //    if ((ch & 0x80) != 0)
        //    {
        //        inputStream.Position = markedPos;

        //        return inputStream;
        //    }

        //    if (!IsPossiblyBase64(ch))
        //    {
        //        inputStream.Position = markedPos;

        //        return new ArmoredInputStream(inputStream);
        //    }

        //    byte[] buf = new byte[ReadAhead];
        //    int count = 1;
        //    int index = 1;

        //    buf[0] = (byte)ch;
        //    while (count != ReadAhead && (ch = inputStream.ReadByte()) >= 0)
        //    {
        //        if (!IsPossiblyBase64(ch))
        //        {
        //            inputStream.Position = markedPos;

        //            return new ArmoredInputStream(inputStream);
        //        }

        //        if (ch != '\n' && ch != '\r')
        //        {
        //            buf[index++] = (byte)ch;
        //        }

        //        count++;
        //    }

        //    inputStream.Position = markedPos;

        //    //
        //    // nothing but new lines, little else, assume regular armoring
        //    //
        //    if (count < 4)
        //    {
        //        return new ArmoredInputStream(inputStream);
        //    }

        //    //
        //    // test our non-blank data
        //    //
        //    byte[] firstBlock = new byte[8];
        //    Array.Copy(buf, 0, firstBlock, 0, firstBlock.Length);
        //    byte[] decoded = Base64.Decode(firstBlock);

        //    //
        //    // it's a base64 PGP block.
        //    //
        //    bool hasHeaders = (decoded[0] & 0x80) == 0;

        //    return new ArmoredInputStream(inputStream, hasHeaders);
        //}

        //public static PgpPublicKeyEncryptedData ExtractPublicKeyEncryptedData(Stream encodedFile)
        //{
        //    PgpEncryptedDataList encryptedDataList = GetEncryptedDataList(encodedFile);
        //    return ExtractPublicKey(encryptedDataList);
        //}

        //public static PgpPublicKeyEncryptedData ExtractPublicKeyEncryptedData(PgpEncryptedDataList encryptedDataList)
        //{
        //    return ExtractPublicKey(encryptedDataList);
        //}

        //public static PgpObject ProcessCompressedMessage(PgpObject message)
        //{
        //    PgpCompressedData compressedData = (PgpCompressedData)message;
        //    Stream compressedDataStream = compressedData.GetDataStream();
        //    PgpObjectFactory compressedFactory = new PgpObjectFactory(compressedDataStream);
        //    message = CheckForOnePassSignatureList(compressedFactory);
        //    return message;
        //}

        //public static PgpObject CheckForOnePassSignatureList(PgpObjectFactory compressedFactory)
        //{
        //    var message = compressedFactory.NextPgpObject();
        //    if (message is PgpOnePassSignatureList)
        //    {
        //        message = compressedFactory.NextPgpObject();
        //    }

        //    return message;
        //}

        //public static PgpObject SkipSignatureList(PgpObjectFactory compressedFactory)
        //{
        //    var message = compressedFactory.NextPgpObject();
        //    while (message is PgpOnePassSignatureList || message is PgpSignatureList)
        //    {
        //        message = compressedFactory.NextPgpObject();
        //    }

        //    return message;
        //}


        //public static PgpObjectFactory GetClearDataStream(PgpPrivateKey privateKey,
        //    PgpPublicKeyEncryptedData publicKeyEncryptedData)
        //{
        //    Stream clearStream = publicKeyEncryptedData.GetDataStream(privateKey);
        //    PgpObjectFactory clearFactory = new PgpObjectFactory(clearStream);
        //    return clearFactory;
        //}

        //public static PgpPublicKeyEncryptedData ExtractPublicKey(PgpEncryptedDataList encryptedDataList)
        //{
        //    return encryptedDataList.GetEncryptedDataObjects().Cast<PgpPublicKeyEncryptedData>()
        //        .FirstOrDefault(encryptedData => encryptedData != null);
        //}

        //public static PgpEncryptedDataList GetEncryptedDataList(Stream encodedFile)
        //{
        //    var factory = new PgpObjectFactory(encodedFile);
        //    PgpObject pgpObject = factory.NextPgpObject();

        //    PgpEncryptedDataList encryptedDataList;

        //    if (pgpObject is PgpEncryptedDataList dataList)
        //    {
        //        encryptedDataList = dataList;
        //    }
        //    else
        //    {
        //        encryptedDataList = (PgpEncryptedDataList)factory.NextPgpObject();
        //    }

        //    return encryptedDataList;
        //}

        //public static PgpOnePassSignatureList GetPgpOnePassSignatureList(Stream encodedFile)
        //{
        //    var factory = new PgpObjectFactory(encodedFile);
        //    PgpObject pgpObject = factory.NextPgpObject();

        //    PgpOnePassSignatureList pgpOnePassSignatureList;

        //    if (pgpObject is PgpOnePassSignatureList onePassSignatureList)
        //    {
        //        pgpOnePassSignatureList = onePassSignatureList;
        //    }
        //    else
        //    {
        //        pgpOnePassSignatureList = (PgpOnePassSignatureList)factory.NextPgpObject();
        //    }

        //    return pgpOnePassSignatureList;
        //}

        /// <summary>
        /// Scores the public key for how suitable it is as an encryption key
        /// Master key += 1
        /// IsEncryptionKey += 2
        /// Either of the encryption flags += 1 (for each)
        /// Highest score is 5
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private static int GetEncryptionScore(PgpPublicKey key)
        {
            int score = 0;
            if (key.IsMasterKey)
                score += 1;
            if (key.IsEncryptionKey)
                score += 2;
            PgpSignature[] signatures = key.GetSignatures().Cast<PgpSignature>()
                .Where(signature => signature.HasSubpackets).ToArray();

            if (signatures.Any(signature =>
                    (signature.GetHashedSubPackets().GetKeyFlags() & KeyFlags.EncryptComms) > 0))
                score += 1;
            if (signatures.Any(signature =>
                    (signature.GetHashedSubPackets().GetKeyFlags() & KeyFlags.EncryptStorage) > 0))
                score += 1;
            return score;
        }

        /// <summary>
        /// Scores the public key for how suitable it is as a verification key
        /// Master key += 1
        /// Signing key flag += 2
        /// Highest score is 3
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private static int GetSigningScore(PgpPublicKey key)
        {
            int score = 0;
            if (key.IsMasterKey)
                score += 1;
            var signatures = key.GetSignatures().Cast<PgpSignature>();
            if (signatures.Any(signature => signature.HasSubpackets &&
                                            (signature.GetHashedSubPackets().GetKeyFlags() & KeyFlags.SignData) > 0))
                score += 2;
            return score;
        }

        /// <summary>
        /// Scores the secret key for how suitable it is as a signing key
        /// Master key += 1
        /// IsSigningKey += 2
        /// Signing key flag += 2
        /// Highest score is 5
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private static int GetSigningScore(PgpSecretKey key)
        {
            int score = 0;
            if (key.IsSigningKey)
                score += 2;
            score += GetSigningScore(key.PublicKey);
            return score;
        }
    }

    /// <seealso href="https://github.com/dotnet/reactive/blob/main/Rx.NET/Source/src/System.Reactive/Disposables/CompositeDisposable.cs">
    /// Simplified adaptation from System.Reactive.
    /// </seealso>
    internal sealed class CompositeDisposable : IDisposable
    {
        private readonly ConcurrentQueue<IDisposable> _disposables = new ConcurrentQueue<IDisposable>();

        public void Add(IDisposable disposable)
        {
            if (disposable == null)
                throw new ArgumentNullException(nameof(disposable));

            _disposables.Enqueue(disposable);
        }

        public void Dispose()
        {
            while (_disposables.TryDequeue(out IDisposable disposable))
                disposable.Dispose();
        }
    }

    public static class Streams
    {
        private const int BufferSize = 512;

        //public static void Drain(Stream inStr)
        //{
        //    byte[] bs = new byte[BufferSize];
        //    while (inStr.Read(bs, 0, bs.Length) > 0)
        //    {
        //    }
        //}

        //public static byte[] ReadAll(Stream inStr)
        //{
        //    MemoryStream buf = new MemoryStream();
        //    PipeAll(inStr, buf);
        //    return buf.ToArray();
        //}

        //public static byte[] ReadAllLimited(Stream inStr, int limit)
        //{
        //    MemoryStream buf = new MemoryStream();
        //    PipeAllLimited(inStr, limit, buf);
        //    return buf.ToArray();
        //}

        //public static int ReadFully(Stream inStr, byte[] buf)
        //{
        //    return ReadFully(inStr, buf, 0, buf.Length);
        //}

        //public static int ReadFully(Stream inStr, byte[] buf, int off, int len)
        //{
        //    int totalRead = 0;
        //    while (totalRead < len)
        //    {
        //        int numRead = inStr.Read(buf, off + totalRead, len - totalRead);
        //        if (numRead < 1)
        //            break;
        //        totalRead += numRead;
        //    }
        //    return totalRead;
        //}

        public static void PipeAll(Stream inStr, Stream outStr)
        {
            byte[] bs = new byte[BufferSize];
            int numRead;
            while ((numRead = inStr.Read(bs, 0, bs.Length)) > 0)
            {
                outStr.Write(bs, 0, numRead);
            }
        }

        /// <summary>
        /// Pipe all bytes from <c>inStr</c> to <c>outStr</c>, throwing <c>StreamFlowException</c> if greater
        /// than <c>limit</c> bytes in <c>inStr</c>.
        /// </summary>
        /// <param name="inStr">
        /// A <see cref="Stream"/>
        /// </param>
        /// <param name="limit">
        /// A <see cref="System.Int64"/>
        /// </param>
        /// <param name="outStr">
        /// A <see cref="Stream"/>
        /// </param>
        /// <returns>The number of bytes actually transferred, if not greater than <c>limit</c></returns>
        /// <exception cref="IOException"></exception>
        //public static long PipeAllLimited(Stream inStr, long limit, Stream outStr)
        //{
        //    byte[] bs = new byte[BufferSize];
        //    long total = 0;
        //    int numRead;
        //    while ((numRead = inStr.Read(bs, 0, bs.Length)) > 0)
        //    {
        //        if (limit - total < numRead)
        //            throw new StreamOverflowException("Data Overflow");
        //        total += numRead;
        //        outStr.Write(bs, 0, numRead);
        //    }
        //    return total;
        //}

        ///// <exception cref="IOException"></exception>
        //public static void WriteBufTo(MemoryStream buf, Stream output)
        //{
        //    buf.WriteTo(output);
        //}

        //public static async Task DrainAsync(Stream inStr)
        //{
        //    byte[] bs = new byte[BufferSize];
        //    while (await inStr.ReadAsync(bs, 0, bs.Length) > 0)
        //    {
        //    }
        //}

        //public static async Task<byte[]> ReadAllAsync(Stream inStr)
        //{
        //    MemoryStream buf = new MemoryStream();
        //    await PipeAllAsync(inStr, buf);
        //    return buf.ToArray();
        //}

        //public static async Task<byte[]> ReadAllLimitedAsync(Stream inStr, int limit)
        //{
        //    MemoryStream buf = new MemoryStream();
        //    await PipeAllLimitedAsync(inStr, limit, buf);
        //    return buf.ToArray();
        //}

        //public static async Task<int> ReadFullyAsync(Stream inStr, byte[] buf)
        //{
        //    return await ReadFullyAsync(inStr, buf, 0, buf.Length);
        //}

        //public static async Task<int> ReadFullyAsync(Stream inStr, byte[] buf, int off, int len)
        //{
        //    int totalRead = 0;
        //    while (totalRead < len)
        //    {
        //        int numRead = await inStr.ReadAsync(buf, off + totalRead, len - totalRead);
        //        if (numRead < 1)
        //            break;
        //        totalRead += numRead;
        //    }
        //    return totalRead;
        //}

        //public static async Task PipeAllAsync(Stream inStr, Stream outStr)
        //{
        //    byte[] bs = new byte[BufferSize];
        //    int numRead;
        //    while ((numRead = await inStr.ReadAsync(bs, 0, bs.Length)) > 0)
        //    {
        //        await outStr.WriteAsync(bs, 0, numRead);
        //    }
        //}

        //public static async Task<long> PipeAllLimitedAsync(Stream inStr, long limit, Stream outStr)
        //{
        //    byte[] bs = new byte[BufferSize];
        //    long total = 0;
        //    int numRead;
        //    while ((numRead = await inStr.ReadAsync(bs, 0, bs.Length)) > 0)
        //    {
        //        if (limit - total < numRead)
        //            throw new StreamOverflowException("Data Overflow");
        //        total += numRead;
        //        await outStr.WriteAsync(bs, 0, numRead);
        //    }
        //    return total;
        //}
    }
    public static class StreamHelper
    {
        public static Stream GetStream(this string s, Encoding encoding = null)
        {
            var stream = new MemoryStream();
            var writer = encoding != null ? new StreamWriter(stream, encoding) : new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        public static async Task<Stream> GetStreamAsync(this string s, Encoding encoding = null)
        {
            var stream = new MemoryStream();
            var writer = encoding != null ? new StreamWriter(stream, encoding) : new StreamWriter(stream);
            await writer.WriteAsync(s);
            await writer.FlushAsync();
            stream.Position = 0;
            return stream;
        }

        public static string GetString(this Stream inputStream)
        {
            var reader = new StreamReader(inputStream);
            var output = reader.ReadToEnd();
            return output;
        }

        public static async Task<string> GetStringAsync(this Stream inputStream)
        {
            var reader = new StreamReader(inputStream);
            var output = await reader.ReadToEndAsync();
            return output;
        }
    }
    internal static class DisposableExtensions
    {
        /// <seealso href="https://github.com/reactiveui/ReactiveUI/blob/main/src/ReactiveUI/Mixins/DisposableMixins.cs#L28">
        /// Adapted from ReactiveUI.
        /// </seealso>
        public static T DisposeWith<T>(this T @this, CompositeDisposable disposables)
            where T : IDisposable
        {
            if (@this == null)
                throw new ArgumentNullException(nameof(@this));
            if (disposables == null)
                throw new ArgumentNullException(nameof(disposables));

            disposables.Add(@this);
            return @this;
        }
    }
}
