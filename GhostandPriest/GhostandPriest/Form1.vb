Imports System.Drawing.Drawing2D

Public Class Form1
    ' Game state variables
    Private priestsLeft As Integer = 3
    Private ghostsLeft As Integer = 3
    Private priestsRight As Integer = 0
    Private ghostsRight As Integer = 0
    Private priestsBoat As Integer = 0
    Private ghostsBoat As Integer = 0
    Private boatOnLeft As Boolean = True
    Private moveCount As Integer = 0
    Private bestScore As Integer = Integer.MaxValue
    
    ' Lives and Timer
    Private lives As Integer = 3
    Private timeRemaining As Integer = 300  ' 5 minutes in seconds
    Private gameTimer As New Timer()
    Private gameActive As Boolean = False

    ' Animation variables
    Private animationTimer As New Timer()
    Private boatAnimationStep As Integer = 0
    Private isAnimating As Boolean = False
    Private boatRotation As Single = 0
    Private boatScale As Single = 1.0F
    
    ' 3D Wave animation
    Private waveTimer As New Timer()
    Private waveOffset As Single = 0
    
    ' Character bounce animation
    Private bounceTimer As New Timer()
    Private bounceOffset As Integer = 0
    
    ' Grass sway animation
    Private grassTimer As New Timer()
    Private grassOffset As Single = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Enable double buffering for smooth animation
        Me.DoubleBuffered = True
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer, True)
        
        ' Set up game timer
        gameTimer.Interval = 1000 ' 1 second
        AddHandler gameTimer.Tick, AddressOf GameTimer_Tick
        
        ' Set up animation timer
        animationTimer.Interval = 20
        AddHandler animationTimer.Tick, AddressOf AnimateBoat
        
        ' Set up wave animation
        waveTimer.Interval = 50
        AddHandler waveTimer.Tick, AddressOf AnimateWaves
        waveTimer.Start()
        
        ' Set up bounce animation
        bounceTimer.Interval = 100
        AddHandler bounceTimer.Tick, AddressOf AnimateBounce
        bounceTimer.Start()
        
        ' Set up grass animation
        grassTimer.Interval = 150
        AddHandler grassTimer.Tick, AddressOf AnimateGrass
        grassTimer.Start()
        
        ' Apply 3D effects to panels
        Apply3DEffect(pnlLeftBank)
        Apply3DEffect(pnlRightBank)
        Apply3DEffect(pnlBoat)
        Apply3DEffect(pnlRiver)
        
        ' Apply gradient to buttons
        SetupButton3D(btnAddPriest)
        SetupButton3D(btnAddGhost)
        SetupButton3D(btnRemovePriest)
        SetupButton3D(btnRemoveGhost)
        SetupButton3D(btnSail)
        SetupButton3D(btnReset)
        
        ' Enable custom painting for boat
        pnlBoat.BackColor = Color.Transparent
        AddHandler pnlBoat.Paint, AddressOf DrawBoat3D
        
        ' Enable custom painting for characters
        lblLeftPriests.Text = ""
        lblLeftGhosts.Text = ""
        lblRightPriests.Text = ""
        lblRightGhosts.Text = ""
        lblBoatPriests.Text = ""
        lblBoatGhosts.Text = ""
        
        AddHandler lblLeftPriests.Paint, AddressOf DrawPriests3D
        AddHandler lblLeftGhosts.Paint, AddressOf DrawGhosts3D
        AddHandler lblRightPriests.Paint, AddressOf DrawPriests3D
        AddHandler lblRightGhosts.Paint, AddressOf DrawGhosts3D
        AddHandler lblBoatPriests.Paint, AddressOf DrawPriests3D
        AddHandler lblBoatGhosts.Paint, AddressOf DrawGhosts3D
        
        ResetGame()
    End Sub
    
    Private Sub AnimateGrass(sender As Object, e As EventArgs)
        grassOffset += 0.15F
        If grassOffset > Math.PI * 2 Then grassOffset = 0
        
        ' Only invalidate if the change is noticeable to reduce flickering
        Static lastUpdate As Integer = 0
        Dim currentTick As Integer = Environment.TickCount
        If currentTick - lastUpdate > 100 Then
            pnlLeftBank.Invalidate()
            pnlRightBank.Invalidate()
            lastUpdate = currentTick
        End If
    End Sub

    Private Sub DrawPriests3D(sender As Object, e As PaintEventArgs)
        Dim lbl As Label = DirectCast(sender, Label)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        
        Dim count As Integer = 0
        If lbl Is lblLeftPriests Then count = priestsLeft
        If lbl Is lblRightPriests Then count = priestsRight
        If lbl Is lblBoatPriests Then count = priestsBoat
        
        If count = 0 Then Return
        
        Dim spacing As Integer = lbl.Width \ (count + 1)
        Dim size As Integer = Math.Min(55, spacing - 5)
        
        For i As Integer = 0 To count - 1
            Dim x As Integer = spacing * (i + 1) - size \ 2
            Dim y As Integer = lbl.Height \ 2 - size \ 2
            Dim bounce As Integer = CInt(Math.Sin(bounceOffset * 0.3 + i) * 3)
            
            DrawPriest3D(g, x, y + bounce, size)
        Next
    End Sub

    Private Sub DrawPriest3D(g As Graphics, x As Integer, y As Integer, size As Integer)
        ' Draw shadow
        Dim shadowBrush As New SolidBrush(Color.FromArgb(80, 0, 0, 0))
        g.FillEllipse(shadowBrush, x + 5, y + size - 5, size - 10, 8)
        
        ' Draw body (robe) with gradient
        Dim bodyRect As New Rectangle(x, y + size \ 3, size, size * 2 \ 3)
        Dim bodyPath As New GraphicsPath()
        bodyPath.AddArc(bodyRect, 0, 180)
        bodyPath.AddLine(bodyRect.Left, bodyRect.Top + bodyRect.Height \ 2, bodyRect.Left, bodyRect.Bottom)
        bodyPath.AddLine(bodyRect.Left, bodyRect.Bottom, bodyRect.Right, bodyRect.Bottom)
        bodyPath.AddLine(bodyRect.Right, bodyRect.Bottom, bodyRect.Right, bodyRect.Top + bodyRect.Height \ 2)
        bodyPath.CloseFigure()
        
        Dim bodyBrush As New LinearGradientBrush(bodyRect, Color.White, Color.FromArgb(200, 200, 220), LinearGradientMode.ForwardDiagonal)
        g.FillPath(bodyBrush, bodyPath)
        g.DrawPath(New Pen(Color.FromArgb(180, 180, 200), 2), bodyPath)
        
        ' Draw head with 3D sphere effect
        Dim headRect As New Rectangle(x + size \ 4, y, size \ 2, size \ 2)
        Dim headPath As New GraphicsPath()
        headPath.AddEllipse(headRect)
        
        ' Create radial gradient for 3D sphere
        Dim headBrush As New PathGradientBrush(headPath)
        headBrush.CenterPoint = New PointF(headRect.X + headRect.Width * 0.35F, headRect.Y + headRect.Height * 0.35F)
        headBrush.CenterColor = Color.FromArgb(255, 230, 200)
        headBrush.SurroundColors = {Color.FromArgb(210, 180, 140)}
        
        g.FillPath(headBrush, headPath)
        g.DrawPath(New Pen(Color.FromArgb(180, 150, 120), 2), headPath)
        
        ' Draw praying hands
        Dim handsRect As New Rectangle(x + size \ 3, y + size \ 2, size \ 3, size \ 4)
        Dim handsBrush As New LinearGradientBrush(handsRect, Color.FromArgb(255, 220, 180), Color.FromArgb(200, 170, 130), LinearGradientMode.Vertical)
        g.FillEllipse(handsBrush, handsRect)
        g.DrawEllipse(New Pen(Color.FromArgb(180, 150, 120), 1), handsRect)
        
        ' Draw halo
        Dim haloRect As New Rectangle(x + size \ 5, y - 8, size * 3 \ 5, 12)
        Dim haloPen As New Pen(Color.Gold, 3)
        g.DrawEllipse(haloPen, haloRect)
        
        ' Add shine highlight on head
        Dim shineRect As New Rectangle(headRect.X + 5, headRect.Y + 3, headRect.Width \ 3, headRect.Height \ 3)
        Dim shineBrush As New LinearGradientBrush(shineRect, Color.FromArgb(180, Color.White), Color.FromArgb(0, Color.White), LinearGradientMode.ForwardDiagonal)
        g.FillEllipse(shineBrush, shineRect)
    End Sub

    Private Sub DrawGhosts3D(sender As Object, e As PaintEventArgs)
        Dim lbl As Label = DirectCast(sender, Label)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        
        Dim count As Integer = 0
        If lbl Is lblLeftGhosts Then count = ghostsLeft
        If lbl Is lblRightGhosts Then count = ghostsRight
        If lbl Is lblBoatGhosts Then count = ghostsBoat
        
        If count = 0 Then Return
        
        Dim spacing As Integer = lbl.Width \ (count + 1)
        Dim size As Integer = Math.Min(55, spacing - 5)
        
        For i As Integer = 0 To count - 1
            Dim x As Integer = spacing * (i + 1) - size \ 2
            Dim y As Integer = lbl.Height \ 2 - size \ 2
            Dim float As Integer = CInt(Math.Sin(bounceOffset * 0.2 + i * 1.5) * 5)
            
            DrawGhost3D(g, x, y + float, size)
        Next
    End Sub

    Private Sub DrawGhost3D(g As Graphics, x As Integer, y As Integer, size As Integer)
        ' Draw shadow (more transparent for floating ghost)
        Dim shadowBrush As New SolidBrush(Color.FromArgb(40, 0, 0, 0))
        g.FillEllipse(shadowBrush, x + 8, y + size - 3, size - 16, 6)
        
        ' Draw ghost body with wavy bottom
        Dim bodyPath As New GraphicsPath()
        
        ' Top rounded part
        Dim topRect As New Rectangle(x, y, size, size * 2 \ 3)
        bodyPath.AddArc(topRect, 180, 180)
        
        ' Wavy bottom
        Dim wavePoints As New List(Of PointF)
        For i As Integer = 0 To 10
            Dim px As Single = x + (size * i / 10)
            Dim py As Single = y + size - Math.Abs(Math.Sin(i * Math.PI / 5 + waveOffset)) * 8
            wavePoints.Add(New PointF(px, py))
        Next
        bodyPath.AddCurve(wavePoints.ToArray())
        bodyPath.CloseFigure()
        
        ' Create ghost gradient (semi-transparent white with glow)
        Dim ghostBrush As New PathGradientBrush(bodyPath)
        ghostBrush.CenterPoint = New PointF(x + size * 0.4F, y + size * 0.4F)
        ghostBrush.CenterColor = Color.FromArgb(220, 255, 255, 255)
        ghostBrush.SurroundColors = {Color.FromArgb(150, 200, 200, 220)}
        
        g.FillPath(ghostBrush, bodyPath)
        
        ' Draw outer glow
        Dim glowPath As New GraphicsPath()
        glowPath.AddPath(bodyPath, False)
        Dim glowPen As New Pen(Color.FromArgb(100, 180, 220, 255), 3)
        g.DrawPath(glowPen, glowPath)
        
        ' Draw outline
        g.DrawPath(New Pen(Color.FromArgb(180, 200, 200, 220), 2), bodyPath)
        
        ' Draw eyes with 3D effect
        Dim leftEyeX As Integer = x + size \ 3
        Dim rightEyeX As Integer = x + size * 2 \ 3
        Dim eyeY As Integer = y + size \ 3
        Dim eyeSize As Integer = size \ 6
        
        ' Eye whites
        g.FillEllipse(Brushes.White, leftEyeX - eyeSize \ 2, eyeY - eyeSize \ 2, eyeSize, eyeSize)
        g.FillEllipse(Brushes.White, rightEyeX - eyeSize \ 2, eyeY - eyeSize \ 2, eyeSize, eyeSize)
        
        ' Pupils
        Dim pupilSize As Integer = eyeSize \ 2
        g.FillEllipse(Brushes.Black, leftEyeX - pupilSize \ 2, eyeY - pupilSize \ 2, pupilSize, pupilSize)
        g.FillEllipse(Brushes.Black, rightEyeX - pupilSize \ 2, eyeY - pupilSize \ 2, pupilSize, pupilSize)
        
        ' Eye shine
        Dim shineSize As Integer = pupilSize \ 3
        g.FillEllipse(Brushes.White, leftEyeX - pupilSize \ 4, eyeY - pupilSize \ 4, shineSize, shineSize)
        g.FillEllipse(Brushes.White, rightEyeX - pupilSize \ 4, eyeY - pupilSize \ 4, shineSize, shineSize)
        
        ' Draw mouth (wavy line)
        Dim mouthPath As New GraphicsPath()
        Dim mouthY As Integer = y + size \ 2
        mouthPath.AddCurve({
            New PointF(x + size \ 4, mouthY),
            New PointF(x + size \ 2, mouthY + 5),
            New PointF(x + size * 3 \ 4, mouthY)
        })
        g.DrawPath(New Pen(Color.FromArgb(100, 0, 0, 0), 2), mouthPath)
    End Sub

    Private Sub AnimateWaves(sender As Object, e As EventArgs)
        waveOffset += 0.1F
        If waveOffset > Math.PI * 2 Then waveOffset = 0
        pnlRiver.Invalidate()
    End Sub

    Private Sub AnimateBounce(sender As Object, e As EventArgs)
        bounceOffset = (bounceOffset + 1) Mod 20
        lblLeftPriests.Invalidate()
        lblLeftGhosts.Invalidate()
        lblRightPriests.Invalidate()
        lblRightGhosts.Invalidate()
        lblBoatPriests.Invalidate()
        lblBoatGhosts.Invalidate()
    End Sub

    Private Sub DrawBoat3D(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        
        ' Save the graphics state
        Dim state As GraphicsState = g.Save()
        
        ' Apply 3D transformation
        Dim centerX As Single = pnlBoat.Width / 2
        Dim centerY As Single = pnlBoat.Height / 2
        
        ' Translate to center, rotate, scale, translate back
        g.TranslateTransform(centerX, centerY)
        g.RotateTransform(boatRotation)
        g.ScaleTransform(boatScale, boatScale)
        g.TranslateTransform(-centerX, -centerY)
        
        ' Draw 3D boat shape
        Dim boatPath As New GraphicsPath()
        
        ' Boat hull (trapezoid for 3D effect)
        Dim hullPoints As Point() = {
            New Point(20, 120),
            New Point(130, 120),
            New Point(140, 140),
            New Point(10, 140)
        }
        boatPath.AddPolygon(hullPoints)
        
        ' Draw boat with gradient
        Dim boatBrush As New LinearGradientBrush(
            New Rectangle(0, 0, pnlBoat.Width, pnlBoat.Height),
            Color.SaddleBrown,
            Color.FromArgb(101, 67, 33),
            LinearGradientMode.Vertical)
        g.FillPath(boatBrush, boatPath)
        
        ' Draw boat outline for depth
        g.DrawPath(New Pen(Color.Black, 2), boatPath)
        
        ' Draw 3D deck
        Dim deckRect As New Rectangle(15, 110, 120, 15)
        Dim deckBrush As New LinearGradientBrush(deckRect, Color.Peru, Color.Chocolate, LinearGradientMode.Horizontal)
        g.FillRectangle(deckBrush, deckRect)
        g.DrawRectangle(New Pen(Color.Black, 1), deckRect)
        
        ' Draw sail mast
        Dim mastPen As New Pen(Color.SaddleBrown, 4)
        g.DrawLine(mastPen, 75, 30, 75, 110)
        
        ' Draw sail with 3D effect
        Dim sailPoints As Point() = {
            New Point(75, 35),
            New Point(120, 55),
            New Point(75, 75)
        }
        Dim sailPath As New GraphicsPath()
        sailPath.AddPolygon(sailPoints)
        
        Dim sailBrush As New LinearGradientBrush(
            New Rectangle(75, 35, 45, 40),
            Color.White,
            Color.LightGray,
            LinearGradientMode.Horizontal)
        g.FillPath(sailBrush, sailPath)
        g.DrawPath(New Pen(Color.Gray, 2), sailPath)
        
        ' Restore graphics state
        g.Restore(state)
    End Sub

    Private Sub Apply3DEffect(panel As Panel)
        ' Set double buffering for the panel to prevent flickering
        Dim panelType As Type = panel.GetType()
        Dim pi As System.Reflection.PropertyInfo = panelType.GetProperty("DoubleBuffered", 
            System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
        pi.SetValue(panel, True, Nothing)
        
        AddHandler panel.Paint, AddressOf Panel_Paint3D
    End Sub

    Private Sub Panel_Paint3D(sender As Object, e As PaintEventArgs)
        Dim panel As Panel = DirectCast(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        
        Dim rect As New Rectangle(0, 0, panel.Width - 1, panel.Height - 1)
        
        If panel Is pnlRiver Then
            ' Draw gradient for water depth
            Dim waterBrush As New LinearGradientBrush(rect,
                Color.FromArgb(95, 158, 160),
                Color.FromArgb(47, 79, 79),
                LinearGradientMode.Vertical)
            g.FillRectangle(waterBrush, rect)
            
            ' Draw animated waves
            For i As Integer = 0 To panel.Width Step 20
                Dim wave As Integer = CInt(Math.Sin(i * 0.1 + waveOffset) * 5)
                Dim wavePen As New Pen(Color.FromArgb(100, Color.White), 2)
                g.DrawLine(wavePen, i, CInt(panel.Height / 2 + wave), i + 15, CInt(panel.Height / 2 + wave))
            Next
            
            ' Draw reflections
            For i As Integer = 0 To 3
                Dim reflectY As Integer = 50 + i * 60
                Dim reflectPen As New Pen(Color.FromArgb(30, Color.White), 1)
                g.DrawLine(reflectPen, 10, reflectY, panel.Width - 10, reflectY)
            Next
            
        ElseIf panel Is pnlLeftBank OrElse panel Is pnlRightBank Then
            ' Cache the background so we don't redraw static elements every frame
            Static leftBankCache As Bitmap = Nothing
            Static rightBankCache As Bitmap = Nothing
            Static lastGrassOffset As Single = -1
            
            ' Determine which cache to use
            Dim useCache As Bitmap = Nothing
            If panel Is pnlLeftBank Then
                useCache = leftBankCache
            Else
                useCache = rightBankCache
            End If
            
            ' Only redraw if cache doesn't exist or grass animation has changed significantly
            If useCache Is Nothing OrElse Math.Abs(grassOffset - lastGrassOffset) > 0.3 Then
                ' Create new cache bitmap
                useCache = New Bitmap(panel.Width, panel.Height)
                Dim cacheGraphics As Graphics = Graphics.FromImage(useCache)
                cacheGraphics.SmoothingMode = SmoothingMode.AntiAlias
                
                ' Draw layered terrain background for depth
                
                ' Sky gradient at top
                Dim skyRect As New Rectangle(0, 0, panel.Width, 50)
                Dim skyBrush As New LinearGradientBrush(skyRect,
                    Color.FromArgb(135, 206, 235),
                    Color.FromArgb(176, 224, 230),
                    LinearGradientMode.Vertical)
                cacheGraphics.FillRectangle(skyBrush, skyRect)
                
                ' Draw mountains/hills in background
                DrawMountains(cacheGraphics, panel, 0, 40)
                
                ' Ground with layered gradient
                Dim groundRect As New Rectangle(0, 50, panel.Width, panel.Height - 50)
                Dim groundPath As New GraphicsPath()
                groundPath.AddRectangle(groundRect)
                
                Dim groundBrush As New PathGradientBrush(groundPath)
                If panel Is pnlLeftBank Then
                    groundBrush.CenterColor = Color.FromArgb(160, 140, 80)
                    groundBrush.SurroundColors = {Color.FromArgb(120, 100, 50)}
                Else
                    groundBrush.CenterColor = Color.FromArgb(100, 180, 100)
                    groundBrush.SurroundColors = {Color.FromArgb(60, 140, 60)}
                End If
                cacheGraphics.FillPath(groundBrush, groundPath)
                
                ' Draw grass blades
                DrawGrass(cacheGraphics, panel)
                
                ' Draw rocks for detail
                DrawRocks(cacheGraphics, panel)
                
                ' Draw trees
                DrawTrees(cacheGraphics, panel)
                
                cacheGraphics.Dispose()
                
                ' Update cache
                If panel Is pnlLeftBank Then
                    leftBankCache = useCache
                Else
                    rightBankCache = useCache
                End If
                
                lastGrassOffset = grassOffset
            End If
            
            ' Draw the cached background
            If useCache IsNot Nothing Then
                g.DrawImage(useCache, 0, 0)
            End If
            
            ' Draw 3D border
            ControlPaint.DrawBorder3D(g, rect, Border3DStyle.Sunken)
            
        Else
            ' Draw gradient background with 3D lighting
            Dim lightColor As Color = ControlPaint.Light(panel.BackColor, 0.3)
            Dim darkColor As Color = ControlPaint.Dark(panel.BackColor, 0.15)
            
            Dim gradientBrush As New LinearGradientBrush(rect, lightColor, darkColor, LinearGradientMode.ForwardDiagonal)
            g.FillRectangle(gradientBrush, rect)
        End If
        
        ' Add highlight for extra depth
        Dim highlightPen As New Pen(Color.FromArgb(80, Color.White), 2)
        g.DrawLine(highlightPen, 5, 5, panel.Width - 5, 5)
        g.DrawLine(highlightPen, 5, 5, 5, panel.Height - 5)
    End Sub

    Private Sub DrawMountains(g As Graphics, panel As Panel, yOffset As Integer, height As Integer)
        ' Draw distant mountains for depth
        Dim mountainPath As New GraphicsPath()
        Dim points As New List(Of Point)
        
        For i As Integer = 0 To 5
            points.Add(New Point(i * 40 - 20, yOffset + height))
            points.Add(New Point(i * 40 + 20, yOffset + height - 30))
        Next
        points.Add(New Point(panel.Width, yOffset + height))
        points.Add(New Point(0, yOffset + height))
        
        mountainPath.AddPolygon(points.ToArray())
        
        Dim mountainBrush As New LinearGradientBrush(
            New Rectangle(0, yOffset, panel.Width, height),
            Color.FromArgb(100, 100, 120),
            Color.FromArgb(60, 60, 80),
            LinearGradientMode.Vertical)
        g.FillPath(mountainBrush, mountainPath)
    End Sub

    Private Sub DrawGrass(g As Graphics, panel As Panel)
        ' Draw animated grass blades
        Dim random As New Random(42) ' Fixed seed for consistent positions
        
        For i As Integer = 0 To 30
            Dim x As Integer = random.Next(5, panel.Width - 5)
            Dim y As Integer = random.Next(80, panel.Height - 30)
            Dim sway As Single = CSng(Math.Sin(grassOffset + i * 0.5) * 2)
            
            Dim grassColor As Color
            If panel Is pnlLeftBank Then
                grassColor = Color.FromArgb(139, 119, 58)
            Else
                grassColor = Color.FromArgb(34, 139, 34)
            End If
            
            Dim grassPen As New Pen(grassColor, 2)
            g.DrawLine(grassPen, x, y + 8, x + sway, y)
        Next
    End Sub

    Private Sub DrawRocks(g As Graphics, panel As Panel)
        ' Draw 3D rocks
        Dim rockPositions As Point() = {
            New Point(20, 120),
            New Point(60, 180),
            New Point(140, 150),
            New Point(170, 200)
        }
        
        For Each pos In rockPositions
            ' Rock body
            Dim rockPath As New GraphicsPath()
            Dim rockRect As New Rectangle(pos.X, pos.Y, 25, 20)
            rockPath.AddEllipse(rockRect)
            
            Dim rockBrush As New PathGradientBrush(rockPath)
            rockBrush.CenterColor = Color.FromArgb(140, 140, 140)
            rockBrush.SurroundColors = {Color.FromArgb(80, 80, 80)}
            g.FillPath(rockBrush, rockPath)
            
            ' Rock highlight
            Dim highlightRect As New Rectangle(pos.X + 5, pos.Y + 3, 8, 6)
            Dim highlightBrush As New LinearGradientBrush(highlightRect,
                Color.FromArgb(100, Color.White),
                Color.FromArgb(0, Color.White),
                LinearGradientMode.ForwardDiagonal)
            g.FillEllipse(highlightBrush, highlightRect)
        Next
    End Sub

    Private Sub DrawTrees(g As Graphics, panel As Panel)
        ' Draw simple trees for scenery
        Dim treePositions As Point() = {
            New Point(30, 70),
            New Point(160, 65)
        }
        
        For Each pos In treePositions
            ' Tree trunk
            Dim trunkRect As New Rectangle(pos.X - 5, pos.Y, 10, 35)
            Dim trunkBrush As New LinearGradientBrush(trunkRect,
                Color.FromArgb(101, 67, 33),
                Color.FromArgb(70, 47, 23),
                LinearGradientMode.Horizontal)
            g.FillRectangle(trunkBrush, trunkRect)
            
            ' Tree foliage (3 circles)
            Dim foliageColor As Color
            If panel Is pnlLeftBank Then
                foliageColor = Color.FromArgb(107, 142, 35)
            Else
                foliageColor = Color.FromArgb(34, 139, 34)
            End If
            
            For i As Integer = 0 To 2
                Dim foliageRect As New Rectangle(pos.X - 15 + i * 10, pos.Y - 25 + i * 8, 30, 30)
                Dim foliagePath As New GraphicsPath()
                foliagePath.AddEllipse(foliageRect)
                
                Dim foliageBrush As New PathGradientBrush(foliagePath)
                foliageBrush.CenterColor = ControlPaint.Light(foliageColor, 0.2)
                foliageBrush.SurroundColors = {ControlPaint.Dark(foliageColor, 0.2)}
                g.FillPath(foliageBrush, foliagePath)
            Next
        Next
    End Sub

    Private Sub SetupButton3D(btn As Button)
        ' Make buttons more 3D
        AddHandler btn.Paint, AddressOf Button_Paint3D
        AddHandler btn.MouseEnter, AddressOf Button_MouseEnter
        AddHandler btn.MouseLeave, AddressOf Button_MouseLeave
        AddHandler btn.MouseDown, AddressOf Button_MouseDown
        AddHandler btn.MouseUp, AddressOf Button_MouseUp
    End Sub

    Private Sub Button_Paint3D(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        
        Dim rect As New Rectangle(0, 0, btn.Width, btn.Height)
        
        ' Create 3D gradient background
        Dim gradientBrush As New LinearGradientBrush(rect,
            ControlPaint.Light(btn.BackColor, 0.4),
            ControlPaint.Dark(btn.BackColor, 0.2),
            LinearGradientMode.Vertical)
        g.FillRectangle(gradientBrush, rect)
        
        ' Add shine effect
        Dim shinePath As New GraphicsPath()
        shinePath.AddEllipse(New Rectangle(5, 5, btn.Width - 10, btn.Height / 2))
        Dim shineBrush As New LinearGradientBrush(
            New Rectangle(0, 0, btn.Width, btn.Height / 2),
            Color.FromArgb(80, Color.White),
            Color.FromArgb(0, Color.White),
            LinearGradientMode.Vertical)
        g.FillPath(shineBrush, shinePath)
        
        ' Draw text with shadow for depth
        Dim sf As New StringFormat()
        sf.Alignment = StringAlignment.Center
        sf.LineAlignment = StringAlignment.Center
        
        ' Shadow
        g.DrawString(btn.Text, btn.Font, New SolidBrush(Color.FromArgb(100, Color.Black)), 
            New Rectangle(2, 2, btn.Width, btn.Height), sf)
        ' Text
        g.DrawString(btn.Text, btn.Font, New SolidBrush(btn.ForeColor), rect, sf)
        
        ' Draw 3D border
        ControlPaint.DrawBorder3D(g, rect, Border3DStyle.Raised)
    End Sub

    Private Sub Button_MouseEnter(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.BackColor = ControlPaint.Light(btn.BackColor, 0.15)
        btn.Cursor = Cursors.Hand
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.BackColor = ControlPaint.Dark(btn.BackColor, 0.15)
        btn.Cursor = Cursors.Default
    End Sub

    Private Sub Button_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.BackColor = ControlPaint.Dark(btn.BackColor, 0.2)
    End Sub

    Private Sub Button_MouseUp(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.BackColor = ControlPaint.Light(btn.BackColor, 0.2)
    End Sub

    Private Sub ResetGame()
        ' Reset all counters
        priestsLeft = 3
        ghostsLeft = 3
        priestsRight = 0
        ghostsRight = 0
        priestsBoat = 0
        ghostsBoat = 0
        boatOnLeft = True
        moveCount = 0
        boatRotation = 0
        boatScale = 1.0F
        
        ' Reset lives and timer
        lives = 3
        timeRemaining = 300
        gameActive = True
        
        ' Start game timer
        gameTimer.Start()
        
        ' Enable controls
        EnableControls()

        ' Update display
        UpdateDisplay()
        UpdateTimerDisplay()
        UpdateLivesDisplay()
        lblTimer.ForeColor = Color.DarkGreen
        lblMoveCount.Text = "Moves: 0" & If(bestScore < Integer.MaxValue, " | Best: " & bestScore, "")
        lblStatus.Text = "🎮 Game started! You have 5 minutes and 3 lives. Good luck!"
        lblStatus.ForeColor = Color.Blue
    End Sub

    Private Sub UpdateDisplay()
        ' Trigger repaints for all character labels
        lblLeftPriests.Invalidate()
        lblLeftGhosts.Invalidate()
        lblRightPriests.Invalidate()
        lblRightGhosts.Invalidate()
        lblBoatPriests.Invalidate()
        lblBoatGhosts.Invalidate()
        
        ' Update move counter
        lblMoveCount.Text = "Moves: " & moveCount & If(bestScore < Integer.MaxValue, " | Best: " & bestScore, "")

        ' Move boat and shadow visually with 3D perspective
        If boatOnLeft Then
            pnlBoat.Location = New Point(340, 230)
            pnlBoatShadow.Location = New Point(345, 410)
            pnlBoat.BackColor = Color.Transparent
            boatScale = 1.0F
        Else
            pnlBoat.Location = New Point(550, 230)
            pnlBoatShadow.Location = New Point(555, 410)
            pnlBoat.BackColor = Color.Transparent
            boatScale = 0.95F
        End If
        
        pnlBoat.Invalidate()
        
        ' Update lives and timer display
        lblLives.Text = "Lives: " & lives
        lblTimer.Text = "Time: " & (timeRemaining \ 60).ToString("D2") & ":" & (timeRemaining Mod 60).ToString("D2")
    End Sub

    Private Sub AnimateBoat(sender As Object, e As EventArgs)
        If Not isAnimating Then Return

        boatAnimationStep += 1
        Dim startX As Integer = If(boatOnLeft, 550, 340)
        Dim endX As Integer = If(boatOnLeft, 340, 550)
        Dim totalSteps As Integer = 40
        
        If boatAnimationStep <= totalSteps Then
            ' Calculate position
            Dim progress As Double = boatAnimationStep / totalSteps
            Dim easedProgress As Double = EaseInOutCubic(progress)
            
            Dim currentX As Integer = startX + CInt((endX - startX) * easedProgress)
            Dim waveOffset As Integer = CInt(Math.Sin(progress * Math.PI * 6) * 12)
            
            ' 3D rotation effect
            boatRotation = CSng(Math.Sin(progress * Math.PI * 2) * 8)
            
            ' 3D scale effect (perspective)
            Dim midPoint As Double = 0.5
            Dim distanceFromMid As Double = Math.Abs(progress - midPoint)
            boatScale = 1.0F + CSng((1 - distanceFromMid * 2) * 0.15)
            
            ' Move boat with wave and 3D effects
            pnlBoat.Location = New Point(currentX, 230 + waveOffset)
            pnlBoatShadow.Location = New Point(currentX + 5, 410)
            
            ' Update boat shadow size with perspective
            Dim shadowWidth As Integer = CInt(170 * boatScale)
            pnlBoatShadow.Size = New Size(shadowWidth, 10)
            
            pnlBoat.Invalidate()
            lblBoatPriests.Invalidate()
            lblBoatGhosts.Invalidate()
        Else
            ' Animation complete
            animationTimer.Stop()
            isAnimating = False
            boatAnimationStep = 0
            boatRotation = 0
            boatScale = If(boatOnLeft, 1.0F, 0.95F)
            
            ' Store the passengers that were on boat before unloading
            Dim tempPriests As Integer = priestsBoat
            Dim tempGhosts As Integer = ghostsBoat
            
            ' Unload passengers
            If boatOnLeft Then
                priestsLeft += priestsBoat
                ghostsLeft += ghostsBoat
            Else
                priestsRight += priestsBoat
                ghostsRight += ghostsBoat
            End If

            priestsBoat = 0
            ghostsBoat = 0
            
            UpdateDisplay()
            
            ' Check game state AFTER unloading
            If CheckLoseCondition() Then
                lblStatus.Text = "❌ Invalid state! Ghosts outnumber priests! Lost a life! ❌"
                lblStatus.ForeColor = Color.Red
                
                ' Undo the move - put passengers back on boat
                If boatOnLeft Then
                    priestsLeft -= tempPriests
                    ghostsLeft -= tempGhosts
                Else
                    priestsRight -= tempPriests
                    ghostsRight -= tempGhosts
                End If
                
                ' Put them back on boat
                priestsBoat = tempPriests
                ghostsBoat = tempGhosts
                
                ' Move boat back to where it came from
                boatOnLeft = Not boatOnLeft
                moveCount -= 1  ' Don't count this as a valid move
                
                UpdateDisplay()
                LoseLife()
                
            ElseIf CheckWinCondition() Then
                gameTimer.Stop()
                gameActive = False
                lblStatus.Text = "🎉 CONGRATULATIONS! You won in " & moveCount & " moves! 🎉"
                lblStatus.ForeColor = Color.DarkGreen
                If moveCount < bestScore Then
                    bestScore = moveCount
                End If
                Dim timeUsed As Integer = 300 - timeRemaining
                Dim timeMinutes As Integer = timeUsed \ 60
                Dim timeSeconds As Integer = timeUsed Mod 60
                MessageBox.Show("Congratulations! You successfully transported everyone across the river!" & vbCrLf & vbCrLf & 
                    "📊 Stats:" & vbCrLf & 
                    "🚢 Moves: " & moveCount & vbCrLf & 
                    "⏱️ Time: " & timeMinutes & ":" & timeSeconds.ToString("D2") & vbCrLf & 
                    "❤️ Lives remaining: " & lives & vbCrLf & vbCrLf & 
                    "🏆 " & If(moveCount = 11, "PERFECT! You found the optimal solution!", "Optimal solution is 11 moves."), 
                    "Victory! 🎉", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DisableControls()
            Else
                lblStatus.Text = "✅ Boat arrived! (Move #" & moveCount & ") Load passengers or sail back."
                lblStatus.ForeColor = Color.Blue
            End If
        End If
    End Sub

    Private Function EaseInOutCubic(t As Double) As Double
        ' Smooth easing function for natural motion
        If t < 0.5 Then
            Return 4 * t * t * t
        Else
            Return 1 - Math.Pow(-2 * t + 2, 3) / 2
        End If
    End Function

    Private Sub btnAddPriest_Click(sender As Object, e As EventArgs) Handles btnAddPriest.Click
        If isAnimating OrElse Not gameActive Then Return
        
        ' Check if boat is full
        If priestsBoat + ghostsBoat >= 2 Then
            lblStatus.Text = "⚠️ Boat is full! (Max 2 people)"
            lblStatus.ForeColor = Color.Red
            Return
        End If

        ' Add priest from current bank to boat
        If boatOnLeft Then
            If priestsLeft > 0 Then
                priestsLeft -= 1
                priestsBoat += 1
                UpdateDisplay()
                lblStatus.Text = "✅ Priest added to boat. (Capacity: " & (priestsBoat + ghostsBoat) & "/2)"
                lblStatus.ForeColor = Color.Green
            Else
                lblStatus.Text = "❌ No priests on this side!"
                lblStatus.ForeColor = Color.Red
            End If
        Else
            If priestsRight > 0 Then
                priestsRight -= 1
                priestsBoat += 1
                UpdateDisplay()
                lblStatus.Text = "✅ Priest added to boat. (Capacity: " & (priestsBoat + ghostsBoat) & "/2)"
                lblStatus.ForeColor = Color.Green
            Else
                lblStatus.Text = "❌ No priests on this side!"
                lblStatus.ForeColor = Color.Red
            End If
        End If
    End Sub

    Private Sub btnAddGhost_Click(sender As Object, e As EventArgs) Handles btnAddGhost.Click
        If isAnimating OrElse Not gameActive Then Return
        
        ' Check if boat is full
        If priestsBoat + ghostsBoat >= 2 Then
            lblStatus.Text = "⚠️ Boat is full! (Max 2 people)"
            lblStatus.ForeColor = Color.Red
            Return
        End If

        ' Add ghost from current bank to boat
        If boatOnLeft Then
            If ghostsLeft > 0 Then
                ghostsLeft -= 1
                ghostsBoat += 1
                UpdateDisplay()
                lblStatus.Text = "✅ Ghost added to boat. (Capacity: " & (priestsBoat + ghostsBoat) & "/2)"
                lblStatus.ForeColor = Color.Green
            Else
                lblStatus.Text = "❌ No ghosts on this side!"
                lblStatus.ForeColor = Color.Red
            End If
        Else
            If ghostsRight > 0 Then
                ghostsRight -= 1
                ghostsBoat += 1
                UpdateDisplay()
                lblStatus.Text = "✅ Ghost added to boat. (Capacity: " & (priestsBoat + ghostsBoat) & "/2)"
                lblStatus.ForeColor = Color.Green
            Else
                lblStatus.Text = "❌ No ghosts on this side!"
                lblStatus.ForeColor = Color.Red
            End If
        End If
    End Sub

    Private Sub btnRemovePriest_Click(sender As Object, e As EventArgs) Handles btnRemovePriest.Click
        If isAnimating OrElse Not gameActive Then Return
        
        ' Remove priest from boat back to current bank
        If priestsBoat > 0 Then
            priestsBoat -= 1
            If boatOnLeft Then
                priestsLeft += 1
            Else
                priestsRight += 1
            End If
            UpdateDisplay()
            lblStatus.Text = "↩️ Priest removed from boat."
            lblStatus.ForeColor = Color.Blue
        Else
            lblStatus.Text = "❌ No priests in the boat!"
            lblStatus.ForeColor = Color.Red
        End If
    End Sub

    Private Sub btnRemoveGhost_Click(sender As Object, e As EventArgs) Handles btnRemoveGhost.Click
        If isAnimating OrElse Not gameActive Then Return
        
        ' Remove ghost from boat back to current bank
        If ghostsBoat > 0 Then
            ghostsBoat -= 1
            If boatOnLeft Then
                ghostsLeft += 1
            Else
                ghostsRight += 1
            End If
            UpdateDisplay()
            lblStatus.Text = "↩️ Ghost removed from boat."
            lblStatus.ForeColor = Color.Blue
        Else
            lblStatus.Text = "❌ No ghosts in the boat!"
            lblStatus.ForeColor = Color.Red
        End If
    End Sub

    Private Sub btnSail_Click(sender As Object, e As EventArgs) Handles btnSail.Click
        If isAnimating OrElse Not gameActive Then Return
        
        ' Check if boat has at least one person
        If priestsBoat + ghostsBoat = 0 Then
            lblStatus.Text = "⚠️ Boat is empty! Add at least 1 person."
            lblStatus.ForeColor = Color.Red
            Return
        End If

        ' Move boat to other side with animation
        boatOnLeft = Not boatOnLeft
        moveCount += 1
        
        lblStatus.Text = "⛵ Sailing across the river..."
        lblStatus.ForeColor = Color.DodgerBlue
        
        isAnimating = True
        boatAnimationStep = 0
        animationTimer.Start()
    End Sub

    Private Function CheckWinCondition() As Boolean
        ' Win if all priests and ghosts are on the right bank
        Return priestsRight = 3 AndAlso ghostsRight = 3
    End Function

    Private Function CheckLoseCondition() As Boolean
        ' Check left bank - ghosts outnumber priests (but only if there ARE priests)
        If priestsLeft > 0 AndAlso ghostsLeft > priestsLeft Then
            Return True
        End If

        ' Check right bank - ghosts outnumber priests (but only if there ARE priests)
        If priestsRight > 0 AndAlso ghostsRight > priestsRight Then
            Return True
        End If

        Return False
    End Function
    
    Private Function CheckInvalidState(priests As Integer, ghosts As Integer, side As String) As Boolean
        ' Returns true if this state is invalid
        ' Invalid: ghosts outnumber priests, BUT ONLY if there are priests present
        If priests > 0 AndAlso ghosts > priests Then
            Return True
        End If
        Return False
    End Function

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If isAnimating Then
            animationTimer.Stop()
            isAnimating = False
        End If
        ResetGame()
    End Sub

    Private Sub GameTimer_Tick(sender As Object, e As EventArgs)
        If Not gameActive Then Return
        
        timeRemaining -= 1
        UpdateTimerDisplay()
        
        If timeRemaining <= 0 Then
            gameTimer.Stop()
            gameActive = False
            lblStatus.Text = "⏰ TIME'S UP! You ran out of time!"
            lblStatus.ForeColor = Color.Red
            MessageBox.Show("Time's up! You didn't complete the puzzle in 5 minutes." & vbCrLf & vbCrLf & 
                "💡 Hint: The optimal solution is 11 moves." & vbCrLf & 
                "Click NEW GAME to try again!", 
                "Time's Up! ⏰", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            DisableControls()
        ElseIf timeRemaining <= 30 Then
            ' Warning when time is running out
            lblTimer.ForeColor = Color.Red
        ElseIf timeRemaining <= 60 Then
            lblTimer.ForeColor = Color.OrangeRed
        End If
    End Sub
    
    Private Sub UpdateTimerDisplay()
        Dim minutes As Integer = timeRemaining \ 60
        Dim seconds As Integer = timeRemaining Mod 60
        lblTimer.Text = String.Format("⏱️ {0}:{1:D2}", minutes, seconds)
    End Sub
    
    Private Sub UpdateLivesDisplay()
        Dim heartsText As String = ""
        For i As Integer = 1 To lives
            heartsText &= "❤️ "
        Next
        For i As Integer = 1 To (3 - lives)
            heartsText &= "🖤 "
        Next
        lblLives.Text = "Lives: " & heartsText.Trim()
    End Sub
    
    Private Sub LoseLife()
        lives -= 1
        UpdateLivesDisplay()
        
        If lives <= 0 Then
            gameTimer.Stop()
            gameActive = False
            lblStatus.Text = "💀 GAME OVER! You lost all your lives!"
            lblStatus.ForeColor = Color.DarkRed
            MessageBox.Show("Game Over! You lost all 3 lives." & vbCrLf & vbCrLf & 
                "Remember: Plan your moves carefully to avoid invalid states!" & vbCrLf & 
                "Click NEW GAME to try again!", 
                "Game Over 💀", MessageBoxButtons.OK, MessageBoxIcon.Error)
            DisableControls()
        Else
            MessageBox.Show("You lost a life! " & lives & " life" & If(lives > 1, "s", "") & " remaining." & vbCrLf & vbCrLf & 
                "Be careful - ghosts cannot outnumber priests on either side!", 
                "Life Lost! 💔", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    
    Private Sub DisableControls()
        btnAddPriest.Enabled = False
        btnAddGhost.Enabled = False
        btnRemovePriest.Enabled = False
        btnRemoveGhost.Enabled = False
        btnSail.Enabled = False
    End Sub
    
    Private Sub EnableControls()
        btnAddPriest.Enabled = True
        btnAddGhost.Enabled = True
        btnRemovePriest.Enabled = True
        btnRemoveGhost.Enabled = True
        btnSail.Enabled = True
    End Sub
End Class
