# Security Algorithm — Encryption Design

## 1. Public entry point

New application code should use one primary public entry point:

`SandevLibrary.SecurityAlgorithm.Encryption.SecureEncryption`

The normal developer workflow is:
1. Generate an AES-256 key once.
2. Store it outside the application database, preferably in a key vault or managed secret store.
3. Encrypt/decrypt using the same key.
4. Optionally supply associated data to bind the ciphertext to its tenant, record type, or column.

## 2. Algorithm and envelope

`SecureEncryption` uses:
- AES-256-GCM authenticated encryption.
- 32-byte key.
- 12-byte random nonce generated for every encryption operation.
- 16-byte authentication tag.
- Versioned envelope with `SDEN` magic bytes and format version `1`.
- Optional Additional Authenticated Data (AAD).

String ciphertext uses the prefix `sandev.aesgcm.v1:` followed by Base64-encoded envelope bytes.
The binary envelope layout is:

| Field | Size |
|---|---:|
| Magic (`SDEN`) | 4 bytes |
| Format version | 1 byte |
| Nonce | 12 bytes |
| Authentication tag | 16 bytes |
| Ciphertext | Variable |

The format version identifies the envelope/algorithm format. It is not a key identifier.

## 3. Key management

`GenerateKey()` returns a random 256-bit key encoded as Base64.

Important:
- Generate a key once per key lifecycle, not once per field or record.
- Do not commit keys to source control.
- Do not store the key in the same database/table as ciphertext.
- Use a secret manager, Key Vault, protected environment configuration, or equivalent.
- Restrict access to the key to services that require encryption/decryption.
- Back up keys securely; losing the key makes encrypted data unrecoverable.
- Plan key rotation and retain old keys for decrypting data encrypted with earlier keys.

The current envelope does not carry a key ID. Applications that need key rotation should maintain key-version metadata alongside the encrypted value and select the correct key before calling `Decrypt`.

## 4. Associated Authenticated Data (AAD)

AAD is optional, non-secret context authenticated by AES-GCM but not encrypted.

Example:

```csharp
string aad = $"Tenant:{tenantId}|Table:MstStaff|Column:EmailAddress";

string encrypted = SecureEncryption.Encrypt(value, key, aad);
string valueAgain = SecureEncryption.Decrypt(encrypted, key, aad);
```

The exact same AAD must be supplied during decryption. AAD is useful to prevent moving a valid ciphertext to a different tenant, table, or column without detection. Do not put confidential information in AAD.

## 5. Password hashing

Do not encrypt user passwords. Use the `PasswordHash` API for one-way password hashing and verification. `SecureEncryption` is for data that must be recovered later.

## 6. Legacy algorithm assessment

The following existing classes are retained for compatibility only:

| Existing class | Assessment | Recommendation |
|---|---|---|
| `AESAlgorithm` | Hard-coded key/IV and legacy CBC-style format | Do not use for new data |
| `AesGCMAlgorithm` | Earlier AES-GCM implementation has an incorrect ciphertext buffer length for non-ASCII text, low PBKDF2 work factor, and no explicit versioned envelope | Migrate to `SecureEncryption` |
| `DESAlgorithm` | DES is obsolete and has a small key size; implementation also uses a fixed key | Do not use |
| `TripleDESAlgorithm` | 3DES is deprecated; legacy methods use ECB and MD5-derived keys | Do not use |
| `RC2Algorithm` | RC2 is obsolete; uses a fixed salt and low PBKDF2 iteration count | Do not use |
| `RC4Algorithm` | RC4 is cryptographically broken | Do not use |
| `BlowFishAlgorithm` | Legacy block cipher implementation; modes/format do not provide modern authenticated encryption | Do not use for new data |
| `TwoFishAlgorithm` | Legacy implementation uses low PBKDF2 iterations and lacks an authenticated envelope | Do not use for new data |
| `RijndaelAlgorithm` | Hard-coded passphrase, salt and IV; legacy derivation | Do not use |
| `HMACSHASecurityAlgorithm` | Legacy implementation contains hard-coded secrets and legacy derivation/mode choices | Do not use |
| `ROT13Algorithm` | Character substitution, not cryptographic encryption | Never use for confidentiality |
| `Argon2Algorithm` / `BCryptAlgorithm` | Password hashing helpers, not reversible encryption | Prefer the current `PasswordHash` API |

Do not silently change old ciphertext formats. Existing encrypted data must be decrypted with its original compatible implementation and re-encrypted with `SecureEncryption`.

## 7. Compatibility policy

Legacy types remain public to avoid breaking applications that already compile against them.
`EditorBrowsable(EditorBrowsableState.Never)` hides them from normal IntelliSense; it does not make
them internal or remove them from the assembly.

A future major release may move legacy APIs to a dedicated legacy namespace or remove them,
but only after downstream application usage and stored encrypted data have been migrated.
