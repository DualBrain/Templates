Imports VbPixelGameEngine

Friend Module Program

  Sub Main()
    Dim game As New Game
    If Not game.Construct(320, 200, 3, 3) Then Return

    ' Start returns at once: from here the browser calls the game back for every frame
    game.Start()
  End Sub

End Module
