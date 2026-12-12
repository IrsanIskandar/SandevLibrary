# SecurityAlgorithm Migration Guide

## New encryption code

Replace new usage of legacy encryption classes with `SecureEncryption`.

```csharp
using SandevLibrary.SecurityAlgorithm.Encryption;

string key = configuration["Security:DataEncryptionKey"]
    ?? throw new InvalidOperationException("Data encryption key is not configured.");

string encrypted = SecureEncryption.Encrypt(
    plainText,
    key,
    associatedData: $"Tenant:{tenantId}|Table:MstStaff|Column:EmailAddress");

string plainTextAgain = SecureEncryption.Decrypt(
    encrypted,
    key,
    associatedData: $"Tenant:{tenantId}|Table:MstStaff|Column:EmailAddress");
```

Provision `DataEncryptionKey` using `SecureEncryption.GenerateKey()` once and save it in a
secure secret store. Do not generate a new key during each application startup.

## Existing encrypted values

Do not try to decrypt existing values with `SecureEncryption`. Its envelope is intentionally
different from the legacy formats.

Migration procedure:
1. Identify which legacy algorithm and key/IV/parameters were used for each data set.
2. Keep the corresponding legacy implementation available.
3. Read/decrypt the old value with its original algorithm.
4. Encrypt the plaintext with `SecureEncryption` and the managed AES-256 key.
5. Store the new versioned ciphertext and key-version metadata.
6. Verify the migrated value and maintain a recoverable backup before retiring old ciphertext.

## Passwords

Do not migrate passwords by decrypting them. Passwords should be verified using their existing
hash format and re-hashed with the current `PasswordHash` implementation after successful
authentication, when needed.

## Compatibility

Existing public legacy classes are retained and hidden from normal IntelliSense. Their signatures
are not removed by this refinement. Applications can migrate gradually.
