<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.minutos = New System.Windows.Forms.Label()
        Me.Start = New System.Windows.Forms.Button()
        Me.Reset = New System.Windows.Forms.Button()
        Me.segundos = New System.Windows.Forms.Label()
        Me.milisegundos = New System.Windows.Forms.Label()
        Me.puntos = New System.Windows.Forms.Label()
        Me.puntos2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'minutos
        '
        Me.minutos.AutoSize = True
        Me.minutos.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.minutos.Location = New System.Drawing.Point(203, 104)
        Me.minutos.Name = "minutos"
        Me.minutos.Size = New System.Drawing.Size(78, 55)
        Me.minutos.TabIndex = 0
        Me.minutos.Text = "00"
        '
        'Start
        '
        Me.Start.Location = New System.Drawing.Point(213, 186)
        Me.Start.Name = "Start"
        Me.Start.Size = New System.Drawing.Size(153, 58)
        Me.Start.TabIndex = 1
        Me.Start.Text = "Start"
        Me.Start.UseVisualStyleBackColor = True
        '
        'Reset
        '
        Me.Reset.Location = New System.Drawing.Point(382, 186)
        Me.Reset.Name = "Reset"
        Me.Reset.Size = New System.Drawing.Size(153, 58)
        Me.Reset.TabIndex = 2
        Me.Reset.Text = "Reset"
        Me.Reset.UseVisualStyleBackColor = True
        '
        'segundos
        '
        Me.segundos.AutoSize = True
        Me.segundos.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.segundos.Location = New System.Drawing.Point(330, 104)
        Me.segundos.Name = "segundos"
        Me.segundos.Size = New System.Drawing.Size(78, 55)
        Me.segundos.TabIndex = 4
        Me.segundos.Text = "00"
        '
        'milisegundos
        '
        Me.milisegundos.AutoSize = True
        Me.milisegundos.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.milisegundos.Location = New System.Drawing.Point(457, 104)
        Me.milisegundos.Name = "milisegundos"
        Me.milisegundos.Size = New System.Drawing.Size(78, 55)
        Me.milisegundos.TabIndex = 5
        Me.milisegundos.Text = "00"
        '
        'puntos
        '
        Me.puntos.AutoSize = True
        Me.puntos.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.puntos.Location = New System.Drawing.Point(287, 104)
        Me.puntos.Name = "puntos"
        Me.puntos.Size = New System.Drawing.Size(37, 55)
        Me.puntos.TabIndex = 6
        Me.puntos.Text = ":"
        '
        'puntos2
        '
        Me.puntos2.AutoSize = True
        Me.puntos2.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.puntos2.Location = New System.Drawing.Point(414, 104)
        Me.puntos2.Name = "puntos2"
        Me.puntos2.Size = New System.Drawing.Size(37, 55)
        Me.puntos2.TabIndex = 7
        Me.puntos2.Text = ":"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(210, 159)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "minutos"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(337, 159)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "segundos"
        '
        'Timer1
        '
        Me.Timer1.Interval = 10
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.puntos2)
        Me.Controls.Add(Me.puntos)
        Me.Controls.Add(Me.milisegundos)
        Me.Controls.Add(Me.segundos)
        Me.Controls.Add(Me.Reset)
        Me.Controls.Add(Me.Start)
        Me.Controls.Add(Me.minutos)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents minutos As Label
    Friend WithEvents Start As Button
    Friend WithEvents Reset As Button
    Friend WithEvents segundos As Label
    Friend WithEvents milisegundos As Label
    Friend WithEvents puntos As Label
    Friend WithEvents puntos2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Timer1 As Timer
End Class
