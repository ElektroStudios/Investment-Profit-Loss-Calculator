<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdvancedCalculationsForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim scenarioGridHeaderStyle As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim scenarioGridCellStyle As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim purchaseGridHeaderStyle As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim purchaseGridCellStyle As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.root = New System.Windows.Forms.TableLayoutPanel()
        Me.navigation = New System.Windows.Forms.FlowLayoutPanel()
        Me.targetPageButton = New System.Windows.Forms.Button()
        Me.riskPageButton = New System.Windows.Forms.Button()
        Me.scenarioPageButton = New System.Windows.Forms.Button()
        Me.averagePageButton = New System.Windows.Forms.Button()
        Me.positionInputs = New System.Windows.Forms.TableLayoutPanel()
        Me.capitalBox = New System.Windows.Forms.TextBox()
        Me.leverageBox = New System.Windows.Forms.TextBox()
        Me.entryBox = New System.Windows.Forms.TextBox()
        Me.sideBox = New Global.ThemedComboBox()
        Me.capitalLabel = New System.Windows.Forms.Label()
        Me.leverageLabel = New System.Windows.Forms.Label()
        Me.entryLabel = New System.Windows.Forms.Label()
        Me.sideLabel = New System.Windows.Forms.Label()
        Me.pageHost = New System.Windows.Forms.Panel()
        Me.targetLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.modeBox = New Global.ThemedComboBox()
        Me.targetModeLabel = New System.Windows.Forms.Label()
        Me.targetBox = New System.Windows.Forms.TextBox()
        Me.targetValueLabel = New System.Windows.Forms.Label()
        Me.targetNote = New System.Windows.Forms.Label()
        Me.targetOutput = New System.Windows.Forms.TextBox()
        Me.riskLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.takeProfitBox = New System.Windows.Forms.TextBox()
        Me.takeProfitLabel = New System.Windows.Forms.Label()
        Me.stopLossBox = New System.Windows.Forms.TextBox()
        Me.stopLossLabel = New System.Windows.Forms.Label()
        Me.riskBudgetBox = New System.Windows.Forms.TextBox()
        Me.riskBudgetLabel = New System.Windows.Forms.Label()
        Me.riskNote = New System.Windows.Forms.Label()
        Me.riskOutput = New System.Windows.Forms.TextBox()
        Me.scenarioLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.scenarioStepBox = New System.Windows.Forms.TextBox()
        Me.scenarioStepLabel = New System.Windows.Forms.Label()
        Me.scenarioStatus = New System.Windows.Forms.Label()
        Me.exportButton = New System.Windows.Forms.Button()
        Me.scenarioGrid = New System.Windows.Forms.DataGridView()
        Me.scenarioChangeColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.scenarioTargetColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.scenarioProfitColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.scenarioRoiColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.averageLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.purchaseAmountBox = New System.Windows.Forms.TextBox()
        Me.purchaseAmountLabel = New System.Windows.Forms.Label()
        Me.purchasePriceBox = New System.Windows.Forms.TextBox()
        Me.purchasePriceLabel = New System.Windows.Forms.Label()
        Me.purchaseActions = New System.Windows.Forms.FlowLayoutPanel()
        Me.addButton = New System.Windows.Forms.Button()
        Me.removePurchaseButton = New System.Windows.Forms.Button()
        Me.useAverageButton = New System.Windows.Forms.Button()
        Me.averageNote = New System.Windows.Forms.Label()
        Me.purchaseOutput = New System.Windows.Forms.TextBox()
        Me.purchaseGrid = New System.Windows.Forms.DataGridView()
        Me.purchaseAmountColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.purchasePriceColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.purchaseQuantityColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.footer = New System.Windows.Forms.FlowLayoutPanel()
        Me.copyButton = New System.Windows.Forms.Button()
        Me.closeButton = New System.Windows.Forms.Button()
        Me.root.SuspendLayout()
        Me.navigation.SuspendLayout()
        Me.positionInputs.SuspendLayout()
        Me.pageHost.SuspendLayout()
        Me.targetLayout.SuspendLayout()
        Me.riskLayout.SuspendLayout()
        Me.scenarioLayout.SuspendLayout()
        Me.averageLayout.SuspendLayout()
        Me.purchaseActions.SuspendLayout()
        Me.footer.SuspendLayout()
        CType(Me.scenarioGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.purchaseGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'root
        '
        Me.root.ColumnCount = 1
        Me.root.RowCount = 4
        Me.root.Dock = System.Windows.Forms.DockStyle.Fill
        Me.root.Padding = New System.Windows.Forms.Padding(14)
        Me.root.Location = New System.Drawing.Point(0, 0)
        Me.root.Size = New System.Drawing.Size(740, 610)
        Me.root.TabIndex = 0
        Me.root.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.root.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.root.Name = "root"
        Me.root.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.root.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.root.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.root.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.root.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.root.Controls.Add(Me.navigation, 0, 0)
        Me.root.Controls.Add(Me.positionInputs, 0, 1)
        Me.root.Controls.Add(Me.pageHost, 0, 2)
        Me.root.Controls.Add(Me.footer, 0, 3)
        '
        'navigation
        '
        Me.navigation.AutoSize = True
        Me.navigation.Dock = System.Windows.Forms.DockStyle.Fill
        Me.navigation.WrapContents = True
        Me.navigation.Location = New System.Drawing.Point(17, 17)
        Me.navigation.Size = New System.Drawing.Size(706, 37)
        Me.navigation.TabIndex = 0
        Me.navigation.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.navigation.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.navigation.Name = "navigation"
        Me.navigation.Controls.Add(Me.targetPageButton)
        Me.navigation.Controls.Add(Me.riskPageButton)
        Me.navigation.Controls.Add(Me.scenarioPageButton)
        Me.navigation.Controls.Add(Me.averagePageButton)
        '
        'targetPageButton
        '
        Me.targetPageButton.Text = "Target P/L"
        Me.targetPageButton.AutoSize = True
        Me.targetPageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.targetPageButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.targetPageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.targetPageButton.UseVisualStyleBackColor = False
        Me.targetPageButton.Location = New System.Drawing.Point(3, 3)
        Me.targetPageButton.Size = New System.Drawing.Size(104, 31)
        Me.targetPageButton.TabIndex = 0
        Me.targetPageButton.BackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.targetPageButton.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.targetPageButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.targetPageButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.targetPageButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        Me.targetPageButton.Name = "targetPageButton"
        '
        'riskPageButton
        '
        Me.riskPageButton.Text = "Risk / Reward"
        Me.riskPageButton.AutoSize = True
        Me.riskPageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.riskPageButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.riskPageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.riskPageButton.UseVisualStyleBackColor = False
        Me.riskPageButton.Location = New System.Drawing.Point(113, 3)
        Me.riskPageButton.Size = New System.Drawing.Size(114, 31)
        Me.riskPageButton.TabIndex = 1
        Me.riskPageButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.riskPageButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.riskPageButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.riskPageButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.riskPageButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.riskPageButton.Name = "riskPageButton"
        '
        'scenarioPageButton
        '
        Me.scenarioPageButton.Text = "Scenarios"
        Me.scenarioPageButton.AutoSize = True
        Me.scenarioPageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.scenarioPageButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.scenarioPageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.scenarioPageButton.UseVisualStyleBackColor = False
        Me.scenarioPageButton.Location = New System.Drawing.Point(233, 3)
        Me.scenarioPageButton.Size = New System.Drawing.Size(92, 31)
        Me.scenarioPageButton.TabIndex = 2
        Me.scenarioPageButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.scenarioPageButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.scenarioPageButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.scenarioPageButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.scenarioPageButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.scenarioPageButton.Name = "scenarioPageButton"
        '
        'averagePageButton
        '
        Me.averagePageButton.Text = "Average entry"
        Me.averagePageButton.AutoSize = True
        Me.averagePageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.averagePageButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.averagePageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.averagePageButton.UseVisualStyleBackColor = False
        Me.averagePageButton.Location = New System.Drawing.Point(331, 3)
        Me.averagePageButton.Size = New System.Drawing.Size(113, 31)
        Me.averagePageButton.TabIndex = 3
        Me.averagePageButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.averagePageButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.averagePageButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.averagePageButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.averagePageButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.averagePageButton.Name = "averagePageButton"
        '
        'positionInputs
        '
        Me.positionInputs.ColumnCount = 4
        Me.positionInputs.RowCount = 2
        Me.positionInputs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.positionInputs.AutoSize = True
        Me.positionInputs.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.positionInputs.Location = New System.Drawing.Point(17, 60)
        Me.positionInputs.Size = New System.Drawing.Size(706, 66)
        Me.positionInputs.TabIndex = 1
        Me.positionInputs.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.positionInputs.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.positionInputs.Name = "positionInputs"
        Me.positionInputs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.positionInputs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.positionInputs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.positionInputs.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.positionInputs.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.positionInputs.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.positionInputs.Controls.Add(Me.capitalLabel, 0, 0)
        Me.positionInputs.Controls.Add(Me.capitalBox, 1, 0)
        Me.positionInputs.Controls.Add(Me.leverageLabel, 2, 0)
        Me.positionInputs.Controls.Add(Me.leverageBox, 3, 0)
        Me.positionInputs.Controls.Add(Me.entryLabel, 0, 1)
        Me.positionInputs.Controls.Add(Me.entryBox, 1, 1)
        Me.positionInputs.Controls.Add(Me.sideLabel, 2, 1)
        Me.positionInputs.Controls.Add(Me.sideBox, 3, 1)
        '
        'capitalBox
        '
        Me.capitalBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.capitalBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.capitalBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.capitalBox.Location = New System.Drawing.Point(100, 5)
        Me.capitalBox.Size = New System.Drawing.Size(249, 23)
        Me.capitalBox.TabIndex = 1
        Me.capitalBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.capitalBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.capitalBox.Name = "capitalBox"
        '
        'leverageBox
        '
        Me.leverageBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leverageBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.leverageBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.leverageBox.Location = New System.Drawing.Point(453, 5)
        Me.leverageBox.Size = New System.Drawing.Size(249, 23)
        Me.leverageBox.TabIndex = 3
        Me.leverageBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.leverageBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.leverageBox.Name = "leverageBox"
        '
        'entryBox
        '
        Me.entryBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.entryBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.entryBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.entryBox.Location = New System.Drawing.Point(100, 38)
        Me.entryBox.Size = New System.Drawing.Size(249, 23)
        Me.entryBox.TabIndex = 5
        Me.entryBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.entryBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.entryBox.Name = "entryBox"
        '
        'sideBox
        '
        Me.sideBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.sideBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.sideBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.sideBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.sideBox.Items.AddRange(New Object() {"Long", "Short"})
        Me.sideBox.Location = New System.Drawing.Point(453, 38)
        Me.sideBox.Size = New System.Drawing.Size(249, 23)
        Me.sideBox.TabIndex = 7
        Me.sideBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.sideBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.sideBox.Name = "sideBox"
        '
        'capitalLabel
        '
        Me.capitalLabel.Text = "Capital ($)"
        Me.capitalLabel.AutoSize = True
        Me.capitalLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.capitalLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.capitalLabel.Location = New System.Drawing.Point(3, 8)
        Me.capitalLabel.Size = New System.Drawing.Size(85, 15)
        Me.capitalLabel.TabIndex = 0
        Me.capitalLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.capitalLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.capitalLabel.Name = "capitalLabel"
        '
        'leverageLabel
        '
        Me.leverageLabel.Text = "Leverage (×)"
        Me.leverageLabel.AutoSize = True
        Me.leverageLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.leverageLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.leverageLabel.Location = New System.Drawing.Point(356, 8)
        Me.leverageLabel.Size = New System.Drawing.Size(85, 15)
        Me.leverageLabel.TabIndex = 2
        Me.leverageLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.leverageLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.leverageLabel.Name = "leverageLabel"
        '
        'entryLabel
        '
        Me.entryLabel.Text = "Entry price"
        Me.entryLabel.AutoSize = True
        Me.entryLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.entryLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.entryLabel.Location = New System.Drawing.Point(3, 41)
        Me.entryLabel.Size = New System.Drawing.Size(85, 15)
        Me.entryLabel.TabIndex = 4
        Me.entryLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.entryLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.entryLabel.Name = "entryLabel"
        '
        'sideLabel
        '
        Me.sideLabel.Text = "Direction"
        Me.sideLabel.AutoSize = True
        Me.sideLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.sideLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.sideLabel.Location = New System.Drawing.Point(356, 41)
        Me.sideLabel.Size = New System.Drawing.Size(85, 15)
        Me.sideLabel.TabIndex = 6
        Me.sideLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.sideLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.sideLabel.Name = "sideLabel"
        '
        'pageHost
        '
        Me.pageHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pageHost.Location = New System.Drawing.Point(17, 132)
        Me.pageHost.Size = New System.Drawing.Size(706, 411)
        Me.pageHost.TabIndex = 2
        Me.pageHost.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.pageHost.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.pageHost.Name = "pageHost"
        Me.pageHost.Controls.Add(Me.targetLayout)
        Me.pageHost.Controls.Add(Me.riskLayout)
        Me.pageHost.Controls.Add(Me.scenarioLayout)
        Me.pageHost.Controls.Add(Me.averageLayout)
        '
        'targetLayout
        '
        Me.targetLayout.ColumnCount = 2
        Me.targetLayout.RowCount = 4
        Me.targetLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.targetLayout.Padding = New System.Windows.Forms.Padding(0, 10, 0, 4)
        Me.targetLayout.Location = New System.Drawing.Point(0, 0)
        Me.targetLayout.Size = New System.Drawing.Size(706, 411)
        Me.targetLayout.TabIndex = 0
        Me.targetLayout.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.targetLayout.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.targetLayout.Name = "targetLayout"
        Me.targetLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.targetLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.targetLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.targetLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.targetLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.targetLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.targetLayout.Controls.Add(Me.targetModeLabel, 0, 0)
        Me.targetLayout.Controls.Add(Me.modeBox, 1, 0)
        Me.targetLayout.Controls.Add(Me.targetValueLabel, 0, 1)
        Me.targetLayout.Controls.Add(Me.targetBox, 1, 1)
        Me.targetLayout.Controls.Add(Me.targetNote, 0, 2)
        Me.targetLayout.SetColumnSpan(Me.targetNote, 2)
        Me.targetLayout.Controls.Add(Me.targetOutput, 0, 3)
        Me.targetLayout.SetColumnSpan(Me.targetOutput, 2)
        '
        'modeBox
        '
        Me.modeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.modeBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.modeBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.modeBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.modeBox.Items.AddRange(New Object() {"Target price", "Price change (%)", "Desired P/L", "Desired ROI (%)"})
        Me.modeBox.Location = New System.Drawing.Point(190, 15)
        Me.modeBox.Size = New System.Drawing.Size(499, 23)
        Me.modeBox.TabIndex = 1
        Me.modeBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.modeBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.modeBox.Name = "modeBox"
        '
        'targetModeLabel
        '
        Me.targetModeLabel.Text = "Target mode"
        Me.targetModeLabel.AutoSize = True
        Me.targetModeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.targetModeLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.targetModeLabel.Location = New System.Drawing.Point(3, 16)
        Me.targetModeLabel.Size = New System.Drawing.Size(175, 15)
        Me.targetModeLabel.TabIndex = 0
        Me.targetModeLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.targetModeLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.targetModeLabel.Name = "targetModeLabel"
        '
        'targetBox
        '
        Me.targetBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.targetBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.targetBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.targetBox.Location = New System.Drawing.Point(190, 48)
        Me.targetBox.Size = New System.Drawing.Size(499, 23)
        Me.targetBox.TabIndex = 3
        Me.targetBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.targetBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.targetBox.Name = "targetBox"
        '
        'targetValueLabel
        '
        Me.targetValueLabel.Text = "Target value"
        Me.targetValueLabel.AutoSize = True
        Me.targetValueLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.targetValueLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.targetValueLabel.Location = New System.Drawing.Point(3, 49)
        Me.targetValueLabel.Size = New System.Drawing.Size(175, 15)
        Me.targetValueLabel.TabIndex = 2
        Me.targetValueLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.targetValueLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.targetValueLabel.Name = "targetValueLabel"
        '
        'targetNote
        '
        Me.targetNote.Text = "Linear estimates only. No commissions, funding, liquidation or execution rules are modeled."
        Me.targetNote.AutoSize = True
        Me.targetNote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.targetNote.Margin = New System.Windows.Forms.Padding(3, 8, 3, 8)
        Me.targetNote.Location = New System.Drawing.Point(3, 84)
        Me.targetNote.Size = New System.Drawing.Size(686, 30)
        Me.targetNote.TabIndex = 4
        Me.targetNote.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.targetNote.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.targetNote.Name = "targetNote"
        '
        'targetOutput
        '
        Me.targetOutput.Multiline = True
        Me.targetOutput.ReadOnly = True
        Me.targetOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.targetOutput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.targetOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.targetOutput.WordWrap = True
        Me.targetOutput.Location = New System.Drawing.Point(3, 122)
        Me.targetOutput.Size = New System.Drawing.Size(686, 282)
        Me.targetOutput.TabIndex = 5
        Me.targetOutput.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.targetOutput.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.targetOutput.Name = "targetOutput"
        '
        'riskLayout
        '
        Me.riskLayout.ColumnCount = 2
        Me.riskLayout.RowCount = 5
        Me.riskLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.riskLayout.Padding = New System.Windows.Forms.Padding(0, 10, 0, 4)
        Me.riskLayout.Location = New System.Drawing.Point(0, 0)
        Me.riskLayout.Size = New System.Drawing.Size(706, 411)
        Me.riskLayout.TabIndex = 1
        Me.riskLayout.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.riskLayout.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.riskLayout.Name = "riskLayout"
        Me.riskLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.riskLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.riskLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.riskLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.riskLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.riskLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.riskLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.riskLayout.Controls.Add(Me.takeProfitLabel, 0, 0)
        Me.riskLayout.Controls.Add(Me.takeProfitBox, 1, 0)
        Me.riskLayout.Controls.Add(Me.stopLossLabel, 0, 1)
        Me.riskLayout.Controls.Add(Me.stopLossBox, 1, 1)
        Me.riskLayout.Controls.Add(Me.riskBudgetLabel, 0, 2)
        Me.riskLayout.Controls.Add(Me.riskBudgetBox, 1, 2)
        Me.riskLayout.Controls.Add(Me.riskNote, 0, 3)
        Me.riskLayout.SetColumnSpan(Me.riskNote, 2)
        Me.riskLayout.Controls.Add(Me.riskOutput, 0, 4)
        Me.riskLayout.SetColumnSpan(Me.riskOutput, 2)
        '
        'takeProfitBox
        '
        Me.takeProfitBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.takeProfitBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.takeProfitBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.takeProfitBox.Location = New System.Drawing.Point(190, 15)
        Me.takeProfitBox.Size = New System.Drawing.Size(499, 23)
        Me.takeProfitBox.TabIndex = 1
        Me.takeProfitBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.takeProfitBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.takeProfitBox.Name = "takeProfitBox"
        '
        'takeProfitLabel
        '
        Me.takeProfitLabel.Text = "Take profit price"
        Me.takeProfitLabel.AutoSize = True
        Me.takeProfitLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.takeProfitLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.takeProfitLabel.Location = New System.Drawing.Point(3, 16)
        Me.takeProfitLabel.Size = New System.Drawing.Size(175, 15)
        Me.takeProfitLabel.TabIndex = 0
        Me.takeProfitLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.takeProfitLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.takeProfitLabel.Name = "takeProfitLabel"
        '
        'stopLossBox
        '
        Me.stopLossBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.stopLossBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.stopLossBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.stopLossBox.Location = New System.Drawing.Point(190, 48)
        Me.stopLossBox.Size = New System.Drawing.Size(499, 23)
        Me.stopLossBox.TabIndex = 3
        Me.stopLossBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.stopLossBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.stopLossBox.Name = "stopLossBox"
        '
        'stopLossLabel
        '
        Me.stopLossLabel.Text = "Stop loss price"
        Me.stopLossLabel.AutoSize = True
        Me.stopLossLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.stopLossLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.stopLossLabel.Location = New System.Drawing.Point(3, 49)
        Me.stopLossLabel.Size = New System.Drawing.Size(175, 15)
        Me.stopLossLabel.TabIndex = 2
        Me.stopLossLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.stopLossLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.stopLossLabel.Name = "stopLossLabel"
        '
        'riskBudgetBox
        '
        Me.riskBudgetBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.riskBudgetBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.riskBudgetBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.riskBudgetBox.Location = New System.Drawing.Point(190, 81)
        Me.riskBudgetBox.Size = New System.Drawing.Size(499, 23)
        Me.riskBudgetBox.TabIndex = 5
        Me.riskBudgetBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.riskBudgetBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.riskBudgetBox.Name = "riskBudgetBox"
        '
        'riskBudgetLabel
        '
        Me.riskBudgetLabel.Text = "Loss budget ($, optional)"
        Me.riskBudgetLabel.AutoSize = True
        Me.riskBudgetLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.riskBudgetLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.riskBudgetLabel.Location = New System.Drawing.Point(3, 82)
        Me.riskBudgetLabel.Size = New System.Drawing.Size(175, 15)
        Me.riskBudgetLabel.TabIndex = 4
        Me.riskBudgetLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.riskBudgetLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.riskBudgetLabel.Name = "riskBudgetLabel"
        '
        'riskNote
        '
        Me.riskNote.Text = "A stop price is a hypothetical exit, not a guarantee of execution. A loss budget is optional."
        Me.riskNote.AutoSize = True
        Me.riskNote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.riskNote.Margin = New System.Windows.Forms.Padding(3, 8, 3, 8)
        Me.riskNote.Location = New System.Drawing.Point(3, 117)
        Me.riskNote.Size = New System.Drawing.Size(686, 30)
        Me.riskNote.TabIndex = 6
        Me.riskNote.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.riskNote.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.riskNote.Name = "riskNote"
        '
        'riskOutput
        '
        Me.riskOutput.Multiline = True
        Me.riskOutput.ReadOnly = True
        Me.riskOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.riskOutput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.riskOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.riskOutput.WordWrap = True
        Me.riskOutput.Location = New System.Drawing.Point(3, 155)
        Me.riskOutput.Size = New System.Drawing.Size(686, 249)
        Me.riskOutput.TabIndex = 7
        Me.riskOutput.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.riskOutput.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.riskOutput.Name = "riskOutput"
        '
        'scenarioLayout
        '
        Me.scenarioLayout.ColumnCount = 2
        Me.scenarioLayout.RowCount = 4
        Me.scenarioLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.scenarioLayout.Padding = New System.Windows.Forms.Padding(0, 10, 0, 4)
        Me.scenarioLayout.Location = New System.Drawing.Point(0, 0)
        Me.scenarioLayout.Size = New System.Drawing.Size(706, 411)
        Me.scenarioLayout.TabIndex = 2
        Me.scenarioLayout.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.scenarioLayout.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.scenarioLayout.Name = "scenarioLayout"
        Me.scenarioLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.scenarioLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.scenarioLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.scenarioLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.scenarioLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.scenarioLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.scenarioLayout.Controls.Add(Me.scenarioStepLabel, 0, 0)
        Me.scenarioLayout.Controls.Add(Me.scenarioStepBox, 1, 0)
        Me.scenarioLayout.Controls.Add(Me.scenarioStatus, 0, 1)
        Me.scenarioLayout.SetColumnSpan(Me.scenarioStatus, 2)
        Me.scenarioLayout.Controls.Add(Me.exportButton, 0, 2)
        Me.scenarioLayout.SetColumnSpan(Me.exportButton, 2)
        Me.scenarioLayout.Controls.Add(Me.scenarioGrid, 0, 3)
        Me.scenarioLayout.SetColumnSpan(Me.scenarioGrid, 2)
        '
        'scenarioStepBox
        '
        Me.scenarioStepBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.scenarioStepBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.scenarioStepBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.scenarioStepBox.Text = "5"
        Me.scenarioStepBox.Location = New System.Drawing.Point(190, 15)
        Me.scenarioStepBox.Size = New System.Drawing.Size(499, 23)
        Me.scenarioStepBox.TabIndex = 1
        Me.scenarioStepBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.scenarioStepBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.scenarioStepBox.Name = "scenarioStepBox"
        '
        'scenarioStepLabel
        '
        Me.scenarioStepLabel.Text = "Price change step (%)"
        Me.scenarioStepLabel.AutoSize = True
        Me.scenarioStepLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.scenarioStepLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.scenarioStepLabel.Location = New System.Drawing.Point(3, 16)
        Me.scenarioStepLabel.Size = New System.Drawing.Size(175, 15)
        Me.scenarioStepLabel.TabIndex = 0
        Me.scenarioStepLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.scenarioStepLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.scenarioStepLabel.Name = "scenarioStepLabel"
        '
        'scenarioStatus
        '
        Me.scenarioStatus.AutoSize = True
        Me.scenarioStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.scenarioStatus.Location = New System.Drawing.Point(3, 46)
        Me.scenarioStatus.Size = New System.Drawing.Size(686, 20)
        Me.scenarioStatus.TabIndex = 2
        Me.scenarioStatus.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.scenarioStatus.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.scenarioStatus.Name = "scenarioStatus"
        '
        'exportButton
        '
        Me.exportButton.Text = "Export CSV..."
        Me.exportButton.AutoSize = True
        Me.exportButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.exportButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.exportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.exportButton.UseVisualStyleBackColor = False
        Me.exportButton.Location = New System.Drawing.Point(3, 72)
        Me.exportButton.Size = New System.Drawing.Size(686, 35)
        Me.exportButton.TabIndex = 3
        Me.exportButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.exportButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.exportButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.exportButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.exportButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.exportButton.Name = "exportButton"
        '
        'scenarioGrid
        '
        Me.scenarioGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.scenarioGrid.ReadOnly = True
        Me.scenarioGrid.AllowUserToAddRows = False
        Me.scenarioGrid.AllowUserToDeleteRows = False
        Me.scenarioGrid.AllowUserToResizeRows = False
        Me.scenarioGrid.MultiSelect = False
        Me.scenarioGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.scenarioGrid.RowHeadersVisible = False
        Me.scenarioGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.scenarioGrid.EnableHeadersVisualStyles = False
        Me.scenarioGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single
        Me.scenarioGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.scenarioGrid.Location = New System.Drawing.Point(3, 113)
        Me.scenarioGrid.Size = New System.Drawing.Size(686, 291)
        Me.scenarioGrid.TabIndex = 4
        Me.scenarioGrid.Name = "scenarioGrid"
        Me.scenarioGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.scenarioChangeColumn, Me.scenarioTargetColumn, Me.scenarioProfitColumn, Me.scenarioRoiColumn})
        scenarioGridCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        scenarioGridCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        scenarioGridCellStyle.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        scenarioGridCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        scenarioGridCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.scenarioGrid.DefaultCellStyle = scenarioGridCellStyle
        scenarioGridHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        scenarioGridHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True
        scenarioGridHeaderStyle.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        scenarioGridHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        scenarioGridHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        scenarioGridHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.scenarioGrid.ColumnHeadersDefaultCellStyle = scenarioGridHeaderStyle
        Me.scenarioGrid.BackgroundColor = System.Drawing.Color.FromArgb(43, 43, 43)
        Me.scenarioGrid.GridColor = System.Drawing.Color.FromArgb(58, 58, 58)
        '
        'scenarioChangeColumn
        '
        Me.scenarioChangeColumn.HeaderText = "Price change (%)"
        Me.scenarioChangeColumn.ReadOnly = True
        Me.scenarioChangeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.scenarioChangeColumn.Name = "scenarioChangeColumn"
        '
        'scenarioTargetColumn
        '
        Me.scenarioTargetColumn.HeaderText = "Target price"
        Me.scenarioTargetColumn.ReadOnly = True
        Me.scenarioTargetColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.scenarioTargetColumn.Name = "scenarioTargetColumn"
        '
        'scenarioProfitColumn
        '
        Me.scenarioProfitColumn.HeaderText = "P/L"
        Me.scenarioProfitColumn.ReadOnly = True
        Me.scenarioProfitColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.scenarioProfitColumn.Name = "scenarioProfitColumn"
        '
        'scenarioRoiColumn
        '
        Me.scenarioRoiColumn.HeaderText = "ROI (%)"
        Me.scenarioRoiColumn.ReadOnly = True
        Me.scenarioRoiColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.scenarioRoiColumn.Name = "scenarioRoiColumn"
        '
        'averageLayout
        '
        Me.averageLayout.ColumnCount = 2
        Me.averageLayout.RowCount = 6
        Me.averageLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.averageLayout.Padding = New System.Windows.Forms.Padding(0, 10, 0, 4)
        Me.averageLayout.Location = New System.Drawing.Point(0, 0)
        Me.averageLayout.Size = New System.Drawing.Size(706, 411)
        Me.averageLayout.TabIndex = 3
        Me.averageLayout.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.averageLayout.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.averageLayout.Name = "averageLayout"
        Me.averageLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.averageLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.averageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.averageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.averageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.averageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.averageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.averageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.averageLayout.Controls.Add(Me.purchaseAmountLabel, 0, 0)
        Me.averageLayout.Controls.Add(Me.purchaseAmountBox, 1, 0)
        Me.averageLayout.Controls.Add(Me.purchasePriceLabel, 0, 1)
        Me.averageLayout.Controls.Add(Me.purchasePriceBox, 1, 1)
        Me.averageLayout.Controls.Add(Me.purchaseActions, 0, 2)
        Me.averageLayout.SetColumnSpan(Me.purchaseActions, 2)
        Me.averageLayout.Controls.Add(Me.averageNote, 0, 3)
        Me.averageLayout.SetColumnSpan(Me.averageNote, 2)
        Me.averageLayout.Controls.Add(Me.purchaseOutput, 0, 4)
        Me.averageLayout.SetColumnSpan(Me.purchaseOutput, 2)
        Me.averageLayout.Controls.Add(Me.purchaseGrid, 0, 5)
        Me.averageLayout.SetColumnSpan(Me.purchaseGrid, 2)
        '
        'purchaseAmountBox
        '
        Me.purchaseAmountBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.purchaseAmountBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.purchaseAmountBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.purchaseAmountBox.Location = New System.Drawing.Point(190, 15)
        Me.purchaseAmountBox.Size = New System.Drawing.Size(499, 23)
        Me.purchaseAmountBox.TabIndex = 1
        Me.purchaseAmountBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.purchaseAmountBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.purchaseAmountBox.Name = "purchaseAmountBox"
        '
        'purchaseAmountLabel
        '
        Me.purchaseAmountLabel.Text = "Amount spent ($)"
        Me.purchaseAmountLabel.AutoSize = True
        Me.purchaseAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.purchaseAmountLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.purchaseAmountLabel.Location = New System.Drawing.Point(3, 16)
        Me.purchaseAmountLabel.Size = New System.Drawing.Size(175, 15)
        Me.purchaseAmountLabel.TabIndex = 0
        Me.purchaseAmountLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.purchaseAmountLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.purchaseAmountLabel.Name = "purchaseAmountLabel"
        '
        'purchasePriceBox
        '
        Me.purchasePriceBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.purchasePriceBox.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.purchasePriceBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.purchasePriceBox.Location = New System.Drawing.Point(190, 48)
        Me.purchasePriceBox.Size = New System.Drawing.Size(499, 23)
        Me.purchasePriceBox.TabIndex = 3
        Me.purchasePriceBox.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.purchasePriceBox.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.purchasePriceBox.Name = "purchasePriceBox"
        '
        'purchasePriceLabel
        '
        Me.purchasePriceLabel.Text = "Purchase price"
        Me.purchasePriceLabel.AutoSize = True
        Me.purchasePriceLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.purchasePriceLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 6)
        Me.purchasePriceLabel.Location = New System.Drawing.Point(3, 49)
        Me.purchasePriceLabel.Size = New System.Drawing.Size(175, 15)
        Me.purchasePriceLabel.TabIndex = 2
        Me.purchasePriceLabel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.purchasePriceLabel.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.purchasePriceLabel.Name = "purchasePriceLabel"
        '
        'purchaseActions
        '
        Me.purchaseActions.AutoSize = True
        Me.purchaseActions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.purchaseActions.WrapContents = True
        Me.purchaseActions.Location = New System.Drawing.Point(3, 79)
        Me.purchaseActions.Size = New System.Drawing.Size(686, 41)
        Me.purchaseActions.TabIndex = 4
        Me.purchaseActions.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.purchaseActions.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.purchaseActions.Name = "purchaseActions"
        Me.purchaseActions.Controls.Add(Me.addButton)
        Me.purchaseActions.Controls.Add(Me.removePurchaseButton)
        Me.purchaseActions.Controls.Add(Me.useAverageButton)
        '
        'addButton
        '
        Me.addButton.Text = "Add purchase"
        Me.addButton.AutoSize = True
        Me.addButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.addButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.addButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.addButton.UseVisualStyleBackColor = False
        Me.addButton.Location = New System.Drawing.Point(3, 3)
        Me.addButton.Size = New System.Drawing.Size(111, 33)
        Me.addButton.TabIndex = 0
        Me.addButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.addButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.addButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.addButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.addButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.addButton.Name = "addButton"
        '
        'removePurchaseButton
        '
        Me.removePurchaseButton.Text = "Remove selected"
        Me.removePurchaseButton.AutoSize = True
        Me.removePurchaseButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.removePurchaseButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.removePurchaseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.removePurchaseButton.UseVisualStyleBackColor = False
        Me.removePurchaseButton.Location = New System.Drawing.Point(120, 3)
        Me.removePurchaseButton.Size = New System.Drawing.Size(130, 33)
        Me.removePurchaseButton.TabIndex = 1
        Me.removePurchaseButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.removePurchaseButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.removePurchaseButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.removePurchaseButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.removePurchaseButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.removePurchaseButton.Name = "removePurchaseButton"
        '
        'useAverageButton
        '
        Me.useAverageButton.Text = "Use average entry in Target P/L"
        Me.useAverageButton.AutoSize = True
        Me.useAverageButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.useAverageButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.useAverageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.useAverageButton.UseVisualStyleBackColor = False
        Me.useAverageButton.Location = New System.Drawing.Point(256, 3)
        Me.useAverageButton.Size = New System.Drawing.Size(176, 33)
        Me.useAverageButton.TabIndex = 2
        Me.useAverageButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.useAverageButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.useAverageButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.useAverageButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.useAverageButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.useAverageButton.Name = "useAverageButton"
        '
        'averageNote
        '
        Me.averageNote.Text = "Use purchases of the same asset in the same currency. The weighted average is total spend divided by total units."
        Me.averageNote.AutoSize = True
        Me.averageNote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.averageNote.Margin = New System.Windows.Forms.Padding(3, 8, 3, 8)
        Me.averageNote.Location = New System.Drawing.Point(3, 128)
        Me.averageNote.Size = New System.Drawing.Size(686, 34)
        Me.averageNote.TabIndex = 5
        Me.averageNote.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.averageNote.ForeColor = System.Drawing.Color.FromArgb(184, 184, 184)
        Me.averageNote.Name = "averageNote"
        '
        'purchaseOutput
        '
        Me.purchaseOutput.Multiline = True
        Me.purchaseOutput.ReadOnly = True
        Me.purchaseOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.purchaseOutput.Dock = System.Windows.Forms.DockStyle.Fill
        Me.purchaseOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.purchaseOutput.WordWrap = True
        Me.purchaseOutput.MinimumSize = New System.Drawing.Size(0, 100)
        Me.purchaseOutput.Location = New System.Drawing.Point(3, 166)
        Me.purchaseOutput.Size = New System.Drawing.Size(686, 115)
        Me.purchaseOutput.TabIndex = 6
        Me.purchaseOutput.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        Me.purchaseOutput.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.purchaseOutput.Name = "purchaseOutput"
        '
        'purchaseGrid
        '
        Me.purchaseGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.purchaseGrid.ReadOnly = True
        Me.purchaseGrid.AllowUserToAddRows = False
        Me.purchaseGrid.AllowUserToDeleteRows = False
        Me.purchaseGrid.AllowUserToResizeRows = False
        Me.purchaseGrid.MultiSelect = False
        Me.purchaseGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.purchaseGrid.RowHeadersVisible = False
        Me.purchaseGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.purchaseGrid.EnableHeadersVisualStyles = False
        Me.purchaseGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single
        Me.purchaseGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.purchaseGrid.Location = New System.Drawing.Point(3, 287)
        Me.purchaseGrid.Size = New System.Drawing.Size(686, 117)
        Me.purchaseGrid.TabIndex = 7
        Me.purchaseGrid.Name = "purchaseGrid"
        Me.purchaseGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.purchaseAmountColumn, Me.purchasePriceColumn, Me.purchaseQuantityColumn})
        purchaseGridCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        purchaseGridCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 45)
        purchaseGridCellStyle.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        purchaseGridCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 103, 192)
        purchaseGridCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.purchaseGrid.DefaultCellStyle = purchaseGridCellStyle
        purchaseGridHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        purchaseGridHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True
        purchaseGridHeaderStyle.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        purchaseGridHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        purchaseGridHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        purchaseGridHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.purchaseGrid.ColumnHeadersDefaultCellStyle = purchaseGridHeaderStyle
        Me.purchaseGrid.BackgroundColor = System.Drawing.Color.FromArgb(43, 43, 43)
        Me.purchaseGrid.GridColor = System.Drawing.Color.FromArgb(58, 58, 58)
        '
        'purchaseAmountColumn
        '
        Me.purchaseAmountColumn.HeaderText = "Amount spent"
        Me.purchaseAmountColumn.ReadOnly = True
        Me.purchaseAmountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.purchaseAmountColumn.Name = "purchaseAmountColumn"
        '
        'purchasePriceColumn
        '
        Me.purchasePriceColumn.HeaderText = "Purchase price"
        Me.purchasePriceColumn.ReadOnly = True
        Me.purchasePriceColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.purchasePriceColumn.Name = "purchasePriceColumn"
        '
        'purchaseQuantityColumn
        '
        Me.purchaseQuantityColumn.HeaderText = "Quantity"
        Me.purchaseQuantityColumn.ReadOnly = True
        Me.purchaseQuantityColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.purchaseQuantityColumn.Name = "purchaseQuantityColumn"
        '
        'footer
        '
        Me.footer.AutoSize = True
        Me.footer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.footer.WrapContents = True
        Me.footer.Location = New System.Drawing.Point(17, 549)
        Me.footer.Size = New System.Drawing.Size(706, 44)
        Me.footer.TabIndex = 3
        Me.footer.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.footer.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.footer.Name = "footer"
        Me.footer.Controls.Add(Me.copyButton)
        Me.footer.Controls.Add(Me.closeButton)
        '
        'copyButton
        '
        Me.copyButton.Text = "Copy summary"
        Me.copyButton.AutoSize = True
        Me.copyButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.copyButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.copyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.copyButton.UseVisualStyleBackColor = False
        Me.copyButton.Location = New System.Drawing.Point(3, 3)
        Me.copyButton.Size = New System.Drawing.Size(115, 33)
        Me.copyButton.TabIndex = 0
        Me.copyButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.copyButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.copyButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.copyButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.copyButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.copyButton.Name = "copyButton"
        '
        'closeButton
        '
        Me.closeButton.Text = "Close"
        Me.closeButton.AutoSize = True
        Me.closeButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.closeButton.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        Me.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.closeButton.UseVisualStyleBackColor = False
        Me.closeButton.Location = New System.Drawing.Point(124, 3)
        Me.closeButton.Size = New System.Drawing.Size(75, 33)
        Me.closeButton.TabIndex = 1
        Me.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.closeButton.BackColor = System.Drawing.Color.FromArgb(55, 55, 55)
        Me.closeButton.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.closeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 80, 80)
        Me.closeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(65, 65, 65)
        Me.closeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(48, 48, 48)
        Me.closeButton.Name = "closeButton"
        '
        'AdvancedCalculationsForm
        '
        Me.Font = System.Drawing.SystemFonts.MessageBoxFont
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.closeButton
        Me.BackColor = System.Drawing.Color.FromArgb(32, 32, 32)
        Me.ForeColor = System.Drawing.Color.FromArgb(243, 243, 243)
        Me.ClientSize = New System.Drawing.Size(740, 610)
        Me.Controls.Add(Me.root)
        Me.MinimumSize = New System.Drawing.Size(650, 540)
        Me.MinimizeBox = False
        Me.Name = "AdvancedCalculationsForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Advanced investment calculations"
        CType(Me.scenarioGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.purchaseGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.footer.ResumeLayout(False)
        Me.footer.PerformLayout()
        Me.purchaseActions.ResumeLayout(False)
        Me.purchaseActions.PerformLayout()
        Me.averageLayout.ResumeLayout(False)
        Me.averageLayout.PerformLayout()
        Me.scenarioLayout.ResumeLayout(False)
        Me.scenarioLayout.PerformLayout()
        Me.riskLayout.ResumeLayout(False)
        Me.riskLayout.PerformLayout()
        Me.targetLayout.ResumeLayout(False)
        Me.targetLayout.PerformLayout()
        Me.pageHost.ResumeLayout(False)
        Me.positionInputs.ResumeLayout(False)
        Me.positionInputs.PerformLayout()
        Me.navigation.ResumeLayout(False)
        Me.navigation.PerformLayout()
        Me.root.ResumeLayout(False)
        Me.root.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents root As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents navigation As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents targetPageButton As System.Windows.Forms.Button
    Friend WithEvents riskPageButton As System.Windows.Forms.Button
    Friend WithEvents scenarioPageButton As System.Windows.Forms.Button
    Friend WithEvents averagePageButton As System.Windows.Forms.Button
    Friend WithEvents positionInputs As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents capitalBox As System.Windows.Forms.TextBox
    Friend WithEvents leverageBox As System.Windows.Forms.TextBox
    Friend WithEvents entryBox As System.Windows.Forms.TextBox
    Friend WithEvents sideBox As Global.ThemedComboBox
    Friend WithEvents capitalLabel As System.Windows.Forms.Label
    Friend WithEvents leverageLabel As System.Windows.Forms.Label
    Friend WithEvents entryLabel As System.Windows.Forms.Label
    Friend WithEvents sideLabel As System.Windows.Forms.Label
    Friend WithEvents pageHost As System.Windows.Forms.Panel
    Friend WithEvents targetLayout As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents modeBox As Global.ThemedComboBox
    Friend WithEvents targetModeLabel As System.Windows.Forms.Label
    Friend WithEvents targetBox As System.Windows.Forms.TextBox
    Friend WithEvents targetValueLabel As System.Windows.Forms.Label
    Friend WithEvents targetNote As System.Windows.Forms.Label
    Friend WithEvents targetOutput As System.Windows.Forms.TextBox
    Friend WithEvents riskLayout As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents takeProfitBox As System.Windows.Forms.TextBox
    Friend WithEvents takeProfitLabel As System.Windows.Forms.Label
    Friend WithEvents stopLossBox As System.Windows.Forms.TextBox
    Friend WithEvents stopLossLabel As System.Windows.Forms.Label
    Friend WithEvents riskBudgetBox As System.Windows.Forms.TextBox
    Friend WithEvents riskBudgetLabel As System.Windows.Forms.Label
    Friend WithEvents riskNote As System.Windows.Forms.Label
    Friend WithEvents riskOutput As System.Windows.Forms.TextBox
    Friend WithEvents scenarioLayout As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents scenarioStepBox As System.Windows.Forms.TextBox
    Friend WithEvents scenarioStepLabel As System.Windows.Forms.Label
    Friend WithEvents scenarioStatus As System.Windows.Forms.Label
    Friend WithEvents exportButton As System.Windows.Forms.Button
    Friend WithEvents scenarioGrid As System.Windows.Forms.DataGridView
    Friend WithEvents scenarioChangeColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents scenarioTargetColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents scenarioProfitColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents scenarioRoiColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents averageLayout As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents purchaseAmountBox As System.Windows.Forms.TextBox
    Friend WithEvents purchaseAmountLabel As System.Windows.Forms.Label
    Friend WithEvents purchasePriceBox As System.Windows.Forms.TextBox
    Friend WithEvents purchasePriceLabel As System.Windows.Forms.Label
    Friend WithEvents purchaseActions As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents addButton As System.Windows.Forms.Button
    Friend WithEvents removePurchaseButton As System.Windows.Forms.Button
    Friend WithEvents useAverageButton As System.Windows.Forms.Button
    Friend WithEvents averageNote As System.Windows.Forms.Label
    Friend WithEvents purchaseOutput As System.Windows.Forms.TextBox
    Friend WithEvents purchaseGrid As System.Windows.Forms.DataGridView
    Friend WithEvents purchaseAmountColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents purchasePriceColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents purchaseQuantityColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents footer As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents copyButton As System.Windows.Forms.Button
    Friend WithEvents closeButton As System.Windows.Forms.Button
End Class
