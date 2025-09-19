Imports System.Runtime.InteropServices
Imports System.Management

Module Module1
#Region "Const"

    Const WINSTA_ALL_ACCESS As Integer = &H37F
    Const LOGON_NETCREDENTIALS_ONLY As Integer = &H1&
    Const CREATE_DEFAULT_ERROR_MODE As Integer = &H4000000
    Private Const CREATE_UNICODE_ENVIRONMENT As Integer = 1024

    'Constants for adjusting token privileges.

    Const ANYSIZE_ARRAY As Integer = 1

    Const TOKEN_QUERY As Integer = &H8
    Const TOKEN_DUPLICATE As Integer = &H2
    Const TOKEN_ASSIGN_PRIMARY As Integer = &H1
    Const TOKEN_ADJUST_PRIVILEGES As Integer = &H20

    Const SE_RESTORE_NAME As String = "SeRestorePrivilege"
    Const SE_BACKUP_NAME As String = "SeBackupPrivilege"
    Const SE_TCB_NAME As String = "SeTcbPrivilege"
    Const SE_ASSIGNPRIMARYTOKEN_NAME As String = "SeAssignPrimaryTokenPrivilege"
    Const SE_INCREASE_QUOTA_NAME As String = "SeIncreaseQuotaPrivilege"
    Const SE_PRIVILEGE_ENABLED As Integer = &H2

    'Process Startup
    Const SW_HIDE As Integer = 0
    Const SW_NORMAL As Integer = 1
    Const SW_SHOWMINIMIZED As Integer = 2
    Const SW_SHOWMAXIMIZED As Integer = 3
    Const SW_SHOWNOACTIVATE As Integer = 4
    Const SW_SHOW As Integer = 5
    Const SW_MINIMIZE As Integer = 6
    Const SW_SHOWMINNOACTIVE As Integer = 7
    Const SW_SHOWNA As Integer = 8
    Const SW_RESTORE As Integer = 9
    Const SW_SHOWDEFAULT As Integer = 10

    Const STARTF_FORCEONFEEDBACK As Integer = &H40
    Const STARTF_FORCEOFFFEEDBACK As Integer = &H80
    Const STARTF_PREVENTPINNING As Integer = &H2000
    Const STARTF_RUNFULLSCREEN As Integer = &H20
    Const STARTF_TITLEISAPPID As Integer = &H1000
    Const STARTF_TITLEISLINKNAME As Integer = &H800
    Const STARTF_USECOUNTCHARS As Integer = &H8
    Const STARTF_USEFILLATTRIBUTE As Integer = &H10
    Const STARTF_USEHOTKEY As Integer = &H200
    Const STARTF_USEPOSITION As Integer = &H4
    Const STARTF_USESHOWWINDOW As Integer = &H1
    Const STARTF_USESIZE As Integer = &H2
    Const STARTF_USESTDHANDLES As Integer = &H100

#End Region

#Region "Enums"

    Private Enum Logon32Type
        Interactive = 2
        Network = 3
        Batch = 4
        Service = 5
        Unlock = 7
        NetworkClearText = 8
        NewCredentials = 9
    End Enum

    Private Enum Logon32Provider
        [Default] = 0
        WinNT40 = 2
        WinNT50 = 3
    End Enum

    Public Enum NERR
        NERR_Success = 0
        NERR_InvalidComputer = 2351
        NERR_NotPrimary = 2226
        NERR_SpeGroupOp = 2234
        NERR_LastAdmin = 2452
        NERR_BadPassword = 2203
        NERR_PasswordTooShort = 2245
        NERR_UserNotFound = 2221
    End Enum

    Friend Enum SECURITY_IMPERSONATION_LEVEL
        SecurityAnonymous = 0
        SecurityIdentification = 1
        SecurityImpersonation = 2
        SecurityDelegation = 3
    End Enum

    Friend Enum TOKEN_TYPE
        TokenPrimary = 1
        TokenImpersonation = 2
    End Enum

#End Region

