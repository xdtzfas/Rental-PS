<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        cmbTipePS = New ComboBox()
        txtNoUnit = New TextBox()
        btnStart = New Button()
        btnStop = New Button()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        lblWaktuMulai = New Label()
        TimerDurasi = New Timer(components)
        Timer1 = New Timer(components)
        btnRefresh = New Button()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' cmbTipePS
        ' 
        cmbTipePS.FormattingEnabled = True
        cmbTipePS.Items.AddRange(New Object() {"PS3", "PS4", "PS5"})
        cmbTipePS.Location = New Point(12, 31)
        cmbTipePS.Name = "cmbTipePS"
        cmbTipePS.Size = New Size(191, 28)
        cmbTipePS.TabIndex = 0
        ' 
        ' txtNoUnit
        ' 
        txtNoUnit.Location = New Point(12, 75)
        txtNoUnit.Name = "txtNoUnit"
        txtNoUnit.Size = New Size(191, 27)
        txtNoUnit.TabIndex = 1
        ' 
        ' btnStart
        ' 
        btnStart.Location = New Point(12, 117)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(176, 40)
        btnStart.TabIndex = 2
        btnStart.Text = "Start"
        btnStart.UseVisualStyleBackColor = True
        ' 
        ' btnStop
        ' 
        btnStop.Location = New Point(12, 174)
        btnStop.Name = "btnStop"
        btnStop.Size = New Size(176, 37)
        btnStop.TabIndex = 3
        btnStop.Text = "Stop"
        btnStop.UseVisualStyleBackColor = True
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.AutoScroll = True
        FlowLayoutPanel1.Location = New Point(266, 31)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(580, 358)
        FlowLayoutPanel1.TabIndex = 4
        ' 
        ' lblWaktuMulai
        ' 
        lblWaktuMulai.AutoSize = True
        lblWaktuMulai.Location = New Point(12, 224)
        lblWaktuMulai.Name = "lblWaktuMulai"
        lblWaktuMulai.Size = New Size(63, 20)
        lblWaktuMulai.TabIndex = 5
        lblWaktuMulai.Text = "00:00:00"
        ' 
        ' TimerDurasi
        ' 
        TimerDurasi.Interval = 1000
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Location = New Point(863, 31)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(122, 36)
        btnRefresh.TabIndex = 6
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(863, 78)
        Label3.Name = "Label3"
        Label3.Size = New Size(63, 20)
        Label3.TabIndex = 7
        Label3.Text = "00:00:00"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1228, 598)
        Controls.Add(Label3)
        Controls.Add(btnRefresh)
        Controls.Add(lblWaktuMulai)
        Controls.Add(FlowLayoutPanel1)
        Controls.Add(btnStop)
        Controls.Add(btnStart)
        Controls.Add(txtNoUnit)
        Controls.Add(cmbTipePS)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmbTipePS As ComboBox
    Friend WithEvents txtNoUnit As TextBox
    Friend WithEvents btnStart As Button
    Friend WithEvents btnStop As Button
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents lblWaktuMulai As Label
    Friend WithEvents TimerDurasi As Timer
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Label3 As Label
End Class
