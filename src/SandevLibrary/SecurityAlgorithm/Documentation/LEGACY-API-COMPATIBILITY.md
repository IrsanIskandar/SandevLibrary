# Legacy API Compatibility

## What changed

Only IntelliSense visibility metadata was added to legacy algorithm types:

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public class AESAlgorithm
{
    // Original implementation and public methods remain unchanged.
}
```

The original class declarations, method signatures, method bodies, constants, key derivation,
cipher modes, padding, and serialized ciphertext formats were preserved in the supplied source.

`EditorBrowsable(Never)` is a design-time hint. It does not change CLR accessibility:
the classes remain public and can still be called by existing applications.

## Retained legacy classes

- `AESAlgorithm`
- `AesGCMAlgorithm`
- `DESAlgorithm`
- `TripleDESAlgorithm`
- `RC2Algorithm`
- `RC4Algorithm`
- `BlowFishAlgorithm`
- `TwoFishAlgorithm`
- `RijndaelAlgorithm`
- `HMACSHASecurityAlgorithm`
- `ROT13Algorithm`
- `Argon2Algorithm`
- `BCryptAlgorithm`

The public `SHAType` and `NumberOfSHA` enums associated with the HMAC implementation are also
retained and hidden from the normal IntelliSense list.

`PasswordHash` and `SecurityPepper` are left unchanged.

## Important security note

Retaining a legacy implementation is not an endorsement of its security. DES, 3DES, RC2, RC4,
ROT13, ECB mode, fixed keys/IVs, low-cost password derivation, and unauthenticated encryption
must not be selected for new security-sensitive data. The exact risk depends on each existing
implementation and how the calling application supplies keys and parameters.

Do not change a legacy implementation in place if stored ciphertext depends on its current
behavior. Doing so can make existing data undecryptable.

## Migration approach

1. Identify the legacy algorithm used for each stored value.
2. Keep the matching legacy implementation and required parameters available.
3. Decrypt using that original implementation.
4. Encrypt the plaintext with `SecureEncryption`.
5. Store the new ciphertext and key-version metadata.
6. Verify the result before retiring the old ciphertext.