#Region "Structures"

    <StructLayout(LayoutKind.Sequential)>
    Public Structure PROCESS_INFORMATION
        Public hProcess As IntPtr
        Public hThread As IntPtr
        Public dwProcessId As System.UInt32
        Public dwThreadId As System.UInt32
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure SECURITY_ATTRIBUTES
        Public nLength As System.UInt32
        Public lpSecurityDescriptor As IntPtr
        Public bInheritHandle As Boolean
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure STARTUPINFO
        Public cb As System.UInt32
        Public lpReserved As String
        Public lpDesktop As String
        Public lpTitle As String
        Public dwX As System.UInt32
        Public dwY As System.UInt32
        Public dwXSize As System.UInt32
        Public dwYSize As System.UInt32
        Public dwXCountChars As System.UInt32
        Public dwYCountChars As System.UInt32
        Public dwFillAttribute As System.UInt32
        Public dwFlags As System.UInt32
        Public wShowWindow As Short
        Public cbReserved2 As Short
        Public lpReserved2 As IntPtr
        Public hStdInput As IntPtr
        Public hStdOutput As IntPtr
        Public hStdError As IntPtr
    End Structure

    Private Structure PROFILEINFO
        Public dwSize As Integer
        Public dwFlags As Integer
        Public lpUserName As String
        Public lpProfilePath As String
        Public lpDefaultPath As String
        Public lpServerName As String
        Public lpPolicyPath As String
        Public hProfile As IntPtr
    End Structure

    <StructLayout(LayoutKind.Sequential)> Public Structure USER_INFO_3
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_name As String
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_password As String
        Public usri3_password_age As Integer
        Public usri3_priv As Integer
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_home_dir As String
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_comment As String
        Public usri3_flags As Integer
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_script_path As String
        Public usri3_auth_flags As Integer
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_full_name As String
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_usr_comment As String
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_parms As String
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_workstations As String
        Public usri3_last_logon As Integer
        Public usri3_last_logoff As Integer
        Public usri3_acct_expires As Integer
        Public usri3_max_storage As Integer
        Public usri3_units_per_week As Integer
        <MarshalAs(UnmanagedType.U1)> Public usri3_logon_hours As Byte
        Public usri3_bad_pw_count As Integer
        Public usri3_num_logons As Integer
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_logon_server As String
        Public usri3_country_code As Integer
        Public usri3_code_page As Integer
        Public usri3_user_id As Integer
        Public usri3_primary_group_id As Integer
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_profile As String
        <MarshalAs(UnmanagedType.LPWStr)> Public usri3_home_dir_drive As String
        Public usri3_password_expired As Integer
    End Structure

    'Structures to adjust token privileges
    Public Structure LUID
        Private lowPart As UInt32
        Private highPart As Int32
    End Structure

    Public Structure LUID_AND_ATTRIBUTES
        Public luid As LUID
        Public attributes As UInt32
    End Structure

    Structure TOKEN_PRIVILEGES
        Public PrivilegeCount As Integer
        Public Privileges As LUID_AND_ATTRIBUTES
        Public Function Size() As Integer
            Return System.Runtime.InteropServices.Marshal.SizeOf(Me)
        End Function
    End Structure

#End Region

