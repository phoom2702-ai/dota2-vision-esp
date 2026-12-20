using System.Diagnostics;
using System.Runtime.InteropServices;
using Dota2Vision.Contracts;

namespace Dota2Vision.Infrastructure.ProcessMemory;

public sealed class DotaMemoryReader : IDisposable
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr handle, nint addr, byte[] buffer, int size, out nint read);

    private const uint PROCESS_VM_READ = 0x0010;
    private const uint PROCESS_QUERY_INFORMATION = 0x0400;

    private IntPtr _handle;

    public bool Attach(string processName = "dota2")
    {
        var proc = Process.GetProcessesByName(processName).FirstOrDefault();
        if (proc is null) return false;
        _handle = OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, proc.Id);
        return _handle != IntPtr.Zero;
    }

    public bool TryRead<T>(nint address, out T value) where T : unmanaged
    {
        value = default;
        if (_handle == IntPtr.Zero) return false;
        var size = Marshal.SizeOf<T>();
        var buf = new byte[size];
        if (!ReadProcessMemory(_handle, address, buf, size, out var read) || read.ToInt64() != size)
            return false;
        value = MemoryMarshal.Read<T>(buf);
        return true;
    }

    public bool IsAttached => _handle != IntPtr.Zero;

    public void Dispose()
    {
        if (_handle != IntPtr.Zero)
        {
            _handle = IntPtr.Zero;
        }
    }
}