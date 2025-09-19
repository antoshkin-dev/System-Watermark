Public Class MyOutlineLabel
    Inherits Label
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

        Dim outlineColor As Color = Color.FromArgb(10, 10, 10)
        Dim textColor As Color = Me.ForeColor
        Dim outlineSize As Integer = 1

        Using outlineBrush As New SolidBrush(outlineColor)
            Using textBrush As New SolidBrush(textColor)
                Dim sf As New StringFormat()
                sf.Alignment = StringAlignment.Near
                sf.LineAlignment = StringAlignment.Center

                g.SmoothingMode = Drawing2D.SmoothingMode.None
                g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

                For dx As Integer = -outlineSize To outlineSize
                    For dy As Integer = -outlineSize To outlineSize
                        'If dx = 0 AndAlso dy = 0 Then Continue For
                        Dim NewRectancle As Rectangle = ClientRectangle
                        NewRectancle.X += dx
                        NewRectancle.Y += dy
                        g.DrawString(Me.Text, Me.Font, outlineBrush, NewRectancle, sf)
                    Next
                Next

                REM Рисуем основной текст, уже с антиалайзом
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias
                g.DrawString(Me.Text, Me.Font, textBrush, ClientRectangle, sf)
            End Using
        End Using
    End Sub
End Class