#Region "API"
    Private Declare Auto Function LogonUserEx Lib "advapi32.dll" (ByVal lpszUsername As String, ByVal lpszDomain As String, ByVal lpszPassword As String, ByVal dwLogonType As Integer, ByVal dwLogonProvider As Integer, <Out()> ByRef hToken As IntPtr, ByVal pLogonSid As IntPtr, ByVal pProfileBuffer As IntPtr, ByVal pdwProfileLength As IntPtr, ByVal pQuotaLimits As IntPtr) As Integer
    Private Declare Auto Function ImpersonateLoggedOnUser Lib "advapi32" (ByVal hToken As IntPtr) As Integer
    Private Declare Auto Function CreateEnvironmentBlock Lib "userenv" (ByRef lpEnvironment As IntPtr, ByVal hToken As IntPtr, ByVal bInherit As Boolean) As Boolean
    Private Declare Auto Function GetUserProfileDirectory Lib "userenv" (ByVal hToken As IntPtr, ByVal lpProfileDir As String, ByRef lpcchSize As Integer) As Boolean
    Private Declare Ansi Function LoadUserProfile Lib "userenv" Alias "LoadUserProfileA" (ByVal hToken As IntPtr, ByRef lpProfileInfo As PROFILEINFO) As Boolean
    Private Declare Auto Function DestroyEnvironmentBlock Lib "userenv" (ByVal lpEnvironment As IntPtr) As Boolean
    Private Declare Auto Function UnloadUserProfile Lib "userenv" (ByVal hToken As IntPtr, ByVal hProfile As IntPtr) As Boolean
    Private Declare Auto Function RevertToSelf Lib "advapi32" () As Integer
    Private Declare Auto Function CloseHandle Lib "kernel32" (ByVal hObject As IntPtr) As Integer
    Private Declare Unicode Function NetUserGetInfo Lib "netapi32" (<MarshalAs(UnmanagedType.LPWStr)> ByVal servername As String, <MarshalAs(UnmanagedType.LPWStr)> ByVal username As String, ByVal level As Integer, ByRef bufptr As IntPtr) As Integer
    Private Declare Function NetApiBufferFree Lib "netapi32" (ByVal Buffer As IntPtr) As Integer
    Private Declare Auto Function CreateProcessAsUser Lib "advapi32" (ByVal hToken As IntPtr, ByVal lpApplicationName As String, ByVal lpCommandLine As String, ByRef lpProcessAttributes As SECURITY_ATTRIBUTES, ByRef lpThreadAttributes As SECURITY_ATTRIBUTES, ByVal bInheritHandles As Boolean, ByVal dwCreationFlags As Integer, ByVal lpEnvironment As IntPtr, ByVal lpCurrentDirectory As String, ByRef lpStartupInfo As STARTUPINFO, ByRef lpProcessInformation As PROCESS_INFORMATION) As Boolean

    'API to adjust token privileges
    Declare Function LookupPrivilegeValueA Lib "advapi32.dll" (ByVal lpSystemName As String, ByVal lpName As String, ByRef lpLuid As LUID) As Boolean
    Declare Function AdjustTokenPrivileges Lib "advapi32.dll" (ByVal TokenHandle As IntPtr, ByVal DisableAllPrivileges As Boolean, ByRef NewState As TOKEN_PRIVILEGES, ByVal BufferLength As Int32, ByVal PreviousState As IntPtr, ByVal ReturnLength As IntPtr) As Boolean

    Declare Auto Function DuplicateTokenEx Lib "advapi32.dll" (ByVal ExistingTokenHandle As IntPtr, ByVal dwDesiredAccess As UInt32, ByRef lpThreadAttributes As SECURITY_ATTRIBUTES, ByVal ImpersonationLevel As Integer, ByVal TokenType As Integer, ByRef DuplicateTokenHandle As System.IntPtr) As Boolean
    Declare Function OpenProcessToken Lib "advapi32.dll" (ByVal ProcessHandle As IntPtr, ByVal DesiredAccess As Integer, ByRef TokenHandle As IntPtr) As Boolean

