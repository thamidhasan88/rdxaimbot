using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace AIMBOT_PANEL_DLL
{
    public class RDXMemory : IDisposable
    {
        public IntPtr pHandle { get; private set; } = IntPtr.Zero;
        public int TargetPid { get; private set; } = 0;
        public string TargetName { get; private set; } = "";
        public bool TargetIs64 { get; private set; } = false;

        public bool IsAttached
        {
            get { return pHandle != IntPtr.Zero && TargetPid != 0; }
        }

        public bool IsAlive
        {
            get
            {
                if (pHandle == IntPtr.Zero || TargetPid == 0) return false;
                try
                {
                    Process p = Process.GetProcessById(TargetPid);
                    return !p.HasExited;
                }
                catch { return false; }
            }
        }

        const uint PROCESS_CREATE_THREAD = 0x0002;
        const uint PROCESS_VM_OPERATION = 0x0008;
        const uint PROCESS_VM_READ = 0x0010;
        const uint PROCESS_VM_WRITE = 0x0020;
        const uint PROCESS_QUERY_INFORMATION = 0x0400;

        const uint PROCESS_ALL_NEEDED =
            PROCESS_CREATE_THREAD | PROCESS_VM_OPERATION |
            PROCESS_VM_READ | PROCESS_VM_WRITE | PROCESS_QUERY_INFORMATION;

        const uint MEM_COMMIT = 0x1000;
        const uint MEM_RESERVE = 0x2000;
        const uint PAGE_READWRITE = 0x04;
        const uint PAGE_EXECUTE_READWRITE = 0x40;

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
            [Out] byte[] lpBuffer, UIntPtr dwSize, out UIntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
            byte[] lpBuffer, UIntPtr nSize, out UIntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool IsWow64Process(IntPtr hProcess, out bool wow64Process);

        [DllImport("kernel32.dll", SetLastError = true, EntryPoint = "VirtualQueryEx")]
        static extern IntPtr VirtualQueryEx64(IntPtr hProcess, IntPtr lpAddress,
            out MEMORY_BASIC_INFORMATION64 lpBuffer, UIntPtr dwLength);

        [DllImport("kernel32.dll", SetLastError = true, EntryPoint = "VirtualQueryEx")]
        static extern IntPtr VirtualQueryEx32(IntPtr hProcess, IntPtr lpAddress,
            out MEMORY_BASIC_INFORMATION32 lpBuffer, UIntPtr dwLength);

        [DllImport("ntdll.dll")]
        static extern int NtWow64QueryInformationProcess64(
            IntPtr processHandle, int processInformationClass,
            out PROCESS_BASIC_INFORMATION64 processInformation,
            uint processInformationLength, IntPtr returnLength);

        [DllImport("ntdll.dll")]
        static extern int NtWow64QueryVirtualMemory64(
            IntPtr processHandle, ulong baseAddress, uint memoryInformationClass,
            ref MEMORY_BASIC_INFORMATION64 memoryInformation,
            ulong memoryInformationLength, out ulong returnLength);

        [DllImport("ntdll.dll")]
        static extern int NtWow64ReadVirtualMemory64(
            IntPtr processHandle, ulong baseAddress,
            [Out] byte[] buffer, ulong bufferSize, out ulong numberOfBytesRead);

        [DllImport("ntdll.dll")]
        static extern int NtWow64WriteVirtualMemory64(
            IntPtr processHandle, ulong baseAddress,
            byte[] buffer, ulong bufferSize, out ulong numberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress,
            UIntPtr dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress,
            UIntPtr dwSize, uint dwFreeType);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr GetModuleHandleW(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes,
            UIntPtr dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter,
            uint dwCreationFlags, out uint lpThreadId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetExitCodeThread(IntPtr hThread, out UIntPtr lpExitCode);

        [StructLayout(LayoutKind.Sequential)]
        struct MEMORY_BASIC_INFORMATION64
        {
            public ulong BaseAddress;
            public ulong AllocationBase;
            public uint AllocationProtect;
            public uint __alignment1;
            public ulong RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
            public uint __alignment2;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct MEMORY_BASIC_INFORMATION32
        {
            public uint BaseAddress;
            public uint AllocationBase;
            public uint AllocationProtect;
            public uint RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct PROCESS_BASIC_INFORMATION64
        {
            public ulong Reserved1;
            public ulong PebBaseAddress;
            public ulong Reserved2_0;
            public ulong Reserved2_1;
            public ulong UniqueProcessId;
            public ulong Reserved3;
        }

        bool CallerIs64
        {
            get { return IntPtr.Size == 8; }
        }

        bool UseWow64Memory
        {
            get { return !CallerIs64 && TargetIs64; }
        }

        public bool Attach(string[] processNames, out string attachedName)
        {
            attachedName = "";
            CloseProcess();

            if (processNames == null) return false;

            for (int n = 0; n < processNames.Length; n++)
            {
                string name = processNames[n];
                if (string.IsNullOrWhiteSpace(name)) continue;

                Process[] procs;
                try { procs = Process.GetProcessesByName(name); }
                catch { continue; }

                if (procs == null || procs.Length == 0) continue;

                Process chosen = null;
                for (int i = 0; i < procs.Length; i++)
                {
                    try
                    {
                        if (procs[i].MainWindowHandle != IntPtr.Zero) { chosen = procs[i]; break; }
                    }
                    catch { }
                }
                if (chosen == null) chosen = procs[0];

                try
                {
                    IntPtr h = OpenProcess(PROCESS_ALL_NEEDED, false, chosen.Id);
                    if (h == IntPtr.Zero) continue;

                    bool wow64 = false;
                    try { IsWow64Process(h, out wow64); } catch { }

                    pHandle = h;
                    TargetPid = chosen.Id;
                    TargetName = name;
                    TargetIs64 = Environment.Is64BitOperatingSystem && !wow64;
                    attachedName = name;
                    return true;
                }
                catch { }
            }
            return false;
        }

        public void CloseProcess()
        {
            try
            {
                if (pHandle != IntPtr.Zero)
                    CloseHandle(pHandle);
            }
            catch { }
            pHandle = IntPtr.Zero;
            TargetPid = 0;
            TargetName = "";
            TargetIs64 = false;
        }

        public void Dispose()
        {
            CloseProcess();
        }

        public byte[] ReadBytesAt(long address, int size)
        {
            if (!IsAttached || size <= 0) return null;
            byte[] buf = new byte[size];

            if (UseWow64Memory)
            {
                ulong read = 0;
                int st = NtWow64ReadVirtualMemory64(pHandle, unchecked((ulong)address), buf,
                    (ulong)size, out read);
                if (st != 0 || read < (ulong)size) return null;
                return buf;
            }

            UIntPtr readNative;
            bool ok = ReadProcessMemory(pHandle, new IntPtr(address), buf,
                new UIntPtr((uint)size), out readNative);
            if (!ok) return null;
            if (readNative.ToUInt64() < (ulong)size) return null;
            return buf;
        }

        public bool WriteBytesAt(long address, byte[] data)
        {
            if (!IsAttached || data == null || data.Length == 0) return false;

            if (UseWow64Memory)
            {
                ulong written = 0;
                int st = NtWow64WriteVirtualMemory64(pHandle, unchecked((ulong)address), data,
                    (ulong)data.Length, out written);
                return st == 0 && written == (ulong)data.Length;
            }

            UIntPtr writtenNative;
            bool ok = WriteProcessMemory(pHandle, new IntPtr(address), data,
                new UIntPtr((uint)data.Length), out writtenNative);
            return ok && writtenNative.ToUInt64() == (ulong)data.Length;
        }

        public int ReadInt32(long address)
        {
            byte[] b = ReadBytesAt(address, 4);
            if (b == null) return 0;
            return BitConverter.ToInt32(b, 0);
        }

        public bool WriteInt32(long address, int value)
        {
            return WriteBytesAt(address, BitConverter.GetBytes(value));
        }

        static bool IsReadableProtect(uint protect)
        {
            if ((protect & 0x100) != 0) return false;
            uint p = protect & 0xFF;
            return p == 0x02 || p == 0x04 || p == 0x08 ||
                   p == 0x20 || p == 0x40 || p == 0x80;
        }

        bool QueryRegion(long address, out long baseAddr, out long regionSize,
            out uint state, out uint protect)
        {
            baseAddr = 0;
            regionSize = 0;
            state = 0;
            protect = 0;

            if (UseWow64Memory)
            {
                MEMORY_BASIC_INFORMATION64 mbi = new MEMORY_BASIC_INFORMATION64();
                ulong retLen = 0;
                int st = NtWow64QueryVirtualMemory64(pHandle,
                    unchecked((ulong)address), 0, ref mbi,
                    (ulong)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION64)), out retLen);
                if (st != 0) return false;

                baseAddr = unchecked((long)mbi.BaseAddress);
                regionSize = unchecked((long)mbi.RegionSize);
                state = mbi.State;
                protect = mbi.Protect;
                return true;
            }

            if (CallerIs64 && TargetIs64)
            {
                MEMORY_BASIC_INFORMATION64 mbi;
                IntPtr r = VirtualQueryEx64(pHandle, new IntPtr(address), out mbi,
                    new UIntPtr((uint)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION64))));
                if (r == IntPtr.Zero) return false;

                baseAddr = unchecked((long)mbi.BaseAddress);
                regionSize = unchecked((long)mbi.RegionSize);
                state = mbi.State;
                protect = mbi.Protect;
                return true;
            }
            else
            {
                MEMORY_BASIC_INFORMATION32 mbi;
                IntPtr r = VirtualQueryEx32(pHandle, new IntPtr(address), out mbi,
                    new UIntPtr((uint)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION32))));
                if (r == IntPtr.Zero) return false;

                baseAddr = mbi.BaseAddress;
                regionSize = mbi.RegionSize;
                state = mbi.State;
                protect = mbi.Protect;
                return true;
            }
        }

        public static void ParsePattern(string pattern, out byte[] bytes, out bool[] mask)
        {
            string[] tokens = (pattern ?? "").Split(
                new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            bytes = new byte[tokens.Length];
            mask = new bool[tokens.Length];

            for (int i = 0; i < tokens.Length; i++)
            {
                string t = tokens[i].Trim();
                if (t == "?" || t == "??")
                {
                    bytes[i] = 0;
                    mask[i] = false;
                    continue;
                }
                try
                {
                    bytes[i] = Convert.ToByte(t, 16);
                    mask[i] = true;
                }
                catch
                {
                    bytes[i] = 0;
                    mask[i] = false;
                }
            }
        }

        public List<long> FindPattern(string pattern, int maxResults = 8)
        {
            var results = new List<long>();
            if (!IsAttached) return results;

            byte[] pat;
            bool[] mask;
            ParsePattern(pattern, out pat, out mask);
            if (pat == null || pat.Length == 0) return results;

            long address = 0x10000;
            long maxAddr = TargetIs64 ? 0x7FFFFFFFFFFFL : 0x7FFFFFFFL;

            while (address < maxAddr && results.Count < maxResults)
            {
                long baseAddr, regionSize;
                uint state, protect;

                if (!QueryRegion(address, out baseAddr, out regionSize, out state, out protect))
                    break;

                if (regionSize <= 0) break;

                long next = baseAddr + regionSize;
                if (next <= address) break;

                if (state == MEM_COMMIT && IsReadableProtect(protect) &&
                    regionSize >= pat.Length)
                {
                    ScanRegion(baseAddr, regionSize, pat, mask, results, maxResults);
                    if (results.Count >= maxResults) break;
                }

                address = next;
            }

            return results;
        }

        void ScanRegion(long baseAddr, long regionSize, byte[] pat, bool[] mask,
            List<long> results, int maxResults)
        {
            const int CHUNK = 1024 * 1024;
            int patLen = pat.Length;
            int tailSize = patLen - 1;
            if (tailSize < 0) tailSize = 0;

            byte[] chunk = new byte[CHUNK];
            byte[] work = new byte[CHUNK + tailSize];
            byte[] tail = new byte[tailSize];
            int tailLen = 0;

            long cur = baseAddr;
            long end = baseAddr + regionSize;

            while (cur < end && results.Count < maxResults)
            {
                int toRead = (int)Math.Min((long)CHUNK, end - cur);
                if (toRead <= 0) break;

                byte[] gotBuf = ReadChunk(cur, toRead);
                int got = gotBuf == null ? 0 : gotBuf.Length;

                if (got <= 0)
                {
                    cur += 0x1000;
                    tailLen = 0;
                    continue;
                }

                int total = tailLen + got;
                if (tailLen > 0) Buffer.BlockCopy(tail, 0, work, 0, tailLen);
                Buffer.BlockCopy(gotBuf, 0, work, tailLen, got);

                long dataStart = cur - tailLen;
                int limit = total - patLen;

                for (int i = 0; i <= limit; i++)
                {
                    if (mask[0] && work[i] != pat[0]) continue;

                    bool match = true;
                    for (int j = 1; j < patLen; j++)
                    {
                        if (mask[j] && work[i + j] != pat[j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        long found = dataStart + i;
                        if (!results.Contains(found))
                            results.Add(found);
                        if (results.Count >= maxResults) return;
                    }
                }

                if (tailSize > 0 && total >= tailSize)
                {
                    Buffer.BlockCopy(work, total - tailSize, tail, 0, tailSize);
                    tailLen = tailSize;
                }
                else tailLen = 0;

                cur += got;
            }
        }

        byte[] ReadChunk(long address, int size)
        {
            if (UseWow64Memory)
            {
                byte[] buf = new byte[size];
                ulong read = 0;
                int st = NtWow64ReadVirtualMemory64(pHandle, unchecked((ulong)address), buf,
                    (ulong)size, out read);
                if (st != 0 || read == 0) return null;
                if (read < (ulong)size)
                {
                    byte[] partial = new byte[(int)read];
                    Buffer.BlockCopy(buf, 0, partial, 0, (int)read);
                    return partial;
                }
                return buf;
            }

            byte[] native = new byte[size];
            UIntPtr readNative;
            bool ok = ReadProcessMemory(pHandle, new IntPtr(address), native,
                new UIntPtr((uint)size), out readNative);
            if (!ok || readNative.ToUInt64() == 0) return null;
            int got = (int)readNative.ToUInt64();
            if (got < size)
            {
                byte[] partial = new byte[got];
                Buffer.BlockCopy(native, 0, partial, 0, got);
                return partial;
            }
            return native;
        }

        // ============================================================
        //  WOW64 (32-bit caller -> 64-bit target) DLL injection
        // ============================================================
        public bool InjectDllWow64To64(string dllPath, out string error)
        {
            error = "";
            if (!IsAttached) { error = "Not attached"; return false; }
            if (!TargetIs64) { error = "Target is not 64-bit"; return false; }
            if (CallerIs64) { error = "Caller is already 64-bit"; return false; }

            try
            {
                ulong pebAddr = GetWow64PebAddress();
                if (pebAddr == 0) { error = "Failed to read PEB"; return false; }

                ulong ldrAddr = ReadU64Wow64(pebAddr + 0x18);
                if (ldrAddr == 0) { error = "Failed to read LDR"; return false; }

                ulong listHead = ldrAddr + 0x20;
                ulong flink = ReadU64Wow64(listHead);
                if (flink == 0) { error = "Failed to read module list"; return false; }

                ulong kernel32Base = 0;
                ulong cur = flink;
                for (int i = 0; i < 200 && cur != 0 && cur != listHead; i++)
                {
                    ulong entry = cur - 0x10;
                    ulong dllBase = ReadU64Wow64(entry + 0x30);
                    ushort nameLen = ReadU16Wow64(entry + 0x58);
                    ulong nameBuf = ReadU64Wow64(entry + 0x60);

                    if (dllBase != 0 && nameBuf != 0 && nameLen > 0 && nameLen < 512)
                    {
                        byte[] nb = ReadBytesWow64(nameBuf, nameLen);
                        if (nb != null)
                        {
                            string modName = Encoding.Unicode.GetString(nb);
                            if (modName.Equals("kernel32.dll", StringComparison.OrdinalIgnoreCase) ||
                                modName.Equals("kernelbase.dll", StringComparison.OrdinalIgnoreCase))
                            {
                                kernel32Base = dllBase;
                                if (modName.Equals("kernel32.dll", StringComparison.OrdinalIgnoreCase))
                                    break;
                            }
                        }
                    }
                    cur = ReadU64Wow64(cur);
                }

                if (kernel32Base == 0) { error = "kernel32.dll not found in target"; return false; }

                ulong loadLibAddr = GetExportAddressWow64(kernel32Base, "LoadLibraryW");
                if (loadLibAddr == 0)
                    loadLibAddr = GetExportAddressWow64(kernel32Base, "LoadLibraryA");
                if (loadLibAddr == 0) { error = "LoadLibrary export not found"; return false; }

                byte[] pathBytes = Encoding.Unicode.GetBytes(dllPath + "\0");
                int pathSize = pathBytes.Length;

                IntPtr remoteMem = IntPtr.Zero;
                int[] hints = { 0x10000000, 0x20000000, 0x30000000, 0x40000000, 0x50000000, 0x60000000 };
                for (int i = 0; i < hints.Length && remoteMem == IntPtr.Zero; i++)
                {
                    remoteMem = VirtualAllocEx(pHandle, new IntPtr(hints[i]),
                        new UIntPtr((uint)(0x200 + pathSize)), MEM_COMMIT | MEM_RESERVE,
                        PAGE_EXECUTE_READWRITE);
                }
                if (remoteMem == IntPtr.Zero)
                {
                    remoteMem = VirtualAllocEx(pHandle, IntPtr.Zero,
                        new UIntPtr((uint)(0x200 + pathSize)), MEM_COMMIT | MEM_RESERVE,
                        PAGE_EXECUTE_READWRITE);
                }
                if (remoteMem == IntPtr.Zero) { error = "VirtualAllocEx failed"; return false; }

                ulong allocAddr = unchecked((ulong)remoteMem.ToInt64());
                if (allocAddr > 0xFFFFFFFFUL)
                {
                    VirtualFreeEx(pHandle, remoteMem, UIntPtr.Zero, 0x8000);
                    error = "Allocated memory above 4GB for 32-bit caller";
                    return false;
                }

                ulong pathAddr = allocAddr + 0x80;

                // 64-bit shellcode: sub rsp, 28h; mov rcx, pathAddr; mov rax, loadLib; call rax; add rsp, 28h; ret
                byte[] code = new byte[31];
                int p = 0;
                code[p++] = 0x48; code[p++] = 0x83; code[p++] = 0xEC; code[p++] = 0x28;
                code[p++] = 0x48; code[p++] = 0xB9;
                BitConverter.GetBytes(pathAddr).CopyTo(code, p); p += 8;
                code[p++] = 0x48; code[p++] = 0xB8;
                BitConverter.GetBytes(loadLibAddr).CopyTo(code, p); p += 8;
                code[p++] = 0xFF; code[p++] = 0xD0;
                code[p++] = 0x48; code[p++] = 0x83; code[p++] = 0xC4; code[p++] = 0x28;
                code[p++] = 0xC3;

                byte[] payload = new byte[0x80 + pathSize];
                Buffer.BlockCopy(code, 0, payload, 0, code.Length);
                Buffer.BlockCopy(pathBytes, 0, payload, 0x80, pathSize);

                if (!WriteBytesAt(unchecked((long)allocAddr), payload))
                {
                    VirtualFreeEx(pHandle, remoteMem, UIntPtr.Zero, 0x8000);
                    error = "WriteProcessMemory shellcode failed";
                    return false;
                }

                uint tid;
                IntPtr hThread = CreateRemoteThread(pHandle, IntPtr.Zero, UIntPtr.Zero,
                    new IntPtr(unchecked((int)allocAddr)), IntPtr.Zero, 0, out tid);
                if (hThread == IntPtr.Zero)
                {
                    VirtualFreeEx(pHandle, remoteMem, UIntPtr.Zero, 0x8000);
                    error = "CreateRemoteThread failed: " + Marshal.GetLastWin32Error();
                    return false;
                }

                try
                {
                    WaitForSingleObject(hThread, 10000);
                    UIntPtr exitCode;
                    GetExitCodeThread(hThread, out exitCode);
                    if (exitCode == UIntPtr.Zero)
                    {
                        VirtualFreeEx(pHandle, remoteMem, UIntPtr.Zero, 0x8000);
                        error = "LoadLibrary returned 0";
                        return false;
                    }
                    return true;
                }
                finally
                {
                    CloseHandle(hThread);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        ulong GetWow64PebAddress()
        {
            PROCESS_BASIC_INFORMATION64 pbi;
            int len = Marshal.SizeOf(typeof(PROCESS_BASIC_INFORMATION64));
            int st = NtWow64QueryInformationProcess64(pHandle, 0, out pbi, (uint)len, IntPtr.Zero);
            if (st != 0) return 0;
            return pbi.PebBaseAddress;
        }

        ulong ReadU64Wow64(ulong addr)
        {
            byte[] b = ReadBytesWow64(addr, 8);
            if (b == null || b.Length < 8) return 0;
            return BitConverter.ToUInt64(b, 0);
        }

        ushort ReadU16Wow64(ulong addr)
        {
            byte[] b = ReadBytesWow64(addr, 2);
            if (b == null || b.Length < 2) return 0;
            return BitConverter.ToUInt16(b, 0);
        }

        uint ReadU32Wow64(ulong addr)
        {
            byte[] b = ReadBytesWow64(addr, 4);
            if (b == null || b.Length < 4) return 0;
            return BitConverter.ToUInt32(b, 0);
        }

        byte[] ReadBytesWow64(ulong addr, int size)
        {
            byte[] buf = new byte[size];
            ulong read = 0;
            int st = NtWow64ReadVirtualMemory64(pHandle, addr, buf, (ulong)size, out read);
            if (st != 0 || read < (ulong)size) return null;
            return buf;
        }

        ulong GetExportAddressWow64(ulong moduleBase, string funcName)
        {
            uint eLfanew = ReadU32Wow64(moduleBase + 0x3C);
            if (eLfanew == 0) return 0;

            ulong nt = moduleBase + eLfanew;
            uint sig = ReadU32Wow64(nt);
            if (sig != 0x00004550) return 0; // "PE\0\0"

            ulong opt = nt + 24;
            uint magic = ReadU16Wow64(opt);
            if (magic != 0x20B) return 0; // PE32+

            ulong exportDirRva = ReadU32Wow64(opt + 112);
            if (exportDirRva == 0) return 0;

            ulong exportDir = moduleBase + exportDirRva;
            uint numNames = ReadU32Wow64(exportDir + 24);
            uint addrFuncsRva = ReadU32Wow64(exportDir + 28);
            uint addrNamesRva = ReadU32Wow64(exportDir + 32);
            uint addrOrdRva = ReadU32Wow64(exportDir + 36);

            if (numNames == 0 || numNames > 65536) return 0;

            ulong funcs = moduleBase + addrFuncsRva;
            ulong names = moduleBase + addrNamesRva;
            ulong ords = moduleBase + addrOrdRva;

            byte[] target = Encoding.ASCII.GetBytes(funcName);

            for (uint i = 0; i < numNames; i++)
            {
                uint nameRva = ReadU32Wow64(names + (ulong)i * 4);
                if (nameRva == 0) continue;

                ulong namePtr = moduleBase + nameRva;
                byte[] nb = ReadBytesWow64(namePtr, target.Length + 1);
                if (nb == null) continue;

                bool eq = true;
                for (int j = 0; j < target.Length; j++)
                {
                    if (nb[j] != target[j]) { eq = false; break; }
                }
                if (!eq || nb[target.Length] != 0) continue;

                ushort ord = ReadU16Wow64(ords + (ulong)i * 2);
                uint funcRva = ReadU32Wow64(funcs + (ulong)ord * 4);
                if (funcRva == 0) return 0;
                return moduleBase + funcRva;
            }
            return 0;
        }
    }
}