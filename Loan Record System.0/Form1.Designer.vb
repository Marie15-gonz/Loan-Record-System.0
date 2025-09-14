<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.lblCustomerID = New System.Windows.Forms.Label()
        Me.lblFullname = New System.Windows.Forms.Label()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.lblContactNumber = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.lblValidID = New System.Windows.Forms.Label()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.txtCustomerID = New System.Windows.Forms.TextBox()
        Me.txtFullname = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.txtValidID = New System.Windows.Forms.TextBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.grpManageRecords = New System.Windows.Forms.GroupBox()
        Me.grpSearch = New System.Windows.Forms.GroupBox()
        Me.grpCustomerInfo = New System.Windows.Forms.GroupBox()
        Me.btnProcessGo = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpManageRecords.SuspendLayout()
        Me.grpSearch.SuspendLayout()
        Me.grpCustomerInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnLoad
        '
        Me.btnLoad.Location = New System.Drawing.Point(1543, 729)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(135, 49)
        Me.btnLoad.TabIndex = 0
        Me.btnLoad.Text = "Load Data"
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(663, 143)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1054, 540)
        Me.DataGridView1.TabIndex = 1
        '
        'lblCustomerID
        '
        Me.lblCustomerID.AutoSize = True
        Me.lblCustomerID.Location = New System.Drawing.Point(6, 51)
        Me.lblCustomerID.Name = "lblCustomerID"
        Me.lblCustomerID.Size = New System.Drawing.Size(147, 26)
        Me.lblCustomerID.TabIndex = 2
        Me.lblCustomerID.Text = "Customer ID :"
        '
        'lblFullname
        '
        Me.lblFullname.AutoSize = True
        Me.lblFullname.Location = New System.Drawing.Point(6, 102)
        Me.lblFullname.Name = "lblFullname"
        Me.lblFullname.Size = New System.Drawing.Size(124, 26)
        Me.lblFullname.TabIndex = 3
        Me.lblFullname.Text = "Full Name :"
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Location = New System.Drawing.Point(6, 145)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(104, 26)
        Me.lblAddress.TabIndex = 4
        Me.lblAddress.Text = "Address :"
        '
        'lblContactNumber
        '
        Me.lblContactNumber.AutoSize = True
        Me.lblContactNumber.Location = New System.Drawing.Point(6, 187)
        Me.lblContactNumber.Name = "lblContactNumber"
        Me.lblContactNumber.Size = New System.Drawing.Size(183, 26)
        Me.lblContactNumber.TabIndex = 5
        Me.lblContactNumber.Text = "Contact Number :"
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(59, 39)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(74, 34)
        Me.btnSave.TabIndex = 6
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(160, 39)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(96, 34)
        Me.btnUpdate.TabIndex = 7
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(285, 39)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(74, 34)
        Me.btnDelete.TabIndex = 8
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(427, 46)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(101, 42)
        Me.btnSearch.TabIndex = 9
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'lblValidID
        '
        Me.lblValidID.AutoSize = True
        Me.lblValidID.Location = New System.Drawing.Point(6, 225)
        Me.lblValidID.Name = "lblValidID"
        Me.lblValidID.Size = New System.Drawing.Size(101, 26)
        Me.lblValidID.TabIndex = 10
        Me.lblValidID.Text = "Valid ID :"
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(6, 46)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(77, 20)
        Me.lblSearch.TabIndex = 11
        Me.lblSearch.Text = "Keyword :"
        '
        'txtCustomerID
        '
        Me.txtCustomerID.Location = New System.Drawing.Point(194, 53)
        Me.txtCustomerID.Name = "txtCustomerID"
        Me.txtCustomerID.Size = New System.Drawing.Size(396, 32)
        Me.txtCustomerID.TabIndex = 12
        '
        'txtFullname
        '
        Me.txtFullname.Location = New System.Drawing.Point(167, 91)
        Me.txtFullname.Name = "txtFullname"
        Me.txtFullname.Size = New System.Drawing.Size(423, 32)
        Me.txtFullname.TabIndex = 13
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(144, 139)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(446, 32)
        Me.txtAddress.TabIndex = 14
        '
        'txtContact
        '
        Me.txtContact.Location = New System.Drawing.Point(220, 184)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(370, 32)
        Me.txtContact.TabIndex = 15
        '
        'txtValidID
        '
        Me.txtValidID.Location = New System.Drawing.Point(144, 222)
        Me.txtValidID.Name = "txtValidID"
        Me.txtValidID.Size = New System.Drawing.Size(446, 32)
        Me.txtValidID.TabIndex = 16
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(112, 46)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(309, 26)
        Me.txtSearch.TabIndex = 17
        '
        'grpManageRecords
        '
        Me.grpManageRecords.Controls.Add(Me.btnSave)
        Me.grpManageRecords.Controls.Add(Me.btnUpdate)
        Me.grpManageRecords.Controls.Add(Me.btnDelete)
        Me.grpManageRecords.Location = New System.Drawing.Point(653, 715)
        Me.grpManageRecords.Name = "grpManageRecords"
        Me.grpManageRecords.Size = New System.Drawing.Size(386, 101)
        Me.grpManageRecords.TabIndex = 18
        Me.grpManageRecords.TabStop = False
        '
        'grpSearch
        '
        Me.grpSearch.Controls.Add(Me.txtSearch)
        Me.grpSearch.Controls.Add(Me.btnSearch)
        Me.grpSearch.Controls.Add(Me.lblSearch)
        Me.grpSearch.Location = New System.Drawing.Point(663, 26)
        Me.grpSearch.Name = "grpSearch"
        Me.grpSearch.Size = New System.Drawing.Size(578, 96)
        Me.grpSearch.TabIndex = 19
        Me.grpSearch.TabStop = False
        '
        'grpCustomerInfo
        '
        Me.grpCustomerInfo.Controls.Add(Me.lblCustomerID)
        Me.grpCustomerInfo.Controls.Add(Me.lblFullname)
        Me.grpCustomerInfo.Controls.Add(Me.lblAddress)
        Me.grpCustomerInfo.Controls.Add(Me.txtValidID)
        Me.grpCustomerInfo.Controls.Add(Me.lblContactNumber)
        Me.grpCustomerInfo.Controls.Add(Me.txtContact)
        Me.grpCustomerInfo.Controls.Add(Me.lblValidID)
        Me.grpCustomerInfo.Controls.Add(Me.txtAddress)
        Me.grpCustomerInfo.Controls.Add(Me.txtCustomerID)
        Me.grpCustomerInfo.Controls.Add(Me.txtFullname)
        Me.grpCustomerInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpCustomerInfo.Location = New System.Drawing.Point(12, 143)
        Me.grpCustomerInfo.Name = "grpCustomerInfo"
        Me.grpCustomerInfo.Size = New System.Drawing.Size(622, 296)
        Me.grpCustomerInfo.TabIndex = 20
        Me.grpCustomerInfo.TabStop = False
        '
        'btnProcessGo
        '
        Me.btnProcessGo.Location = New System.Drawing.Point(1523, 59)
        Me.btnProcessGo.Name = "btnProcessGo"
        Me.btnProcessGo.Size = New System.Drawing.Size(194, 63)
        Me.btnProcessGo.TabIndex = 21
        Me.btnProcessGo.Text = "Process"
        Me.btnProcessGo.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1729, 828)
        Me.Controls.Add(Me.btnProcessGo)
        Me.Controls.Add(Me.grpCustomerInfo)
        Me.Controls.Add(Me.grpSearch)
        Me.Controls.Add(Me.grpManageRecords)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnLoad)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpManageRecords.ResumeLayout(False)
        Me.grpSearch.ResumeLayout(False)
        Me.grpSearch.PerformLayout()
        Me.grpCustomerInfo.ResumeLayout(False)
        Me.grpCustomerInfo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnLoad As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lblCustomerID As Label
    Friend WithEvents lblFullname As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents lblContactNumber As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents lblValidID As Label
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtCustomerID As TextBox
    Friend WithEvents txtFullname As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtContact As TextBox
    Friend WithEvents txtValidID As TextBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents grpManageRecords As GroupBox
    Friend WithEvents grpSearch As GroupBox
    Friend WithEvents grpCustomerInfo As GroupBox
    Friend WithEvents btnProcessGo As Button
End Class
