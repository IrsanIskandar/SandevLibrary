# SandevLibrary — SecurityAlgorithm

Security and cryptography utilities included in SandevLibrary.

## Recommended API for new encryption

Use `SecureEncryption` for new application data that must be encrypted and later decrypted.

```csharp
using SandevLibrary.SecurityAlgorithm.Encryption;

// Generate a key once and store it in a secure secret store.
string key = SecureEncryption.GenerateKey();

string cipherText = SecureEncryption.Encrypt(
    "Sensitive information",
    key,
    associatedData: "Tenant:10|Table:MstStaff|Column:EmailAddress");

string plainText = SecureEncryption.Decrypt(
    cipherText,
    key,
    associatedData: "Tenant:10|Table:MstStaff|Column:EmailAddress");
```

`SecureEncryption` uses AES-256-GCM, a new random nonce per encryption, and an authenticated
versioned ciphertext envelope. It is intended for .NET 8 and later.

## Existing APIs remain available

All existing algorithm source files and public method signatures from the supplied
`SecurityAlgorithm.zip` are retained. Existing methods were not replaced with calls to the new
implementation, and existing ciphertext formats were not changed.

Legacy classes are marked with `EditorBrowsable(EditorBrowsableState.Never)` so they are hidden
from the normal IntelliSense list. This attribute does **not** make a type internal or prevent
existing applications from calling it. For example, existing calls to `AESAlgorithm`,
`DESAlgorithm`, or `HMACSHASecurityAlgorithm` remain source-compatible.

The old algorithms are retained only for compatibility and for reading/writing existing legacy
formats where an application still depends on them. They should not be selected for new security
designs. Some are obsolete or cryptographically weak.

## Password hashing is not encryption

- `PasswordHash` is the recommended password-hashing API. Hashes are one-way and cannot be
  decrypted.
- `Argon2Algorithm` and `BCryptAlgorithm` remain available for compatibility with existing hashes.
- `SecureEncryption` is for data that must be recovered later.

Do not encrypt passwords with a reversible encryption algorithm.

## Key management

- Generate the AES key once; do not generate a new key for each record or application startup.
- Store it in a Key Vault, secret manager, or protected secret configuration.
- Do not store the key beside ciphertext or commit it to source control.
- Back up keys securely and plan key rotation.
- The optional associated data (AAD) is authenticated but not encrypted. Supply exactly the same
  value to `Decrypt` as was supplied to `Encrypt`.

## Compatibility warning

Do not attempt to decrypt existing legacy ciphertext using `SecureEncryption`. Each legacy
algorithm has its own historical format and key derivation behavior. Continue using the original
class and parameters for legacy data. Migrate data deliberately by decrypting with the original
algorithm and then encrypting with `SecureEncryption`.
