#if DEBUG
#define CODE_ANALYSIS
#endif

#region License

/*
 *  Copyright (C) 2026 AxCrypt AB
 *
 *  This program is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with this program.  If not, see <http://www.gnu.org/licenses/>.
 *
 *  If you'd like to license this program under any other terms than the
 *  above, please contact the author and copyright holder.
 *
 *  Contact: mailto:support@axcrypt.net
 */

#endregion License

using AxCrypt.Abstractions;
using System.Security.Cryptography;
using System.Text;
using static AxCrypt.Abstractions.TypeResolve;

namespace AxCrypt.Core.Crypto;

/// <summary>
/// This is essentially a wrapper around the ProtectedData API, with the addition of AppDomain-specific entropy, causing encrypted values to
/// only be decryptable within the life-time of the AppDomain. If the AppDomain is restarted, new entropy is generated and old values are
/// no longer possible to decrypt.
/// </summary>
public class TransientProtectedData
{
    /// <summary>
    /// This is what makes the encryption unique to this instance of the AppDomain.
    /// </summary>
    ///
    private readonly object _entropyLock = new object();

    private byte[] _entropy;
    private byte[] _key;

    public TransientProtectedData(byte[] key)
    {
        Entropy();
        _key = key;
    }

    private byte[] Entropy()
    {
        lock (_entropyLock)
        {
            if (_entropy == null)
            {
                _entropy = New<IRandomGenerator>().Generate(16);
            }
        }
        return _entropy;
    }

    public void Entropy(byte[] value)
    {
        lock (_entropyLock)
        {
            if (value != null)
            {
                throw new ArgumentException("Only resetting is supported, this will invalidate all previous encryptions.", "value");
            }
            _entropy = value;
        }
    }

    public byte[] Protect(string value)
    {
        byte[] bytes = Encoding.Unicode.GetBytes(value);
        byte[] protectedBytes = Protect(bytes);
        Array.Clear(bytes, 0, bytes.Length);
        return protectedBytes;
    }

    /// <summary>
    /// Protects a string with a caller-supplied key. Read it back with <see cref="TryUnprotect(byte[], byte[], out string)"/>,
    /// which decodes the same UTF-8 encoding.
    /// </summary>
    public byte[] Protect(string value, byte[] key)
    {
        return Protect(Encoding.UTF8.GetBytes(value), key);
    }

    public byte[] Protect(byte[] userData, byte[] key)
    {
        key = key ?? _key;
        byte[] protectedBytes = CustomAesEncryption.EncryptData(userData, key, _entropy);
        Array.Clear(userData, 0, userData.Length);
        return protectedBytes;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
    public byte[] Unprotect(byte[] encryptedData, byte[] key)
    {
        byte[] bytes;
        try
        {
            key = key ?? _key;
            if (!CustomAesEncryption.TryUnprotect(encryptedData, key, out bytes))
            {
                return null;
            }

            return bytes;
        }
        catch (CryptographicException cex)
        {
            New<IReport>().Exception(cex);
            return null;
        }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
    public bool TryUnprotect(byte[] protectedValue, byte[] key, out string value)
    {
        value = null;
        byte[] bytes;
        if (!CustomAesEncryption.TryUnprotect(protectedValue, key, out bytes))
        {
            return false;
        }
        try
        {
            value = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
        }
        catch
        {
            return false;
        }
        finally
        {
            if (bytes != null)
            {
                Array.Clear(bytes, 0, bytes.Length);
            }
        }
        return true;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
    public bool TryUnprotect(byte[] protectedValue, out string value)
    {
        value = null;
        byte[] bytes;
        if (!TryUnprotect(protectedValue, out bytes))
        {
            return false;
        }
        try
        {
            value = Encoding.Unicode.GetString(bytes, 0, bytes.Length);
        }
        catch
        {
            return false;
        }
        finally
        {
            if (bytes != null)
            {
                Array.Clear(bytes, 0, bytes.Length);
            }
        }
        return true;
    }

    public bool TryUnprotect(byte[] protectedValue, out byte[] bytes)
    {
        bytes = null;
        try
        {
            bytes = New<IProtectedData>().Unprotect(protectedValue, _entropy);
        }
        catch (AxCryptException)
        {
            return false;
        }
        catch (FormatException)
        {
            return false;
        }
        return bytes != null;
    }

    public byte[] Protect(byte[] value)
    {
        byte[] protectedBytes = New<IProtectedData>().Protect(value, Entropy());
        return protectedBytes;
    }

}