#End Region
    Function RunAsUser(ByVal RunProcessPath As String) As String
        Dim p_token As IntPtr = IntPtr.Zero
        Dim p_env As IntPtr = IntPtr.Zero
        Dim p_processtoken As IntPtr = IntPtr.Zero
        Dim UserProfile As New PROFILEINFO
        Dim sa As SECURITY_ATTRIBUTES = New SECURITY_ATTRIBUTES
        sa.nLength = Convert.ToUInt32(Marshal.SizeOf(sa))
        Dim DupedToken As IntPtr = IntPtr.Zero

        'Имя процесса без полного пути
        Dim RunProcessName As String = RunProcessPath.Replace(".exe", "")
        RunProcessName = Mid(RunProcessName, 1 + InStrRev(RunProcessName, "\"))
        '*********
        Dim ps As Process() = Process.GetProcessesByName("explorer")

        For Each proc As Process In ps 'Перебираем все процессы эксполера для определения живых пользователей
            'Теперь проверяем, что в этой сессии живого пользователя не запущен нужный нам процесс

            Dim RunnedProcess As Process() = Process.GetProcessesByName(RunProcessName)
            Dim IsRunned As Boolean = False
            If RunnedProcess.Length > 0 Then
                For Each rp As Process In RunnedProcess
                    If rp.SessionId = proc.SessionId Then
                        Console.WriteLine("runned " & rp.Id & " in session " & rp.SessionId)
                        IsRunned = True
                        Exit For
                    End If
                Next rp
            End If
            If IsRunned = True Then Continue For

            Dim p As Process = Process.GetProcessById(proc.Id)

            'Dim p As Process = Process.GetProcessById(ps(0).Id)
            If OpenProcessToken(p.Handle, TOKEN_DUPLICATE, p_processtoken) = False Then
                Return ("PROCFAILED=OpenProcessToken Failed: " & Marshal.GetLastWin32Error.ToString)
            End If

            If DuplicateTokenEx(p_processtoken, Convert.ToUInt32(TOKEN_ASSIGN_PRIMARY Or TOKEN_DUPLICATE Or TOKEN_QUERY), sa, CType(SECURITY_IMPERSONATION_LEVEL.SecurityIdentification, Integer), CType(TOKEN_TYPE.TokenPrimary, Integer), DupedToken) = False Then
                Return ("PROCFAILED=DuplicateTokenEx Failed: " & Marshal.GetLastWin32Error.ToString)
            End If

            If CreateEnvironmentBlock(p_env, DupedToken, True) = False Then
                Return ("PROCFAILED=CreateEnvironmentBlock Failed: " & Marshal.GetLastWin32Error.ToString)
            End If

            Dim s_ProfilePath() As String = Environment.GetEnvironmentVariable("USERPROFILE").Split(CChar("\"))
            Dim ProfilePath As String = ""
            Dim Path As New ManagementPath("root\cimv2")
            Dim Scope As New ManagementScope(Path)
            Dim objectQuery As New ObjectQuery("select * from Win32_Process")
            Dim searcher As New ManagementObjectSearcher(CType(Scope, ManagementScope), objectQuery)
            Dim Owner(1) As String

            Console.WriteLine("foreach")
            For Each os As ManagementObject In searcher.Get()
                Try
                    os.InvokeMethod("GetOwner", CType(Owner, Object()))
                    If os("Caption").ToString = "explorer.exe" Then
                        Exit For
                    End If
                Catch ex As Exception
                    'MsgBox(ex.Message)
                End Try
            Next os

            ProfilePath &= s_ProfilePath(0) & "\" & s_ProfilePath(1) & "\" & Owner(0)

            Environment.SetEnvironmentVariable("USERPROFILE", ProfilePath)
            Dim EXE As String = RunProcessPath
            Dim Arg As String = ""

            Dim saProcess As SECURITY_ATTRIBUTES
            Dim sathread As SECURITY_ATTRIBUTES
            Dim si As STARTUPINFO
            Dim pi As PROCESS_INFORMATION
            Dim Executable As String = RunProcessPath
            Console.WriteLine("run exec")
            If CreateProcessAsUser(DupedToken, EXE, Arg, saProcess, sathread, True, Nothing, Nothing, Nothing, si, pi) = False Then
                If CreateProcessAsUser(DupedToken, Nothing, Executable, saProcess, sathread, True, Nothing, Nothing, Nothing, si, pi) = False Then
                    Return ("PROCFAILED=CreateProcessAsUser Failed: " & Marshal.GetLastWin32Error.ToString)
                End If
            End If
        Next proc
        Return "true"
    End Function
    Sub Main()

        Console.WriteLine("running")
        RunAsUser(AppDomain.CurrentDomain.BaseDirectory & "\system watermark.exe")
        Console.WriteLine("runned")
    End Sub

End Module
