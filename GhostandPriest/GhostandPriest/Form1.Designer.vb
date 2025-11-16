<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlLeftBank = New System.Windows.Forms.Panel()
        Me.lblLeftPriests = New System.Windows.Forms.Label()
        Me.lblLeftGhosts = New System.Windows.Forms.Label()
        Me.pnlRightBank = New System.Windows.Forms.Panel()
        Me.lblRightPriests = New System.Windows.Forms.Label()
        Me.lblRightGhosts = New System.Windows.Forms.Label()
        Me.pnlBoat = New System.Windows.Forms.Panel()
        Me.lblBoatPriests = New System.Windows.Forms.Label()
        Me.lblBoatGhosts = New System.Windows.Forms.Label()
        Me.btnAddPriest = New System.Windows.Forms.Button()
        Me.btnAddGhost = New System.Windows.Forms.Button()
        Me.btnRemovePriest = New System.Windows.Forms.Button()
        Me.btnRemoveGhost = New System.Windows.Forms.Button()
        Me.btnSail = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblInstructions = New System.Windows.Forms.Label()
        Me.lblLeftBank = New System.Windows.Forms.Label()
        Me.lblRightBank = New System.Windows.Forms.Label()
        Me.pnlRiver = New System.Windows.Forms.Panel()
        Me.pnlLeftShadow = New System.Windows.Forms.Panel()
        Me.pnlRightShadow = New System.Windows.Forms.Panel()
        Me.pnlBoatShadow = New System.Windows.Forms.Panel()
        Me.pnlControls = New System.Windows.Forms.Panel()
        Me.lblMoveCount = New System.Windows.Forms.Label()
        Me.lblTimer = New System.Windows.Forms.Label()
        Me.lblLives = New System.Windows.Forms.Label()
        Me.pnlLeftBank.SuspendLayout()
        Me.pnlRightBank.SuspendLayout()
        Me.pnlBoat.SuspendLayout()
        Me.pnlControls.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Arial Black", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 25, 112)
        Me.lblTitle.Location = New System.Drawing.Point(180, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(640, 52)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "🙏 3 Priests and 3 Ghosts 👻"
        '
        'lblTimer
        '
        Me.lblTimer.AutoSize = False
        Me.lblTimer.BackColor = System.Drawing.Color.FromArgb(255, 250, 205)
        Me.lblTimer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTimer.Font = New System.Drawing.Font("Arial Black", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTimer.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblTimer.Location = New System.Drawing.Point(20, 80)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(200, 70)
        Me.lblTimer.TabIndex = 21
        Me.lblTimer.Text = "⏱️ 5:00"
        Me.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblLives
        '
        Me.lblLives.AutoSize = False
        Me.lblLives.BackColor = System.Drawing.Color.FromArgb(255, 240, 240)
        Me.lblLives.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblLives.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLives.ForeColor = System.Drawing.Color.Red
        Me.lblLives.Location = New System.Drawing.Point(230, 80)
        Me.lblLives.Name = "lblLives"
        Me.lblLives.Size = New System.Drawing.Size(200, 70)
        Me.lblLives.TabIndex = 22
        Me.lblLives.Text = "Lives: ❤️ ❤️ ❤️"
        Me.lblLives.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblInstructions
        '
        Me.lblInstructions.AutoSize = False
        Me.lblInstructions.BackColor = System.Drawing.Color.FromArgb(240, 248, 255)
        Me.lblInstructions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblInstructions.Font = New System.Drawing.Font("Arial", 10.0!)
        Me.lblInstructions.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblInstructions.Location = New System.Drawing.Point(440, 80)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Padding = New System.Windows.Forms.Padding(10, 5, 10, 5)
        Me.lblInstructions.Size = New System.Drawing.Size(540, 70)
        Me.lblInstructions.TabIndex = 1
        Me.lblInstructions.Text = "🎯 Goal: Get all 3 priests and 3 ghosts across in 5 minutes!" & vbCrLf &
                                    "⚠️ Rules: Boat holds max 2 people. Ghosts can't outnumber priests." & vbCrLf &
                                    "❤️ You have 3 lives. Lose a life if you sail into an invalid state!"
        '
        'pnlRiver
        '
        Me.pnlRiver.BackColor = System.Drawing.Color.CadetBlue
        Me.pnlRiver.Location = New System.Drawing.Point(280, 170)
        Me.pnlRiver.Name = "pnlRiver"
        Me.pnlRiver.Size = New System.Drawing.Size(440, 320)
        Me.pnlRiver.TabIndex = 14
        '
        'pnlLeftShadow
        '
        Me.pnlLeftShadow.BackColor = System.Drawing.Color.FromArgb(50, 0, 0, 0)
        Me.pnlLeftShadow.Location = New System.Drawing.Point(25, 495)
        Me.pnlLeftShadow.Name = "pnlLeftShadow"
        Me.pnlLeftShadow.Size = New System.Drawing.Size(240, 10)
        Me.pnlLeftShadow.TabIndex = 15
        '
        'pnlLeftBank
        '
        Me.pnlLeftBank.BackColor = System.Drawing.Color.SandyBrown
        Me.pnlLeftBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlLeftBank.Controls.Add(Me.lblLeftPriests)
        Me.pnlLeftBank.Controls.Add(Me.lblLeftGhosts)
        Me.pnlLeftBank.Location = New System.Drawing.Point(20, 170)
        Me.pnlLeftBank.Name = "pnlLeftBank"
        Me.pnlLeftBank.Size = New System.Drawing.Size(240, 320)
        Me.pnlLeftBank.TabIndex = 2
        '
        'lblLeftBank
        '
        Me.lblLeftBank.AutoSize = True
        Me.lblLeftBank.BackColor = System.Drawing.Color.Transparent
        Me.lblLeftBank.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeftBank.ForeColor = System.Drawing.Color.SaddleBrown
        Me.lblLeftBank.Location = New System.Drawing.Point(60, 155)
        Me.lblLeftBank.Name = "lblLeftBank"
        Me.lblLeftBank.Size = New System.Drawing.Size(140, 22)
        Me.lblLeftBank.TabIndex = 3
        Me.lblLeftBank.Text = "🏔️ Left Bank"
        '
        'lblLeftPriests
        '
        Me.lblLeftPriests.BackColor = System.Drawing.Color.Transparent
        Me.lblLeftPriests.Location = New System.Drawing.Point(5, 60)
        Me.lblLeftPriests.Name = "lblLeftPriests"
        Me.lblLeftPriests.Size = New System.Drawing.Size(230, 70)
        Me.lblLeftPriests.TabIndex = 0
        Me.lblLeftPriests.Text = ""
        '
        'lblLeftGhosts
        '
        Me.lblLeftGhosts.BackColor = System.Drawing.Color.Transparent
        Me.lblLeftGhosts.Location = New System.Drawing.Point(5, 150)
        Me.lblLeftGhosts.Name = "lblLeftGhosts"
        Me.lblLeftGhosts.Size = New System.Drawing.Size(230, 70)
        Me.lblLeftGhosts.TabIndex = 1
        Me.lblLeftGhosts.Text = ""
        '
        'pnlRightShadow
        '
        Me.pnlRightShadow.BackColor = System.Drawing.Color.FromArgb(50, 0, 0, 0)
        Me.pnlRightShadow.Location = New System.Drawing.Point(745, 495)
        Me.pnlRightShadow.Name = "pnlRightShadow"
        Me.pnlRightShadow.Size = New System.Drawing.Size(240, 10)
        Me.pnlRightShadow.TabIndex = 16
        '
        'pnlRightBank
        '
        Me.pnlRightBank.BackColor = System.Drawing.Color.LightGreen
        Me.pnlRightBank.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlRightBank.Controls.Add(Me.lblRightPriests)
        Me.pnlRightBank.Controls.Add(Me.lblRightGhosts)
        Me.pnlRightBank.Location = New System.Drawing.Point(740, 170)
        Me.pnlRightBank.Name = "pnlRightBank"
        Me.pnlRightBank.Size = New System.Drawing.Size(240, 320)
        Me.pnlRightBank.TabIndex = 4
        '
        'lblRightBank
        '
        Me.lblRightBank.AutoSize = True
        Me.lblRightBank.BackColor = System.Drawing.Color.Transparent
        Me.lblRightBank.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblRightBank.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblRightBank.Location = New System.Drawing.Point(800, 155)
        Me.lblRightBank.Name = "lblRightBank"
        Me.lblRightBank.Size = New System.Drawing.Size(160, 22)
        Me.lblRightBank.TabIndex = 5
        Me.lblRightBank.Text = "🏝️ Right Bank"
        '
        'lblRightPriests
        '
        Me.lblRightPriests.BackColor = System.Drawing.Color.Transparent
        Me.lblRightPriests.Location = New System.Drawing.Point(5, 60)
        Me.lblRightPriests.Name = "lblRightPriests"
        Me.lblRightPriests.Size = New System.Drawing.Size(230, 70)
        Me.lblRightPriests.TabIndex = 0
        Me.lblRightPriests.Text = ""
        '
        'lblRightGhosts
        '
        Me.lblRightGhosts.BackColor = System.Drawing.Color.Transparent
        Me.lblRightGhosts.Location = New System.Drawing.Point(5, 150)
        Me.lblRightGhosts.Name = "lblRightGhosts"
        Me.lblRightGhosts.Size = New System.Drawing.Size(230, 70)
        Me.lblRightGhosts.TabIndex = 1
        Me.lblRightGhosts.Text = ""
        '
        'pnlBoatShadow
        '
        Me.pnlBoatShadow.BackColor = System.Drawing.Color.FromArgb(80, 0, 0, 0)
        Me.pnlBoatShadow.Location = New System.Drawing.Point(345, 410)
        Me.pnlBoatShadow.Name = "pnlBoatShadow"
        Me.pnlBoatShadow.Size = New System.Drawing.Size(170, 10)
        Me.pnlBoatShadow.TabIndex = 17
        '
        'pnlBoat
        '
        Me.pnlBoat.BackColor = System.Drawing.Color.SaddleBrown
        Me.pnlBoat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBoat.Controls.Add(Me.lblBoatPriests)
        Me.pnlBoat.Controls.Add(Me.lblBoatGhosts)
        Me.pnlBoat.Location = New System.Drawing.Point(340, 230)
        Me.pnlBoat.Name = "pnlBoat"
        Me.pnlBoat.Size = New System.Drawing.Size(170, 175)
        Me.pnlBoat.TabIndex = 6
        '
        'lblBoatPriests
        '
        Me.lblBoatPriests.BackColor = System.Drawing.Color.Transparent
        Me.lblBoatPriests.Location = New System.Drawing.Point(5, 20)
        Me.lblBoatPriests.Name = "lblBoatPriests"
        Me.lblBoatPriests.Size = New System.Drawing.Size(160, 60)
        Me.lblBoatPriests.TabIndex = 0
        Me.lblBoatPriests.Text = ""
        '
        'lblBoatGhosts
        '
        Me.lblBoatGhosts.BackColor = System.Drawing.Color.Transparent
        Me.lblBoatGhosts.Location = New System.Drawing.Point(5, 90)
        Me.lblBoatGhosts.Name = "lblBoatGhosts"
        Me.lblBoatGhosts.Size = New System.Drawing.Size(160, 60)
        Me.lblBoatGhosts.TabIndex = 1
        Me.lblBoatGhosts.Text = ""
        '
        'pnlControls
        '
        Me.pnlControls.BackColor = System.Drawing.Color.FromArgb(230, 240, 250)
        Me.pnlControls.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlControls.Controls.Add(Me.btnAddPriest)
        Me.pnlControls.Controls.Add(Me.btnAddGhost)
        Me.pnlControls.Controls.Add(Me.btnRemovePriest)
        Me.pnlControls.Controls.Add(Me.btnRemoveGhost)
        Me.pnlControls.Controls.Add(Me.btnSail)
        Me.pnlControls.Controls.Add(Me.btnReset)
        Me.pnlControls.Controls.Add(Me.lblMoveCount)
        Me.pnlControls.Location = New System.Drawing.Point(20, 510)
        Me.pnlControls.Name = "pnlControls"
        Me.pnlControls.Size = New System.Drawing.Size(960, 100)
        Me.pnlControls.TabIndex = 18
        '
        'btnAddPriest
        '
        Me.btnAddPriest.BackColor = System.Drawing.Color.Gold
        Me.btnAddPriest.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAddPriest.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddPriest.ForeColor = System.Drawing.Color.DarkRed
        Me.btnAddPriest.Location = New System.Drawing.Point(20, 15)
        Me.btnAddPriest.Name = "btnAddPriest"
        Me.btnAddPriest.Size = New System.Drawing.Size(130, 70)
        Me.btnAddPriest.TabIndex = 7
        Me.btnAddPriest.Text = "➕ Add" & vbCrLf & "Priest 🙏"
        Me.btnAddPriest.UseVisualStyleBackColor = False
        '
        'btnAddGhost
        '
        Me.btnAddGhost.BackColor = System.Drawing.Color.MediumPurple
        Me.btnAddGhost.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAddGhost.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddGhost.ForeColor = System.Drawing.Color.White
        Me.btnAddGhost.Location = New System.Drawing.Point(160, 15)
        Me.btnAddGhost.Name = "btnAddGhost"
        Me.btnAddGhost.Size = New System.Drawing.Size(130, 70)
        Me.btnAddGhost.TabIndex = 8
        Me.btnAddGhost.Text = "➕ Add" & vbCrLf & "Ghost 👻"
        Me.btnAddGhost.UseVisualStyleBackColor = False
        '
        'btnRemovePriest
        '
        Me.btnRemovePriest.BackColor = System.Drawing.Color.Coral
        Me.btnRemovePriest.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnRemovePriest.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnRemovePriest.ForeColor = System.Drawing.Color.DarkRed
        Me.btnRemovePriest.Location = New System.Drawing.Point(300, 15)
        Me.btnRemovePriest.Name = "btnRemovePriest"
        Me.btnRemovePriest.Size = New System.Drawing.Size(110, 70)
        Me.btnRemovePriest.TabIndex = 9
        Me.btnRemovePriest.Text = "➖" & vbCrLf & "Priest 🙏"
        Me.btnRemovePriest.UseVisualStyleBackColor = False
        '
        'btnRemoveGhost
        '
        Me.btnRemoveGhost.BackColor = System.Drawing.Color.Coral
        Me.btnRemoveGhost.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnRemoveGhost.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnRemoveGhost.ForeColor = System.Drawing.Color.White
        Me.btnRemoveGhost.Location = New System.Drawing.Point(420, 15)
        Me.btnRemoveGhost.Name = "btnRemoveGhost"
        Me.btnRemoveGhost.Size = New System.Drawing.Size(110, 70)
        Me.btnRemoveGhost.TabIndex = 10
        Me.btnRemoveGhost.Text = "➖" & vbCrLf & "Ghost 👻"
        Me.btnRemoveGhost.UseVisualStyleBackColor = False
        '
        'btnSail
        '
        Me.btnSail.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnSail.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSail.Font = New System.Drawing.Font("Arial Black", 18.0!, System.Drawing.FontStyle.Bold)
        Me.btnSail.ForeColor = System.Drawing.Color.White
        Me.btnSail.Location = New System.Drawing.Point(550, 15)
        Me.btnSail.Name = "btnSail"
        Me.btnSail.Size = New System.Drawing.Size(180, 70)
        Me.btnSail.TabIndex = 11
        Me.btnSail.Text = "⛵ SAIL"
        Me.btnSail.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.OrangeRed
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnReset.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnReset.ForeColor = System.Drawing.Color.White
        Me.btnReset.Location = New System.Drawing.Point(830, 15)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(110, 70)
        Me.btnReset.TabIndex = 12
        Me.btnReset.Text = "🔄 NEW" & vbCrLf & "GAME"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'lblMoveCount
        '
        Me.lblMoveCount.AutoSize = True
        Me.lblMoveCount.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblMoveCount.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblMoveCount.Location = New System.Drawing.Point(750, 35)
        Me.lblMoveCount.Name = "lblMoveCount"
        Me.lblMoveCount.Size = New System.Drawing.Size(70, 19)
        Me.lblMoveCount.TabIndex = 19
        Me.lblMoveCount.Text = "Moves: 0"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = False
        Me.lblStatus.BackColor = System.Drawing.Color.FromArgb(240, 248, 255)
        Me.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblStatus.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.ForeColor = System.Drawing.Color.Blue
        Me.lblStatus.Location = New System.Drawing.Point(20, 620)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(10)
        Me.lblStatus.Size = New System.Drawing.Size(960, 60)
        Me.lblStatus.TabIndex = 13
        Me.lblStatus.Text = "Ready to start! Load the boat and sail."
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ClientSize = New System.Drawing.Size(1000, 700)
        Me.Controls.Add(Me.lblLives)
        Me.Controls.Add(Me.lblTimer)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.pnlControls)
        Me.Controls.Add(Me.pnlBoat)
        Me.Controls.Add(Me.pnlBoatShadow)
        Me.Controls.Add(Me.lblRightBank)
        Me.Controls.Add(Me.pnlRightBank)
        Me.Controls.Add(Me.pnlRightShadow)
        Me.Controls.Add(Me.lblLeftBank)
        Me.Controls.Add(Me.pnlLeftBank)
        Me.Controls.Add(Me.pnlLeftShadow)
        Me.Controls.Add(Me.pnlRiver)
        Me.Controls.Add(Me.lblInstructions)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "🙏 3 Priests and 3 Ghosts 👻 - River Crossing Puzzle"
        Me.pnlLeftBank.ResumeLayout(False)
        Me.pnlRightBank.ResumeLayout(False)
        Me.pnlBoat.ResumeLayout(False)
        Me.pnlControls.ResumeLayout(False)
        Me.pnlControls.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents pnlLeftBank As Panel
    Friend WithEvents lblLeftPriests As Label
    Friend WithEvents lblLeftGhosts As Label
    Friend WithEvents pnlRightBank As Panel
    Friend WithEvents lblRightPriests As Label
    Friend WithEvents lblRightGhosts As Label
    Friend WithEvents pnlBoat As Panel
    Friend WithEvents lblBoatPriests As Label
    Friend WithEvents lblBoatGhosts As Label
    Friend WithEvents btnAddPriest As Button
    Friend WithEvents btnAddGhost As Button
    Friend WithEvents btnRemovePriest As Button
    Friend WithEvents btnRemoveGhost As Button
    Friend WithEvents btnSail As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblInstructions As Label
    Friend WithEvents lblLeftBank As Label
    Friend WithEvents lblRightBank As Label
    Friend WithEvents pnlRiver As Panel
    Friend WithEvents pnlLeftShadow As Panel
    Friend WithEvents pnlRightShadow As Panel
    Friend WithEvents pnlBoatShadow As Panel
    Friend WithEvents pnlControls As Panel
    Friend WithEvents lblMoveCount As Label
    Friend WithEvents lblTimer As Label
    Friend WithEvents lblLives As Label

End Class
