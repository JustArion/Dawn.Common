using JetBrains.Annotations;
using Microsoft.Win32;

namespace Dawn.Common.Windows.Extensions;

[PublicAPI]
public static class RegistryEx
{
    extension(RegistryKey registry)
    {
        public RegistryKey CreateOrOpenSubKey(string subkey, bool writable = false) => registry.OpenSubKey(subkey, writable) ?? registry.CreateSubKey(subkey, writable);
    }
}
