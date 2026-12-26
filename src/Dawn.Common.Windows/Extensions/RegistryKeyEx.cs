using JetBrains.Annotations;
using Microsoft.Win32;

namespace Dawn.Common.Windows.Extensions;

[PublicAPI]
public static class RegistryKeyEx
{
    extension(RegistryKey key)
    {
        public RegistryKey CreateOrOpenSubKey(string subkey, bool writable = false) => key.OpenSubKey(subkey, writable) ?? key.CreateSubKey(subkey, writable);
        
        public T? GetValue<T>(string? keyName) => key.GetValue(keyName) is T value 
            ? value 
            : default;
    }
}
