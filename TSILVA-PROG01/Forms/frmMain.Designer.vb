<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ClsViagens", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Viagem")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Descritivo")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Tipo_Viagem", -1, Nothing, 0, Infragistics.Win.UltraWinGrid.SortIndicator.Ascending, False)
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("SIGLA_Tipo_Viagem")
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("DESC_Tipo_Viagem")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Viatura")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Viatura")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Rota")
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Data_Viagem")
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Dia_Semana")
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ETD")
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ATD")
        Dim UltraGridColumn13 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Motorista")
        Dim UltraGridColumn14 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Nome_Motorista")
        Dim UltraGridColumn15 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Num_Paragens")
        Dim UltraGridColumn16 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FLG_Estado")
        Dim UltraGridColumn17 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Num_KM")
        Dim UltraGridColumn18 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FLG_Ativo")
        Dim UltraGridColumn19 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Lista_VParagens")
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("Lista_VParagens", 0)
        Dim UltraGridColumn20 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Viagem")
        Dim UltraGridColumn21 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Paragem")
        Dim UltraGridColumn22 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Ordem")
        Dim UltraGridColumn23 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Descritivo")
        Dim UltraGridColumn24 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ETD")
        Dim UltraGridColumn25 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ATD")
        Dim UltraGridColumn26 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Loc01")
        Dim UltraGridColumn27 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Loc02")
        Dim UltraGridColumn28 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Localizacao")
        Dim UltraGridColumn29 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FLG_Ativo")
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ClsViagem_Passageiros", -1)
        Dim UltraGridColumn30 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Viagem")
        Dim UltraGridColumn33 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Passageiro")
        Dim UltraGridColumn48 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Nome")
        Dim UltraGridColumn34 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Paragem_Inicio")
        Dim UltraGridColumn35 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Paragem_Fim")
        Dim UltraGridColumn49 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Destino_Descritivo")
        Dim UltraGridColumn36 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Desconto")
        Dim UltraGridColumn37 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FLG_Ida_Volta")
        Dim UltraGridColumn46 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Preco")
        Dim UltraGridColumn47 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FLG_Ativo")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ClsViagem_Paragens", -1)
        Dim UltraGridColumn39 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Viagem")
        Dim UltraGridColumn31 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Cod_Paragem")
        Dim UltraGridColumn32 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Ordem")
        Dim UltraGridColumn40 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Descritivo")
        Dim UltraGridColumn41 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ETD")
        Dim UltraGridColumn42 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ATD")
        Dim UltraGridColumn43 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Loc01")
        Dim UltraGridColumn44 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Loc02")
        Dim UltraGridColumn45 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Localizacao")
        Dim UltraGridColumn38 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("FLG_Ativo")
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("Num_KM")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl()
        Me.xtpViagens = New DevExpress.XtraTab.XtraTabPage()
        Me.ugViagens = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.xtpMapa = New DevExpress.XtraTab.XtraTabPage()
        Me.WebView21 = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.xtpPassageiro = New DevExpress.XtraTab.XtraTabPage()
        Me.btnContinuar = New System.Windows.Forms.Button()
        Me.ugPassageiros = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextEditParagem = New DevExpress.XtraEditors.TextEdit()
        Me.xtpParagens = New DevExpress.XtraTab.XtraTabPage()
        Me.UltraLiveTileView1 = New Infragistics.Win.UltraWinLiveTileView.UltraLiveTileView()
        Me.cmsViagens = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cmsIniciar = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.mHora_TE = New DevExpress.XtraEditors.TextEdit()
        Me.lblDescritivo = New System.Windows.Forms.Label()
        Me.ugParagens = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1.SuspendLayout()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.xtpViagens.SuspendLayout()
        CType(Me.ugViagens, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtpMapa.SuspendLayout()
        CType(Me.WebView21, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtpPassageiro.SuspendLayout()
        CType(Me.ugPassageiros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextEditParagem.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtpParagens.SuspendLayout()
        CType(Me.UltraLiveTileView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.cmsViagens.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.mHora_TE.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ugParagens, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.XtraTabControl1)
        Me.Panel1.Location = New System.Drawing.Point(583, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1164, 653)
        Me.Panel1.TabIndex = 0
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.xtpViagens
        Me.XtraTabControl1.Size = New System.Drawing.Size(1164, 653)
        Me.XtraTabControl1.TabIndex = 0
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.xtpViagens, Me.xtpMapa, Me.xtpPassageiro, Me.xtpParagens})
        '
        'xtpViagens
        '
        Me.xtpViagens.Controls.Add(Me.ugViagens)
        Me.xtpViagens.Name = "xtpViagens"
        Me.xtpViagens.Size = New System.Drawing.Size(1162, 628)
        Me.xtpViagens.Text = "Viagens"
        '
        'ugViagens
        '
        Appearance1.BackColor = System.Drawing.SystemColors.Window
        Appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Me.ugViagens.DisplayLayout.Appearance = Appearance1
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn4.Header.VisiblePosition = 3
        UltraGridColumn5.Header.VisiblePosition = 4
        UltraGridColumn6.Header.VisiblePosition = 5
        UltraGridColumn7.Header.VisiblePosition = 6
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn9.Header.VisiblePosition = 8
        UltraGridColumn10.Header.VisiblePosition = 9
        UltraGridColumn11.Header.VisiblePosition = 10
        UltraGridColumn12.Header.VisiblePosition = 11
        UltraGridColumn13.Header.VisiblePosition = 12
        UltraGridColumn14.Header.VisiblePosition = 13
        UltraGridColumn15.Header.VisiblePosition = 14
        UltraGridColumn16.Header.VisiblePosition = 15
        UltraGridColumn17.Header.VisiblePosition = 16
        UltraGridColumn18.Header.VisiblePosition = 17
        UltraGridColumn19.Header.VisiblePosition = 18
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12, UltraGridColumn13, UltraGridColumn14, UltraGridColumn15, UltraGridColumn16, UltraGridColumn17, UltraGridColumn18, UltraGridColumn19})
        UltraGridColumn20.Header.VisiblePosition = 0
        UltraGridColumn21.Header.VisiblePosition = 1
        UltraGridColumn22.Header.VisiblePosition = 2
        UltraGridColumn23.Header.VisiblePosition = 3
        UltraGridColumn24.Header.VisiblePosition = 4
        UltraGridColumn25.Header.VisiblePosition = 5
        UltraGridColumn26.Header.VisiblePosition = 6
        UltraGridColumn27.Header.VisiblePosition = 7
        UltraGridColumn28.Header.VisiblePosition = 8
        UltraGridColumn29.Header.VisiblePosition = 9
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn20, UltraGridColumn21, UltraGridColumn22, UltraGridColumn23, UltraGridColumn24, UltraGridColumn25, UltraGridColumn26, UltraGridColumn27, UltraGridColumn28, UltraGridColumn29})
        Me.ugViagens.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.ugViagens.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.ugViagens.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.ugViagens.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance2.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance2.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance2.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance2.BorderColor = System.Drawing.SystemColors.Window
        Me.ugViagens.DisplayLayout.GroupByBox.Appearance = Appearance2
        Appearance3.ForeColor = System.Drawing.SystemColors.GrayText
        Me.ugViagens.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance3
        Me.ugViagens.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Appearance4.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance4.BackColor2 = System.Drawing.SystemColors.Control
        Appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance4.ForeColor = System.Drawing.SystemColors.GrayText
        Me.ugViagens.DisplayLayout.GroupByBox.PromptAppearance = Appearance4
        Me.ugViagens.DisplayLayout.MaxColScrollRegions = 1
        Me.ugViagens.DisplayLayout.MaxRowScrollRegions = 1
        Appearance5.BackColor = System.Drawing.SystemColors.Window
        Appearance5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ugViagens.DisplayLayout.Override.ActiveCellAppearance = Appearance5
        Appearance6.BackColor = System.Drawing.SystemColors.Highlight
        Appearance6.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.ugViagens.DisplayLayout.Override.ActiveRowAppearance = Appearance6
        Me.ugViagens.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.ugViagens.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance7.BackColor = System.Drawing.SystemColors.Window
        Me.ugViagens.DisplayLayout.Override.CardAreaAppearance = Appearance7
        Appearance8.BorderColor = System.Drawing.Color.Silver
        Appearance8.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.ugViagens.DisplayLayout.Override.CellAppearance = Appearance8
        Me.ugViagens.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Me.ugViagens.DisplayLayout.Override.CellPadding = 0
        Appearance9.BackColor = System.Drawing.SystemColors.Control
        Appearance9.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance9.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance9.BorderColor = System.Drawing.SystemColors.Window
        Me.ugViagens.DisplayLayout.Override.GroupByRowAppearance = Appearance9
        Appearance10.TextHAlignAsString = "Left"
        Me.ugViagens.DisplayLayout.Override.HeaderAppearance = Appearance10
        Me.ugViagens.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Me.ugViagens.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance11.BackColor = System.Drawing.SystemColors.Window
        Appearance11.BorderColor = System.Drawing.Color.Silver
        Me.ugViagens.DisplayLayout.Override.RowAppearance = Appearance11
        Me.ugViagens.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        Appearance12.BackColor = System.Drawing.SystemColors.ControlLight
        Me.ugViagens.DisplayLayout.Override.TemplateAddRowAppearance = Appearance12
        Me.ugViagens.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.ugViagens.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.ugViagens.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ugViagens.Location = New System.Drawing.Point(0, 0)
        Me.ugViagens.Name = "ugViagens"
        Me.ugViagens.Size = New System.Drawing.Size(1162, 628)
        Me.ugViagens.TabIndex = 0
        Me.ugViagens.Text = "UltraGrid1"
        '
        'xtpMapa
        '
        Me.xtpMapa.Controls.Add(Me.WebView21)
        Me.xtpMapa.Name = "xtpMapa"
        Me.xtpMapa.Size = New System.Drawing.Size(1162, 628)
        Me.xtpMapa.Text = "Mapa"
        '
        'WebView21
        '
        Me.WebView21.AllowExternalDrop = True
        Me.WebView21.CreationProperties = Nothing
        Me.WebView21.DefaultBackgroundColor = System.Drawing.Color.White
        Me.WebView21.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WebView21.Location = New System.Drawing.Point(0, 0)
        Me.WebView21.Name = "WebView21"
        Me.WebView21.Size = New System.Drawing.Size(1162, 628)
        Me.WebView21.TabIndex = 0
        Me.WebView21.ZoomFactor = 1.0R
        '
        'xtpPassageiro
        '
        Me.xtpPassageiro.Controls.Add(Me.btnContinuar)
        Me.xtpPassageiro.Controls.Add(Me.ugPassageiros)
        Me.xtpPassageiro.Controls.Add(Me.Label1)
        Me.xtpPassageiro.Controls.Add(Me.TextEditParagem)
        Me.xtpPassageiro.Name = "xtpPassageiro"
        Me.xtpPassageiro.Size = New System.Drawing.Size(1162, 628)
        Me.xtpPassageiro.Text = "Passageiro"
        '
        'btnContinuar
        '
        Me.btnContinuar.Location = New System.Drawing.Point(350, 75)
        Me.btnContinuar.Name = "btnContinuar"
        Me.btnContinuar.Size = New System.Drawing.Size(168, 45)
        Me.btnContinuar.TabIndex = 3
        Me.btnContinuar.Text = "Continuar Viagem"
        Me.btnContinuar.UseVisualStyleBackColor = True
        '
        'ugPassageiros
        '
        Appearance13.BackColor = System.Drawing.Color.White
        Me.ugPassageiros.DisplayLayout.Appearance = Appearance13
        UltraGridColumn30.Header.VisiblePosition = 0
        UltraGridColumn33.Header.VisiblePosition = 1
        UltraGridColumn48.Header.VisiblePosition = 2
        UltraGridColumn34.Header.VisiblePosition = 3
        UltraGridColumn35.Header.VisiblePosition = 4
        UltraGridColumn49.Header.VisiblePosition = 5
        UltraGridColumn36.Header.VisiblePosition = 6
        UltraGridColumn37.Header.VisiblePosition = 7
        UltraGridColumn46.Header.VisiblePosition = 8
        UltraGridColumn47.Header.VisiblePosition = 9
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn30, UltraGridColumn33, UltraGridColumn48, UltraGridColumn34, UltraGridColumn35, UltraGridColumn49, UltraGridColumn36, UltraGridColumn37, UltraGridColumn46, UltraGridColumn47})
        Me.ugPassageiros.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.ugPassageiros.DisplayLayout.EmptyRowSettings.ShowEmptyRows = True
        Me.ugPassageiros.DisplayLayout.MaxColScrollRegions = 1
        Me.ugPassageiros.DisplayLayout.MaxRowScrollRegions = 1
        Appearance14.BackColor = System.Drawing.Color.Transparent
        Me.ugPassageiros.DisplayLayout.Override.CardAreaAppearance = Appearance14
        Me.ugPassageiros.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance15.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance15.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance15.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance15.FontData.BoldAsString = "True"
        Appearance15.FontData.Name = "Arial"
        Appearance15.FontData.SizeInPoints = 10.0!
        Appearance15.ForeColor = System.Drawing.Color.White
        Appearance15.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.ugPassageiros.DisplayLayout.Override.HeaderAppearance = Appearance15
        Me.ugPassageiros.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Appearance16.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance16.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance16.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.ugPassageiros.DisplayLayout.Override.RowSelectorAppearance = Appearance16
        Appearance17.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance17.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance17.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.ugPassageiros.DisplayLayout.Override.SelectedRowAppearance = Appearance17
        Me.ugPassageiros.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.ugPassageiros.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.ugPassageiros.Dock = System.Windows.Forms.DockStyle.Right
        Me.ugPassageiros.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.ugPassageiros.Location = New System.Drawing.Point(861, 0)
        Me.ugPassageiros.Name = "ugPassageiros"
        Me.ugPassageiros.Size = New System.Drawing.Size(301, 628)
        Me.ugPassageiros.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(346, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(163, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "PASSE O CARTÃO"
        '
        'TextEditParagem
        '
        Me.TextEditParagem.Location = New System.Drawing.Point(318, 49)
        Me.TextEditParagem.Name = "TextEditParagem"
        Me.TextEditParagem.Size = New System.Drawing.Size(231, 20)
        Me.TextEditParagem.TabIndex = 0
        '
        'xtpParagens
        '
        Me.xtpParagens.Controls.Add(Me.UltraLiveTileView1)
        Me.xtpParagens.Name = "xtpParagens"
        Me.xtpParagens.Size = New System.Drawing.Size(1162, 628)
        Me.xtpParagens.Text = "Paragens"
        '
        'UltraLiveTileView1
        '
        Me.UltraLiveTileView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraLiveTileView1.Location = New System.Drawing.Point(0, 0)
        Me.UltraLiveTileView1.Name = "UltraLiveTileView1"
        Me.UltraLiveTileView1.Size = New System.Drawing.Size(1162, 628)
        Me.UltraLiveTileView1.TabIndex = 0
        Me.UltraLiveTileView1.Text = "UltraLiveTileView1"
        '
        'cmsViagens
        '
        Me.cmsViagens.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.cmsIniciar})
        Me.cmsViagens.Name = "cmsViagens"
        Me.cmsViagens.Size = New System.Drawing.Size(107, 26)
        '
        'cmsIniciar
        '
        Me.cmsIniciar.Image = Global.DEMO_BACKOFFICE.My.Resources.Resources._next
        Me.cmsIniciar.Name = "cmsIniciar"
        Me.cmsIniciar.Size = New System.Drawing.Size(106, 22)
        Me.cmsIniciar.Text = "Iniciar"
        '
        'lblWelcome
        '
        Me.lblWelcome.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.Location = New System.Drawing.Point(129, 12)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(327, 20)
        Me.lblWelcome.TabIndex = 1
        Me.lblWelcome.Text = "Bem-vindo, nome motorista."
        Me.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.Controls.Add(Me.mHora_TE)
        Me.Panel2.Controls.Add(Me.lblDescritivo)
        Me.Panel2.Controls.Add(Me.ugParagens)
        Me.Panel2.Controls.Add(Me.PictureBox2)
        Me.Panel2.Controls.Add(Me.PictureBox1)
        Me.Panel2.Controls.Add(Me.lblWelcome)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(590, 653)
        Me.Panel2.TabIndex = 2
        '
        'mHora_TE
        '
        Me.mHora_TE.Location = New System.Drawing.Point(133, 51)
        Me.mHora_TE.Name = "mHora_TE"
        Me.mHora_TE.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 25.0!)
        Me.mHora_TE.Properties.Appearance.Options.UseFont = True
        Me.mHora_TE.Properties.Appearance.Options.UseTextOptions = True
        Me.mHora_TE.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.mHora_TE.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.mHora_TE.Size = New System.Drawing.Size(323, 46)
        Me.mHora_TE.TabIndex = 7
        '
        'lblDescritivo
        '
        Me.lblDescritivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescritivo.Location = New System.Drawing.Point(130, 32)
        Me.lblDescritivo.Name = "lblDescritivo"
        Me.lblDescritivo.Size = New System.Drawing.Size(323, 16)
        Me.lblDescritivo.TabIndex = 5
        Me.lblDescritivo.Text = "Paragens da Viagem: VIURB-001"
        Me.lblDescritivo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ugParagens
        '
        Me.ugParagens.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Appearance18.BackColor = System.Drawing.Color.White
        Me.ugParagens.DisplayLayout.Appearance = Appearance18
        UltraGridColumn39.Header.VisiblePosition = 0
        UltraGridColumn31.Header.VisiblePosition = 1
        UltraGridColumn32.Header.VisiblePosition = 2
        UltraGridColumn40.Header.VisiblePosition = 3
        UltraGridColumn41.Format = "dd/MM HH:mm"
        UltraGridColumn41.Header.VisiblePosition = 4
        UltraGridColumn42.Format = "dd/MM HH:mm"
        UltraGridColumn42.Header.VisiblePosition = 5
        UltraGridColumn43.Header.VisiblePosition = 6
        UltraGridColumn44.Header.VisiblePosition = 7
        UltraGridColumn45.Header.VisiblePosition = 8
        UltraGridColumn38.Header.VisiblePosition = 9
        UltraGridColumn50.Header.VisiblePosition = 10
        UltraGridColumn50.Hidden = True
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn39, UltraGridColumn31, UltraGridColumn32, UltraGridColumn40, UltraGridColumn41, UltraGridColumn42, UltraGridColumn43, UltraGridColumn44, UltraGridColumn45, UltraGridColumn38, UltraGridColumn50})
        Me.ugParagens.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.ugParagens.DisplayLayout.EmptyRowSettings.ShowEmptyRows = True
        Me.ugParagens.DisplayLayout.MaxColScrollRegions = 1
        Me.ugParagens.DisplayLayout.MaxRowScrollRegions = 1
        Appearance19.BackColor = System.Drawing.Color.Transparent
        Me.ugParagens.DisplayLayout.Override.CardAreaAppearance = Appearance19
        Me.ugParagens.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Appearance20.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance20.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance20.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance20.FontData.BoldAsString = "True"
        Appearance20.FontData.Name = "Arial"
        Appearance20.FontData.SizeInPoints = 10.0!
        Appearance20.ForeColor = System.Drawing.Color.White
        Appearance20.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.ugParagens.DisplayLayout.Override.HeaderAppearance = Appearance20
        Me.ugParagens.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Appearance21.BackColor = System.Drawing.Color.FromArgb(CType(CType(89, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(214, Byte), Integer))
        Appearance21.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(150, Byte), Integer))
        Appearance21.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.ugParagens.DisplayLayout.Override.RowSelectorAppearance = Appearance21
        Appearance22.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(148, Byte), Integer))
        Appearance22.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(149, Byte), Integer), CType(CType(21, Byte), Integer))
        Appearance22.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.ugParagens.DisplayLayout.Override.SelectedRowAppearance = Appearance22
        Me.ugParagens.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.ugParagens.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.ugParagens.Location = New System.Drawing.Point(12, 103)
        Me.ugParagens.Name = "ugParagens"
        Me.ugParagens.Size = New System.Drawing.Size(565, 384)
        Me.ugParagens.TabIndex = 4
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Image = Global.DEMO_BACKOFFICE.My.Resources.Resources.sair
        Me.PictureBox2.Location = New System.Drawing.Point(3, 613)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(165, 37)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.Image = Global.DEMO_BACKOFFICE.My.Resources.Resources._Default
        Me.PictureBox1.Location = New System.Drawing.Point(12, 500)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(150, 150)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1747, 653)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmMain"
        Me.Text = "ATLAS - Motorista"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.xtpViagens.ResumeLayout(False)
        CType(Me.ugViagens, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtpMapa.ResumeLayout(False)
        CType(Me.WebView21, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtpPassageiro.ResumeLayout(False)
        Me.xtpPassageiro.PerformLayout()
        CType(Me.ugPassageiros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextEditParagem.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtpParagens.ResumeLayout(False)
        CType(Me.UltraLiveTileView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.cmsViagens.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.mHora_TE.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ugParagens, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents xtpViagens As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents xtpMapa As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents xtpParagens As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents ugViagens As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents cmsViagens As ContextMenuStrip
    Friend WithEvents cmsIniciar As ToolStripMenuItem
    Friend WithEvents WebView21 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents lblWelcome As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblDescritivo As Label
    Friend WithEvents ugParagens As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents UltraLiveTileView1 As Infragistics.Win.UltraWinLiveTileView.UltraLiveTileView
    Friend WithEvents Timer1 As Timer
    Friend WithEvents mHora_TE As DevExpress.XtraEditors.TextEdit
    Friend WithEvents xtpPassageiro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Label1 As Label
    Friend WithEvents TextEditParagem As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btnContinuar As Button
    Friend WithEvents ugPassageiros As Infragistics.Win.UltraWinGrid.UltraGrid
End Class
