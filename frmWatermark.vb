Imports System.Net.NetworkInformation
Imports System.Runtime.InteropServices

Public Class frmWatermark
    <DllImport("user32.dll")>
    Private Shared Function SetWindowPos(hWnd As IntPtr, hWndInsertAfter As IntPtr,
                                         X As Integer, Y As Integer, cx As Integer, cy As Integer,
                                         uFlags As UInteger) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, Msg As Integer, wParam As Integer, lParam As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function

    Private Shared ReadOnly HWND_BOTTOM As IntPtr = New IntPtr(1)
    Private Const SWP_NOSIZE As UInteger = &H1
    Private Const SWP_NOMOVE As UInteger = &H2
    Private Const SWP_NOACTIVATE As UInteger = &H10
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

    Private Sub frmWatermark_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim MyInfo As String = "Server: " & Environment.MachineName & vbCrLf
        MyInfo &= "User: " & Environment.UserName & vbCrLf

        Dim myNetworkAdapters() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces
        Dim myAdapterProps As IPInterfaceProperties = Nothing

        Dim N As Integer = 1
        For Each MyAdapter As NetworkInterface In myNetworkAdapters
            myAdapterProps = MyAdapter.GetIPProperties
            For Each Gateway As IPAddressInformation In MyAdapter.GetIPProperties.UnicastAddresses
                If (Gateway.Address.ToString <> "127.0.0.1" And Gateway.Address.ToString <> "::1") Then
                    MyInfo &= "IP" & N & ": " & Gateway.Address.ToString & vbCrLf
                    N += 1
                End If
            Next
        Next
        lblInformation.Text = MyInfo
        SetPossition()
    End Sub
    Private Sub SetPossition()
        Try 'Приложение может запуститься в отключенной сессии, поэтому положение на экране выставить не получится
            Me.Width = lblInformation.Width + lblInformation.Left
            Me.Height = lblInformation.Height + lblInformation.Top
            Me.Left = Screen.PrimaryScreen.Bounds.Width - Me.Width
            Me.Top = Screen.PrimaryScreen.Bounds.Height - Me.Height - 100
        Catch
        End Try
    End Sub
    Private Sub lblInformation_MouseEnter(sender As Object, e As EventArgs) Handles lblInformation.MouseEnter
        Me.Visible = False
    End Sub

    Private Sub tmrTick_Tick(sender As Object, e As EventArgs) Handles tmrTick.Tick
        If Me.Visible = False Then
            Dim MousePos As Point = Cursor.Position
            If MousePos.X < Me.Left Or MousePos.X > Me.Left + Me.Width Or
                MousePos.Y < Me.Top Or MousePos.Y > Me.Top + Me.Height Then
                Me.Visible = True
            End If
            Debug.Print("cursor x:" & MousePos.X & " / y: " & MousePos.Y)
            Debug.Print("me x:" & Me.Left & " / y: " & Me.Top)
        End If
        SetPossition() 'Разрешение экрана может измениться, поэтому корректируем положение окна на экране 
    End Sub
End Class
