# SecureEncryption

## API

Namespace: `SandevLibrary.SecurityAlgorithm.Encryption`

Class: `SecureEncryption`

| Method | Purpose |
|---|---|
| `GenerateKey()` | Creates a random 256-bit key and returns Base64 |
| `Encrypt(plainText, base64Key, associatedData)` | Encrypts UTF-8 text |
| `Decrypt(cipherText, base64Key, associatedData)` | Authenticates and decrypts text |

## Cryptographic parameters

- Cipher: AES-256-GCM
- Key: 32 bytes
- Nonce: 12 random bytes per encryption
- Authentication tag: 16 bytes
- Envelope header: 4-byte `SDEN` magic + 1-byte version
- String format: `sandev.aesgcm.v1:` followed by Base64 envelope

The envelope stores the nonce, authentication tag, and ciphertext. It does not contain the
secret key.

## Associated data

Associated data (AAD) is optional context authenticated by GCM but not encrypted. It can bind
ciphertext to a tenant, record type, or column:

```csharp
string aad = $"Tenant:{tenantId}|Table:MstStaff|Column:EmailAddress";
```

The exact same AAD is required during decryption. Do not put secrets in AAD.

## Runtime support

The AES-GCM implementation is compiled for .NET 8 and later. On older target frameworks, the
class remains compilable but its encryption/decryption operations throw
`PlatformNotSupportedException`.

## Key lifecycle

Keep keys outside the database containing ciphertext. Use a secret manager or key vault, limit
access, back up keys, and plan rotation. The current envelope has a format version but no key ID;
the application must store/select key-version metadata separately when rotating keys.
