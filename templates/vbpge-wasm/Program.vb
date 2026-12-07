Imports VbPixelGameEngine

' This game runs in a web page, on .NET's WebAssembly runtime: "dotnet run" starts a small web server and opens the page.

Friend Module Program

  Sub Main()
    Dim game As New VbpgeGame
    If Not game.Construct(320, 200, 3, 3) Then Return

    ' Start returns at once: from here the browser calls the game back for every frame
    game.Start()
  End Sub

End Module

Friend Class VbpgeGame
  Inherits PixelGameEngine

  Private m_angle As Single

  Public Sub New()
    AppName = "VbpgeGame"
  End Sub

  Protected Overrides Function OnUserCreate() As Boolean
    Return True
  End Function

  Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean

    m_angle += elapsedTime
    Clear(Presets.VeryDarkBlue)

    Dim cx = ScreenWidth \ 2, cy = ScreenHeight \ 2
    For i = 0 To 5
      Dim a = m_angle + i * MathF.PI / 3
      DrawLine(cx, cy, cx + CInt(60 * MathF.Cos(a)), cy + CInt(60 * MathF.Sin(a)), Presets.Cyan)
    Next
    DrawCircle(cx, cy, 60, Presets.Cyan)
    FillCircle(GetMouseX(), GetMouseY(), 4, Presets.Yellow)

    DrawString(4, 4, "Running in a browser", Presets.White)
    DrawString(4, ScreenHeight - 12, "Esc stops", Presets.Grey)

    Return Not GetKey(Key.ESCAPE).Pressed

  End Function

End Class
