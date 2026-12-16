Imports System.Runtime.InteropServices

''' <summary>
''' Provides helper utilities for managing and positioning the application's console window via the Windows API.
''' </summary>
Module ConsoleHelper

    ''' <summary>
    ''' Retrieves a handle to the foreground window (the window with which the user is currently working).
    ''' </summary>
    ''' <returns>The return value is a handle to the foreground window.</returns>
    <DllImport("user32.dll")>
    Private Function GetForegroundWindow() As IntPtr
    End Function

    ''' <summary>
    ''' Retrieves the dimensions of the bounding rectangle of the specified window.
    ''' </summary>
    ''' <param name="hWnd">A handle to the window.</param>
    ''' <param name="lpRect">A pointer to a <see cref="RECT"/> structure that receives the screen coordinates of the upper-left and lower-right corners of the window.</param>
    ''' <returns>If the function succeeds, the return value is true.</returns>
    <DllImport("user32.dll")>
    Private Function GetWindowRect(hWnd As IntPtr, ByRef lpRect As Rect) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>
    ''' Changes the position and dimensions of the specified window.
    ''' </summary>
    ''' <param name="hWnd">A handle to the window.</param>
    ''' <param name="x">The new position of the left side of the window.</param>
    ''' <param name="y">The new position of the top of the window.</param>
    ''' <param name="nWidth">The new width of the window.</param>
    ''' <param name="nHeight">The new height of the window.</param>
    ''' <param name="bRepaint">Indicates whether the window is to be repainted.</param>
    <DllImport("user32.dll")>
    Private Sub MoveWindow(hWnd As IntPtr, x As Integer, y As Integer, nWidth As Integer, nHeight As Integer, bRepaint As Boolean)
    End Sub

    ''' <summary>
    ''' Retrieves a handle to the display monitor that has the largest area of intersection with the bounding rectangle of a specified window.
    ''' </summary>
    ''' <param name="hwnd">A handle to the window of interest.</param>
    ''' <param name="dwFlags">Determines the function's return value if the window does not intersect any display monitor.</param>
    ''' <returns>If the window intersects one or more display monitor rectangles, the return value is an HMONITOR handle to the innermost display monitor.</returns>
    <DllImport("user32.dll")>
    Private Function MonitorFromWindow(hwnd As IntPtr, dwFlags As UInteger) As IntPtr
    End Function

    ''' <summary>
    ''' Retrieves information about a display monitor.
    ''' </summary>
    ''' <param name="hMonitor">A handle to the display monitor of interest.</param>
    ''' <param name="lpmi">A pointer to a <see cref="MONITORINFO"/> structure that receives information about the specified display monitor.</param>
    ''' <returns>If the function succeeds, the return value is true.</returns>
    <DllImport("user32.dll")>
    Private Function GetMonitorInfo(hMonitor As IntPtr, ByRef lpmi As MonitorInfo) As Boolean
    End Function

    ''' <summary>
    ''' Determines the return value if the window does not intersect any display monitor. Returns a handle to the display monitor that is closest to the window.
    ''' </summary>
    Private Const MonitorDefaultToNearest As UInteger = 2

    ''' <summary>
    ''' Defines the coordinates of the upper-left and lower-right corners of a rectangle.
    ''' </summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure Rect
        ''' <summary>
        ''' Gets or sets the x-coordinate of the upper-left corner of the rectangle.
        ''' </summary>
        Public Left As Integer
        ''' <summary>
        ''' Gets or sets the y-coordinate of the upper-left corner of the rectangle.
        ''' </summary>
        Public Top As Integer
        ''' <summary>
        ''' Gets or sets the x-coordinate of the lower-right corner of the rectangle.
        ''' </summary>
        Public Right As Integer
        ''' <summary>
        ''' Gets or sets the y-coordinate of the lower-right corner of the rectangle.
        ''' </summary>
        Public Bottom As Integer
    End Structure

    ''' <summary>
    ''' Contains information about a display monitor, including its total boundaries and working area boundaries.
    ''' </summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure MonitorInfo

        ''' <summary>
        ''' Gets or sets the size of the structure, in bytes.
        ''' </summary>
        Public cbSize As Integer

        ''' <summary>
        ''' Gets or sets a <see cref="RECT"/> structure that specifies the display monitor rectangle, expressed in virtual-screen coordinates.
        ''' </summary>
        Public rcMonitor As Rect

        ''' <summary>
        ''' Gets or sets a <see cref="RECT"/> structure that specifies the work area rectangle of the display monitor, expressed in virtual-screen coordinates.
        ''' </summary>
        Public rcWork As Rect

        ''' <summary>
        ''' Gets or sets a set of flags that represent attributes of the display monitor.
        ''' </summary>
        Public dwFlags As UInteger
    End Structure

    ''' <summary>
    ''' Automatically detects the current monitor the console is running on and repositions 
    ''' the console window to the exact center of the screen, accounting for the taskbar.
    ''' </summary>
    Public Sub CenterConsoleWindow()
        Dim hWnd As IntPtr = GetForegroundWindow()
        If hWnd.Equals(IntPtr.Zero) Then Return

        Dim rect As New Rect()
        If Not GetWindowRect(hWnd, rect) Then Return
        Dim width As Integer = rect.Right - rect.Left
        Dim height As Integer = rect.Bottom - rect.Top

        Dim hMonitor As IntPtr = MonitorFromWindow(hWnd, MonitorDefaultToNearest)
        Dim mi As New MonitorInfo()
        mi.cbSize = Marshal.SizeOf(mi)

        If GetMonitorInfo(hMonitor, mi) Then
            Dim screenWidth As Integer = mi.rcWork.Right - mi.rcWork.Left
            Dim screenHeight As Integer = mi.rcWork.Bottom - mi.rcWork.Top

            Dim x As Integer = mi.rcWork.Left + (screenWidth - width) \ 2
            Dim y As Integer = mi.rcWork.Top + (screenHeight - height) \ 2

            MoveWindow(hWnd, x, y, width, height, True)
        End If
    End Sub

End Module