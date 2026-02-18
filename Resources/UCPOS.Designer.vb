<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCPOS
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSaleSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSaleCancel = New Guna.UI2.WinForms.Guna2Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtSaleStockLeft = New System.Windows.Forms.TextBox()
        Me.txtSaleItemSold = New System.Windows.Forms.TextBox()
        Me.txtSaleCategory = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtSaleDiscount = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtSalePrice = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtSaleProductName = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtCategoryName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel8 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnCategoryEdit = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCategoryAdd = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCategoryDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnSaleSave)
        Me.Panel1.Controls.Add(Me.btnSaleCancel)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.txtSaleStockLeft)
        Me.Panel1.Controls.Add(Me.txtSaleItemSold)
        Me.Panel1.Controls.Add(Me.txtSaleCategory)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.txtSaleDiscount)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.txtSalePrice)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.txtSaleProductName)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Location = New System.Drawing.Point(302, 323)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(539, 242)
        Me.Panel1.TabIndex = 13
        '
        'btnSaleSave
        '
        Me.btnSaleSave.BorderRadius = 5
        Me.btnSaleSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaleSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaleSave.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaleSave.ForeColor = System.Drawing.Color.White
        Me.btnSaleSave.Location = New System.Drawing.Point(419, 161)
        Me.btnSaleSave.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSaleSave.Name = "btnSaleSave"
        Me.btnSaleSave.Size = New System.Drawing.Size(93, 23)
        Me.btnSaleSave.TabIndex = 41
        Me.btnSaleSave.Text = "Save"
        '
        'btnSaleCancel
        '
        Me.btnSaleCancel.BorderRadius = 5
        Me.btnSaleCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaleCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaleCancel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaleCancel.ForeColor = System.Drawing.Color.White
        Me.btnSaleCancel.Location = New System.Drawing.Point(419, 196)
        Me.btnSaleCancel.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSaleCancel.Name = "btnSaleCancel"
        Me.btnSaleCancel.Size = New System.Drawing.Size(93, 23)
        Me.btnSaleCancel.TabIndex = 40
        Me.btnSaleCancel.Text = "Cancel"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(21, 161)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(91, 20)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Item Sold:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(21, 196)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(97, 20)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "Stock Left:"
        '
        'txtSaleStockLeft
        '
        Me.txtSaleStockLeft.Location = New System.Drawing.Point(193, 199)
        Me.txtSaleStockLeft.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSaleStockLeft.Name = "txtSaleStockLeft"
        Me.txtSaleStockLeft.Size = New System.Drawing.Size(195, 22)
        Me.txtSaleStockLeft.TabIndex = 14
        '
        'txtSaleItemSold
        '
        Me.txtSaleItemSold.Location = New System.Drawing.Point(193, 164)
        Me.txtSaleItemSold.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSaleItemSold.Name = "txtSaleItemSold"
        Me.txtSaleItemSold.Size = New System.Drawing.Size(195, 22)
        Me.txtSaleItemSold.TabIndex = 13
        '
        'txtSaleCategory
        '
        Me.txtSaleCategory.Location = New System.Drawing.Point(193, 128)
        Me.txtSaleCategory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSaleCategory.Name = "txtSaleCategory"
        Me.txtSaleCategory.Size = New System.Drawing.Size(195, 22)
        Me.txtSaleCategory.TabIndex = 12
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(21, 126)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(86, 20)
        Me.Label9.TabIndex = 11
        Me.Label9.Text = "Category:"
        '
        'txtSaleDiscount
        '
        Me.txtSaleDiscount.Location = New System.Drawing.Point(193, 92)
        Me.txtSaleDiscount.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSaleDiscount.Name = "txtSaleDiscount"
        Me.txtSaleDiscount.Size = New System.Drawing.Size(195, 22)
        Me.txtSaleDiscount.TabIndex = 10
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(21, 89)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(85, 20)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "Discount:"
        '
        'txtSalePrice
        '
        Me.txtSalePrice.Location = New System.Drawing.Point(193, 54)
        Me.txtSalePrice.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSalePrice.Name = "txtSalePrice"
        Me.txtSalePrice.Size = New System.Drawing.Size(195, 22)
        Me.txtSalePrice.TabIndex = 8
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(21, 50)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(54, 20)
        Me.Label11.TabIndex = 7
        Me.Label11.Text = "Price:"
        '
        'txtSaleProductName
        '
        Me.txtSaleProductName.Location = New System.Drawing.Point(193, 20)
        Me.txtSaleProductName.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSaleProductName.Name = "txtSaleProductName"
        Me.txtSaleProductName.Size = New System.Drawing.Size(195, 22)
        Me.txtSaleProductName.TabIndex = 6
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(21, 17)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(127, 20)
        Me.Label12.TabIndex = 5
        Me.Label12.Text = "Product Name:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Red
        Me.Label6.Location = New System.Drawing.Point(450, 81)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(276, 47)
        Me.Label6.TabIndex = 56
        Me.Label6.Text = "POINT OF SALE"
        '
        'txtCategoryName
        '
        Me.txtCategoryName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCategoryName.DefaultText = ""
        Me.txtCategoryName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCategoryName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCategoryName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCategoryName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCategoryName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCategoryName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCategoryName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCategoryName.Location = New System.Drawing.Point(541, 211)
        Me.txtCategoryName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtCategoryName.Name = "txtCategoryName"
        Me.txtCategoryName.PlaceholderText = ""
        Me.txtCategoryName.SelectedText = ""
        Me.txtCategoryName.Size = New System.Drawing.Size(267, 36)
        Me.txtCategoryName.TabIndex = 58
        '
        'Guna2HtmlLabel8
        '
        Me.Guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel8.Location = New System.Drawing.Point(333, 215)
        Me.Guna2HtmlLabel8.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel8.Name = "Guna2HtmlLabel8"
        Me.Guna2HtmlLabel8.Size = New System.Drawing.Size(95, 22)
        Me.Guna2HtmlLabel8.TabIndex = 57
        Me.Guna2HtmlLabel8.Text = "Item Name:"
        '
        'btnCategoryEdit
        '
        Me.btnCategoryEdit.BorderRadius = 5
        Me.btnCategoryEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCategoryEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCategoryEdit.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategoryEdit.ForeColor = System.Drawing.Color.White
        Me.btnCategoryEdit.Location = New System.Drawing.Point(517, 145)
        Me.btnCategoryEdit.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnCategoryEdit.Name = "btnCategoryEdit"
        Me.btnCategoryEdit.Size = New System.Drawing.Size(106, 42)
        Me.btnCategoryEdit.TabIndex = 59
        Me.btnCategoryEdit.Text = "VOID"
        '
        'btnCategoryAdd
        '
        Me.btnCategoryAdd.BorderRadius = 5
        Me.btnCategoryAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCategoryAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCategoryAdd.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategoryAdd.ForeColor = System.Drawing.Color.White
        Me.btnCategoryAdd.Location = New System.Drawing.Point(359, 145)
        Me.btnCategoryAdd.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnCategoryAdd.Name = "btnCategoryAdd"
        Me.btnCategoryAdd.Size = New System.Drawing.Size(106, 42)
        Me.btnCategoryAdd.TabIndex = 60
        Me.btnCategoryAdd.Text = "S. ITEM"
        '
        'btnCategoryDelete
        '
        Me.btnCategoryDelete.BorderRadius = 5
        Me.btnCategoryDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCategoryDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCategoryDelete.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategoryDelete.ForeColor = System.Drawing.Color.White
        Me.btnCategoryDelete.Location = New System.Drawing.Point(678, 145)
        Me.btnCategoryDelete.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnCategoryDelete.Name = "btnCategoryDelete"
        Me.btnCategoryDelete.Size = New System.Drawing.Size(115, 42)
        Me.btnCategoryDelete.TabIndex = 61
        Me.btnCategoryDelete.Text = "DISCOUNT"
        '
        'UCPOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Controls.Add(Me.btnCategoryEdit)
        Me.Controls.Add(Me.btnCategoryAdd)
        Me.Controls.Add(Me.btnCategoryDelete)
        Me.Controls.Add(Me.txtCategoryName)
        Me.Controls.Add(Me.Guna2HtmlLabel8)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Panel1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "UCPOS"
        Me.Size = New System.Drawing.Size(1179, 644)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSaleSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSaleCancel As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSaleStockLeft As TextBox
    Friend WithEvents txtSaleItemSold As TextBox
    Friend WithEvents txtSaleCategory As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtSaleDiscount As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtSalePrice As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtSaleProductName As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCategoryName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel8 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnCategoryEdit As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCategoryAdd As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCategoryDelete As Guna.UI2.WinForms.Guna2Button
End Class
